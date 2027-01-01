using System.Net.Sockets;
using StarTrack.Proto;
using StarTrack.Server.Channels;
using StarTrack.Server.Game;

namespace StarTrack.Server.Gate;

/// <summary>
/// One client TCP connection. Owns the two RC4 keystreams (read = KeyC2S, write = KeyS2C)
/// and a single writer so outbound frames keep the keystream in step, mirroring NetCore's
/// dedicated sending thread.
/// </summary>
public sealed class ClientConnection(
    Socket socket, IRpcRouter router, PlayerProgressStore progressStore, ILogger logger,
    bool randomAtBonus = false) : IDisposable
{
    private readonly FrameDecoder _inbound = new(ProtocolKeys.ClientToServer);
    private readonly FrameEncoder _outbound = new(ProtocolKeys.ServerToClient);
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly byte[] _readBuffer = new byte[8192];
    private readonly ILogger _logger = logger;
    private readonly Socket _socket = socket;

    /// <summary>Story and world state for whoever is logged in on this socket.</summary>
    public Game.GameSession Session { get; } = new() { UseRandomAtBonus = randomAtBonus };

    /// <summary>Invoked once a login has attached an account, for the test-only live-session registry.</summary>
    public Action<ClientConnection>? SignedIn { get; set; }

    /// <summary>
    /// Optional warm-up the host installs ahead of the first login: awaited before sign-in starts so
    /// a login that arrives early joins the warm-up instead of racing it. Only the offline host sets
    /// it; the desktop server leaves it null.
    /// </summary>
    internal static Func<CancellationToken, Task>? LoginPrewarm { get; set; }

    public async Task RunAsync(CancellationToken ct)
    {
        while (true)
        {
            var count = await _socket.ReceiveAsync(_readBuffer, SocketFlags.None, ct);
            if (count == 0) return; // client closed

            _inbound.Feed(_readBuffer.AsSpan(0, count));
            foreach (var (type, msg) in _inbound.ReadAll())
            {
                await Dispatch(type, msg, ct);
            }
        }
    }

    private async Task Dispatch(MessageType type, ClientMessage msg, CancellationToken ct)
    {
        switch (type)
        {
            case MessageType.Login:
                await HandleLogin(msg.Login, ct);
                break;
            case MessageType.Rpc:
                // Two sockets on one account share one PlayerProgress, and nothing on that type is
                // thread-safe, so the whole batch -- routing and the snapshot that follows it -- runs
                // under the account's gate. Releasing between messages would let the other socket
                // mutate mid-snapshot.
                var gate = progressStore.GateFor(Session.Account);
                await gate.WaitAsync(ct);
                try
                {
                    var flushMode = FlushMode.None;
                    foreach (var rpc in msg.RpcPack)
                    {
                        await router.Route(this, rpc, ct);
                        var mode = ClassifyFlush(rpc);
                        if (mode > flushMode) flushMode = mode;
                    }
                    if (flushMode == FlushMode.Full)
                        await FlushProgressIfChanged(ct);
                    else if (flushMode == FlushMode.BattleOnly)
                    {
                        if (!await progressStore.SaveBattleOnlyIfChangedAsync(
                                Session.Account, Session.Progress, ct))
                            await FlushProgressIfChanged(ct);
                    }
                }
                finally
                {
                    gate.Release();
                }
                break;
            default:
                _logger.LogInformation("unexpected message type {Type}", type);
                break;
        }
    }

    private async Task HandleLogin(LoginMessage? login, CancellationToken ct)
    {
        var username = login?.Username ?? "(none)";
        var password = login is null ? "" : System.Text.Encoding.UTF8.GetString(login.Password);
        // Offline builds warm the design tables in the background from the moment the gate opens;
        // a login that arrives meanwhile waits for that instead of loading the same tables again.
        if (LoginPrewarm is { } prewarm) await prewarm(ct);

        var progress = await progressStore.SignInAsync(username, password, ct);
        if (progress is null)
        {
            // No session is attached and no established push follows, so the client stays on the
            // login scene instead of half-logging in on someone else's account. Errno carries
            // LoginErrno.LoginAuthError (16) so the client maps it to its own auth-failure text
            // ("无效的ID或者密码。") instead of the generic unknown-error dialog (0x0026 / 0x0000).
            await Send(MessageType.Login, new ClientMessage
            {
                LoginReply = new LoginReplyMessage { Success = false, Errno = 16 },
            }, ct);
            return;
        }

        Session.Account = PlayerProgressStore.NormalizeAccount(username);
        Session.AttachProgress(progress, progressStore);
        // An expired finished win still owes its 107 settlement; do it before the login syncs.
        Session.SettleExpiredBattleOnLogin();
        // Retire the previous daily cycle before the initial quest sync is assembled.
        Session.EnsureDailyQuestsOnLogin();
        SignedIn?.Invoke(this);
        // A save that is already past a story door catches up before it syncs, so the quests the
        // package hands out through a predecessor are in the journal it reads on this login.
        Session.OpenStoryFrontier();
        _logger.LogInformation("login from user {User}; data={Data}", username, login?.JsonData);

        await Send(MessageType.Login, new ClientMessage
        {
            LoginReply = new LoginReplyMessage { Success = true },
        }, ct);

        // Nothing else arrives from the client until we push NotifySessionEstablished, and
        // PlayerSession drops that push silently unless the reply above already set IsLoggedIn,
        // so the order here is load-bearing.
        await Send(MessageType.Rpc,
            new ClientMessage { RpcPack = { SessionChannel.NotifyEstablished() } }, ct);
    }

    private enum FlushMode { None = 0, BattleOnly = 1, Full = 2 }

    /// <summary>
    /// Which persistence a routed batch needs. Heartbeats and the public-chat poll touch no
    /// account progress; battle turn commands only move the action resume row; everything else
    /// (and any turn that settled the fight) takes the full save path.
    /// </summary>
    private FlushMode ClassifyFlush(RpcMessage rpc)
    {
        var cmd = rpc.Cmd();
        if (rpc.Index == RpcChannels.C2S_PlayerSession && cmd == 16) return FlushMode.None;
        if (rpc.Index == RpcChannels.C2S_PlayerChatRoom && cmd == 339) return FlushMode.None;
        if (rpc.Index == RpcChannels.C2S_PlayerBattle)
        {
            switch (cmd)
            {
                case 101: case 103: case 104: case 105: case 108:
                case 109: case 111: case 113: case 114: case 115:
                    return Session.LiveBattleNeedsFullProgressSave
                        ? FlushMode.Full : FlushMode.BattleOnly;
                default:
                    return FlushMode.Full;
            }
        }
        return FlushMode.Full;
    }

    /// <summary>
    /// Saves whatever this socket's session moved, skipping the write entirely when nothing did.
    /// Called at the end of an RPC batch rather than at each of the places that touch progress,
    /// because the snapshot has to be taken on the loop that is doing the mutating.
    /// </summary>
    public Task FlushProgressIfChanged(CancellationToken ct) => FlushAsync(force: false, ct);

    /// <summary>The last chance to persist before the connection goes away.</summary>
    public async Task FlushProgress(CancellationToken ct)
    {
        if (Session.Account.Length == 0) return;

        var gate = progressStore.GateFor(Session.Account);
        // The wait is bounded on purpose: a co-tenant that stopped reading mid batch must not turn
        // teardown into a hang, and flushing without the lock still beats losing the session tail.
        var locked = await gate.WaitAsync(TimeSpan.FromSeconds(5), ct);
        if (!locked)
            _logger.LogWarning("account gate for {Account} stayed busy; flushing unlocked", Session.Account);
        try
        {
            await FlushAsync(force: true, ct);
        }
        finally
        {
            if (locked) gate.Release();
        }
    }

    private Task FlushAsync(bool force, CancellationToken ct) => Session.Account.Length == 0
        ? Task.CompletedTask
        : force
            ? progressStore.FlushAsync(Session.Account, Session.Progress, ct)
            : progressStore.FlushIfChangedAsync(Session.Account, Session.Progress, ct);

    public async Task Send(MessageType type, ClientMessage message, CancellationToken ct)
    {
        var frame = _outbound.Encode(type, message);
        await _sendLock.WaitAsync(ct);
        try
        {
            await _socket.SendAsync(frame, SocketFlags.None, ct);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    public void Dispose()
    {
        // Do not abandon a training run here: its battle record is what lets the next login resume.
        // The next socket's TakeOverTrainingOwner clears the stale owner lock.
        _sendLock.Dispose();
        _socket.Dispose();
    }
}

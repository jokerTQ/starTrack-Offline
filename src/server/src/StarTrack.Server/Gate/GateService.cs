using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Options;
using StarTrack.Proto;

namespace StarTrack.Server.Gate;

/// <summary>
/// Plays NetCore's peer: accepts the client's TCP connection, splits the RC4 byte stream
/// into titan frames, and hands decoded messages to the RPC router.
/// </summary>
public sealed class GateService(
    IOptions<GateOptions> options,
    IRpcRouter router,
    Game.PlayerProgressStore progressStore,
    ILogger<GateService> logger) : BackgroundService
{
    private readonly GateOptions _options = options.Value;
    private TcpListener? _listener;

    /// <summary>
    /// The live connection per account, used only by the test-only /debug/gm endpoint. The game
    /// protocol never looks a connection up by name; sessions are socket-local.
    /// </summary>
    private static readonly ConcurrentDictionary<string, ClientConnection> Live = new(StringComparer.Ordinal);

    public static ClientConnection? Find(string account) =>
        Live.GetValueOrDefault(Game.PlayerProgressStore.NormalizeAccount(account));

    /// <summary>
    /// The accounts holding a socket at this instant, for the operator's lookup page. A snapshot
    /// can go stale between the call and the reply, which for a status column is harmless.
    /// </summary>
    public static IReadOnlyList<string> OnlineAccounts() => Live.Keys.Order(StringComparer.Ordinal).ToList();

    private static void Register(ClientConnection conn)
    {
        var account = conn.Session.Account;
        // A login is the account's new owner. The previous socket may have died without Dispose
        // (emulator kill, network drop), leaving PlayerProgress.TrainingOwner naming a GUID no live
        // request can clear -- every later 挑战 then answers 操作失败. Clear it unconditionally;
        // a client that reconnects cannot resume a half-open training anyway.
        conn.Session.TakeOverTrainingOwner();
        Live[account] = conn;
    }

    private static void Unregister(ClientConnection conn) =>
        ((ICollection<KeyValuePair<string, ClientConnection>>)Live)
        .Remove(new KeyValuePair<string, ClientConnection>(conn.Session.Account, conn));

    /// <summary>The port actually bound; non-zero once the gate has started.</summary>
    public int BoundPort => _listener is null ? 0 : ((IPEndPoint)_listener.LocalEndpoint).Port;

    public async Task StartedAsync(CancellationToken ct)
    {
        while (BoundPort == 0)
        {
            await Task.Delay(10, ct);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = IPAddress.TryParse(_options.Bind, out var ip) ? ip : IPAddress.Loopback;
        _listener = new TcpListener(host, _options.Port);
        _listener.Start();
        logger.LogInformation("gate listening on {Host}:{Port}", _options.Bind, BoundPort);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var socket = await _listener.AcceptSocketAsync(stoppingToken);
                _ = HandleClient(socket, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // shutting down
        }
        finally
        {
            _listener.Stop();
            logger.LogInformation("gate stopped");
        }
    }

    private async Task HandleClient(Socket socket, CancellationToken ct)
    {
        var remote = socket.RemoteEndPoint?.ToString() ?? "?";
        logger.LogInformation("client connected: {Remote}", remote);
        using var conn = new ClientConnection(socket, router, progressStore, logger,
            _options.RandomAtBonus);
        conn.SignedIn = Register;
        try
        {
            await conn.RunAsync(ct);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "client {Remote} ended with error", remote);
        }
        finally
        {
            Unregister(conn);
            // Shutdown cancels ct while connections are still being drained, so this deliberately
            // ignores it -- losing the tail of a session is the whole thing the save exists to stop.
            await conn.FlushProgress(CancellationToken.None);
            logger.LogInformation("client disconnected: {Remote}", remote);
        }
    }
}

public sealed class GateOptions
{
    public string Bind { get; set; } = "127.0.0.1";

    /// <summary>0 lets the OS pick a port; the client's baked ConfigLogin port must match.</summary>
    public int Port { get; set; } = 9400;

    /// <summary>
    /// Live fights roll a five-slot AT window. Tests that assert a recorded replay set this false
    /// so the authored case-None window stays deterministic.
    /// </summary>
    public bool RandomAtBonus { get; set; } = true;
}

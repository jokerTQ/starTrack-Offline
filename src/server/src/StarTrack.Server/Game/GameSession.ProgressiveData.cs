using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// ProgressiveData: the one counter the client asks the server to hold, and in this build exactly one
/// thing spends it -- <c>PanelEndlessTower</c> reads <c>GetData(cron.progressiveId).Count</c> as the
/// index into the purchase ladder before it prices a batch of keys.
///
/// The shape is unusually bare. Both replies are one string and nothing else: no error slot, no second
/// bucket, no way for the server to say "no" -- <c>HandleUpdateCmd</c> deserialises whatever arrives
/// and writes it into its dictionary keyed by the id the object itself names. So an update request has
/// to be answered with a row even when the account has no progress on it, because a silent one leaves
/// the tower panel's loading flag registered and its 钥匙不足 dialog never opens.
///
/// Login blocks on the sync, which is why it is answered first and unconditionally.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>ProgressiveDataRpcServerCmd: the whole dictionary, then one design row.</summary>
    private const uint ProgressiveSyncReq = 1;

    private const uint ProgressiveUpdateReq = 2;

    /// <summary>ProgressiveDataRpcClientCmd.</summary>
    private const uint ProgressiveSyncReply = 99;

    private const uint ProgressiveUpdateReply = 98;

    public IReadOnlyList<SyncChannels.Reply> HandleProgressiveRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            var designId = (int)rpc.Arg(1);
            return rpc.Cmd(ProgressiveSyncReq) switch
            {
                ProgressiveSyncReq => [ProgressiveReply(ProgressiveSyncReply, ProgressiveBook())],
                ProgressiveUpdateReq when designId > 0 =>
                    [ProgressiveReply(ProgressiveUpdateReply, ProgressiveValue(designId))],
                _ => [],
            };
        }
    }

    /// <summary>
    /// Everything the account has progress on, in the Lua-table dictionary <c>HandleSyncCmd</c>
    /// replaces its own map with. An untouched account is genuinely empty -- the client's
    /// <c>?? 0</c> reads the same first rung of the ladder either way -- so the rows the package ships
    /// but nothing in this build reads (2, 3 and 4) are not invented into it.
    /// </summary>
    private Dictionary<string, object> ProgressiveBook() =>
        _progress.Progressives.ToDictionary(
            pair => pair.Key.ToString(CultureInfo.InvariantCulture),
            pair => (object)ProgressiveValue(pair.Key));

    /// <summary>A row the account has stepped on, or a zero for one it has not.</summary>
    private object ProgressiveValue(int designId) =>
        _progress.Progressives.TryGetValue(designId, out var counter)
            ? new
            {
                id = designId,
                count = counter.Count,
                last_update = counter.LastUpdate,
            }
            : new { id = designId, count = 0, last_update = Now() };

    /// <summary>
    /// The counter a step is being recorded on, created at zero the first time the account earns one.
    /// </summary>
    private PlayerProgress.ProgressiveCounter OwnedProgressive(int designId)
    {
        if (!_progress.Progressives.TryGetValue(designId, out var counter))
            _progress.Progressives[designId] = counter =
                new PlayerProgress.ProgressiveCounter(0, Now());
        return counter;
    }

    /// <summary>
    /// What the ladder says without touching it. Reading the price has to be possible on its own: a row
    /// created only to look up a rung would survive as save state after the purchase it priced got
    /// refused, and the sync would then report a step the account never took.
    /// </summary>
    private int ProgressiveCount(int designId) =>
        _progress.Progressives.TryGetValue(designId, out var counter) ? counter.Count : 0;

    private static SyncChannels.Reply ProgressiveReply(uint cmd, object payload) =>
        new(RpcChannels.S2C_PlayerProgressiveData, cmd, Json: [JsonSerializer.Serialize(payload)]);
}

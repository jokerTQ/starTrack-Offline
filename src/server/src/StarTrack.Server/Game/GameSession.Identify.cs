using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 鉴定 on the wire: BackpackRpcCmd cmd 27 with no argument, answered by cmd 28 whose first two
/// ints are the BackpackRpcErrno PlayerBackpack checks (outer and inner both have to be 0) and whose
/// string is the IdentifyDatas payload.
///
/// The panel sends one request for the whole bag and closes its loading key only when the cmd-28
/// handler dispatches BackpackEvent(8), so even a request with nothing to pay answers Success with
/// three empty lists -- a refusal would be logged and the panel would stay locked.
///
/// Every stack whose container resolves is opened once per item (IdentifyTables.Roll), and every
/// resolved stack is consumed even when its draw happens to be empty -- the box is spent either way.
/// An identifying item the export could not resolve is left untouched: it is not in the remains bag,
/// so the panel never lists it.
/// </summary>
public sealed partial class GameSession
{
    // BackpackRpcCmd.
    private const uint IdentifyRequest = 27;
    private const uint IdentifyReply = 28;

    private IReadOnlyList<SyncChannels.Reply> Identify()
    {
        // Materialise the stacks first: the pay-out below rewrites _progress.Items when it consumes
        // them, and a dictionary cannot be walked while it is being written.
        var stacks = _progress.Items
            .Where(pair => pair.Value > 0 && IdentifyTables.ContainerFor(pair.Key) is not null)
            .OrderBy(pair => pair.Key)
            .Select(pair => (ItemId: pair.Key, Amount: pair.Value))
            .ToList();

        var payout = new IdentifyTables.Payout();
        foreach (var (itemId, amount) in stacks)
        {
            var container = IdentifyTables.ContainerFor(itemId)!;
            // A stack of N boxes is N openings: each one draws its own pool.
            for (var open = 0; open < amount; open++)
                payout.Merge(IdentifyTables.Roll(container, Random.Shared));
        }

        var replies = new List<SyncChannels.Reply>();
        foreach (var (type, amount) in payout.Currencies)
        {
            AddCurrency(type, amount);
            replies.Add(CurrencyReply(type));
        }
        foreach (var (id, amount) in payout.Items) AddItem(id, amount);
        // GrantRole pushes the role, its level frame and the bag cells it was created with, so its
        // own replies already carry a bag frame -- the consume push below still follows it.
        foreach (var (id, amount) in payout.Roles) GrantRole(id, amount, replies);
        foreach (var (itemId, amount) in stacks) AddItem(itemId, -amount);
        if (payout.Items.Count > 0 || payout.Roles.Count > 0 || stacks.Count > 0) replies.Add(BackpackReply());

        replies.Add(new(RpcChannels.S2C_PlayerBackpack, IdentifyReply,
            IntArgs: [0, 0],
            Json: [JsonSerializer.Serialize(new
            {
                identify = new
                {
                    item = payout.Items,
                    currency = payout.Currencies,
                    role = payout.Roles,
                },
            })],
            EchoId: true));
        return replies;
    }
}

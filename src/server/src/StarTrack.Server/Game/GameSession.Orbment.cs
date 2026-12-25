using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The 导力器 on the wire: what the client is told about a build, and what it takes to change one.
///
/// Six requests arrive on C2S_PlayerOrbment and each has one answer, either the operation's own
/// command or 65535 with an <c>OrbmentRpcErrno</c>. The refusal matters as much as the confirmation:
/// PlayerOrbment waits on an AsyncOp for events 4..9 and only event 255 interrupts it, so silence
/// is a hung panel rather than a no-op.
///
/// Three rules the reply order is built around:
///
/// - The backpack push goes out first. HandleInsertQuartzCmd resolves the sid through bag 8's derived
///   list and returns without dispatching anything when the lookup misses, which would leave the very
///   op the client is waiting on unfired. The same holds for the promotion, whose re-insert reads the
///   cell back out of the bag it names.
/// - The role goes out last, and it is not decoration. RoleData derives a socket's EP and each quartz's
///   attributes in its own deserialization callback, so an orbment change that does not re-push the
///   role leaves the character's numbers on the previous build.
/// - Costs are checked before anything moves. Every test here is the client's own test re-read from the
///   server side, so a request the UI allowed is one this code also allows; anything else refuses
///   instead of half-applying.
/// </summary>
public sealed partial class GameSession
{
    // OrbmentRpcClientCmd.
    private const uint OrbmentCreateReply = 513;
    private const uint InsertQuartzReply = 528;
    private const uint RemoveQuartzReply = 529;
    private const uint UpgradeQuartzReply = 531;
    private const uint UnlockSlotReply = 544;
    private const uint UpgradeSlotReply = 545;
    private const uint OrbmentErrorReply = 65535;

    // The same channel's request numbers, from the client's ServerRpc.PlayerOrbmentServerCmd calls.
    private const uint InsertQuartzReq = 272;
    private const uint RemoveQuartzReq = 273;
    private const uint UpgradeQuartzReq = 274;
    private const uint UnlockSlotReq = 288;
    private const uint UpgradeSlotReq = 289;

    // OrbmentRpcErrno, one per mutating operation.
    private const int InsertQuartzError = 1;
    private const int RemoveQuartzError = 2;
    private const int UpgradeQuartzError = 3;
    private const int UnlockSlotError = 4;
    private const int UpgradeSlotError = 5;

    /// <summary>
    /// OrbmentSyncData for every character the account owns. The two quartz maps both carry bag cells:
    /// the client walks slot_quartz_iids and resolves each value as a *slot* id unless slot_quartz_sids
    /// names one, and the sid is the only handle that tells two sockets holding the same item apart.
    /// </summary>
    public string OrbmentSyncData()
    {
        var orbments = new Dictionary<string, object>();
        foreach (var (roleId, record) in _progress.Orbments.OrderBy(pair => pair.Key))
            orbments[OrbmentState.UidOf(roleId)] = OrbmentPayload(record);
        return JsonSerializer.Serialize(new { orbments });
    }

    /// <summary>A newly owned character's build, pushed as the single-record Create reply.</summary>
    public SyncChannels.Reply? OrbmentCreateFor(int roleId)
    {
        if (!_progress.Orbments.TryGetValue(roleId, out var record)) return null;
        var payload = JsonSerializer.Serialize(new { uid = OrbmentState.UidOf(roleId), orbment = OrbmentPayload(record) });
        return new SyncChannels.Reply(RpcChannels.S2C_PlayerOrbment, OrbmentCreateReply, Json: [payload]);
    }

    public IReadOnlyList<SyncChannels.Reply> HandleOrbmentRequest(RpcMessage rpc)
    {
        var ints = rpc.UintArgs(1);
        var strs = rpc.JsonArgs(0);
        var uid = strs.Count > 0 ? strs[0] : "";
        return rpc.Cmd() switch
        {
            InsertQuartzReq => InsertQuartz(uid, At(ints, 0), At(ints, 2)),
            RemoveQuartzReq => RemoveQuartz(uid, At(ints, 0)),
            UpgradeQuartzReq => UpgradeQuartz(uid, At(ints, 0), At(ints, 1), At(ints, 2)),
            UnlockSlotReq => UnlockSlot(uid, At(ints, 0)),
            UpgradeSlotReq => UpgradeSlot(uid, At(ints, 0)),
            _ => [],
        };
    }

    private IReadOnlyList<SyncChannels.Reply> InsertQuartz(string uid, int socket, int sid)
    {
        if (OrbmentOf(uid) is not { } record || OrbmentCell(sid) is not { } cell || !CanInsert(record, socket, cell))
            return Refuse(InsertQuartzError);

        FillSocket(record, socket, cell);
        return Changed(record, InsertQuartzReply, [(uint)socket, (uint)cell.Sid], uid, paid: false);
    }

    private IReadOnlyList<SyncChannels.Reply> RemoveQuartz(string uid, int socket)
    {
        if (OrbmentOf(uid) is not { } record) return Refuse(RemoveQuartzError);

        // The master has no test of its own beyond holding something, and both branches answer the same
        // way: the socket goes empty and the cell goes back to the bag the inventory reads. A socket
        // outside 0..6 has no sid to begin with, so it falls into the same refusal as an empty one.
        var sid = record.SidOf(socket);
        if (sid == 0 || OrbmentCell(sid) is not { } cell) return Refuse(RemoveQuartzError);

        record.ClearSocket(socket);
        cell.Bag = OrbmentTables.LooseQuartzBag;
        return Changed(record, RemoveQuartzReply, [(uint)socket], uid, paid: false);
    }

    /// <summary>
    /// A promotion turns the cell's item into the next rank's item under the same sid, which is what
    /// lets the client re-insert the socket's quartz and read the new row off the bag.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> UpgradeQuartz(string uid, int socket, int bag, int sid)
    {
        if (OrbmentCell(sid) is not { } cell || !BagIsAsRequested(bag, cell.Bag) ||
            OrbmentTables.QuartzForItem(cell.ItemId) is not { } quartz ||
            !quartz.HasCostOnUpgrade || !quartz.HasRankOnUpgrade ||
            // Quartz.TestUpgrade gates a master on xp the client only ever learns through command 530,
            // which nothing sends. All but one exported row carries a cap of 0, so this mirrors the
            // client's rule instead of standing in the way of a promotion.
            (quartz.type == OrbmentTables.QuartzTypeMaster && quartz.XpCap > 0) ||
            OrbmentTables.QuartzForItem(quartz.rank_on_upgrade) is null ||
            OrbmentTables.CostFor(quartz.cost_on_upgrade) is not { } cost || !IsCostAffordable(cost))
            return Refuse(UpgradeQuartzError);

        SpendCost(cost);
        cell.ItemId = quartz.rank_on_upgrade;
        // 强化结晶回路 is the normal ladder; 强化核心回路 is the same command aimed at a master cell.
        CarnivalTables.Credit(_progress,
            quartz.type == OrbmentTables.QuartzTypeMaster
                ? CarnivalTables.Counter.MasterQuartzPromotion
                : CarnivalTables.Counter.QuartzPromotion);

        var replies = new List<SyncChannels.Reply>(ResourceReplies())
        {
            // The request's own bag number goes back: HandleUpgradeQuartzCmd turns it into a client bag
            // and looks the cell up there, so an echo of 8 instead of 5 would miss.
            new(RpcChannels.S2C_PlayerOrbment, UpgradeQuartzReply,
                IntArgs: [(uint)socket, (uint)bag, (uint)cell.Sid],
                Json: uid.Length == 0 ? [] : [uid]),
        };
        if (uid.Length != 0 && OrbmentOf(uid) is { } record) replies.Add(RoleRefresh(record.RoleId));
        return replies;
    }

    private IReadOnlyList<SyncChannels.Reply> UnlockSlot(string uid, int socket)
    {
        if (OrbmentOf(uid) is not { } record || !record.IsLocked(socket)) return Refuse(UnlockSlotError);

        // Orbment.IterateLinks walks the rings in table order, and a socket only gates on the entry
        // before it in its own ring -- the ring is data, so the ladder is not 1..6.
        if (LayoutOf(record) is not { } layout) return Refuse(UnlockSlotError);
        var predecessor = layout.UnlockPredecessor(socket);
        if (predecessor != 0 && record.IsLocked(predecessor)) return Refuse(UnlockSlotError);
        if (!layout.HasSlotCostOnUnlock(socket) ||
            OrbmentTables.CostFor(layout.SlotCostOnUnlock(socket)) is not { } cost ||
            !IsCostAffordable(cost))
            return Refuse(UnlockSlotError);

        SpendCost(cost);
        record.SlotRanks[socket] = 1;
        // 导力器开封结晶孔: a locked socket becoming rank 1 is the only unlock event.
        CarnivalTables.Credit(_progress, CarnivalTables.Counter.OrbmentUnlock);
        return Changed(record, UnlockSlotReply, [(uint)socket], uid, paid: true);
    }

    private IReadOnlyList<SyncChannels.Reply> UpgradeSlot(string uid, int socket)
    {
        if (OrbmentOf(uid) is not { } record || LayoutOf(record) is not { } layout)
            return Refuse(UpgradeSlotError);
        var rank = record.SlotRank(socket);
        if (rank == 0 || rank >= layout.SlotMaxRank(socket) || !layout.HasSlotCostOnUpgrade(socket, rank) ||
            OrbmentTables.CostFor(layout.SlotCostOnUpgrade(socket, rank)) is not { } cost ||
            !IsCostAffordable(cost))
            return Refuse(UpgradeSlotError);

        SpendCost(cost);
        record.SlotRanks[socket] = rank + 1;
        return Changed(record, UpgradeSlotReply, [(uint)socket], uid, paid: true);
    }

    /// <summary>Orbment.TestInsertQuartz and TestInsertMasterQuartz, read from the other side.</summary>
    private bool CanInsert(PlayerProgress.OrbmentProgress record, int socket, PlayerProgress.QuartzCell cell)
    {
        if (OrbmentTables.QuartzForItem(cell.ItemId) is not { } quartz) return false;
        if (socket == OrbmentTables.MasterSocket) return quartz.type == OrbmentTables.QuartzTypeMaster;
        if (!IsSocket(socket) || record.IsLocked(socket) || LayoutOf(record) is not { } layout) return false;
        if (quartz.type != OrbmentTables.QuartzTypeSlot) return false;

        var element = layout.SlotElementType(socket);
        if (element != OrbmentTables.ElementTypeVoid && element != quartz.element_type) return false;
        if (record.SlotRank(socket) < quartz.rank) return false;
        if (!quartz.HasGroup) return true;

        for (var other = 1; other <= OrbmentTables.SlotCount; other++)
        {
            if (other == socket || record.SidOf(other) == 0) continue;
            if (OrbmentState.QuartzOf(_progress, record.SidOf(other))?.group == quartz.group) return false;
        }
        return true;
    }

    /// <summary>
    /// The cell moves into the socket bag and whatever it displaces moves back out. The client's
    /// InsertQuartz overwrites the socket without a second thought, so a displaced cell the server left
    /// in bag 8 would be reachable by sid but invisible in the inventory that offers quartz.
    /// </summary>
    private void FillSocket(PlayerProgress.OrbmentProgress record, int socket, PlayerProgress.QuartzCell cell)
    {
        var displaced = record.SidOf(socket);
        if (displaced != 0 && displaced != cell.Sid && OrbmentCell(displaced) is { } previous)
            previous.Bag = OrbmentTables.LooseQuartzBag;
        record.SetSocket(socket, cell.Sid);
        cell.Bag = OrbmentTables.SocketedQuartzBag;
    }

    private IReadOnlyList<SyncChannels.Reply> Changed(
        PlayerProgress.OrbmentProgress record, uint replyCmd, uint[] args, string uid, bool paid)
    {
        IReadOnlyList<SyncChannels.Reply> pushes = paid ? ResourceReplies() : [BackpackReply()];
        return
        [
            .. pushes,
            new(RpcChannels.S2C_PlayerOrbment, replyCmd, IntArgs: args, Json: [uid]),
            RoleRefresh(record.RoleId),
        ];
    }

    private static IReadOnlyList<SyncChannels.Reply> Refuse(int errno) =>
        [new(RpcChannels.S2C_PlayerOrbment, OrbmentErrorReply, IntArgs: [(uint)errno])];

    private SyncChannels.Reply RoleRefresh(int roleId) => RoleCardFor(roleId, 561);

    /// <summary>
    /// The exam loadout the video shows before the first exam board: 纳哈特 has HP1 and 克洛伊 has
    /// STR1. The quartz is both a stat row and the element that lets the client's 魔法 tab offer
    /// 冰之刃/火之矢, so this has to be real equipped state rather than a server-only Kit entry.
    /// The method is idempotent: a socket already holding the row, or a loose cell the player moved,
    /// is left where it is.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> EnsureExamLoadout(OpeningBattleCast.Cast cast)
    {
        if (cast.MobGroupId is not (101 or 102 or 103)) return [];
        var replies = new List<SyncChannels.Reply>();
        EnsureSocketedQuartz(StarterData.StarterRoleId, 302001, replies);  // HP1
        EnsureSocketedQuartz(StarterData.PrologueRoleId, 304001, replies); // STR1
        return replies;
    }

    private void EnsureSocketedQuartz(int roleId, int itemId, List<SyncChannels.Reply> replies)
    {
        OrbmentState.EnsureOwned(_progress);
        if (!_progress.Orbments.TryGetValue(roleId, out var record)) return;

        for (var slot = 1; slot <= OrbmentTables.SlotCount; slot++)
            if (OrbmentState.Cell(_progress, record.SidOf(slot))?.ItemId == itemId) return;

        var socket = Enumerable.Range(1, OrbmentTables.SlotCount)
            .FirstOrDefault(s => record.SlotRank(s) > 0 && record.SidOf(s) == 0);
        if (socket == 0) return;

        var cell = _progress.QuartzCells.Values
            .FirstOrDefault(c => c.ItemId == itemId && c.Bag == OrbmentTables.LooseQuartzBag)
            ?? OrbmentState.AddCell(_progress, itemId, OrbmentTables.SocketedQuartzBag);
        FillSocket(record, socket, cell);

        replies.Add(BackpackReply());
        if (OrbmentCreateFor(roleId) is { } create) replies.Add(create);
        replies.Add(RoleCardFor(roleId, 561));
    }

    /// <summary>
    /// One character's whole RoleData, pushed as the replacement the client overwrites its copy with.
    /// The level has to ride along: HandleServerSyncRole replaces the RoleData it is handed, so a
    /// refresh that named none would send a trained character back to the payload's default. The lock has
    /// to ride along for the same reason: a refresh that left it out would unlock the card the player
    /// just protected.
    /// </summary>
    private SyncChannels.Reply RoleCardFor(int pid, uint cmd)
    {
        var (orbment, quartz) = OrbmentState.CardArrays(_progress, pid);
        var (equipment, equipmentLevels) = EquipmentState.InnateArrays(_progress, pid);
        // 561 replaces the client's RoleData whole, and RoleCreateType only reaches the event arguments,
        // so 1 (Normal) is the honest label for a refresh rather than the 2 a grant uses.
        return new(RpcChannels.S2C_PlayerRole, cmd, IntArgs: [1],
            Json: [StarterData.RoleUpdateFor(
                pid, orbment, quartz, equipment, equipmentLevels,
                EquipmentState.WornItemsJson(_progress, pid), _progress.RoleLevel(pid),
                _progress.IsRoleLocked(pid), _progress.DesignOf,
                crafts: _progress.Crafts, attrBonuses: _progress.AttrBonuses,
                behavior: RoleBehaviorFor(pid), avatars: _progress.RoleAvatars,
                kizuna: RoleStats.KizunaCardOf(_progress, pid))]);
    }

    private object OrbmentPayload(PlayerProgress.OrbmentProgress record) => new
    {
        id = record.LayoutId,
        master_quartz_sid = record.MasterQuartzSid,
        slot_ranks = SocketsBy(socket => record.SlotRank(socket)),
        slot_quartz_iids = SocketsBy(socket => record.SidOf(socket)),
        slot_quartz_sids = new Dictionary<int, int>(),
    };

    /// <summary>A socket map the client walks, with the locked or empty sockets left out.</summary>
    private static Dictionary<string, int> SocketsBy(Func<int, int> valueAt)
    {
        var map = new Dictionary<string, int>();
        for (var socket = 1; socket <= OrbmentTables.SlotCount; socket++)
        {
            var value = valueAt(socket);
            if (value != 0) map[socket.ToString()] = value;
        }
        return map;
    }

    private PlayerProgress.OrbmentProgress? OrbmentOf(string uid) =>
        int.TryParse(uid, out var roleId) && _progress.OwnedRoles.Contains(roleId) &&
        _progress.Orbments.TryGetValue(roleId, out var record) ? record : null;

    private PlayerProgress.QuartzCell? OrbmentCell(int sid) => OrbmentState.Cell(_progress, sid);

    private static OrbmentTables.Layout? LayoutOf(PlayerProgress.OrbmentProgress record) =>
        OrbmentTables.LayoutFor(record.LayoutId);

    private static bool IsSocket(int socket) => socket is >= 1 and <= OrbmentTables.SlotCount;

    /// <summary>The request carries the transferred bag number, so the pair has to agree.</summary>
    private static bool BagIsAsRequested(int requested, int actual) =>
        requested == actual switch
        {
            OrbmentTables.SocketedQuartzBag => OrbmentTables.TransferredQuartzBag,
            OrbmentTables.LooseQuartzBag => OrbmentTables.TransferredLooseQuartzBag,
            _ => -1,
        };

    private static int At(IReadOnlyList<uint> args, int index) => args.Count > index ? (int)args[index] : 0;

    private bool IsCostAffordable(OrbmentTables.Cost cost) =>
        cost.Currencies.All(pair => HasCurrency(pair.Id, pair.Amount)) &&
        cost.Items.All(pair => ItemCount(pair.Id) >= pair.Amount);

    private bool HasCurrency(int type, int amount) =>
        type switch
        {
            1 => _progress.Cash >= amount,
            16 => _progress.Mira >= amount,
            _ => _progress.ExtraCurrencies.TryGetValue(type, out var held) && held >= amount,
        };

    /// <summary>
    /// CostHandler spends every non-zero pair of the row at once, and the quartz bag is not among the
    /// bags it counts -- which is why work/export_orbment.py refuses a cost row that prices a quartz.
    /// </summary>
    private void SpendCost(OrbmentTables.Cost cost)
    {
        foreach (var (type, amount) in cost.Currencies) AddCurrency(type, -amount);
        foreach (var (id, amount) in cost.Items) AddItem(id, -amount);
    }

    private int ItemCount(int id) => _progress.Items.TryGetValue(id, out var amount) ? amount : 0;

    /// <summary>
    /// Whether a starter wears a master quartz in the central socket -- the reference server's
    /// <c>_party_has_master_quartz</c> check before it plays the MASTER ARTS opening. A story guest
    /// never qualifies (it owns no orbment), and a loose master quartz in the bag does not count
    /// until it is inserted: only the socket the client renders at index 0 is read.
    /// </summary>
    public bool PartyHasMasterQuartz(OpeningBattleCast.Cast cast) =>
        cast.All.Any(member => member.Player && member.Owned &&
            _progress.Orbments.TryGetValue(PlayerPid(member), out var orbment) &&
            orbment.MasterQuartzSid != 0);
}

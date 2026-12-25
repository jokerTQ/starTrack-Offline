using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 星石 as an item: the bag entry that carries `attr["star_stone"]`, and the push that makes the client
/// hold it.
///
/// The client registers a stone in exactly two places, and only those two:
/// * the **full** backpack sync (82) walks every entry and, for a class-16 item with an
///   `attr["star_stone"]` object, hands it to `PlayerStarStone.UpdateStarStone`
///   (PlayerBackpack.cs:1218-1230);
/// * a `C_STAR_STONE` cmd1 push, `strings=[uid, json]`.
/// The 145 incremental frame does **not** register one. So a stone granted mid-session is invisible to
/// the stone panel until this file pushes it -- which is why every grant is remembered and flushed with
/// the same batch that carries the backpack change.
///
/// What a stone carries today is its element contribution and its level. `attr_list` stays empty: the
/// numbers a stone rolls are not in any table (see work/export_star_stone.py), so they are left out
/// rather than invented.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>StarStoneCleintRpcCmd.updateStarStoneData / removeStarStoneData.</summary>
    private const uint StarStoneUpdate = 1;
    private const uint StarStoneRemove = 2;
    /// <summary>StarStoneServerRpcCmd.insertStarStone / takeOutStarStone / strengthen.</summary>
    private const uint StarStoneInsert = 1;
    private const uint StarStoneTakeOut = 2;
    private const uint StarStoneStrengthen = 3;

    /// <summary>
    /// 星石's two commands. The client never waits for a reply: every change is answered by re-pushing the
    /// plate (S2C 星盘 1) and, when the stone's own record moved, the stone (S2C 星石 1).
    ///
    /// `insertStarStone` carries [roleGroupId, socketNum] and strings [roleUid, stoneUid]; the role group
    /// in the int bucket is the client's copy of the same number, so the server reads it from the design
    /// row rather than trusting the request.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleStarStoneRequest(RpcMessage rpc)
    {
        if (rpc.Index != RpcChannels.C2S_PlayerStarStone) return [];
        return rpc.Cmd() switch
        {
            // insertStarStone: strings=[roleUid, stoneUid]
            StarStoneInsert => InsertStone(rpc),
            // takeOutStarStone: strings=[stoneUid] only -- the owner comes off the stone itself.
            StarStoneTakeOut => TakeOutStone(rpc),
            // strengthenStarStone: intargs=[count], strings=[sacrificeUid..., targetUid]
            StarStoneStrengthen => StrengthenStone(rpc),
            _ => [],
        };
    }

    private IReadOnlyList<SyncChannels.Reply> InsertStone(RpcMessage rpc)
    {
        var socket = (int)rpc.Arg(2);
        if (!int.TryParse(rpc.JsonArgs(0).FirstOrDefault(), out var pid) ||
            !_progress.OwnedRoles.Contains(pid) || socket <= 0) return [];
        if (StoneOfUid(rpc.JsonArgs(0).Skip(1).FirstOrDefault()) is not { } stone) return [];

        var roleGroup = AdvanceTables.RoleGroupOf(_progress.DesignOf(pid));
        if (roleGroup == 0) return [];
        var plate = _progress.StarPlateOf(pid, roleGroup);
        if (!CanInsert(plate, socket, stone)) return [];

        plate.Sockets[socket] = stone.Sid;
        stone.InsertedRole = pid;
        QueueStarStone(stone.Sid);
        return [.. StarPlatePushes(pid, plate), .. StarStonePushes()];
    }

    /// <summary>`takeOutStarStone` carries [socketNum] and the stone uid; the owner is read off the stone.</summary>
    private IReadOnlyList<SyncChannels.Reply> TakeOutStone(RpcMessage rpc)
    {
        var socket = (int)rpc.Arg(1);
        if (StoneOfUid(rpc.JsonArgs(0).FirstOrDefault()) is not { } stone) return [];
        if (stone.InsertedRole == 0 || !_progress.StarPlates.TryGetValue(stone.InsertedRole, out var plate))
            return [];
        var pid = stone.InsertedRole;
        if (!plate.Sockets.TryGetValue(socket, out var held) || held != stone.Sid) return [];

        plate.Sockets.Remove(socket);
        stone.InsertedRole = 0;
        QueueStarStone(stone.Sid);
        return [.. StarPlatePushes(pid, plate), .. StarStonePushes()];
    }

    /// <summary>
    /// 强化: the last uid is the target, every other one is burned into it.
    ///
    /// What a sacrifice is worth is `item_exp[its expGroup][its level]` -- a level-0 rank-1 stone is
    /// worth 75, a level-9 one 3045 -- and the price is the target's `upgradePrice` cost row, charged
    /// **per level of progress consumed**: a full level costs the whole row, a partial one costs its
    /// share, rounded up per bucket (the client's UITransmuteCost does the same).
    ///
    /// Reaching +3 / +6 / +9 adds the fixed milestone bundle to the stone's stat lines. The client never
    /// derives stats from the level -- `StarStoneData.GetAttrs` only sums `attr_list` -- so this is the
    /// only way a level can mean anything.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> StrengthenStone(RpcMessage rpc)
    {
        var uids = rpc.JsonArgs(0);
        if (uids.Count < 2 || StoneOfUid(uids[^1]) is not { } target) return [];

        var sacrifices = new List<PlayerProgress.StarStoneProgress>();
        foreach (var uid in uids.Take(uids.Count - 1))
        {
            if (StoneOfUid(uid) is not { } stone) return [];
            // A stone on a plate cannot be burned: the socket would dangle.
            if (stone.Sid == target.Sid || stone.InsertedRole != 0) return [];
            if (sacrifices.Any(burned => burned.Sid == stone.Sid)) return [];
            sacrifices.Add(stone);
        }

        var design = StarStoneTables.StoneOf(target.DesignId);
        var track = StarStoneTables.TrackOf(design?.level_group ?? 0);
        if (design is null || track is null) return [];

        var gained = sacrifices.Sum(stone => StarStoneTables.ExpOf(
            StarStoneTables.StoneOf(stone.DesignId)?.exp_group ?? 0, stone.Level));
        var (level, xp, rates) = WalkLevels(target.Level, target.Xp, track, gained);
        // No rates means the target is already at its cap: nothing to buy, so nothing is spent.
        if (rates.Count == 0) return [];

        var cost = StarStoneTables.CostOf(design.upgrade_cost);
        var currencies = Prorate(cost?.currencies, rates);
        var items = Prorate(cost?.items, rates);
        if (!currencies.All(pair => HasCurrency(pair.Key, pair.Value)) ||
            !items.All(pair => ItemCount(pair.Key) >= pair.Value))
            return [];

        foreach (var (type, amount) in currencies) AddCurrency(type, -amount);
        foreach (var (id, amount) in items) AddItem(id, -amount);
        foreach (var stone in sacrifices)
        {
            stone.ItemId = 0;
            QueueStarStoneRemoval(stone.Sid);
        }

        var before = target.Level;
        target.Level = level;
        target.Xp = xp;
        for (var reached = before + 1; reached <= level; reached++)
            if (StarStoneTables.IsMilestone(reached))
                foreach (var (attrId, value) in StarStoneTables.MilestoneBonus)
                    target.Attrs[attrId] = target.Attrs.GetValueOrDefault(attrId) + value;
        QueueStarStone(target.Sid);

        var replies = new List<SyncChannels.Reply>();
        if (target.InsertedRole != 0 &&
            _progress.StarPlates.TryGetValue(target.InsertedRole, out var plate))
            replies.Add(StarPlatePush(target.InsertedRole, plate));
        replies.AddRange(ResourceReplies());
        return replies;
    }

    /// <summary>
    /// Level.CalcNewLv over the stone's own track, plus the share of each level the exp bought -- that
    /// share is what the price is computed from.
    /// </summary>
    private static (int Level, int Xp, List<double> Rates) WalkLevels(
        int level, int xp, StarStoneTables.Track track, int gained)
    {
        var rates = new List<double>();
        while (gained > 0 && level < track.lv_max)
        {
            var cap = track.xp_caps.GetValueOrDefault(level);
            if (cap <= 0) break;
            var need = cap - xp;
            if (gained >= need)
            {
                rates.Add(1);
                gained -= need;
                level++;
                xp = 0;
            }
            else
            {
                // The leftover stays as experience inside this level, which is also the share the price
                // is computed from.
                rates.Add((double)gained / cap);
                xp += gained;
                gained = 0;
            }
        }
        return (level, xp, rates);
    }

    /// <summary>Each level's share of the row, rounded up per bucket -- the client's own rounding.</summary>
    private static Dictionary<int, int> Prorate(List<int[]>? buckets, List<double> rates)
    {
        var priced = new Dictionary<int, int>();
        if (buckets is null) return priced;
        foreach (var pair in buckets)
        {
            if (pair.Length < 2) continue;
            var total = rates.Sum(rate => (int)Math.Ceiling(rate * pair[1]));
            if (total != 0) priced[pair[0]] = priced.GetValueOrDefault(pair[0]) + total;
        }
        return priced;
    }

    /// <summary>
    /// The three gates the offline build's `do_insert` applies: the socket must be empty, the stone must
    /// be loose, and it must match the socket's element. On top of those, two stones of one
    /// `insertGroup` cannot share a plate -- that is what the 「同组冲突」 line is about.
    /// </summary>
    private bool CanInsert(
        PlayerProgress.StarPlateProgress plate, int socket, PlayerProgress.StarStoneProgress stone)
    {
        if (plate.Sockets.ContainsKey(socket) || stone.InsertedRole != 0 || stone.ItemId == 0) return false;
        var design = StarStoneTables.StoneOf(stone.DesignId);
        if (design is null) return false;
        var wants = SocketElement(plate.RoleGroup, socket);
        if (wants != 0 && wants != design.element_type) return false;
        foreach (var sid in plate.Sockets.Values)
            if (sid != stone.Sid && InsertGroupOf(sid) == design.insert_group) return false;
        return true;
    }

    /// <summary>The insert group of a stone already on the plate; 0 when it has no design.</summary>
    private int InsertGroupOf(int sid) =>
        _progress.StarStones.TryGetValue(sid, out var other) && other.ItemId != 0
            ? StarStoneTables.StoneOf(other.DesignId)?.insert_group ?? 0
            : 0;

    /// <summary>
    /// The element socket <paramref name="socket"/> wants. A socket belongs to exactly one LINE, so the
    /// lookup walks the group's lines and takes the one that lists it.
    /// </summary>
    private static int SocketElement(int roleGroup, int socket)
    {
        foreach (var line in StarPlateTables.LinesOf(roleGroup).Values)
            if (line.active.Contains(socket))
                return StarPlateTables.SocketElement(line, socket);
        return 0;
    }

    /// <summary>A stone uid is "16:&lt;sid&gt;"; anything else is not a stone this account holds.</summary>
    private PlayerProgress.StarStoneProgress? StoneOfUid(string? uid)
    {
        if (uid is null) return null;
        var separator = uid.LastIndexOf(':');
        if (separator < 0 || !int.TryParse(uid[(separator + 1)..], out var sid)) return null;
        return _progress.StarStones.TryGetValue(sid, out var stone) && stone.ItemId != 0 ? stone : null;
    }

    private IEnumerable<SyncChannels.Reply> StarPlatePushes(int pid, PlayerProgress.StarPlateProgress plate)
    {
        yield return new SyncChannels.Reply(RpcChannels.S2C_PlayerStarPlate, 1,
            Json: [pid.ToString(), StarPlateJson(plate)]);
    }

    /// <summary>Stones granted or changed since the last flush; flushed with the backpack batch.</summary>
    private readonly HashSet<int> _starStonesToPush = [];
    private readonly HashSet<int> _starStonesToRemove = [];

    /// <summary>The uid the client keys a stone by -- the same string the bag entry spells.</summary>
    internal static string StarStoneUid(PlayerProgress.StarStoneProgress stone) =>
        $"{stone.Bag}:{stone.Sid}";

    /// <summary>
    /// One bag entry for a stone. `attr` is what separates a live stone from the "此星石為舊版道具" case
    /// the client logs when the key is missing, so it is always present, even for a stone with no attrs.
    /// </summary>
    private static object StarStoneEntry(PlayerProgress.StarStoneProgress stone)
    {
        var uid = StarStoneUid(stone);
        return Entry(StarStoneTables.Bag, stone.Sid, stone.ItemId, 1, new Dictionary<string, object>
        {
            ["star_stone"] = StarStoneData(stone, uid),
        });
    }

    /// <summary>StarStoneData, in the shape the client deserializes (StarStoneData.cs:14-46).</summary>
    internal static Dictionary<string, object?> StarStoneData(
        PlayerProgress.StarStoneProgress stone, string uid)
    {
        var design = StarStoneTables.StoneOf(stone.DesignId);
        var elements = new Dictionary<string, int>();
        if (design is not null)
            foreach (var pair in design.elements)
                if (pair.Length >= 2) elements[pair[0].ToString()] = pair[1];
        var track = StarStoneTables.TrackOf(design?.level_group ?? 0);
        return new Dictionary<string, object?>
        {
            ["star_stone_uid"] = uid,
            ["item_id"] = stone.ItemId,
            ["item_sid"] = stone.Sid,
            ["backpack_type"] = StarStoneTables.Bag,
            ["stone_design_id"] = stone.DesignId,
            // Empty while the stone sits in the bag; a socket fill writes the owner here.
            ["insert_plate_role_uid"] = stone.InsertedRole == 0 ? "" : stone.InsertedRole.ToString(),
            ["extra_rule_first"] = 0,
            ["element_sum_tbl"] = elements,
            ["level_tbl"] = new Dictionary<string, object?>
            {
                ["id"] = design?.level_group ?? 0,
                ["type"] = 0,
                ["uid"] = uid,
                ["lv"] = stone.Level,
                ["xp"] = stone.Xp,
            },
            ["attr_ver"] = 1,
            ["attr_list"] = stone.Attrs.ToDictionary(
                pair => pair.Key.ToString(),
                pair => (object)new Dictionary<string, object>
                {
                    ["id"] = pair.Key,
                    ["value_type"] = 1,
                    ["value"] = pair.Value,
                }),
        };
    }

    /// <summary>Remember a stone for the next batch; a grant and a change look the same to the client.</summary>
    private void QueueStarStone(int sid) => _starStonesToPush.Add(sid);

    private void QueueStarStoneRemoval(int sid)
    {
        _starStonesToPush.Remove(sid);
        _starStonesToRemove.Add(sid);
    }

    /// <summary>
    /// The C_STAR_STONE frames owed since the last batch. Called from the same place the backpack change
    /// is built, so a stone never arrives without the slot that holds it.
    /// </summary>
    internal IEnumerable<SyncChannels.Reply> StarStonePushes()
    {
        foreach (var sid in _starStonesToRemove.Order())
        {
            if (_progress.StarStones.TryGetValue(sid, out var live) && live.ItemId != 0) continue;
            yield return new SyncChannels.Reply(RpcChannels.S2C_PlayerStarStone, StarStoneRemove,
                Json: [$"{StarStoneTables.Bag}:{sid}"]);
        }
        _starStonesToRemove.Clear();
        foreach (var sid in _starStonesToPush.Order())
            if (_progress.StarStones.TryGetValue(sid, out var stone) && stone.ItemId != 0)
                yield return new SyncChannels.Reply(RpcChannels.S2C_PlayerStarStone, StarStoneUpdate,
                    Json: [StarStoneUid(stone), JsonSerializer.Serialize(StarStoneData(stone, StarStoneUid(stone)))]);
        _starStonesToPush.Clear();
    }
}

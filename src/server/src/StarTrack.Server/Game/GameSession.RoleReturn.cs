using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 归还: paying out what the panel already showed, for the characters whose list is all the server can hand over.
///
/// The request carries one uid and no numbers (UIRoleReturn.cs:790-797 -> PlayerRole.cs's
/// `PlayerRoleServerCmd(274u, null, [uid])`), because every number in this cut is the client's own: the
/// panel walks five giftbox families off the character it is about to lose (UIRoleReturn.cs:384-388), prices
/// the cut at one `cost` row (PlayerRole.cs:1519-1532), and then reads only a success int back out of 566
/// (PlayerRole.cs:695-704). So the server owes the same ladder, id for id -- and a ladder it invented would
/// pay a list the player never saw.
///
/// Two of the five walks read account ledgers this server has no state for -- 战技 sums
/// `PlayerRole.GetCraft(group)` and 属性点 sums `RoleData.AttrBonus` -- and both pools are filled by syncs
/// this server does not send, so they are empty on the client too and name no gift at all. Reproducing them
/// is therefore reproducing the client's own answer, not guessing at it.
///
/// The hand-backs are the part that stays unpaid. Walks 1 and 3 also produce characters -- `id - id % 100 + 6`
/// per star rung above 6, `RoleGroup` per craft rung -- and no giftbox row in the exported block carries a
/// type-3 entry, so those lines are the panel's invention rather than a table's. Handing a second copy of a
/// design row back is issue #33's instance model, which that issue proved this package cannot settle, so a
/// ladder that reaches a hand-back is refused whole instead of paying the money-halves of it and keeping the
/// people. Which is also why the refusal needs no latch: 274 sets no RoleRpcClickFlag member at all, and
/// ReturnRoleReceived plays the miss effect and resets the form whether or not the answer says 1.
///
/// An empty ladder refuses too. `ActiveConfirmButton(roleReturnResult != null && _returnRewards.Count > 0)`
/// (UIRoleReturn.cs:368-371) leaves the 确认 button dead when the walks name nothing -- a Lv2 5★ with no
/// upgraded gear and no unlocked socket, since the family rows 100010002..100010012 exist but are empty --
/// so the panel cannot even send this request, and a server that paid for nothing would be paying for a cut
/// the client says never happened.
///
/// The panel's two last tests before it lets 领取 send are reproduced here as well: the storage bag the
/// build lands in must not already be full, and the roster must not already be past its MaxNumber
/// (UIRoleReturn.cs:862-873, msg 7624 and 83). Both read numbers this server pushes, so the refusal and the
/// panel's own decline cannot disagree -- the bag question is the row of <see cref="BackpackRows"/> the
/// client compares, and the roster question is PlayerRole.IsRoleOverflow's strict >.
/// </summary>
public sealed partial class GameSession
{
    private const uint ReturnRoleRequest = 274;
    private const uint ReturnRoleAnswer = 566;

    // The star floor walks 1 pays at instead of handing characters back (UIRoleReturn.cs:494-496).
    private const int HandBackStar = 6;

    /// <summary>One uid string, no int: the panel's whole request is the character it is about to lose.</summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleReturn(RpcMessage rpc)
    {
        if (rpc.Cmd() != ReturnRoleRequest) return [];
        // intargs[0] != 1 is the panel's own failure branch: the loading closes, ShowFx(false) plays the miss
        // and ResetUI puts the form back, so the answer has to arrive either way.
        if (!int.TryParse(rpc.JsonArgs(0).FirstOrDefault(), out var pid) ||
            !_progress.OwnedRoles.Contains(pid) ||
            // RoleReturnRule.cs:71 refuses the locked card, and 260 is what puts that flag in server state.
            _progress.IsRoleLocked(pid) ||
            _progress.IsKizunaMember(pid) || _progress.HasKizunaMembers(pid) ||
            RoleReturnTables.RowFor(_progress.DesignOf(pid)) is not { } row)
            return ReturnRefused;

        var ladder = ReturnLadder(pid, row);
        // Two hand-back lines, two verdicts. The star one is the panel's own arithmetic
        // (`id - id % 100 + 6` per rung, a code constant nothing in the giftbox table names), so it stays
        // refused whole until that display is filmed. The craft one is `role_group` -- a design column,
        // and the same number PlayerRole.GetRoleReturnBaseRoleID(id, 1) returns -- so it is paid.
        if (ladder.StarHandBacks.Count > 0 || ladder.Rewards.Count == 0) return ReturnRefused;

        foreach (var pair in RoleReturnTables.CostOf)
            if (pair.Length >= 2 && CurrencyBalance(pair[0]) < pair[1]) return ReturnRefused;

        // The panel's own last two tests, both of which run before the only 274 goes out: 领取 declines
        // when the bag the build lands in is full, and again when the roster is already past its 上限
        // (UIRoleReturn.cs:862-873, msg 7624 and 83). The storage row is the one a retired character's
        // cells move into, so the count has to come from the same row the client was pushed.
        if (HasBuildToHandBack(pid) && BackpackRows.IsFull(_progress, BackpackRows.Storage))
            return ReturnRefused;
        if (_progress.IsRoleWarehouseOverflow) return ReturnRefused;
        // The returned character leaves before the copies arrive, so the room they need is N - 1.
        var copies = ladder.CraftHandBacks.Values.Sum();
        if (_progress.OwnedRoles.Count - 1 + copies > _progress.RoleWarehouseSize) return ReturnRefused;

        var replies = new List<SyncChannels.Reply>();
        foreach (var pair in RoleReturnTables.CostOf)
            if (pair.Length >= 2) AddCurrency(pair[0], -pair[1]);
        replies.AddRange(Consume(pid));

        foreach (var (type, id, amount) in ladder.Rewards)
        {
            if (type == RoleReturnTables.CurrencyEntry) AddCurrency(id, amount);
            else if (type == RoleReturnTables.ItemEntry) AddItem(id, amount);
        }
        // 战技 levels hand the 1★ head of the family back, one copy per level above the first
        // (UIRoleReturn.cs:570-582 -> GetRoleReturnBaseRoleID(id, 1) == role_group). They arrive as
        // gift-box cards, the same create type a 招募 duplicate uses, because this is not a story join.
        foreach (var (roleId, amount) in ladder.CraftHandBacks.OrderBy(pair => pair.Key))
            GrantRole(roleId, amount, replies);
        replies.AddRange(ResourceReplies());
        replies.Add(TeamOrderReply());
        replies.Add(new(RpcChannels.S2C_PlayerRole, ReturnRoleAnswer, IntArgs: [1]));
        return replies;
    }

    private static readonly IReadOnlyList<SyncChannels.Reply> ReturnRefused =
        [new(RpcChannels.S2C_PlayerRole, ReturnRoleAnswer, IntArgs: [0])];

    /// <summary>
    /// RoleData.HasAnyQuartz and RoleData.HasEquipmentItem (RoleData.cs:1185-1195, 1404-1414): whether there
    /// is a build to release at all. The panel only asks the bag question when there is one, and the two
    /// records it reads are the same ones Consume empties -- every socket the 导力器 still holds, and every
    /// item worn in the four slots.
    /// </summary>
    private bool HasBuildToHandBack(int pid) =>
        (_progress.Orbments.TryGetValue(pid, out var orbment) &&
            (orbment.MasterQuartzSid != 0 || orbment.SlotQuartzSids.Values.Any(sid => sid != 0))) ||
        (_progress.Equipment.TryGetValue(pid, out var gear) &&
            gear.Worn.Values.Any(worn => worn.ItemId != 0));

    /// <summary>
    /// The five walks, in the panel's order. `Rewards` is the giftbox block already folded down to what
    /// lands in the wallet and the bags -- currency and item entries multiplied by how many times a walk
    /// named their row, which is the same product GetReturnRoleGiftIDs builds (UIRoleReturn.cs:379-423) and
    /// GetReturnRoleRewards flattens into the list the confirm button counts.
    /// </summary>
    private Ladder ReturnLadder(int pid, RoleReturnTables.Row row)
    {
        var gifts = new Dictionary<int, int>();
        var starHandBacks = new Dictionary<int, int>();
        var craftHandBacks = new Dictionary<int, int>();
        var level = _progress.RoleLevel(pid);

        // 等级: one rung of the rarity's own family, then the star ladder above 6.
        if (row.rarity == 5 && level > 1) AddGift(gifts, 100010000 + level);
        else if (row.rarity == 6) AddGift(gifts, 100010030 + level);
        var aboveStar = row.star - HandBackStar;
        if (aboveStar > 0)
        {
            if (row.return_type == 0)
            {
                AddGift(gifts, 100010110 + aboveStar);
                // The Lv1 head of the same hundred block, once per rung -- and only while its row exists, which
                // is what AddDictRoleItem checks (UIRoleReturn.cs:464-475) and RoleReturnTables.HasRow answers
                // for every head a returnable character can reach.
                var head = _progress.DesignOf(pid) - row.star + HandBackStar;
                if (RoleReturnTables.HasRow(head))
                    for (var rung = 0; rung < aboveStar; rung++)
                        starHandBacks[head] = starHandBacks.GetValueOrDefault(head) + 1;
            }
            else if (row.return_type == 1) AddGift(gifts, 100010100 + aboveStar);
        }

        // 装备: one rung above the element's own base per worn piece that has been upgraded at all.
        if (_progress.Equipment.TryGetValue(pid, out var gear))
        {
            var weapon = RoleReturnTables.WeaponGiftBase(row.element);
            var armor = RoleReturnTables.ArmorGiftBase(row.element);
            var weaponCount = UpgradeCountOf(gear, EquipmentTables.TypeWeapon);
            if (weapon != 0 && weaponCount > 0) AddGift(gifts, weapon + weaponCount + 1);
            var armorCount = UpgradeCountOf(gear, EquipmentTables.TypeArmor);
            if (armor != 0 && armorCount > 0) AddGift(gifts, armor + armorCount + 1);
        }

        // 回路: per socket the layout did not start with and the account unlocked, and per socket it pushed
        // past its starting rank -- the two lists the same walk splits (UIRoleReturn.cs:598-612).
        if (OrbmentTables.LayoutFor(row.orbment) is { } layout &&
            RoleReturnTables.OrbmentGiftBase(LinkShape(layout.Rings)) is [var unlockedBase, var upgradedBase])
        {
            var unlocked = 0;
            var upgraded = 0;
            _progress.Orbments.TryGetValue(pid, out var orbment);
            for (var socket = 1; socket <= OrbmentTables.SlotCount; socket++)
            {
                var rank = orbment?.SlotRank(socket) ?? 0;
                if (layout.SlotDefaultRank(socket) == 0 && rank > 0) unlocked++;
                if (layout.SlotDefaultRank(socket) <= 1 && rank > 1) upgraded++;
            }
            // AddOrbmentGift counts up from 1, so the base id itself is never a gift (UIRoleReturn.cs:693-700).
            for (var rung = 1; rung <= unlocked; rung++) AddGift(gifts, unlockedBase + rung);
            for (var rung = 1; rung <= upgraded; rung++) AddGift(gifts, upgradedBase + rung);
        }

        // 战技: one gift per 指挥技能 learned, then one rung per level above the first -- and, for a
        // returnType-0 row, one base-role hand-back per level, which the caller refuses on. GetRoleCraftData
        // reads the group's ledger (UIRoleReturn.cs:230-242), the same list 565 keeps up to date.
        var craftGroup = BattleTiming.CraftGroupOf(_progress.DesignOf(pid));
        var levels = 0;
        var auras = 0;
        foreach (var skill in _progress.CraftOf(craftGroup))
        {
            var skillLevel = GrowthTables.SkillOf(skill)?.lv ?? 0;
            if (skillLevel <= 0) continue;
            if (GrowthTables.IsAura(skill)) auras++;
            if (skillLevel > 1) levels += skillLevel - 1;
        }
        for (var learned = 0; learned < auras; learned++) AddGift(gifts, 100013000);
        if (levels > 0)
        {
            if (row.return_type == 0)
            {
                AddGift(gifts, 100012800 + levels);
                // PlayerRole.GetRoleReturnBaseRoleID(id, 1) is the row's role_group -- the 1★ head.
                var head = AdvanceTables.RoleOf(_progress.DesignOf(pid))?.role_group ?? 0;
                // The head has to be a design row the server can actually grant.
                if (head != 0 && BattleTiming.HasRole(head))
                    craftHandBacks[head] = craftHandBacks.GetValueOrDefault(head) + levels;
            }
            else if (row.return_type == 1) AddGift(gifts, 100012600 + levels);
        }

        // 属性点: the two dice groups pay separately -- 2 is MaxHp/Str/Def, 3 is MaxEp/Ats/Adf
        // (UIRoleReturn.cs:657-691). A character with no points names no rung.
        var physical = AttrPointsOf(pid, 2);
        var magic = AttrPointsOf(pid, 3);
        if (physical > 0) AddGift(gifts, 100012000 + physical);
        if (magic > 0) AddGift(gifts, 100012300 + magic);

        var rewards = new List<(int Type, int Id, int Amount)>();
        foreach (var (giftId, times) in gifts)
            foreach (var entry in RoleReturnTables.EntriesOf(giftId))
                if (entry.Length >= 3)
                    rewards.Add((entry[0], entry[1], entry[2] * times));
        return new Ladder(rewards, starHandBacks, craftHandBacks);
    }

    /// <summary>The points this character has on one dice group's attributes.</summary>
    private int AttrPointsOf(int pid, int groupId)
    {
        if (GrowthTables.AttrGroupOf(groupId) is not { } group) return 0;
        var total = 0;
        foreach (var attrId in group.attrs) total += _progress.AttrBonusOf(pid, attrId);
        return total;
    }

    /// <summary>RoleData.GetEquipUpgradeCount (RoleData.cs:1490-1509): ten rungs per gear tier, plus the level.</summary>
    private static int UpgradeCountOf(PlayerProgress.RoleEquipment gear, int type)
    {
        var equipmentId = gear.InnateId(type);
        if (EquipmentTables.EquipmentFor(equipmentId) is null) return 0;
        var tier = equipmentId % 100;
        return (tier > 0 ? (tier - 1) * 10 : 0) + gear.InnateLevel(type);
    }

    /// <summary>
    /// UIRoleReturn.GetOrbmentLinkType (UIRoleReturn.cs:702-778): a ring of six links decides the shape at
    /// once, and otherwise the counts of four-, three-, two- and one-link rings do. Null is the switch's
    /// own `Unknown`, which the panel warns about and pays nothing for.
    /// </summary>
    private static string? LinkShape(IEnumerable<int[]> rings)
    {
        var four = 0;
        var three = 0;
        var two = 0;
        var one = 0;
        foreach (var link in rings)
            switch (link.Length - 1)
            {
                case 6: return "Link_6_0";
                case 5: return "Link_5_1";
                case 4: four++; break;
                case 3: three++; break;
                case 2: two++; break;
                case 1: one++; break;
            }
        if (four == 1)
            return two == 1 ? "Link_4_2" : one == 2 ? "Link_4_1_1" : null;
        if (three == 2) return "Link_3_3";
        if (three == 1)
            return two == 1 && one == 1 ? "Link_3_2_1" : one == 3 ? "Link_3_1_1_1" : null;
        if (two == 3) return "Link_2_2_2";
        return two == 2 && one == 2 ? "Link_2_2_1_1" : null;
    }

    /// <summary>AddDictGiftItem's fold: naming the same row twice pays it twice (UIRoleReturn.cs:451-457).</summary>
    private static void AddGift(Dictionary<int, int> gifts, int giftId) =>
        gifts[giftId] = gifts.GetValueOrDefault(giftId) + 1;

    private sealed record Ladder(
        IReadOnlyList<(int Type, int Id, int Amount)> Rewards,
        IReadOnlyDictionary<int, int> StarHandBacks,
        IReadOnlyDictionary<int, int> CraftHandBacks);
}

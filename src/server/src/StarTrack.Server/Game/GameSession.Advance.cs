using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 角色觉醒 / 究极觉醒 -- the one request both ladders share.
///
/// PlayerRole.AdvanceRole (:895-908) sends cmd 262 with a single int (the chance-item checkbox, which no
/// row in this build charges for) and one string per uid: the base character first, then each material.
/// The answer is 518 with one int -- 1 success, 0 failure -- and the panel plays its FX off that alone
/// (UIAdvancing.cs:615-618). Nothing in the reply carries the new character: the role arrives as a 561
/// card, exactly the way 招募 hands one over, because awakening replaces the design row under the *same*
/// uid (204 -> 205 -> 206 for 纳哈特). That is why the base keeps its pid and only RoleDesigns moves.
///
/// Both ladders read the same three tables (see AdvanceTables) and differ in two places only:
/// the material count -- 1/2/3/4/5 by rarity versus 1 (2 at 7★) -- and which materials qualify, which is
/// `specialUpgradeRoles` / `specialUpgradeMaterialRank` instead of a rarity match.
///
/// Failure still consumes. The roll is 100/90/70/40/20 and a free retry would make the printed rate
/// meaningless, so materials and 米拉 leave the account on both branches; the client's 1104 「觉醒失败」
/// is the only feedback it gets. This is the one rule here the tables cannot prove -- it is the genre's
/// convention, not a row.
/// </summary>
public sealed partial class GameSession
{
    private const uint AdvanceReq = 262;
    private const uint AdvanceReply = 518;

    /// <summary>
    /// A refusal is still an answer. The client latches RoleRpcClickFlag.AdvanceRole before it sends and
    /// only HandleServerAdvanceRole (PlayerRole.cs:531-537) clears it, so silence leaves 觉醒 permanently
    /// dead on that page. 0 is the client's own failure branch.
    /// </summary>
    private static readonly IReadOnlyList<SyncChannels.Reply> AdvanceRefused =
        [new(RpcChannels.S2C_PlayerRole, AdvanceReply, IntArgs: [0])];

    public IReadOnlyList<SyncChannels.Reply> HandleRoleAdvance(RpcMessage rpc) =>
        rpc.Cmd() != AdvanceReq ? [] : Advance(rpc.JsonArgs(0), Random.Shared);

    internal IReadOnlyList<SyncChannels.Reply> Advance(IReadOnlyList<string> uids, Random random)
    {
        // Everything is checked before the first number moves: the click is irreversible on both
        // branches, so a half-validated request would eat a character it then refused.
        if (uids.Count < 2 || !int.TryParse(uids[0], out var basePid) ||
            !_progress.OwnedRoles.Contains(basePid))
            return AdvanceRefused;

        var baseDesign = _progress.DesignOf(basePid);
        if (AdvanceTables.RoleOf(baseDesign) is not { } baseRow) return AdvanceRefused;

        // No row in this build carries both ladders, so the base's own columns pick the branch.
        var special = baseRow.next == 0;
        var target = special ? baseRow.special_next : baseRow.next;
        if (target == 0 || target == baseDesign) return AdvanceRefused;

        if (AdvanceTables.UpgradeOf(special ? baseRow.special_upgrade : baseRow.upgrade) is not { } upgrade)
            return AdvanceRefused;
        if (AdvanceTables.CostOf(upgrade.cost) is not { } cost || cost.type == 0 || cost.amount < 0)
            return AdvanceRefused;

        // Both ladders are level-gated twice over: upgrade.param is the printed requirement and the
        // base's own curve is where the panel stops offering the button (AdvancingRule.GetConsumeSelectStatus).
        if (BattleTiming.LevelRowOfRole(baseDesign) == 0 || BattleTiming.LevelRowOfRole(target) == 0)
            return AdvanceRefused;
        var level = _progress.RoleLevel(basePid);
        if (level < upgrade.param || level < BattleTiming.CurveOfRole(baseDesign).LvMax)
            return AdvanceRefused;

        var required = AdvanceTables.MaterialCount(baseRow, special);
        if (required == 0 || uids.Count - 1 != required) return AdvanceRefused;

        var materials = new List<int>(required);
        foreach (var uid in uids.Skip(1))
        {
            if (!int.TryParse(uid, out var pid) || pid == basePid || materials.Contains(pid) ||
                !_progress.OwnedRoles.Contains(pid) || _progress.IsRoleLocked(pid) ||
                _progress.IsKizunaMember(pid) || _progress.HasKizunaMembers(pid))
                return AdvanceRefused;

            var design = _progress.DesignOf(pid);
            if (AdvanceTables.RoleOf(design) is not { } mat) return AdvanceRefused;
            // The 觉醒 feed list greys a row out on this flag before it ever reaches the rarity check
            // (AdvancingRule.cs:210), which is what keeps 青铜/白银/黄金 out of the material slot.
            if (!RoleConsumeTables.Consumable(design, RoleConsumeTables.Advance)) return AdvanceRefused;
            if (!IsAdvanceMaterial(baseRow, baseDesign, mat, design, special)) return AdvanceRefused;
            materials.Add(pid);
        }

        if (CurrencyBalance(cost.type) < cost.amount) return AdvanceRefused;

        // CalcAdvancingExtraChance (:1478-1500): a same-role-group material or a catalyst-bit-1 one
        // (彩虹咪西) adds its own bonus, which is how 抹茶 stays at the printed rate and 彩虹 does not.
        var chance = upgrade.chance;
        foreach (var pid in materials)
        {
            var mat = AdvanceTables.RoleOf(_progress.DesignOf(pid))!;
            if (mat.role_group == baseRow.role_group ||
                (mat.catalyst & AdvanceTables.CatalystSameRole) != 0)
                chance += mat.bonus_chance;
        }
        var success = random.Next(100) < Math.Min(chance, 100);

        // 换装觉醒: a same-name costume used on the special ladder does not just vanish, it unlocks
        // that appearance for the base. Capture it before Consume retires the material's pid.
        var targetRow = AdvanceTables.RoleOf(target);
        // 每周/每月成就: the success/failure counts and the monthly per-rarity tiers.
        CreditAwakening(success, baseRow.rarity, targetRow?.rarity ?? 0);
        var avatarUnlocks = special && targetRow is not null
            ? CostumeAvatarsFor(baseRow, targetRow, materials)
            : [];

        AddCurrency(cost.type, -cost.amount);
        var replies = new List<SyncChannels.Reply>();
        foreach (var pid in materials) replies.AddRange(Consume(pid));

        if (success)
        {
            // The design row moves under the same pid: RoleData.id changes, uid and build do not.
            _progress.RoleDesigns[basePid] = target;
            var curve = BattleTiming.CurveOfRole(target);
            _progress.Roles[basePid] = new PlayerProgress.RoleGrowth(basePid, curve.LvMin, 0);
            foreach (var avatarId in avatarUnlocks) _progress.UnlockRoleAvatar(basePid, avatarId);
            replies.Add(RoleCardFor(basePid, 561));
            replies.Add(new(RpcChannels.S2C_PlayerLevel, LevelUpdate, IntArgs: [0],
                Json: [JsonSerializer.Serialize(RoleLevelFrame(basePid))]));
        }

        replies.AddRange(ResourceReplies());
        if (materials.Count > 0) replies.Add(TeamOrderReply());
        replies.Add(new(RpcChannels.S2C_PlayerRole, AdvanceReply, IntArgs: [(uint)(success ? 1 : 0)]));
        return replies;
    }

    /// <summary>
    /// The appearance ids one 究极觉醒 hands to the base. A material qualifies when it belongs to the
    /// base's role_group, and its avatar (or an appearance that material had already unlocked) has a
    /// design row in the base's *new* switch band -- the same AvatarLookUp lookup UIAvatarMenu uses.
    /// A duplicate of the base's own look contributes nothing because it is already the default.
    /// </summary>
    private HashSet<int> CostumeAvatarsFor(
        AdvanceTables.Role baseRow, AdvanceTables.Role targetRow, IEnumerable<int> materials)
    {
        var unlocked = new HashSet<int>();
        if (targetRow.avatar_switch_group == 0) return unlocked;

        var candidates = new HashSet<int>();
        foreach (var pid in materials)
        {
            if (AdvanceTables.RoleOf(_progress.DesignOf(pid)) is not { } mat) continue;
            if (mat.role_group != baseRow.role_group) continue;
            if (mat.avatar_id != 0) candidates.Add(mat.avatar_id);
            candidates.UnionWith(_progress.RoleAvatarExtras(pid).Keys);
        }

        foreach (var avatarId in candidates)
            if (avatarId != targetRow.avatar_id &&
                AdvanceTables.AvatarTargetOf(targetRow.role_group, targetRow.avatar_switch_group, avatarId) != 0)
                unlocked.Add(avatarId);
        // Switching to the costume changes the design row's own avatar id, so the base's original
        // look has to be kept as an extra too; otherwise the menu could switch out and never back.
        if (unlocked.Count > 0 && targetRow.avatar_id != 0 &&
            AdvanceTables.AvatarTargetOf(
                targetRow.role_group, targetRow.avatar_switch_group, targetRow.avatar_id) != 0)
            unlocked.Add(targetRow.avatar_id);
        return unlocked;
    }

    /// <summary>
    /// AdvancingRule's two material predicates plus the legend gate it applies before either of them.
    ///
    /// * normal (:299): `base.Rarity == material.Rarity`, and a material that also matches the special
    ///   list is *refused* -- the client's `|| IsSpecialConsumable` arm is an exclusion, not an extra way in;
    /// * special (:307-317): the explicit `specialUpgradeRoles` list, or the same role_group with a
    ///   material rank at least as high -- which is why only 石墨咪西（无） (mat_rank 0 on every element
    ///   row, so the group arm never fires) can carry a 究极觉醒;
    /// * legend (:171-180): an LE base only eats LE or legend-catalyst rows, and a non-LE base never
    ///   eats one. 紫/樱 and their 传说 rows are also mutually exclusive.
    /// * element (:219): a 6★ base only takes same-element fodder on the normal ladder.
    /// </summary>
    private static bool IsAdvanceMaterial(
        AdvanceTables.Role baseRow, int baseDesign, AdvanceTables.Role mat, int matDesign, bool special)
    {
        var baseLegend = baseRow.rank == AdvanceTables.LegendRank;
        var matLegend = mat.rank == AdvanceTables.LegendRank;
        if (baseLegend && (mat.catalyst & AdvanceTables.CatalystLegend) == 0 && !matLegend) return false;
        if (!baseLegend && (baseRow.catalyst & AdvanceTables.CatalystLegend) == 0 &&
            ((mat.catalyst & AdvanceTables.CatalystLegend) != 0 || matLegend)) return false;
        if (baseDesign is 21 or 31 && matDesign is 85001 or 85002) return false;
        if (baseDesign is 85001 or 85002 && matDesign is 21 or 31) return false;

        if (special)
            return baseRow.special_roles.Contains(matDesign) ||
                   (baseRow.role_group == mat.role_group && baseRow.mat_rank != 0 && mat.mat_rank != 0 &&
                    baseRow.mat_rank >= mat.mat_rank);

        if (mat.rarity != baseRow.rarity) return false;
        if (baseRow.special_roles.Contains(matDesign)) return false;
        if (baseRow.rarity >= 6 && mat.element != baseRow.element) return false;
        return true;
    }
}

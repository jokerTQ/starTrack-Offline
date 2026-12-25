using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The star ladder's price list: which row a character turns into, what that roll costs, and which
/// characters may be fed to it.
///
/// The client prices the same rows before it asks -- PlayerRole.CalcNormalAdvancingResult (:1400-1436)
/// reads `role.upgrade_request`, CalcSpecialAdvancingResult (:1438-1477) reads
/// `role.special_upgrade_request` -- and the panel draws 消费米拉 straight off the `cost` row
/// (PlayerRole.cs:1423 -> UpgradeHandler.GetCostCurrency). A server that charged a different number
/// would have the panel promise one sum and the wallet lose another, so every figure here is exported
/// from the tables rather than typed in (work/export_advance.py).
///
/// Two things are *not* in the tables and are reproduced from code:
/// * the material count, GetAdvancingConsumableCount (:1702-1728): 1/2/3/4/5 for 1★..5★, and one for
///   the special chain (two at 7★);
/// * the bonus-chance rule, CalcAdvancingExtraChance (:1478-1500): a material whose role_group matches
///   the base's, or whose catalyst carries bit 1 (彩虹咪西), adds its own `upgrade_bonus_chance`.
/// </summary>
public static class AdvanceTables
{
    /// <summary>RoleRank.LE. A legend row may only be eaten by another legend or a legend-catalyst row.</summary>
    public const int LegendRank = 99;

    /// <summary>RoleCatalyst bit 1 -- 彩虹咪西's "counts as the same character" flag.</summary>
    public const int CatalystSameRole = 1;

    /// <summary>RoleCatalyst bit 2 -- a training feed that raises one random owned craft.</summary>
    public const int CatalystUpgradeCraft = 2;

    /// <summary>RoleCatalyst bit 4 -- a training feed that teaches/raises the 指挥技能.</summary>
    public const int CatalystAuraCraft = 4;

    /// <summary>RoleCatalyst bit 8 -- a training feed that rolls its own 潜力 group.</summary>
    public const int CatalystAttrBonus = 8;

    /// <summary>RoleCatalyst bit 16 -- the legend gate AdvancingRule.cs:171-180 reads.</summary>
    public const int CatalystLegend = 16;

    public sealed class Role
    {
        public int rarity { get; init; }
        public int element { get; init; }
        public int rank { get; init; }
        public int catalyst { get; init; }
        public int level_group { get; init; }
        public int next { get; init; }
        public int special_next { get; init; }
        public int upgrade { get; init; }
        public int special_upgrade { get; init; }
        public List<int> special_roles { get; init; } = [];
        public int mat_rank { get; init; }
        public int role_group { get; init; }
        public int bonus_chance { get; init; }
        public int avatar_id { get; init; }
        public int avatar_lv_max { get; init; }
        public int avatar_switch_group { get; init; }
    }

    /// <summary>
    /// One row of R_DesignRoleForm.AvatarLookUp: a player-visible appearance id and the design row
    /// that renders it for one role group and one star band. UIAvatarMenu resolves the picked
    /// costume through exactly this key before it sends 270.
    /// </summary>
    public sealed class AvatarTarget
    {
        public int role_group { get; init; }
        public int switch_group { get; init; }
        public int avatar_id { get; init; }
        public int role_id { get; init; }
    }

    public sealed class Upgrade
    {
        public int chance { get; init; }
        public int cost { get; init; }
        public int condition { get; init; }
        public int param { get; init; }
    }

    public sealed class Cost
    {
        public int type { get; init; }
        public int amount { get; init; }
    }

    private sealed class Document
    {
        public Dictionary<int, Role> roles { get; init; } = [];
        public List<AvatarTarget> avatar_targets { get; init; } = [];
        public Dictionary<int, Upgrade> upgrades { get; init; } = [];
        public Dictionary<int, Cost> costs { get; init; } = [];
    }

    private static readonly Document Table = Load();

    private static readonly Dictionary<(int RoleGroup, int SwitchGroup, int AvatarId), int> AvatarTargets =
        Table.avatar_targets.ToDictionary(
            row => (row.role_group, row.switch_group, row.avatar_id), row => row.role_id);

    public static Role? RoleOf(int roleId) => Table.roles.GetValueOrDefault(roleId);

    public static Upgrade? UpgradeOf(int upgradeId) => Table.upgrades.GetValueOrDefault(upgradeId);

    /// <summary>
    /// R_DesignRoleForm.AvatarLookUp[role_group][switch_group][avatar_id]. 0 means the appearance
    /// has no design row at this star band, so it cannot be switched to.
    /// </summary>
    public static int AvatarTargetOf(int roleGroup, int switchGroup, int avatarId) =>
        AvatarTargets.GetValueOrDefault((roleGroup, switchGroup, avatarId));

    /// <summary>
    /// `role.role_group` -- the family head every hand-back and every 星盘 plate is keyed by. Read from
    /// this export because it is the one place the role table's columns already ride.
    /// </summary>
    public static int RoleGroupOf(int roleId) => RoleOf(roleId)?.role_group ?? 0;

    /// <summary>
    /// The identity the client uses when it says "same character": role_group, with the design row as
    /// a fallback for a row the export does not carry. Two costumes or star rungs of one character
    /// share this value, which is why team rules, 4048 training and 换装 all compare it.
    /// </summary>
    public static int FamilyOf(int roleId)
    {
        var group = RoleGroupOf(roleId);
        return group != 0 ? group : roleId;
    }

    public static Cost? CostOf(int costId) => Table.costs.GetValueOrDefault(costId);

    /// <summary>
    /// GetAdvancingConsumableCount (:1702-1728). Rarity 6 and 7 both answer 5 on the normal ladder --
    /// the switch folds SSR/UR/LE into one arm -- and the special chain answers 1, or 2 for a 7★ base.
    /// </summary>
    public static int MaterialCount(Role row, bool special) =>
        special ? (row.rarity >= 7 ? 2 : 1) : row.rarity switch
        {
            1 => 1,
            2 => 2,
            3 => 3,
            4 => 4,
            >= 5 => 5,
            _ => 0,
        };

    private static Document Load()
    {
        using var stream = typeof(AdvanceTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.advance.json")
            ?? throw new InvalidOperationException("advance.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("advance.json is empty");
    }
}

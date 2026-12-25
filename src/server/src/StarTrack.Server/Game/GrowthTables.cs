using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The two ledgers 训练 writes -- 战技 levels and 潜力 points -- plus the tables that decide who may
/// learn what.
///
/// 战技 is not a level column anywhere: a skill *is* its level. `skill.next_level` chains 金刚击 to
/// 金刚击Ⅱ to 金刚击Ⅲ, and the client keeps the id it was given (Craft.GetLearningSkill, Craft.cs:77-101).
/// So raising a skill is replacing one id with the next one in its own chain, and `craft_learning` says
/// which chains a character owns at its rarity and costume (Craft.CheckCraftLearning, :49-76).
///
/// 指挥技能 is just an aura: EnType 4. `GetCrafts(learned: true)` only keeps an aura the ledger already
/// names (:61-63), which is why one starts unlearned and 水蓝咪西 is the only way in.
///
/// 潜力 is a plain attrID -> point map on the role; `role_attribute_bonus_rule` turns a point into
/// stats (`GetConvertValue` = indicate × point) and caps it (maxPoint).
/// </summary>
public static class GrowthTables
{
    // CraftLearningCond: 1 Rarity (>= param), 2 Friendship, 3 Aura, 4 Avatar (== param), 5 Equipment.
    public const int CondRarity = 1;
    public const int CondAura = 3;
    public const int CondAvatar = 4;
    public const int CondEquipment = 5;

    /// <summary>EnType.Aura -- the client's 指挥技能.</summary>
    public const int TypeAura = 4;

    public sealed class Entry
    {
        public int skill { get; init; }
        public List<int[]> conditions { get; init; } = [];
    }

    public sealed class Skill
    {
        public int lv { get; init; }
        public int next { get; init; }
        public int group { get; init; }
        public int type { get; init; }
    }

    public sealed class AttrGroup
    {
        public int dice { get; init; }
        public List<int> attrs { get; init; } = [];
        public List<int> points { get; init; } = [];
    }

    public sealed class AttrRule
    {
        public int max { get; init; }
        public int indicate { get; init; }
    }

    public sealed class Role
    {
        public int rarity { get; init; }
        public int avatar { get; init; }
        public int attr_group { get; init; }
    }

    private sealed class Document
    {
        public Dictionary<int, List<Entry>> craft_learning { get; init; } = [];
        public Dictionary<int, Skill> skills { get; init; } = [];
        public Dictionary<int, AttrGroup> attr_groups { get; init; } = [];
        public Dictionary<int, AttrRule> attr_rules { get; init; } = [];
        public Dictionary<int, Role> roles { get; init; } = [];
    }

    private static readonly Document Table = Load();

    public static IReadOnlyList<Entry> EntriesFor(int craftGroup) =>
        Table.craft_learning.GetValueOrDefault(craftGroup) ?? [];

    public static Skill? SkillOf(int skillId) => Table.skills.GetValueOrDefault(skillId);

    public static int GroupOf(int skillId) => SkillOf(skillId)?.group ?? 0;

    public static bool IsAura(int skillId) => SkillOf(skillId)?.type == TypeAura;

    /// <summary>The next id up this skill's own chain, or 0 when it is already at its last level.</summary>
    public static int NextLevel(int skillId) => SkillOf(skillId)?.next ?? 0;

    public static Role? RoleOf(int roleId) => Table.roles.GetValueOrDefault(roleId);

    public static AttrGroup? AttrGroupOf(int groupId) => Table.attr_groups.GetValueOrDefault(groupId);

    public static AttrRule? AttrRuleOf(int attrId) => Table.attr_rules.GetValueOrDefault(attrId);

    /// <summary>
    /// Craft.CheckCraftLearning (:49-76) with `learned: true`, the arm GetCrafts uses. An aura passes
    /// only when the ledger already names it. An Equipment condition (the 16 rows that carry one are
    /// 换装 weapons) passes only through <paramref name="hasEquipment"/>; without it the condition
    /// reads as unmet, which is the panel's safe default.
    /// </summary>
    public static bool Qualifies(Entry entry, int rarity, int avatar, IReadOnlyCollection<int> learned,
        Func<int, bool>? hasEquipment = null)
    {
        foreach (var condition in entry.conditions)
        {
            if (condition.Length < 2) continue;
            switch (condition[0])
            {
                case CondRarity:
                    if (rarity < condition[1]) return false;
                    break;
                case CondAura:
                    if (!LearnsGroup(learned, entry.skill)) return false;
                    break;
                case CondAvatar:
                    if (avatar != condition[1]) return false;
                    break;
                case CondEquipment:
                    if (hasEquipment is null || !hasEquipment(condition[1])) return false;
                    break;
            }
        }
        return true;
    }

    /// <summary>
    /// Craft.GetCrafts (:103-117): one skill per learnable group, at whatever level the ledger already
    /// names, in table order. This is the list 火焰咪西 picks from and the list the panel draws.
    /// </summary>
    public static IReadOnlyList<int> OwnedSkills(
        int craftGroup, int rarity, int avatar, IReadOnlyCollection<int> learned,
        Func<int, bool>? hasEquipment = null)
    {
        var owned = new List<int>();
        foreach (var entry in EntriesFor(craftGroup))
        {
            if (LearnsGroup(owned, entry.skill)) continue;
            if (!Qualifies(entry, rarity, avatar, learned, hasEquipment)) continue;
            owned.Add(LearnedOf(learned, entry.skill));
        }
        return owned;
    }

    /// <summary>
    /// The same walk with `learned: false` -- Craft.GetActivatableAuras (:124-137), which is how the
    /// panel lists the 指挥技能 a character could still learn. An aura passes only while the ledger
    /// does *not* name it, which is the opposite arm of <see cref="Qualifies"/>.
    /// </summary>
    public static bool QualifiesUnlearned(Entry entry, int rarity, int avatar, IReadOnlyCollection<int> learned)
    {
        foreach (var condition in entry.conditions)
        {
            if (condition.Length < 2) continue;
            switch (condition[0])
            {
                case CondRarity:
                    if (rarity < condition[1]) return false;
                    break;
                case CondAura:
                    if (LearnsGroup(learned, entry.skill)) return false;
                    break;
                case CondAvatar:
                    if (avatar != condition[1]) return false;
                    break;
                case CondEquipment:
                    return false;
            }
        }
        return true;
    }

    /// <summary>Craft.GetLearningSkill (:77-101): the ledger's id for this skill's group, else the base id.</summary>
    public static int LearnedOf(IReadOnlyCollection<int> learned, int skillId)
    {
        var group = GroupOf(skillId);
        foreach (var id in learned)
            if (GroupOf(id) == group) return id;
        return skillId;
    }

    private static bool LearnsGroup(IReadOnlyCollection<int> skills, int skillId)
    {
        var group = GroupOf(skillId);
        foreach (var id in skills)
            if (GroupOf(id) == group) return true;
        return false;
    }

    private static Document Load()
    {
        using var stream = typeof(GrowthTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.growth.json")
            ?? throw new InvalidOperationException("growth.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("growth.json is empty");
    }
}

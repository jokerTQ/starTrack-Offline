namespace StarTrack.Server.Game;

/// <summary>
/// What a 训练 feed leaves behind besides experience: the 战技 ledger and the 潜力 ledger.
///
/// The rules are the client's own preview code, not a guess:
/// * 潜力 -- RoleUtil.AttrBonusUpgradeSimulation (:102-140). Every feed's accumulated points move to
///   the base, capped by `role_attribute_bonus_rule.maxPoint`; then each feed whose catalyst carries
///   bit 8 (紫咪西 21 / 樱咪西 31 and their 传说 rows) rolls once on its own `role_attribute_bonus`
///   group. 紫's group is MaxHp/Str/Def, 樱's is MaxEp/Ats/Adf -- "其中一项", exactly one.
/// * 战技 -- 4048: 「使用相同的角色进行训练，可提升战技等级」. `TrainingRule.IsMaterialToUpgradeCraft`
///   compares RoleGroup (so any star/costume of the same character counts), plus catalyst bit 2 for
///   火焰咪西. One random owned skill, one level, through its own `next_level` chain.
/// * 指挥技能 -- 46052: 「若六星角色有未习得的指挥战技，则必定习得；如已习得或该角色无指挥战技，
///   则30%机率随机战技等级+1」. 指挥战技 is EnType.Aura; GetCrafts only keeps an aura the ledger
///   already names (Craft.cs:61-63), so it starts unlearned and this is the only door in.
///
/// The 6★ gate is the item text's, not the row's: the aura rows themselves say rarity >= 5, and a
/// 5★ that feeds 水蓝 falls through to the 30% arm and still gets its aura at 6★.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>46052's 「六星角色」. See the class comment for why the row says five.</summary>
    private const int CommandLearnRarity = 6;

    /// <summary>46052's fallback: 「30%机率随机战技等级+1」.</summary>
    private const int CommandFallbackPercent = 30;

    /// <summary>
    /// Applies every feed's ledger effect. Transfers run first and rolls second, which is the order
    /// AttrBonusUpgradeSimulation walks: a 紫咪西 that itself carries points hands them over *and*
    /// rolls its own die.
    /// </summary>
    private void ApplyFeedLedgers(int basePid, IReadOnlyList<int> feeds, Random random)
    {
        foreach (var feed in feeds) TransferAttrBonus(basePid, feed);
        var baseDesign = _progress.DesignOf(basePid);
        var baseGroup = AdvanceTables.RoleGroupOf(baseDesign);
        foreach (var feed in feeds)
        {
            var design = _progress.DesignOf(feed);
            var catalyst = AdvanceTables.RoleOf(design)?.catalyst ?? 0;
            // 4048: 使用相同的角色进行训练，可提升战技等级. TrainingRule.IsMaterialToUpgradeCraft
            // compares RoleGroup, not design id: a 4★ original, a 5★ copy and a 6★ costume of the
            // same character all feed the same one-random-skill arm. Catalyst bit 2 is its other
            // way in (火焰咪西), so no row id is special-cased here.
            if ((baseGroup != 0 && AdvanceTables.RoleGroupOf(design) == baseGroup) ||
                (catalyst & AdvanceTables.CatalystUpgradeCraft) != 0)
                LevelRandomSkill(basePid, random);
            // TrainingRule.CanProvideAttrBonus / IsMaterialToActivateAura: the two other feed
            // catalysts are bits too, and the client previews them independently of the craft arm.
            if ((catalyst & AdvanceTables.CatalystAttrBonus) != 0)
                RollAttrBonus(basePid, design, random);
            if ((catalyst & AdvanceTables.CatalystAuraCraft) != 0)
                LearnCommandOrLevel(basePid, random);
        }
    }

    /// <summary>AttrBonusUpgradeSimulation's first loop: the feed's own points move, capped, not dropped.</summary>
    private void TransferAttrBonus(int basePid, int feedPid)
    {
        if (!_progress.AttrBonuses.TryGetValue(feedPid, out var points)) return;
        foreach (var (attrId, point) in points.ToList())
            _progress.AddAttrBonus(basePid, attrId, point);
    }

    /// <summary>AttrBonusUpgradeSimulation's catalyst-8 loop: one roll on the feed's own dice row.</summary>
    private void RollAttrBonus(int basePid, int feedDesign, Random random)
    {
        if (GrowthTables.RoleOf(feedDesign) is not { attr_group: > 0 } meta) return;
        if (GrowthTables.AttrGroupOf(meta.attr_group) is not { } group || group.attrs.Count == 0) return;
        var rolls = Math.Max(1, group.dice);
        for (var roll = 0; roll < rolls; roll++)
        {
            var index = random.Next(group.attrs.Count);
            _progress.AddAttrBonus(basePid, group.attrs[index], group.points[index]);
        }
    }

    /// <summary>One random owned skill, one level up: 4048 same-family feed, or 火焰咪西's catalyst bit.</summary>
    private bool LevelRandomSkill(int pid, Random random)
    {
        var design = _progress.DesignOf(pid);
        var craftGroup = BattleTiming.CraftGroupOf(design);
        if (craftGroup == 0 || GrowthTables.RoleOf(design) is not { } meta) return false;

        var learned = _progress.CraftOf(craftGroup);
        var candidates = GrowthTables.OwnedSkills(craftGroup, meta.rarity, meta.avatar, learned)
            .Where(skill => GrowthTables.NextLevel(skill) != 0)
            .ToList();
        if (candidates.Count == 0) return false;

        var next = GrowthTables.NextLevel(candidates[random.Next(candidates.Count)]);
        WriteSkill(craftGroup, next);
        return true;
    }

    /// <summary>46052: the guaranteed 指挥技能 first, then the 30% arm.</summary>
    private bool LearnCommandOrLevel(int pid, Random random)
    {
        var design = _progress.DesignOf(pid);
        var craftGroup = BattleTiming.CraftGroupOf(design);
        if (craftGroup == 0 || GrowthTables.RoleOf(design) is not { } meta) return false;

        if (meta.rarity >= CommandLearnRarity)
        {
            var learned = _progress.CraftOf(craftGroup);
            foreach (var entry in GrowthTables.EntriesFor(craftGroup))
            {
                if (!GrowthTables.IsAura(entry.skill)) continue;
                if (!GrowthTables.QualifiesUnlearned(entry, meta.rarity, meta.avatar, learned)) continue;
                WriteSkill(craftGroup, entry.skill);
                return true;
            }
        }

        return random.Next(100) < CommandFallbackPercent && LevelRandomSkill(pid, random);
    }

    /// <summary>
    /// Writes one skill into the group's ledger. A level replaces the entry of the same skill family
    /// rather than joining it: GetLearningSkill returns the *first* id of the group it finds, so a
    /// second entry would shadow the newer level as often as not.
    /// </summary>
    private void WriteSkill(int craftGroup, int skillId)
    {
        if (!_progress.Crafts.TryGetValue(craftGroup, out var skills))
            _progress.Crafts[craftGroup] = skills = [];
        var family = GrowthTables.GroupOf(skillId);
        var index = skills.FindIndex(id => GrowthTables.GroupOf(id) == family);
        if (index >= 0) skills[index] = skillId;
        else skills.Add(skillId);
    }
}

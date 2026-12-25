using System.Text.Json;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The 活动 tab's battle stages: 大乱斗 (book 19003) and 连续接战 (book 19004). They use the same
/// PlayerTrainingEvent channel as 训练/探索, so a stage is executed with the same Execute reply and
/// then fought as a training battle. The difference is where the board comes from: these rows carry
/// no trigger/mob_group, only a detail line naming the boss and partners. The exports resolve those
/// names to role ids; the cast below scales their level down until the account's own party can finish
/// the board, because the battle engine has no defeat branch.
/// </summary>
public sealed partial class GameSession
{
    private const int ActivityMobGroup = 5001;
    /// <summary>大乱斗's forest board (bb_scene_b21).</summary>
    private const int ActivityScene = 221;
    /// <summary>
    /// 连续接战's board: the CN59/CN22/CN27 films show the magma arena, which is
    /// battle_scene 210 -> bb_scene_b10 (its objects include scene_b10_magma). The client has no
    /// stage-to-scene column; this is the video-derived mapping, not a training-board default.
    /// </summary>
    private const int ContinuousScene = 210;
    /// <summary>The client's enemy side is not the four-slot party: CN17 films six riflemen.</summary>
    private const int ActivityEnemyCap = 8;

    /// <summary>
    /// Zero-based wave of the activity stage being fought. 连续接战's wave-chained rows fight one
    /// wave per battle (PlayerBattle.NowWave/MaxWave draws 战斗 N/M, HasNext drives the 107 hand-off),
    /// and this is the server's cursor through that chain. Always 0 outside an activity run.
    /// </summary>
    private int _activityWaveIndex;

    /// <summary>
    /// Party members that fell in the waves before <see cref="_activityWaveIndex"/>. Each wave starts
    /// its own script, so the falls of a closed wave are banked here and counted with the final
    /// wave's own at the result: a stage is 3★ only when nobody fell across the whole chain.
    /// </summary>
    private int _activityFallen;

    internal int ActivityWaveIndex => _activityWaveIndex;

    /// <summary>How many waves an activity stage fights; 1 for single-wave and non-activity stages.</summary>
    internal int ActivityWaveCount(int stageId) =>
        ActivityTables.ById.TryGetValue(stageId, out var stage) && stage.waves.Count > 0
            ? stage.waves.Count
            : 1;

    /// <summary>True when this activity stage has another wave behind the one being fought.</summary>
    internal bool ActivityHasNextWave(ActivityTables.Stage stage) =>
        stage.waves.Count > 0 && _activityWaveIndex + 1 < stage.waves.Count;

    /// <summary>Falls across the whole activity run, including the live script's current wave.</summary>
    internal int ActivityFallenCount() =>
        _activityFallen + (TrainingBattle.Started && !TrainingBattle.Finished
            ? TrainingBattle.FallenPartyCount()
            : 0);

    /// <summary>
    /// Every enemy role an activity stage fields across its waves, in wave order. Empty for stages
    /// without a wave build (大乱斗) and for every non-activity mode, so callers can fall back to
    /// the cast's own enemies.
    /// </summary>
    internal static IReadOnlyList<int> ActivityStageRoles(int stageId) =>
        ActivityTables.ById.TryGetValue(stageId, out var stage) && stage.waves.Count > 0
            ? stage.waves.SelectMany(wave => wave.enemies)
                .Where(enemy => BattleTiming.HasRole(enemy.role))
                .Select(enemy => enemy.role).ToList()
            : [];

    private void ResetActivityWaves()
    {
        _activityWaveIndex = 0;
        _activityFallen = 0;
    }

    private IReadOnlyList<SyncChannels.Reply> ExecuteActivity(ActivityTables.Stage stage)
    {
        var owner = _progress.TrainingOwner;
        var ap = ActionPool().Ap;
        var running = TrainingBattle.Started && !TrainingBattle.Finished;
        // The gate always judges the opening wave: a stale cursor from an interrupted run must not
        // make a new attempt measure the wrong side.
        var cast = ActivityCast(stage.id, reward: "", wave: 0);
        if (owner is not null || ap < stage.ap || running || cast is null)
        {
            // One line an operator can hand back when the client only shows 操作失败: the reply is
            // code 18 for all four causes, so the reason has to be in the server console.
            Console.Error.WriteLine(
                $"activity {stage.id} refused: owner={owner?.ToString() ?? "-"} socket={_trainingOwner} " +
                $"ap={ap}/{stage.ap} running={running} cast={cast is not null}");
            return [TrainingRefusal()];
        }

        if (!PayActionAp(stage.ap)) return [TrainingRefusal()];
        ResetActivityWaves();
        var entrance = AddTrainingEntrance(stage.id, 1);
        _progress.TrainingReward.TryGetValue(stage.id, out var reward);
        CurrentTrainingId = stage.id;
        _progress.TrainingOwner = _trainingOwner;
        return
        [
            new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.ExecuteReply,
                IntArgs: [0, (uint)stage.id, (uint)entrance, (uint)reward], EchoId: true),
            new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate,
                Json: [JsonSerializer.Serialize(ActionEnergyFrame())]),
            new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]),
        ];
    }

    /// <summary>
    /// A chapter chest press. The client only renders the row as pressable once its c_stage (the
    /// chapter's last battle) is cleared, and it draws the contents from the design table, so this
    /// gate is the server's own copy of that condition -- without it a player could pay nothing for
    /// five stages and still open the chapter's box. `ap` is 0 on every chest row.
    ///
    /// The reply shape is the training type-2 cheat's: the Execute frame carries reward=1, which is
    /// what makes the client's IsStageCleared true inside the same callback that opens the reward
    /// panel (PanelQuickBattle.Executed -> StageRewardCompleted, Quest==0 -> ShowGiftBoxRewardContent).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ExecuteActivityChest(ActivityTables.Chest chest)
    {
        var owner = _progress.TrainingOwner;
        var running = TrainingBattle.Started && !TrainingBattle.Finished;
        var cleared = _progress.TrainingReward.ContainsKey(chest.id);
        var gate = chest.gate_stage == 0 || _progress.TrainingReward.ContainsKey(chest.gate_stage);
        if (owner is not null || running || cleared || !gate || chest.clear_gift.Count == 0)
        {
            Console.Error.WriteLine(
                $"chest {chest.id} refused: owner={owner?.ToString() ?? "-"} running={running} " +
                $"cleared={cleared} gate={gate} ({chest.gate_stage})");
            return [TrainingRefusal()];
        }

        var replies = new List<SyncChannels.Reply>();
        var entrance = AddTrainingEntrance(chest.id, 1);
        replies.Add(new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.ExecuteReply,
            IntArgs: [0, (uint)chest.id, (uint)entrance, 1u], EchoId: true));
        var items = false;
        foreach (var entry in chest.clear_gift)
            ApplyGiftEntry(entry.type, entry.id, entry.amount, replies, ref items);
        if (items) replies.Add(BackpackReply());
        _progress.TrainingReward[chest.id] = 1;
        replies.AddRange(ResourceReplies());
        replies.Add(TrainingSyncReply());
        return replies;
    }

    /// <summary>
    /// The board an activity stage fields. An operator-authored overlay wins over the generated side,
    /// exactly as the training/story overlays do; without one, the detail line's boss/partners are the
    /// client's own role names, resolved at export time, and the cast scales their level (and if needed
    /// the partner count) down until the same forecast the training list uses says it is winnable.
    /// Either board must pass the Clearable gate: the engine has no defeat branch, so an unclearable
    /// board refuses before any AP is spent rather than fielding a side the account cannot finish.
    /// </summary>
    /// <param name="wave">
    /// Zero-based wave to field. A wave-chained stage (连续接战) has its own mob_group row (CP gain,
    /// combat banner, remaining-battle flag) and its own fixed enemy build per wave, so each battle
    /// casts one wave alone; single-wave stages and 大乱斗 ignore it.
    /// </param>
    internal OpeningBattleCast.Cast? ActivityCast(int stageId, string reward,
        BattleRosters.Roster? preview = null, bool gate = true, int wave = 0)
    {
        if (!ActivityTables.ById.TryGetValue(stageId, out var stage)) return null;
        var party = TrainingParty();
        var levels = TrainingPartyLevels();
        if (party.Count == 0) return null;

        // A stage carries its own mob_group (CP, combat banner, wave chain) and, for 连续接战, a
        // fixed enemy build exported from the stage rows. The group is pinned onto an overlay exactly
        // as before; the scene is the mode's own board (continuous = magma, melee = forest).
        var waveRow = stage.waves.Count > 0
            ? stage.waves[Math.Clamp(wave, 0, stage.waves.Count - 1)]
            : null;
        var group = waveRow is { mob_group: > 0 } ? waveRow.mob_group
            : stage.mob_group != 0 ? stage.mob_group : ActivityMobGroup;
        var scene = stage.book == 19004 ? ContinuousScene : ActivityScene;
        var key = $"{ActivityTables.KeyPrefix(stage.book)}:{stageId}";
        // The rehearsal hands in the page's unsaved column through `preview`; a live fight resolves
        // the saved overlay first, then the embedded default, exactly as every other mode does.
        if ((preview ?? BoardLibrary.Resolve(key)) is { Enemies.Length: > 0 } authored)
        {
            var cast = BoardLibrary.BuildCast(authored with { MobGroup = group, Scene = scene },
                party, levels, reward, designOf: _progress.DesignOf);
            var deployed = WithBattleSkills(WithOwnedKits(
                OpeningBattleCast.WithDeploymentAndParty(
                    cast, _progress.DeploymentOf(_progress.TeamSelect), authored.Party)));
            return gate && !BoardBalance.Clearable(deployed, TrainingPartyStats()) ? null : deployed;
        }

        // 连续接战's fixed side. Every enemy is a faction-1 combat row whose stats are the export's
        // SetMobGrow derivation (stage 1 keeps the filmed anchor), fielded wave by wave: the boss a
        // wave chain holds back for 战斗 2/2 is not padded into wave 1. A fixed board is fielded
        // as-is; the no-defeat-branch Clearable gate is deliberately skipped here because stage 1
        // must stay the Lv3 challenge the video shows.
        var fixedEnemies = new List<ActivityTables.WaveEnemy>();
        if (waveRow is not null)
            fixedEnemies.AddRange(waveRow.enemies.Where(enemy => BattleTiming.HasRole(enemy.role)));
        if (fixedEnemies.Count > 0)
        {
            var cells = TrainingBattleCast.CellsFor(fixedEnemies.Select(enemy => enemy.role).ToList());
            var fixedRoster = fixedEnemies.Select((enemy, index) => new BattleRosters.Enemy(
                enemy.role, enemy.level, cells[index].X, cells[index].Y, 1, [], [], 1,
                Stats: new Dictionary<string, int>(enemy.stats))).ToList();
            var cast = TrainingBattleCast.BuildAuthored(group, scene, fixedRoster,
                fixedRoster[0].Level, party, levels, reward, designOf: _progress.DesignOf);
            return WithBattleSkills(WithOwnedKits(
                OpeningBattleCast.WithDeployment(cast, _progress.DeploymentOf(_progress.TeamSelect))));
        }

        var enemies = stage.enemies.Where(BattleTiming.HasRole).ToList();
        if (enemies.Count == 0) return null;
        var average = levels.Count == 0 ? 1 : (int)Math.Round(levels.Values.Average());
        var start = Math.Max(1, average + (stage.order - 1) / 3);
        for (var count = Math.Min(enemies.Count, ActivityEnemyCap); count >= 1; count--)
        {
            var roster = enemies.Take(count).ToList();
            for (var level = start; level >= 1; level--)
            {
                var cast = TrainingBattleCast.BuildBoard(group, scene, roster, level,
                    party, levels, reward, designOf: _progress.DesignOf);
                var deployed = WithBattleSkills(WithOwnedKits(
                    OpeningBattleCast.WithDeployment(cast, _progress.DeploymentOf(_progress.TeamSelect))));
                if (BoardBalance.Clearable(deployed, TrainingPartyStats())) return deployed;
            }
        }
        return null;
    }

    /// <summary>
    /// Attaches the account's learned craft_learning passives and command auras to the on-field
    /// player members. The 编成 has eight slots: the four in the cast are the top row (on-field), and
    /// every one of them projects its own command. The bottom row's support bonuses/passives are not
    /// in the cast yet. Weapon-gated passives only pass when the matching item is actually worn.
    /// </summary>
    internal OpeningBattleCast.Cast WithBattleSkills(OpeningBattleCast.Cast cast)
    {
        var members = cast.All.Select(member =>
        {
            if (!member.Player || !member.Owned) return member;
            var pid = member.Pid != 0 ? member.Pid : member.RoleId;
            return member with
            {
                Passives = BattlePassivesFor(pid)
                    .Concat(BattleSupportPassives())
                    .Concat(KizunaTables.ActiveSkills(_progress, pid))
                    .Distinct().ToArray(),
                Auras = BattleAuraFor(pid),
                // The equipped master quartz's battle-start slice. Resolved here because the script
                // holds no account; an empty central socket resolves to nothing.
                MasterQuartz = MasterQuartzEffectsFor(pid),
                // The six regular sockets; attr-only quartz contribute nothing, the special-effect
                // families (之刃/之牙/铃/驱动/省EP/耀脉/缚魔/脱兔/妨害) are parsed into this table.
                RegularQuartz = RegularQuartzEffectsFor(pid),
            };
        }).ToArray();
        return new OpeningBattleCast.Cast(cast.MobGroupId, cast.SceneId, cast.Reward, members,
            cast.Levels, cast.Scrafts, cast.Crafts, cast.AtBonus, cast.AtBonusPool, cast.Rules);
    }

    /// <summary>
    /// The start-triggered effects of the character's equipped master quartz. The row behind the
    /// item id is the one the client renders at socket 0; a loose cell in the bag is not equipped
    /// and contributes nothing.
    /// </summary>
    private IReadOnlyList<MasterQuartzTables.Effect> MasterQuartzEffectsFor(int pid)
    {
        if (!_progress.Orbments.TryGetValue(pid, out var record) || record.MasterQuartzSid == 0)
            return [];
        var itemId = OrbmentState.ItemOf(_progress, record.MasterQuartzSid);
        return itemId == 0 ? [] : MasterQuartzTables.EffectsForItem(itemId);
    }

    /// <summary>
    /// The special effects of the six regular quartz sockets. An empty socket and an attr-only
    /// quartz both resolve to nothing; the battle script reads them for normal-attack procs, the
    /// static art modifiers, the opening 缚魔 roll and the kill rewards.
    /// </summary>
    private IReadOnlyList<RegularQuartzTables.Effect> RegularQuartzEffectsFor(int pid)
    {
        if (!_progress.Orbments.TryGetValue(pid, out var record)) return [];
        var effects = new List<RegularQuartzTables.Effect>();
        for (var socket = 1; socket <= OrbmentTables.SlotCount; socket++)
        {
            var itemId = OrbmentState.ItemOf(_progress, record.SidOf(socket));
            if (itemId != 0) effects.AddRange(RegularQuartzTables.EffectsForItem(itemId));
        }
        return effects;
    }

    private int[] BattlePassivesFor(int pid) => BattleCraftSkills(pid, type: 3);

    /// <summary>
    /// Support-row passives that reach the squad. The 20% stat package is slot-paired, and only a
    /// skill whose own cast mask covers the support's team may be projected: the CN guide's
    /// 辅助技能 descriptions name the scope themselves (自身 vs 我方全体), and 战鬼体魄·改 is
    /// 自身 — projecting it per on-field member turned a self-only passive into a party-wide
    /// physical shield. Self-only entries therefore stay off the field: the support is not a battle
    /// unit, so there is no caster for them to land on. Type-4 commands do not project either.
    /// </summary>
    private int[] BattleSupportPassives()
    {
        var passives = new List<int>();
        foreach (var pid in _progress.SupportSlots())
        {
            if (pid == 0 || !_progress.OwnedRoles.Contains(pid)) continue;
            var design = _progress.DesignOf(pid);
            if (!BattleTiming.HasRole(design)) continue;
            passives.AddRange(BattleTiming.AddSkillsOfRole(design)
                .Where(ProjectsToParty));
            passives.AddRange(BattleCraftSkills(pid, type: 3).Where(ProjectsToParty));
        }
        return passives.Distinct().ToArray();
    }

    /// <summary>The skill's own cast side reaches the caster's team (我方全体), not just itself.</summary>
    private static bool ProjectsToParty(int skillId) =>
        BattleTiming.SkillOf(skillId) is { } skill &&
        (skill.CastTargets & (BattleTiming.TargetSelfTeam | BattleTiming.TargetSelfTeamDeaths |
                              BattleTiming.TargetSelfTeamSubstitute |
                              BattleTiming.TargetSelfTeamDeathSubstitute)) != 0;

    private int[] BattleAuraFor(int pid) => BattleCraftSkills(pid, type: 4).Take(1).ToArray();

    private int[] BattleCraftSkills(int pid, int type)
    {
        var design = _progress.DesignOf(pid);
        var group = BattleTiming.CraftGroupOf(design);
        if (group == 0 || GrowthTables.RoleOf(design) is not { } meta) return [];
        return GrowthTables.OwnedSkills(group, meta.rarity, meta.avatar,
                _progress.CraftOf(group), HasEquipment(pid))
            .Where(skillId => GrowthTables.SkillOf(skillId)?.type == type)
            .ToArray();
    }

    /// <summary>CraftLearningCond 5 names an item id; only a worn copy satisfies the exclusive weapon.</summary>
    private Func<int, bool> HasEquipment(int pid) => itemId =>
        _progress.Equipment.TryGetValue(pid, out var equipment) &&
        equipment.Worn.Values.Any(worn => worn.ItemId == itemId);

    /// <summary>The result panel's payload for an activity clear; the first clear shows the stage's gift.</summary>
    internal string ActivityBattleReward(int stageId)
    {
        var stage = ActivityTables.ById[stageId];
        var items = new Dictionary<int, int>();
        var currencies = new Dictionary<int, int>();
        // The prep page prints the stage's rush gift; a win pays that same rolled list, exactly
        // as a training/exploration clear does. The clear gift below is the first-clear extra.
        if (_battleGiftRoll is { } roll && roll.Stage == stageId)
        {
            foreach (var (id, amount) in roll.Currencies) currencies[id] = amount;
            foreach (var (id, amount) in roll.Items) items[id] = amount;
        }
        if (!_progress.TrainingReward.ContainsKey(stageId))
            foreach (var entry in stage.clear_gift)
            {
                if (entry.type == 1)
                    currencies[entry.id] = currencies.GetValueOrDefault(entry.id) + entry.amount;
                else if (entry.type == 2)
                    items[entry.id] = items.GetValueOrDefault(entry.id) + entry.amount;
            }

        var party = TrainingParty();
        var levels = TrainingPartyLevels();
        var exps = party.Select((roleId, order) => new { order, lv = levels[roleId] })
            .ToDictionary(entry => entry.order, entry => new[]
            {
                new { old_lv = entry.lv, new_lv = entry.lv, exp = 0 },
                new { old_lv = 0, new_lv = 0, exp = 0 },
            });
        return JsonSerializer.Serialize(new
        {
            items, sepiths = currencies, exps,
            // A wave chain's earlier waves are already banked in ActivityFallenCount, so the
            // result panel draws the whole run's falls and not just the last wave's.
            death = ActivityFallenCount(),
        });
    }

    /// <summary>
    /// The stage row's three rating achievements, in 1★/2★/3★ order. The rule is the training stages':
    /// clearing always earns 1★, at most one fallen member keeps 2★, nobody fallen earns 3★. The
    /// client's stage item reads these ids from PlayerAchievement, so without this the panel draws
    /// every activity stage at 0★ even when the result says no one fell.
    /// </summary>
    internal void MarkActivityStars(int stageId, int? fallen = null)
    {
        if (ActivityTables.ById.TryGetValue(stageId, out var stage))
            GrantStageStars(stage.stage_achv, fallen ?? ActivityFallenCount());
    }

    /// <summary>Pays the activity clear before the result panel is drawn, mirroring the training reward.</summary>
    private IReadOnlyList<SyncChannels.Reply> PayActivityRewardBeforeResult(int stageId)
    {
        if (_progress.TrainingOwner != _trainingOwner ||
            !ActivityTables.ById.TryGetValue(stageId, out var stage)) return [];

        // The board was started with the pre-battle reward payload (death count still 0); refresh it
        // now that the rush-gift roll and every fall are known, exactly as the training result does.
        MarkActivityStars(stageId);
        var replies = new List<SyncChannels.Reply>();
        var (giftCurrencies, giftItems, giftRoles) =
            RollGiftEntries($"activity:{stageId}", stage.rush_gift, 1, Random.Shared);
        _battleGiftRoll = (stageId, giftCurrencies, giftItems, giftRoles);
        foreach (var (id, amount) in giftCurrencies) AddCurrency(id, amount);
        foreach (var (id, amount) in giftItems) AddItem(id, amount);
        foreach (var (id, amount) in giftRoles) GrantRole(id, amount, replies);
        TrainingBattle.SetReward(ActivityBattleReward(stageId));
        var leveled = GrantPlayerXp(stage.reward_exp);
        if (!_progress.TrainingReward.ContainsKey(stageId))
        {
            var items = false;
            foreach (var entry in stage.clear_gift)
                ApplyGiftEntry(entry.type, entry.id, entry.amount, replies, ref items);
            if (items) replies.Add(BackpackReply());
            _progress.TrainingReward[stageId] = 1;
        }
        replies.AddRange(ResourceReplies());
        if (leveled) replies.Add(ActionEnergyUpdate());
        return replies;
    }
}

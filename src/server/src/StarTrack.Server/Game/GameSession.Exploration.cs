using System.Text.Json;
using StarTrack.Server.Channels;
using static StarTrack.Server.Game.EarlyMainlineData;

namespace StarTrack.Server.Game;

/// <summary>
/// 探索 book-1 quick-battle stages. They share PlayerTrainingEvent with 训练/活动. A daily row
/// carries <c>quest == 0</c>: its start gate is the row's own <c>c_stage</c>/<c>c_trigger</c>, and a
/// clear is the account's <c>TrainingReward</c> flag rather than a quest's status. The twenty-one
/// 剧情戰役 rows (chapter 50) are the exception -- the client reads them through their own type-33
/// quest, so <see cref="ExecuteTraining"/> accepts that quest and the win closes it.
///
/// The shipped trigger tables only carry complete battle rows for three of the nineteen daily
/// areas (5005/5405/5605 chains). B-area normal (5801-5820) is authored from its own stage rows,
/// mob_group skins and role witness because all of its action rows are absent; the remaining areas
/// are authored the same way, so <c>unsupported_daily_areas</c> is empty. A stage the server does
/// not carry is refused before AP is spent.
/// </summary>
public sealed partial class GameSession
{
    private bool TryStageRow(int stageId, out JsonElement stage)
    {
        if (EarlyMainlineData.Training.TryGetValue(stageId, out stage)) return true;
        return EarlyMainlineData.ExplorationStages.TryGetValue(stageId, out stage);
    }

    /// <summary>
    /// The client's TrainingEventUtil.IsStageStartable for a quest-less row: CStage cleared and
    /// CTrigger's own conditions. Weekday/date windows are all-days on every exported exploration
    /// row, so they add nothing here.
    /// </summary>
    private bool ExplorationQualified(JsonElement stage)
    {
        var previous = stage.Number("c_stage");
        if (previous != 0 && !_progress.TrainingReward.ContainsKey(previous)) return false;
        var gate = stage.Number("c_trigger");
        return gate == 0 || ConditionsOfTriggerHold(gate);
    }

    /// <summary>
    /// The board an exploration stage fields. An operator-authored board wins; without one the
    /// exporter's role witness (area boss + normal mob) lays a three-enemy column on the layout.
    /// That generated side is provisional: the design tables name no member list, and only the three
    /// fully-triggered areas were shipped with enough data to name a species at all.
    /// </summary>
    internal OpeningBattleCast.Cast? ExplorationCast(int stageId, string reward,
        BattleRosters.Roster? preview = null, bool gate = true)
    {
        if (!EarlyMainlineData.ExplorationStages.TryGetValue(stageId, out var stage) ||
            stage.Number("type") != 1)
            return null;
        var triggerId = stage.Number("action") != 0 ? stage.Number("action") : stage.Number("trigger");
        var hasTrigger = false;
        var trigger = default(JsonElement);
        if (triggerId != 0 && Triggers.TryGetValue(triggerId, out var triggerRow) &&
            triggerRow.Flag("a_battle_enable"))
        {
            trigger = triggerRow;
            hasTrigger = true;
        }
        // The A-area boss and the B-area normal chain have no action rows in the shipped trigger
        // tables. Their stage rows still carry the board identity (the B stage's action id is also
        // its mob_group id) and a role witness, so a missing action row must not strand 挑战 before
        // the overlay or the exported witness is consulted.
        var authored = preview ?? BoardLibrary.Resolve($"training:{stageId}");
        // The action row's scene is the daily encounter's generic board. The exported stage row
        // pins the explored area's own map when the film shows one (East Bose runs on the
        // stone-slab forest 221, not 60001's 215/bb_scene_b15), so the stage wins when it names
        // a scene at all.
        var sceneId = stage.TryGetProperty("battle_scene", out var sceneValue) ? sceneValue.GetInt32() : 0;
        if (sceneId == 0 && hasTrigger) sceneId = trigger.Number("a_battle_scene");
        if (sceneId == 0) sceneId = authored?.Scene ?? 0;
        // The stage row's own mob_group is the exploration board identity and outranks a trigger
        // row: chapter 7-9's story triggers reuse numeric ids in the 60800 band, so a stage whose
        // action id happens to equal one of them must still field its own group.
        var stageGroup = stage.TryGetProperty("mob_group", out var stageGroupValue) &&
                         stageGroupValue.ValueKind == JsonValueKind.Number
            ? stageGroupValue.GetInt32()
            : 0;
        var groupId = stageGroup != 0
            ? stageGroup
            : hasTrigger ? trigger.Number("a_battle_mob_group") : authored?.MobGroup ?? 0;
        if (groupId == 0 && authored is not null) groupId = authored.MobGroup;
        if (groupId == 0 || sceneId == 0) return null;

        var party = TrainingParty();
        var levels = TrainingPartyLevels();
        if (party.Count == 0) return null;
        // A quest-backed row is a 剧情戰役 replay of a story battle: whether the party can win is the
        // player's call (the script has a defeat branch), the same way a story fight is. Only a
        // quest-less daily wave keeps the predicted-clearability gate.
        var gateBoard = gate && stage.Number("quest") == 0;

        // The rehearsal hands in the page's unsaved column through `preview`; a live fight resolves
        // the saved overlay first, then the embedded default.
        if (authored is not null)
        {
            var cast = BoardLibrary.BuildCast(
                authored with
                {
                    MobGroup = groupId,
                    Scene = sceneId,
                },
                party, levels, reward, designOf: _progress.DesignOf);
            var deployed = WithOwnedKits(
                OpeningBattleCast.WithDeploymentAndParty(
                    cast, _progress.DeploymentOf(_progress.TeamSelect), authored.Party));
            return gateBoard && !BoardBalance.Clearable(deployed, TrainingPartyStats()) ? null : deployed;
        }

        // A row without a role witness (剧情戰役 takes its whole cast from the overlay board) has nothing
        // to derive a column from once the overlay is missing, so it is refused instead of throwing.
        var roles = stage.TryGetProperty("exploration_roles", out var witness)
            ? witness.EnumerateArray().Select(value => value.GetInt32()).Where(id => id > 0).ToList()
            : [];
        if (roles.Count == 0) return null;
        var startLevel = stage.TryGetProperty("exploration_level", out var levelValue)
            ? levelValue.GetInt32()
            : 1;
        if (startLevel <= 0) return null;
        for (var level = startLevel; level >= 1; level--)
        {
            var cast = TrainingBattleCast.BuildBoard(
                groupId, sceneId,
                roles, level, party, levels, reward, designOf: _progress.DesignOf);
            var deployed = WithOwnedKits(
                OpeningBattleCast.WithDeployment(cast, _progress.DeploymentOf(_progress.TeamSelect)));
            if (!gateBoard || BoardBalance.Clearable(deployed, TrainingPartyStats())) return deployed;
        }
        return null;
    }

    /// <summary>
    /// Type-2 treasure row: no battle, just the first-clear gift and the cleared flag.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> CompleteExplorationRewardStage(
        int stageId, JsonElement stage)
    {
        var replies = new List<SyncChannels.Reply>();
        if (_progress.TrainingReward.ContainsKey(stageId)) return replies;
        var items = false;
        if (stage.Number("clear_gift") != 0 && HasGift(stage.Number("clear_gift")))
            foreach (var entry in Gifts(stage.Number("clear_gift")).EnumerateArray())
                ApplyGiftEntry(entry.Number("type"), entry.Number("id"),
                    entry.Number("amount"), replies, ref items);
        if (items) replies.Add(BackpackReply());
        _progress.TrainingReward[stageId] = 1;
        _progress.SettledTriggers.Add(ExplorationChestMarker(stageId));
        replies.Add(TrainingSyncReply());
        return replies;
    }

    /// <summary>
    /// The one-time marker for an exploration chest's clear gift. An older path (and the sweep
    /// refusal's predecessor) could set TrainingReward[chest] without paying clear_gift; a login
    /// repair pays the box once for those saves, and new clears mark it here so they never re-pay.
    /// The range is far above every trigger row id.
    /// </summary>
    private const int ExplorationChestMarkerBase = 2_000_000_000;

    private static int ExplorationChestMarker(int stageId) =>
        ExplorationChestMarkerBase + stageId;

    /// <summary>
    /// Repairs the East Bose (and every sibling) exploration chest whose COMPLETE/已领取 flag was
    /// written without the clear gift. The gift is the stage's own clear_gift box; the marker makes
    /// the pass idempotent across logins.
    /// </summary>
    internal void RepairExplorationChestGifts()
    {
        foreach (var stage in ExplorationStages.Values)
        {
            if (stage.Number("type") != 2) continue;
            var id = stage.Number("id");
            if (!_progress.TrainingReward.ContainsKey(id)) continue;
            if (!_progress.SettledTriggers.Add(ExplorationChestMarker(id))) continue;
            if (stage.Number("clear_gift") == 0 || !HasGift(stage.Number("clear_gift"))) continue;
            var replies = new List<SyncChannels.Reply>();
            var items = false;
            foreach (var entry in Gifts(stage.Number("clear_gift")).EnumerateArray())
                ApplyGiftEntry(entry.Number("type"), entry.Number("id"),
                    entry.Number("amount"), replies, ref items);
        }
    }
}

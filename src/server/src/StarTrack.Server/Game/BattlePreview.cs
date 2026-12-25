using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// Operator rehearsal over the production battle engine.
///
/// The preview owns no arithmetic of its own: stats come from the same
/// <see cref="BattleTiming.MobGrowth"/>/RoleStats composition the fight runs, costs and status locks
/// from <see cref="OpeningBattleScript"/>'s own helpers, and every beat is played through the public
/// PlayTurn/PlayManualAttack/PlaySpell/SBreak/Wait methods the live client drives. What this type adds
/// is only the loop around them -- enemy beats resolve automatically, a player beat consumes the next
/// operator step (or the engine's own auto picker when <paramref name="auto"/> is set), and the HP/EP/
/// CP deltas between two engine calls become the battle log.
///
/// It is deterministic on purpose: the RNG is seeded and the AT window is the authored neutral one,
/// so the same board plus the same step list always produces the same answer. That is what makes a
/// step-by-step preview possible without keeping server-side state -- each request replays the list.
/// </summary>
public static class BattlePreview
{
    /// <summary>One operator beat. <c>common</c>/<c>craft</c>/<c>art</c>/<c>sbreak</c>/<c>wait</c>.</summary>
    public sealed record Step(string Kind, int Skill = 0, int[]? Targets = null, int? X = null, int? Y = null);

    /// <summary>One unit in the rehearsal's current state.</summary>
    public sealed record UnitState(
        int Order, int Role, int Level, bool Player, int X, int Y,
        int Hp, int MaxHp, int Ep, int MaxEp, int Cp, bool Alive, bool Fell, int[] Statuses);

    /// <summary>The command wheel the front player unit would see, priced by the engine itself.</summary>
    public sealed record ActionOption(
        int Skill, string Kind, int Cost, string CostKind, bool Affordable, bool Banned,
        bool SelectsEnemy, bool SelectsSelf, bool SelectMap);

    /// <summary>One unit's pool movement across a beat; negative HP is damage, positive is healing.</summary>
    public sealed record Change(int Order, int Hp, int Ep, int Cp);

    /// <summary>One resolved beat: who acted, which row the engine played, and the pool deltas.</summary>
    public sealed record LogEntry(
        int Turn, int Actor, int ActorRole, bool Player, int Skill, bool MainSkill,
        int TotalDamage, IReadOnlyList<Change> Changes);

    /// <summary>
    /// The rehearsal's answer. <see cref="Ok"/> false carries an operator-readable
    /// <see cref="Error"/> and the step index that was refused; the caller drops that step and asks
    /// again, which is safe because the replay is deterministic.
    /// </summary>
    public sealed record Outcome(
        bool Ok, string? Error, int FailedStep,
        bool Victory, bool Defeat, bool Finished, int Turns, bool Stuck,
        IReadOnlyList<UnitState> Units, UnitState? Front, bool FrontMustAuto,
        IReadOnlyList<ActionOption> Actions, IReadOnlyList<LogEntry> Log);

    public const int DefaultTurnBudget = 200;
    private const int Seed = 20261112;
    private const int StuckLimit = 6;

    public static Outcome Run(OpeningBattleCast.Cast cast,
        IReadOnlyDictionary<int, BattleTiming.Growth>? playerStats,
        IReadOnlyList<Step>? steps, bool auto, int turnBudget = DefaultTurnBudget)
    {
        steps ??= [];
        var script = new OpeningBattleScript { Rng = new Random(Seed) };
        try
        {
            // The authored neutral window (no restore/crit/guard slots) keeps a prediction
            // comparable across runs; the live training window is random and is not what a
            // difficulty preview should be guessing at.
            script.Start(cast, playerStats, new AtBonusQueue(AtBonusQueue.DeclaredSlots));
        }
        catch (Exception error)
        {
            return new Outcome(false, error.Message, -1, false, false, true, 0, false,
                [], null, false, [], []);
        }

        var log = new List<LogEntry>();
        var stepIndex = 0;
        var turn = 0;
        var stuck = 0;
        while (!script.Victory && !script.Defeat && !script.Finished && turn < turnBudget)
        {
            var before = script.PreviewUnits().ToDictionary(unit => unit.Order);
            var actor = script.FrontOrder;
            if (!before.TryGetValue(actor, out var actorState))
                return OutcomeOf(false, "战斗队列指向了一个不存在的单位", stepIndex,
                    script, log, false);

            IReadOnlyList<SyncChannels.Reply> frames;
            if (!script.PreviewFrontIsPlayer || script.PreviewFrontMustAuto)
            {
                frames = script.PlayTurn(0);
            }
            else if (stepIndex < steps.Count)
            {
                var applied = stepIndex;
                var step = steps[stepIndex];
                frames = Apply(script, step, out var error);
                if (error is not null)
                    return OutcomeOf(false, error, applied, script, log, false);
                if (Rejected(frames))
                    return OutcomeOf(false,
                        $"第 {applied + 1} 步无法执行：目标、射程或消耗不满足", applied,
                        script, log, false);
                stepIndex++;
            }
            else if (auto)
            {
                frames = script.PlayTurn(0);
            }
            else
            {
                break;
            }

            if (Rejected(frames))
                return OutcomeOf(false, "该行动无法执行：目标、射程或消耗不满足", -1,
                    script, log, false);

            turn++;
            var after = script.PreviewUnits();
            var changes = after
                .Where(unit => before.TryGetValue(unit.Order, out var previous) &&
                    (previous.Hp != unit.Hp || previous.Ep != unit.Ep || previous.Cp != unit.Cp))
                .Select(unit =>
                {
                    var previous = before[unit.Order];
                    return new Change(unit.Order, unit.Hp - previous.Hp,
                        unit.Ep - previous.Ep, unit.Cp - previous.Cp);
                })
                .ToArray();
            var (skill, mainSkill) = SkillOf(frames);
            log.Add(new LogEntry(turn, actor, actorState.Role, actorState.Player, skill, mainSkill,
                changes.Where(change => change.Hp < 0).Sum(change => -change.Hp), changes));

            stuck = changes.Length == 0 && script.FrontOrder == actor &&
                    !script.Victory && !script.Defeat && !script.Finished
                ? stuck + 1
                : 0;
            if (stuck >= StuckLimit) break;
        }

        var stopped = stuck >= StuckLimit || turn >= turnBudget;
        return OutcomeOf(true, null, -1, script, log, stopped);
    }

    private static IReadOnlyList<SyncChannels.Reply> Apply(
        OpeningBattleScript script, Step step, out string? error)
    {
        error = null;
        var front = script.FrontOrder;
        switch (step.Kind)
        {
            case "wait":
                return script.PlayWait();
            case "sbreak":
            {
                if (step.Skill == 0)
                {
                    error = "S BREAK 步骤没有指定技能";
                    return [];
                }
                var frames = script.PlaySBreak(front + 1).ToList();
                if (RejectedSBreak(frames))
                {
                    error = "S BREAK 当前不可用（CP 不足或状态封锁）";
                    return [];
                }
                frames.AddRange(script.PlayManualAttack(step.Skill, step.Targets, step.X, step.Y,
                    attackerOrder: front + 1));
                return frames;
            }
            case "art":
                if (step.Skill == 0)
                {
                    error = "魔法步骤没有指定技能";
                    return [];
                }
                return script.PlaySpell(step.Skill, step.X, step.Y);
            case "common":
                return script.PlayManualAttack(
                    step.Skill != 0 ? step.Skill : script.PreviewCommonSkill,
                    step.Targets, step.X, step.Y);
            default:
                if (step.Skill == 0)
                {
                    error = "战技步骤没有指定技能";
                    return [];
                }
                return script.PlayManualAttack(step.Skill, step.Targets, step.X, step.Y);
        }
    }

    /// <summary>BattleChannel.RejectAction: the beat never committed, so the turn did not move.</summary>
    private static bool Rejected(IReadOnlyList<SyncChannels.Reply> frames) =>
        frames.Count == 1 && frames[0].Cmd == BattleChannel.S2CRequestAction &&
        frames[0].SintArgs is [0];

    /// <summary>PlaySBreak refuses with 210 intargs[0]=0; the art must not be played either.</summary>
    private static bool RejectedSBreak(IReadOnlyList<SyncChannels.Reply> frames) =>
        frames.Count == 1 && frames[0].Cmd == BattleChannel.S2CSBreak &&
        frames[0].SintArgs is [0];

    /// <summary>The main row the engine played, read off the 225 BattleAttackInfo it serialized.</summary>
    private static (int Skill, bool MainSkill) SkillOf(IReadOnlyList<SyncChannels.Reply> frames)
    {
        foreach (var frame in frames)
        {
            if (frame.Cmd != BattleChannel.S2CSkillPolling || frame.Json is not { Length: > 0 } json)
                continue;
            try
            {
                if (JsonNode.Parse(json[0]) is JsonArray hits && hits.Count > 0 &&
                    hits[0] is JsonObject hit)
                {
                    return (hit["skill"]?.GetValue<int>() ?? 0,
                        hit["is_main_skill"]?.GetValue<bool>() ?? false);
                }
            }
            catch (JsonException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }
        return (0, false);
    }

    private static Outcome OutcomeOf(bool ok, string? error, int failedStep,
        OpeningBattleScript script, IReadOnlyList<LogEntry> log, bool stuck)
    {
        var units = script.PreviewUnits();
        var finished = script.Victory || script.Defeat || script.Finished;
        UnitState? front = null;
        var frontMustAuto = false;
        IReadOnlyList<ActionOption> actions = [];
        if (!finished && units.FirstOrDefault(unit => unit.Order == script.FrontOrder) is { } current)
        {
            front = current;
            frontMustAuto = script.PreviewFrontMustAuto;
            if (current.Player && !frontMustAuto) actions = script.PreviewActions();
        }
        return new Outcome(ok, error, failedStep,
            script.Victory, script.Defeat, script.Finished, log.Count, stuck,
            units, front, frontMustAuto, actions, log);
    }
}

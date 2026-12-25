using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The Battle tab's custom test battle (`battle start`). The client's PlayerBattle.OnGMCmd rewrites
/// the console's `battle start 1 &lt;combat&gt; &lt;deploy&gt; &lt;lv&gt; &lt;mob...&gt;` into
/// `battle start {mob_ids,mob_lv,...}` before the command reaches the server, so this side parses
/// the same TestData shape and arms one fight.
///
/// The board itself is not authored here: an existing training board supplies the account's own
/// party, its deployment and the enemy tiles, and only the enemy column is replaced. That keeps the
/// party composition, the ownership flags and the map_deployment entries on the exact builders every
/// other fight uses; the GM-specific part is the mob list, its level and the combat state/deployment
/// values the operator picked.
///
/// The fight is a sandbox: no quest hand-off, no encounter records and no reward settlement. It is
/// in-memory only, so a reconnect during a GM battle drops it rather than restoring it.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>UISelectMobMenu lets the console hold eight; the authored board with the most training
    /// slots (1012) has six, so a longer list is refused rather than stacked on one tile.</summary>
    private const int GmBattleMaxEnemies = 6;

    /// <summary>The training board whose party/deployment/enemy anchors this sandbox borrows.</summary>
    private const int GmBattleTemplateStage = 1012;

    internal sealed record GmBattlePlan(
        IReadOnlyList<int> MobIds, int Level, int CombatState, int Deployment);

    private GmBattlePlan? _gmBattlePlan;

    /// <summary>The script instance the GM fight runs on; separate from story and training.</summary>
    public OpeningBattleScript GmBattle { get; } = new();

    internal bool HasGmBattle => _gmBattlePlan is not null;

    internal GmBattlePlan? GmBattlePlanOrNull => _gmBattlePlan;

    internal void EndGmBattle()
    {
        _gmBattlePlan = null;
        if (GmBattle.Started) GmBattle.CloseSandbox();
    }

    /// <summary>
    /// Parses the TestData the client sends after `battle start`. The command has already rewritten
    /// the console arguments, so the second token is the JSON object; nothing else is accepted.
    /// </summary>
    private bool GmBattleStart(List<string> args, List<SyncChannels.Reply> frames,
        List<string> outputs)
    {
        if (args.Count < 2 || args[0] != "start")
        {
            // `battle` without `start` is the console's client-side debug namespace.
            outputs.Add("battle: client-side");
            return true;
        }
        if (_gmBattlePlan is not null ||
            (OpeningBattle.Started && !OpeningBattle.Finished) ||
            (TrainingBattle.Started && !TrainingBattle.Finished) ||
            (GmBattle.Started && !GmBattle.Finished) ||
            CurrentTrainingId != 0 ||
            _progress.BattleResume is not null)
        {
            outputs.Add("battle: another fight is already live");
            return false;
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(args[1]);
        }
        catch (JsonException)
        {
            outputs.Add("battle start: invalid TestData");
            return false;
        }

        using (document)
        {
            var root = document.RootElement;
            var mobIds = MobIdsOf(root);
            if (mobIds.Count == 0)
            {
                outputs.Add("battle start: no enemy role ids");
                return false;
            }
            if (mobIds.Count > GmBattleMaxEnemies)
            {
                outputs.Add($"battle start: at most {GmBattleMaxEnemies} enemies");
                return false;
            }
            if (mobIds.Any(id => !BattleTiming.HasRole(id)))
            {
                outputs.Add("battle start: unknown enemy role id");
                return false;
            }

            var level = Math.Clamp(IntOf(root, "mob_lv", 1), 1, 100);
            var combatState = Math.Clamp(IntOf(root, "combat_state", 1), 0, 99);
            var deployment = Math.Clamp(IntOf(root, "deployment", 0), 0, 99);
            // A story row that already pushed ShowLoading but has not sent 117 is the previous
            // hand-off; the console is asking for the sandbox instead. A fight already started is
            // refused above.
            _pendingBattle = null;
            _gmBattlePlan = new GmBattlePlan(mobIds, level, combatState, deployment);
            // ShowLoading is what makes the client load the battle scene and ask 117; the plan has
            // to exist before that request lands, exactly like a story hand-off.
            frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]));
            outputs.Add($"battle {string.Join(",", mobIds)} lv{level} combat{combatState} deploy{deployment}");
            return true;
        }
    }

    /// <summary>
    /// The board a GM StartBattle runs. TrainingCast already composed the account's party on its
    /// saved deployment and attached every owned craft; WithEnemies keeps that side and re-fields
    /// the enemy anchors with the requested roles at the requested level.
    /// </summary>
    internal OpeningBattleCast.Cast? GmBattleCast(GmBattlePlan plan)
    {
        var template = TrainingCast(GmBattleTemplateStage, "");
        if (template is null) return null;
        var anchors = template.Enemies.ToList();
        if (anchors.Count == 0 || plan.MobIds.Count > anchors.Count) return null;
        var enemies = plan.MobIds.Select((roleId, index) =>
        {
            var anchor = anchors[index];
            return new BattleRosters.Enemy(
                roleId, plan.Level, anchor.X, anchor.Y, anchor.Direction,
                Kit: [], Beats: [], Wave: 1, StartDelay: anchor.StartDelay);
        }).ToArray();
        return OpeningBattleCast.WithEnemies(template, enemies);
    }

    private static List<int> MobIdsOf(JsonElement root)
    {
        var ids = new List<int>();
        if (root.TryGetProperty("mob_ids", out var mobIds) && mobIds.ValueKind == JsonValueKind.Array)
            foreach (var entry in mobIds.EnumerateArray())
                if (entry.TryGetInt32(out var id) && id > 0) ids.Add(id);
        if (ids.Count == 0 &&
            root.TryGetProperty("enemy_roles", out var roles) && roles.ValueKind == JsonValueKind.Array)
            foreach (var role in roles.EnumerateArray())
                if (role.TryGetProperty("id", out var id) && id.TryGetInt32(out var value) && value > 0)
                    ids.Add(value);
        return ids;
    }

    private static int IntOf(JsonElement root, string name, int fallback) =>
        root.TryGetProperty(name, out var value) && value.TryGetInt32(out var number)
            ? number : fallback;
}

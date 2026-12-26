using System.Globalization;
using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The story slice: quests, triggers, AVGs, marker links and the chapter/coverage manifest. The
/// class keeps its historical name, but the data is no longer "early": work/story-chapters.json
/// owns which chapters are wired (prologue and chapter 6 today), and support content (training,
/// gifts, mob groups) travels in story-content.json. Both files are merged here so every reader
/// below keeps the single-document view.
/// </summary>
internal static class EarlyMainlineData
{
    private static readonly JsonDocument Document = LoadStory();
    private static readonly JsonDocument DailyDocument = Load("daily-quests.json");
    public static readonly IReadOnlyDictionary<int, JsonElement> Training = Index("training");
    public static readonly IReadOnlyDictionary<int, JsonElement> ExplorationStages = Merge("exploration_stages");
    public static readonly IReadOnlyDictionary<int, JsonElement> Triggers = Merge("triggers");
    public static readonly IReadOnlyDictionary<int, JsonElement> Quests = Merge("quests");

    // Quest rows carried only because a shipped condition tests their status. Their own trigger
    // columns are outside the slice, so they are not checked as story rows.
    public static readonly IReadOnlySet<int> QuestRowsOnly = MergeIds("quest_rows_only");

    /// <summary>
    /// The journal's side-quest label counts CompletedStep (UIGuildQuestLabelsCtrl's "n/N"), so a
    /// quest whose first step is the accept itself reads 0/N until a 530 step-1 arrives. CN73 shows
    /// 455 at 1/8 and 403 at 1/7 right after 接受; their step-1 scenes still play afterwards because
    /// the marker windows start at step 1 and step-1 triggers accept the completed step too.
    /// </summary>
    public static readonly IReadOnlySet<int> AcceptSettlesFirstStep =
        MergeIds("accept_settles_first_step");
    public static readonly IReadOnlyDictionary<int, JsonElement> DistrictEvents = Merge("district_events");
    public static readonly IReadOnlyDictionary<int, JsonElement> WorldEvents = Merge("world_events");

    /// <summary>
    /// Every quest a chapter recipe lists. The slice also carries rows-only quests and content the
    /// recipe never claims to run; the step-chain audit in the test project walks only these, which
    /// is the set a player can actually be standing in.
    /// </summary>
    public static readonly IReadOnlySet<int> ChapterQuestIds = Document.RootElement
        .GetProperty("chapters").EnumerateArray()
        .SelectMany(chapter => chapter.GetProperty("quests").EnumerateArray())
        .Select(quest => quest.GetInt32()).ToHashSet();

    /// <summary>
    /// The live `quest.type == 16` rows. The base table also carries 17 level-999 rows that no CN
    /// account can reach; the daily export filters those out.
    /// </summary>
    public static readonly IReadOnlySet<int> DailyQuestIds = Quests.Values
        .Where(row => row.Number("type") == 16).Select(row => row.Number("id")).ToHashSet();

    public static bool IsDailyQuest(int id) => DailyQuestIds.Contains(id);

    public static bool IsExplorationStage(int id) => ExplorationStages.ContainsKey(id);

    public sealed record DailyStep(
        int Quest, int Step, int TargetStep, int Trigger, int Advance, int Avg, int Hint,
        int Greeting, int Check,
        IReadOnlyList<(int Type, int Amount)> CostCurrencies,
        IReadOnlyList<(int Id, int Amount)> CostItems);

    private static readonly IReadOnlyDictionary<(int Quest, int Step), DailyStep> DailySteps =
        LoadDailySteps();

    public static DailyStep? DailyStepFor(int quest, int step) =>
        DailySteps.TryGetValue((quest, step), out var row) ? row : null;

    /// <summary>
    /// The local 06:00 boundary the daily rows share, in the row's own timezone. The client's
    /// QuestUtil only uses the cycle to draw "时间限制"; the server has to compare this key to the
    /// saved one to actually retire yesterday's accepts.
    /// </summary>
    public static string DailyCycleKey(DateTime utcNow)
    {
        if (DailyQuestIds.Count == 0) return "static";
        var row = Quests[DailyQuestIds.Min()];
        var cycle = row.Number("date_cycle");
        var startText = row.Text("date_start");
        if (cycle <= 0 || startText.Length == 0) return "static";
        var zone = row.Number("date_time_zone");
        var startLocal = DateTime.ParseExact(startText, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
        var startUtc = new DateTimeOffset(startLocal, TimeSpan.FromHours(zone)).UtcDateTime;
        var seconds = cycle * 60.0;
        var index = (long)Math.Floor((utcNow - startUtc).TotalSeconds / seconds);
        // The key is the local boundary the player sees, not the UTC instant it happens at.
        return startUtc.AddSeconds(index * seconds).AddHours(zone)
            .ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// The epoch of the next 06:00 boundary, for the achievement window the client draws. It is the
    /// same cycle the daily quests use (the CN row is 1440 minutes at +08:00); 0 means the slice
    /// has no daily row and the client should not be told a deadline it cannot honour.
    /// </summary>
    public static long NextDailyCycleUnix(DateTime utcNow)
    {
        if (DailyQuestIds.Count == 0) return 0;
        var row = Quests[DailyQuestIds.Min()];
        var cycle = row.Number("date_cycle");
        var startText = row.Text("date_start");
        if (cycle <= 0 || startText.Length == 0) return 0;
        var zone = row.Number("date_time_zone");
        var startLocal = DateTime.ParseExact(startText, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
        var startUtc = new DateTimeOffset(startLocal, TimeSpan.FromHours(zone)).UtcDateTime;
        var seconds = cycle * 60.0;
        var index = (long)Math.Floor((utcNow - startUtc).TotalSeconds / seconds);
        var boundary = DateTime.SpecifyKind(
            startUtc.AddSeconds(index * seconds).AddHours(zone), DateTimeKind.Unspecified);
        return new DateTimeOffset(boundary.AddMinutes(cycle), TimeSpan.FromHours(zone)).ToUnixTimeSeconds();
    }

    /// <summary>
    /// The local Monday 06:00 the weekly achievement tab belongs to. The hour is the daily row's
    /// own 06:00 -- the same boundary TrainingEventUtil subtracts six hours for when it decides a
    /// stage's weekday -- and the zone is the CN daily row's +08:00.
    /// </summary>
    public static string WeeklyCycleKey(DateTime utcNow) =>
        WeeklyBoundary(utcNow).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    /// <summary>Epoch of the next Monday 06:00, for the client's weekly countdown.</summary>
    public static long NextWeeklyCycleUnix(DateTime utcNow) => BoundaryUnix(WeeklyBoundary(utcNow).AddDays(7));

    /// <summary>The local first-of-month 06:00 the monthly achievement tab belongs to.</summary>
    public static string MonthlyCycleKey(DateTime utcNow) =>
        MonthlyBoundary(utcNow).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    /// <summary>Epoch of the next first-of-month 06:00, for the client's monthly countdown.</summary>
    public static long NextMonthlyCycleUnix(DateTime utcNow) => BoundaryUnix(MonthlyBoundary(utcNow).AddMonths(1));

    private static (int Zone, int Hour) CycleAnchor()
    {
        if (DailyQuestIds.Count == 0) return (0, 6);
        var row = Quests[DailyQuestIds.Min()];
        var startText = row.Text("date_start");
        var zone = row.Number("date_time_zone");
        if (startText.Length == 0) return (zone, 6);
        var startLocal = DateTime.ParseExact(startText, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
        return (zone, startLocal.Hour);
    }

    private static DateTime WeeklyBoundary(DateTime utcNow)
    {
        var (zone, hour) = CycleAnchor();
        var shifted = DateTime.SpecifyKind(utcNow.AddHours(zone), DateTimeKind.Unspecified)
            .AddHours(-hour);
        var daysSinceMonday = ((int)shifted.DayOfWeek + 6) % 7;
        return shifted.Date.AddDays(-daysSinceMonday).AddHours(hour);
    }

    private static DateTime MonthlyBoundary(DateTime utcNow)
    {
        var (zone, hour) = CycleAnchor();
        var shifted = DateTime.SpecifyKind(utcNow.AddHours(zone), DateTimeKind.Unspecified)
            .AddHours(-hour);
        return new DateTime(shifted.Year, shifted.Month, 1).AddHours(hour);
    }

    private static long BoundaryUnix(DateTime boundary)
    {
        var (zone, _) = CycleAnchor();
        return new DateTimeOffset(boundary, TimeSpan.FromHours(zone)).ToUnixTimeSeconds();
    }

    // The AVG scripts the exported rows play, read out of the client's own story bundles. A script names
    // the trigger the client sends when playback ends -- no design column carries that link -- so this is
    // how the server can be checked for having a row for every beat the story walks into.
    public static readonly IReadOnlyDictionary<int, JsonElement> AvgScripts = Merge("avg_scripts");

    // avg_replay's chapter index: the AVG ids one story chapter plays, in the client's own order, with
    // the title and location strings it shows. The server never reads it to run anything -- it is here
    // so TriggerRowTests can fail when the exported row set stops covering a beat.
    public static readonly IReadOnlyDictionary<int, JsonElement> AvgChapters = Index("avg_chapters");

    // Rows that change server state but are not client_triggerable, recorded against the client
    // row whose playback the player already reported. The trigger table cannot express this: no
    // action group references a trigger id. See COMPANION_ACTIONS in the export script.
    private static readonly ILookup<int, int> Links = Document.RootElement
        .GetProperty("trigger_links").EnumerateArray()
        .ToLookup(link => link.Number("from"), link => link.Number("to"));

    // Most companion links are one-shot because their target pays server state. A link whose only
    // effect is a client-owned AVG (the journal's 451 hint 145132 -> 145134/AVG 29047) is a
    // presentation hand-off and has to keep playing on every click, so the settled ledger must not
    // swallow it -- including on saves written before this flag existed.
    private static readonly HashSet<(int From, int To)> RepeatableLinks = Document.RootElement
        .GetProperty("trigger_links").EnumerateArray()
        .Where(link => link.TryGetProperty("repeatable", out var flag) && flag.ValueKind == JsonValueKind.True)
        .Select(link => (link.Number("from"), link.Number("to")))
        .ToHashSet();

    public static bool IsRepeatableLink(int from, int to) => RepeatableLinks.Contains((from, to));

    /// <summary>
    /// A companion link that only presents a client AVG may hand over to a more specific sibling
    /// once that sibling's own c_quest gate holds. 451's step-3 journal tap sends the empty guide row
    /// 145132; the design ships 145134/AVG 29047 (finish the local requests, then take the airship)
    /// and 145133/AVG 29048 (find 赛兰德社 in Aden and deliver), the latter gated on quest 404's step
    /// 2 as ever completed -- the flight's landing. <see cref="Optional"/> keeps the closed gate from
    /// blocking the source row, and <see cref="Replaces"/> names the fallback it takes over from.
    /// </summary>
    public sealed record LinkRule(bool Optional, int Replaces);

    private static readonly IReadOnlyDictionary<(int From, int To), LinkRule> LinkRules =
        Document.RootElement.GetProperty("trigger_links").EnumerateArray()
            .Where(link => link.TryGetProperty("optional", out _) || link.TryGetProperty("replaces", out _))
            .ToDictionary(
                link => (link.Number("from"), link.Number("to")),
                link => new LinkRule(
                    link.TryGetProperty("optional", out var optional) &&
                    optional.ValueKind == JsonValueKind.True,
                    link.TryGetProperty("replaces", out var replaces) ? replaces.GetInt32() : 0));

    public static LinkRule? LinkRuleFor(int from, int to) =>
        LinkRules.TryGetValue((from, to), out var rule) ? rule : null;

    // A scripted battle never lets an AVG finish, so the client has no playback to report. The row
    // that follows the fight is therefore pushed by the battle channel instead of requested, and
    // any action-only rows the chain would have reached next are applied with it. A board can be
    // reused by more than one quest (60555 serves 554 step 4 and 560 step 6), so one trigger keeps
    // every entry and the session picks the one whose follow-up names the live quest.
    public sealed record AftermathEntry(int FollowUp, int[] Settle, bool ReturnCity,
        int StoryEvent, string Why, int DefeatReplay = 0);

    // The district tap that takes or advances a quest also enters the beat standing there. No design
    // column carries that link; the export declares it and checks it against avg_replay.
    /// <summary>
    /// One marker beat. <c>Trigger</c> is the first candidate; <c>Candidates</c> carries the
    /// alternatives a marker may answer with when its context differs (304's 缇欧/提妲 beats:
    /// the 缇欧 row is gated on quest 25227 completed, the 提妲 row is the fallback).
    /// </summary>
    public sealed record DistrictStoryEntry(int Trigger, int[] Settle, int Step, string Why,
        IReadOnlyList<int> Candidates);

    // A journal-accepted quest whose first step is a scene rather than a marker tap. The event is
    // the ex_quest_guide step-1 marker; accepting pushes the same row a tap there would, so the AVG
    // starts without leaving the panel (CN13 12:42-14:27: quest 107 -> AVG 10127).
    public sealed record QuestStartStoryEntry(int Quest, int Event, int Trigger, int[] Settle, string Why);

    private static readonly IReadOnlyDictionary<int, QuestStartStoryEntry> QuestStartStory =
        Document.RootElement.GetProperty("quest_start_story").EnumerateArray()
            .ToDictionary(entry => entry.Number("quest"), entry => new QuestStartStoryEntry(
                entry.Number("quest"), entry.Number("event"), entry.Number("trigger"),
                [.. entry.GetProperty("settle").EnumerateArray().Select(row => row.GetInt32())],
                entry.Text("why")));

    public static QuestStartStoryEntry? QuestStartStoryFor(int questId) =>
        QuestStartStory.GetValueOrDefault(questId);

    // A permanent marker (step window 0/0) whose tap opens a panel rather than playing a beat. The
    // 导力商店《原点》row is the one such marker in the slice; trigger 721 carries
    // `a_panel_name=panel_orbment`. A marker that must dispatch another quest's scene carries
    // Quest/Step instead: 空港's token row 6001 plays 105 step 5's airport beat (CN10 0:08).
    public sealed record DistrictActionEntry(int Trigger, int Quest, int Step, string Why);

    // A story row that moves the party to another city. The client has no design column for the
    // city pair; the export declares it so a new switch is data, not another trigger id in C#.
    public sealed record CityTransitionEntry(int Trigger, int City, int Map, string Why);

    // The quests nothing in the package hands out. Chapter 6 opens its own quests with atype-3 rows,
    // which advance a quest the account already holds, so the row the journal browses a quest with is
    // the only statement of which quest comes before it. `AfterStep` 0 means "once After closes";
    // a positive value means "as soon as After reaches that step" (空港 opens at 105 step 5, CN10).
    public sealed record StoryEntry(int Quest, int After, int AfterStep, string Why);

    // A mainline quest the CN package never unlocks: its browse and qualify rows still ask for the
    // placeholder level 999. The server offers it as Startable once `After` closes, and the accept
    // path skips that placeholder for these rows. JP 1.9.6's same trigger ids carry real levels.
    public sealed record StoryOffer(int Quest, int After, string Why);

    // A step the client never reports but the next phase's rows require completed (quest 156's shop
    // phase). The row named by Trigger settles the step as it opens; a save already left pending on
    // the step is repaired at login.
    public sealed record SettleStartedEntry(int Trigger, int Quest, int Step, string Why);

    private static readonly IReadOnlyDictionary<int, SettleStartedEntry> SettleStarted =
        Document.RootElement.GetProperty("settle_started").EnumerateArray()
            .ToDictionary(entry => entry.Number("trigger"), entry => new SettleStartedEntry(
                entry.Number("trigger"), entry.Number("quest"), entry.Number("step"),
                entry.Text("why")));

    public static SettleStartedEntry? SettleStartedFor(int triggerId) =>
        SettleStarted.GetValueOrDefault(triggerId);

    public static IEnumerable<SettleStartedEntry> SettleStartedEntries => SettleStarted.Values;

    // A quest that rests between two story phases with no live step. The client draws progress from
    // CompletedStep and CheckCompletedStep insists PendingStep is 0, so "waiting at N/M" is exactly
    // completed_step=N / pending_step=0. Quest 451 is the one such state in this slice: AVG 10317
    // ends the hospital phase at 3/4 (CN70 f_0110), and 402's qualify row 140293 checks that 3/4.
    public sealed record WaitingStateEntry(int After, int Quest, int CompletedStep, string Why);

    private static readonly IReadOnlyDictionary<int, WaitingStateEntry> WaitingStates =
        Document.RootElement.GetProperty("waiting_states").EnumerateArray()
            .ToDictionary(entry => entry.Number("after"), entry => new WaitingStateEntry(
                entry.Number("after"), entry.Number("quest"), entry.Number("completed_step"),
                entry.Text("why")));

    public static WaitingStateEntry? WaitingStateFor(int triggerId) =>
        WaitingStates.GetValueOrDefault(triggerId);

    public static IEnumerable<WaitingStateEntry> WaitingStateEntries => WaitingStates.Values;

    // Rows that must run right after another one although the client never sends them. Quest 304's
    // 缇欧 branch ends AVG 10063 on 130430, which only hands out the route marker quest 25227;
    // 130431 completes that marker and 130432 advances 304 to step 4. The 提妲 branch ends on
    // 130432 directly (AVG 10064's finish), so only the 缇欧 chain needs the pair.
    private static readonly IReadOnlyDictionary<int, int[]> FollowUps =
        Document.RootElement.GetProperty("follow_ups").EnumerateArray()
            .GroupBy(entry => entry.Number("after"))
            .ToDictionary(group => group.Key,
                group => group.Select(entry => entry.Number("trigger")).ToArray());

    public static IReadOnlyList<int> FollowUpsFor(int triggerId) =>
        FollowUps.TryGetValue(triggerId, out var rows) ? rows : [];

    // A client-only AVG that becomes due after one of several sibling completion rows. `Quest` and
    // `Step` describe the state already reached when the AVG is owed, so a later login at step 3
    // does not replay the scene. `LiveStep` marks the other shape: the scene *is* the live step's
    // objective (307's police-school beat 10122), so the row is owed while PendingStep == Step and
    // stops being owed once the client's finish row settles it.
    public sealed record ReadyAfterEntry(
        int Trigger, int Quest, int Step, bool LiveStep, IReadOnlyList<int> After, string Why);

    private static readonly ReadyAfterEntry[] ReadyAfterEntries = Document.RootElement
        .GetProperty("ready_after").EnumerateArray()
        .Select(entry => new ReadyAfterEntry(
            entry.Number("trigger"), entry.Number("quest"), entry.Number("step"),
            entry.TryGetProperty("live_step", out var live) && live.ValueKind == JsonValueKind.True,
            [.. entry.GetProperty("after").EnumerateArray().Select(row => row.GetInt32())],
            entry.Text("why")))
        .ToArray();

    public static IEnumerable<ReadyAfterEntry> ReadyAfter => ReadyAfterEntries;

    public static IEnumerable<ReadyAfterEntry> ReadyAfterFor(int triggerId) =>
        ReadyAfterEntries.Where(entry => entry.After.Contains(triggerId));

    private static readonly IReadOnlyDictionary<int, int[]> QuestNotifications =
        Document.RootElement.GetProperty("quest_notifications").EnumerateArray()
            .ToDictionary(row => row.Number("quest"),
                row => row.GetProperty("notifications").EnumerateArray()
                    .Select(id => id.GetInt32()).ToArray());

    public static IReadOnlyList<int> NotificationsForQuest(int questId) =>
        QuestNotifications.TryGetValue(questId, out var ids) ? ids : [];

    // Client-owned trigger rows a completed quest owes: the 剧情支援招募 carousel is a notifier
    // with no server action, so the only way it reaches the client is the trigger push.
    private static readonly IReadOnlyDictionary<int, int[]> QuestCompletePushes =
        Document.RootElement.GetProperty("quest_complete_pushes").EnumerateArray()
            .ToDictionary(row => row.Number("quest"),
                row => row.GetProperty("triggers").EnumerateArray()
                    .Select(id => id.GetInt32()).ToArray());

    public static IReadOnlyList<int> PushesForQuest(int questId) =>
        QuestCompletePushes.TryGetValue(questId, out var ids) ? ids : [];

    // Manual pages a completed quest makes readable. The client's JournalManual tab reads
    // PlayerGeneral.Tutorial, which the general sync writes from SeenTutorials.
    private static readonly IReadOnlyDictionary<int, int[]> QuestTutorialUnlocks =
        Document.RootElement.GetProperty("quest_tutorial_unlocks").EnumerateArray()
            .ToDictionary(row => row.Number("quest"),
                row => row.GetProperty("pages").EnumerateArray()
                    .Select(id => id.GetInt32()).ToArray());

    public static IReadOnlyList<int> TutorialUnlocksForQuest(int questId) =>
        QuestTutorialUnlocks.TryGetValue(questId, out var pages) ? pages : [];

    /// <summary>
    /// What a completed quest owes besides its own reward: a gifted box, 说明书 pages that pop up
    /// once, the next guide quest and the arming step that guide needs settled. The awakening hand
    /// after 203 is the one entry today; `why` carries the video evidence.
    /// </summary>
    public sealed record QuestFollowUp(
        int Quest, int[] Giftboxes, int[] Tutorials, int[] Starts, int[] SettleSteps, string Why);

    private static readonly IReadOnlyDictionary<int, QuestFollowUp> QuestFollowUps =
        Document.RootElement.GetProperty("quest_follow_ups").EnumerateArray()
            .ToDictionary(row => row.Number("quest"), row => new QuestFollowUp(
                row.Number("quest"), row.Numbers("giftboxes"), row.Numbers("tutorials"),
                row.Numbers("starts"), row.Numbers("settle"), row.Text("why")));

    public static QuestFollowUp? FollowUpForQuest(int questId) =>
        QuestFollowUps.TryGetValue(questId, out var followUp) ? followUp : null;

    // Quest ids chapter 1's accept gates reference that belong to subsystems outside the slice
    // (training milestones 411xx, the 10504 exploration quest, the 9016 airship tutorial). They are
    // seeded completed at login so the client's local QuestUtil can draw 接受; a selected quest is
    // never seeded, because its completion is the player's own progress.
    public static readonly IReadOnlyList<int> GateFillers = Document.RootElement
        .GetProperty("gate_fillers").EnumerateArray()
        .Select(entry => entry.Number("quest")).ToArray();

    private static readonly IReadOnlyDictionary<int, AftermathEntry[]> Aftermath = Document.RootElement
        .GetProperty("battle_aftermath").EnumerateArray()
        .GroupBy(link => link.Number("trigger"))
        .ToDictionary(group => group.Key, group => group.Select(link => new AftermathEntry(
            link.Number("follow_up"), link.Numbers("settle"), link.Flag("return_city"),
            link.TryGetProperty("story_event", out var story) ? story.GetInt32() : 0,
            link.Text("why"),
            link.TryGetProperty("defeat_replay", out var replay) ? replay.GetInt32() : 0)).ToArray());

    // Keyed by (event, step): one marker may stay up for several steps and answer differently on
    // each (251's 庭园大道 marker 125103 is steps 2 and 3). The event-only view keeps the first
    // entry, which is what the preview tool and the audit use.
    private static readonly IReadOnlyDictionary<(int Event, int Step), DistrictStoryEntry> DistrictStoryByStep =
        Document.RootElement.GetProperty("district_story").EnumerateArray()
            .ToDictionary(link => (link.Number("event"), link.Number("step")),
                link => new DistrictStoryEntry(link.Number("trigger"), link.Numbers("settle"),
                    link.Number("step"), link.Text("why"), CandidatesOf(link)));

    private static readonly IReadOnlyDictionary<int, DistrictStoryEntry> DistrictStory =
        DistrictStoryByStep.GroupBy(pair => pair.Key.Event)
            .ToDictionary(group => group.Key, group => group.First().Value);

    // The same contract on the world map: exploration 128 names one world_event row and the server
    // answers with the beat standing on that city. Chapter 1's 王都格兰赛尔 marker is the first.
    private static readonly IReadOnlyDictionary<(int Event, int Step), DistrictStoryEntry> WorldStoryByStep =
        Document.RootElement.GetProperty("world_story").EnumerateArray()
            .ToDictionary(link => (link.Number("event"), link.Number("step")),
                link => new DistrictStoryEntry(link.Number("trigger"), link.Numbers("settle"),
                    link.Number("step"), link.Text("why"), CandidatesOf(link)));

    /// <summary>The row plus the alternates a marker may answer with, first one tried first.</summary>
    private static IReadOnlyList<int> CandidatesOf(JsonElement link)
    {
        var trigger = link.Number("trigger");
        if (!link.TryGetProperty("alternates", out var alternates)) return [trigger];
        return [trigger, .. alternates.EnumerateArray().Select(row => row.GetInt32())];
    }

    private static readonly IReadOnlyDictionary<int, DistrictStoryEntry> WorldStory =
        WorldStoryByStep.GroupBy(pair => pair.Key.Event)
            .ToDictionary(group => group.Key, group => group.First().Value);

    private static readonly IReadOnlyDictionary<int, List<DistrictActionEntry>> DistrictActions =
        Document.RootElement.GetProperty("district_actions").EnumerateArray()
            .Select(link => new
            {
                Event = link.Number("event"),
                Action = new DistrictActionEntry(link.Number("trigger"),
                    link.TryGetProperty("quest", out var quest) ? quest.GetInt32() : 0,
                    link.TryGetProperty("step", out var step) ? step.GetInt32() : 0,
                    link.Text("why")),
            })
            .GroupBy(entry => entry.Event)
            .ToDictionary(group => group.Key, group => group.Select(entry => entry.Action).ToList());

    private static readonly IReadOnlyDictionary<int, CityTransitionEntry> CityTransitions =
        Document.RootElement.GetProperty("city_transitions").EnumerateArray()
            .ToDictionary(link => link.Number("trigger"), link => new CityTransitionEntry(
                link.Number("trigger"), link.Number("city"), link.Number("map"), link.Text("why")));

    // The airship's first voyage. The world map draws only what the visited ledger names
    // (SubSceneWorld.InitWorldMapCity), so a story that crosses a border has to unlock the
    // destination itself; the row that starts the new step is the natural trigger.
    public sealed record CityUnlockEntry(int Trigger, int City, int Map, string Why);

    private static readonly IReadOnlyDictionary<int, CityUnlockEntry> CityUnlocks =
        Document.RootElement.GetProperty("city_unlocks").EnumerateArray()
            .ToDictionary(link => link.Number("trigger"), link => new CityUnlockEntry(
                link.Number("trigger"), link.Number("city"), link.Number("map"), link.Text("why")));

    public static CityUnlockEntry? CityUnlockFor(int triggerId) =>
        CityUnlocks.GetValueOrDefault(triggerId);

    internal static IEnumerable<CityTransitionEntry> CityTransitionsAll => CityTransitions.Values;
    internal static IEnumerable<CityUnlockEntry> CityUnlocksAll => CityUnlocks.Values;

    // A story row that opens the world-map subscene. ExplorationRpcClientCmd.SwitchMap (6) is the
    // only client handler that enters it; the row's own client row cannot carry a scene action.
    public sealed record MapEntry(int Trigger, int Map, int Quest, int Step, string Why);

    private static readonly IReadOnlyDictionary<int, MapEntry> MapEntries =
        Document.RootElement.GetProperty("map_entries").EnumerateArray()
            .ToDictionary(link => link.Number("trigger"), link => new MapEntry(
                link.Number("trigger"), link.Number("map"), link.Number("quest"),
                link.Number("step"), link.Text("why")));

    public static MapEntry? MapEntryFor(int triggerId) =>
        MapEntries.GetValueOrDefault(triggerId);

    // A finished AVG that hands straight over to the next beat at the same location entry. The
    // client sends the AVG's trigger_on_finish; the server pushes the next marker's start trigger
    // in the same reply so the player does not have to tap the same NPC again.
    public sealed record StoryChain(int After, int Event, int Step, string Why);

    private static readonly IReadOnlyDictionary<int, StoryChain> StoryChains =
        Document.RootElement.GetProperty("story_chains").EnumerateArray()
            .ToDictionary(link => link.Number("after"), link => new StoryChain(
                link.Number("after"), link.Number("event"), link.Number("step"), link.Text("why")));

    public static StoryChain? StoryChainFor(int triggerId) =>
        StoryChains.GetValueOrDefault(triggerId);

    // The orange chapter banner is a RewardNotifier carousel row (client_triggerable=false): the
    // client only sees it when the server pushes the row, because it has no request path of its own.
    public sealed record ChapterBanner(int Quest, int Start, int Text, string Why);

    private static readonly IReadOnlyDictionary<int, ChapterBanner> ChapterBanners =
        Document.RootElement.GetProperty("chapter_banners").EnumerateArray()
            .ToDictionary(link => link.Number("quest"), link => new ChapterBanner(
                link.Number("quest"), link.Number("start"), link.Number("text"), link.Text("why")));

    public static ChapterBanner? ChapterBannerFor(int questId) =>
        ChapterBanners.GetValueOrDefault(questId);

    // The manual page the first arrival at a world-map city pops (chapter 1's 飞行船 - 出航).
    // The client reports the new location through exploration 96, which is the only signal the
    // server gets that the 世界航行 leg actually happened.
    public sealed record WorldTutorial(int Quest, int Step, int City, int Map, int Page, string Why);

    private static readonly WorldTutorial[] WorldTutorialSteps = Document.RootElement
        .GetProperty("world_tutorials").EnumerateArray()
        .Select(entry => new WorldTutorial(
            entry.Number("quest"), entry.Number("step"), entry.Number("city"),
            entry.Number("map"), entry.Number("page"), entry.Text("why")))
        .ToArray();

    public static WorldTutorial? WorldTutorialFor(int city, int map) =>
        WorldTutorialSteps.FirstOrDefault(entry => entry.City == city && entry.Map == map);

    // exploration_city pairs a free-travel city with the map its scene loads (Exploration cmd 48
    // carries only the city id; the reply needs both). 101->101 Crossbell, 201/301/501/601/701 ->
    // 100 Liberl, 401 -> 99.
    private static readonly IReadOnlyDictionary<int, int> CityMaps =
        Document.RootElement.GetProperty("city_maps").EnumerateArray()
            .GroupBy(row => row.Number("city"))
            .ToDictionary(group => group.Key, group => group.Last().Number("map"));

    public static int MapForCity(int city) => CityMaps.GetValueOrDefault(city);

    /// <summary>
    /// exploration_city rows whose CityType is StoryPoint (4). They are map landmarks for world
    /// markers, not destinations: the client only draws one while a world_event stands on it, so
    /// they must stay out of city_list or a visit makes them a standing city with an 探索 button.
    /// </summary>
    public static readonly IReadOnlySet<int> StoryPointCities = MergeIds("story_point_cities");

    /// <summary>
    /// The first real city on a map, preferring one this account has already visited. Used to move a
    /// save that was parked inside a StoryPoint back onto the world map (0 = no real city there).
    /// </summary>
    public static int RealCityOnMap(int map, IReadOnlySet<int>? visited = null)
    {
        var cities = CityMaps
            .Where(pair => pair.Value == map && !StoryPointCities.Contains(pair.Key))
            .Select(pair => pair.Key)
            .Order()
            .ToList();
        if (cities.Count == 0) return 0;
        var seen = cities.Where(city => visited?.Contains(city) == true).ToList();
        return (seen.Count > 0 ? seen : cities)[0];
    }

    /// <summary>
    /// Story points some loaded world_event row actually enters (action_time 2): tapping the marker
    /// walks the client into that field and the server persists the landing (WorldEventHolds). Every
    /// other story point is a pure map marker — its rows are action_time 1, "play the beat on the
    /// map" — so nothing may park the save inside it. 5022 蒙雷茵废弃矿山 and 6039 are of that kind;
    /// the set is data-driven, so it only holds what the loaded slice carries (today: 5003).
    /// </summary>
    public static readonly IReadOnlySet<int> EnterableStoryPoints = WorldEvents.Values
        .Where(marker => marker.Number("action_time") == 2 && marker.Number("story_point") > 0)
        .Select(marker => marker.Number("story_point"))
        .Where(StoryPointCities.Contains)
        .ToHashSet();

    /// <summary>
    /// True for a story point that only ever carries map markers. A client that still asks to enter
    /// one (an old design table whose quest guide named it as a district, a stale UI path) must be
    /// answered with a real city instead, or the save ends up inside a field the world map does not
    /// draw as a city.
    /// </summary>
    public static bool IsMarkerOnlyCity(int city) =>
        StoryPointCities.Contains(city) && !EnterableStoryPoints.Contains(city);

    private static readonly StoryEntry[] Entries = Document.RootElement
        .GetProperty("story_entry").EnumerateArray()
        .Select(entry => new StoryEntry(entry.Number("quest"), entry.Number("after"),
            entry.TryGetProperty("after_step", out var step) ? step.GetInt32() : 0,
            entry.Text("why")))
        .ToArray();

    private static readonly StoryOffer[] Offers = Document.RootElement
        .GetProperty("story_offers").EnumerateArray()
        .Select(entry => new StoryOffer(entry.Number("quest"), entry.Number("after"),
            entry.Text("why")))
        .ToArray();

    // The export still publishes `qualify_gated_offers` -- the two chain quests (710, 712) whose
    // qualify row names a quest that is not their predecessor. The server no longer reads it: every
    // chain offer, accept and withdrawal answers the quest's whole gate (ChainOfferHolds).

    // The opening battle's per-actor button tutorials. Keyed by role id, because the board order of a
    // fight can change while the beat belongs to the character.
    public sealed record BattleTutorial(
        int Role, int Quest, int Start, int Complete, int Gate, int ArmStep, int Page, string Why);

    private static readonly IReadOnlyDictionary<int, BattleTutorial> Tutorials = Document.RootElement
        .GetProperty("battle_tutorials").EnumerateArray()
        .ToDictionary(beat => beat.Number("role"), beat => new BattleTutorial(
            beat.Number("role"), beat.Number("quest"), beat.Number("start"), beat.Number("complete"),
            beat.Number("gate"), beat.Number("arm_step"), beat.Number("page"), beat.Text("why")));

    public static BattleTutorial? BattleTutorialFor(int roleId) =>
        Tutorials.TryGetValue(roleId, out var beat) ? beat : null;
    public static IEnumerable<BattleTutorial> BattleTutorials => Tutorials.Values;

    /// <summary>
    /// A button tutorial on the way out of the prologue. These are not battle beats and have no
    /// per-role key: the chain is ordered by <see cref="After"/>, so adding a step is a data edit.
    ///
    /// <see cref="ArmStep"/> is the step settled as soon as the quest starts. The client's own
    /// TriggerAction rows (95729 on the Explore button, 95739 on the journal's quest tag) are gated
    /// by CheckCompletedStep, so leaving the step pending makes the click silently do nothing and the
    /// quest never closes -- which is what kept 略过教学 on screen and 9073 from ever starting.
    /// </summary>
    public sealed record MapTutorial(
        int Quest, int Start, int Complete, int After, int ArmStep, bool Enabled,
        string CompleteOn, string Why,
        // A story-gated beat opens on a quest *step* rather than on a predecessor's closure, and
        // closes when that story quest closes (9003 hangs off quest 102's report step).
        int WhenQuest, int WhenStep, int CompleteWhen);

    private static readonly MapTutorial[] MapTutorialSteps = Document.RootElement
        .GetProperty("map_tutorials").EnumerateArray()
        .Select(step => new MapTutorial(
            step.Number("quest"), step.Number("start"), step.Number("complete"),
            step.Number("after"), step.Number("arm_step"), step.Flag("enabled"),
            step.Text("complete_on"), step.Text("why"),
            Optional(step, "when_quest"), Optional(step, "when_step"), Optional(step, "complete_when")))
        .ToArray();

    public static IEnumerable<MapTutorial> MapTutorials => MapTutorialSteps;

    /// <summary>
    /// The naming beat that follows the manual's unlock (CN03 5:33--5:47). It is a four-step quest
    /// rather than a map tutorial: every step is reported by a button the journal prefab carries
    /// (交流 tab, 身份证明 row, name input, confirm), and the journal's guide overlays are gated on the
    /// step each of those rows completes. The server starts it when the manual's tutorial closes (the
    /// same <see cref="Start"/> row Michel's bubble carries) but never settles step 1 itself: step 1
    /// *is* the 交流 click, and settling it would skip the journal's first guide.
    /// <see cref="GuardedStart"/> is the same start gated on the quest being untaken, so a repeated
    /// tap is answered with nothing.
    /// </summary>
    public sealed record NamingTutorial(
        int Quest, int Start, int GuardedStart, int Complete, int After, bool Enabled,
        IReadOnlyDictionary<int, int> Steps, string Why);

    private static readonly NamingTutorial? NamingBeat =
        Document.RootElement.TryGetProperty("naming_tutorial", out var naming)
            ? new NamingTutorial(
                naming.Number("quest"), naming.Number("start"), naming.Number("guarded_start"),
                naming.Number("complete"), naming.Number("after"), naming.Flag("enabled"),
                naming.GetProperty("steps").EnumerateObject()
                    .ToDictionary(entry => int.Parse(entry.Name), entry => entry.Value.GetInt32()),
                naming.Text("why"))
            : null;

    public static NamingTutorial? NamingTutorialStep => NamingBeat;

    /// <summary>
    /// The recruit result 返回 guide: 9005 pending lights the gacha 返回 hand (90051) on the
    /// result page and again on the book page. 90051 is in no TriggerTutorialCheck list, so the
    /// 确认 stays clickable. The 确认 hand the official video shows is not in this package
    /// (panel_charinfo's only new-role hand sits on the charinfo close button), so the server
    /// does not open a second carrier. The hand closes when the gacha hall closes.
    /// </summary>
    public sealed record RecruitGuide(
        int BackQuest, int BackStart, int BackStep, bool Enabled, string Why);

    private static readonly RecruitGuide? RecruitBeat =
        Document.RootElement.TryGetProperty("recruit_guide", out var recruit)
            ? new RecruitGuide(
                recruit.Number("back_quest"), recruit.Number("back_start"),
                recruit.Number("back_step"), recruit.Flag("enabled"), recruit.Text("why"))
            : null;

    public static RecruitGuide? RecruitGuideBeat => RecruitBeat;

    /// <summary>
    /// One 说明书 book the server has to finish. The client's panel-name hook
    /// (<c>PlayerGeneral.OnTutorialByPanelName</c>) queues only the entry page -- the row whose
    /// <c>type</c> is 1 and whose <c>arg3</c> is the panel name -- and the book's own page count is
    /// the length of that queue, so a three-page book is three enqueues: the client's one plus one
    /// S2C_PlayerGeneral 528 per follow-up page. <see cref="Pages"/> is read off the tutorial table
    /// by work/export_early_mainline.py (entry row plus its arg1/arg2), never authored here.
    /// </summary>
    public sealed record PanelTutorial(
        string Panel, int[] Pages, string[] Titles, string Why);

    private static readonly PanelTutorial[] PanelTutorialBooks = Document.RootElement
        .GetProperty("panel_tutorials").EnumerateArray()
        .Select(book => new PanelTutorial(
            book.Text("panel"), book.Numbers("pages"),
            [.. book.GetProperty("titles").EnumerateArray().Select(title => title.GetString() ?? "")],
            book.Text("why")))
        .ToArray();

    /// <summary>
    /// The book a panel report belongs to, matched on the page the client reported -- which is
    /// always the entry page, because that is the only one the client can queue by itself.
    /// </summary>
    public static PanelTutorial? PanelTutorialFor(uint tutorialId) =>
        PanelTutorialBooks.FirstOrDefault(book => book.Pages.Length > 0 && book.Pages[0] == tutorialId);

    public static IEnumerable<int> LinkedTriggers(int id) => Links[id];

    /// <summary>Every source→companion row pair, for the login repair and the slice audit.</summary>
    public static IEnumerable<(int From, int To)> TriggerLinks =>
        Document.RootElement.GetProperty("trigger_links").EnumerateArray()
            .Select(link => (link.Number("from"), link.Number("to")));
    /// <summary>Every aftermath declared for a board; a board reused by two quests keeps both.</summary>
    public static IReadOnlyList<AftermathEntry> AftermathEntriesFor(int triggerId) =>
        Aftermath.TryGetValue(triggerId, out var entries) ? entries : Array.Empty<AftermathEntry>();

    public static AftermathEntry? AftermathFor(int triggerId) =>
        Aftermath.TryGetValue(triggerId, out var entries) ? entries[0] : null;

    /// <summary>
    /// The client-triggerable carousel rows for "new character joins", keyed by the role the story
    /// pays. Each has no server action; the client's GlobalCarouselHandler turns the row into the
    /// numbered RewardNotifier whose Label_Title/Label_Sub are the yellow banner. Notifier 6 (the
    /// generic "获得「{0}」！" toast) is not one of these; it is what a 561 with a non-Normal create
    /// type draws by itself.
    /// </summary>
    public static readonly IReadOnlyDictionary<int, int> RoleJoinTriggers = Document.RootElement
        .GetProperty("role_join_triggers").EnumerateObject()
        .ToDictionary(entry => int.Parse(entry.Name), entry => entry.Value.GetInt32());

    public static int? RoleJoinTriggerFor(int roleId) =>
        RoleJoinTriggers.TryGetValue(roleId, out var trigger) ? trigger : null;

    public static DistrictStoryEntry? DistrictStoryFor(int eventId, int step = 0) =>
        step > 0 && DistrictStoryByStep.TryGetValue((eventId, step), out var exact)
            ? exact
            : DistrictStory.TryGetValue(eventId, out var first) ? first : null;

    /// <summary>
    /// True when the quest is a search marker: one of its district markers names its own scene.
    /// The 空港 token 26001 is the counter-example -- its markers forward to whichever quest stands
    /// at the airport -- so only search markers close with the parent step that handed them out.
    /// </summary>
    public static bool IsSearchMarkerQuest(int questId) =>
        DistrictEvents.Values.Any(marker => marker.Number("quest_id") == questId &&
                                            DistrictStory.ContainsKey(marker.Number("id")));

    /// <summary>
    /// The cities a quest's own markers stand in. The 选择地点 panel of a live quest may travel to
    /// one the account has never visited (303 sends the player from 克洛斯贝尔 to 蔡斯), so the
    /// free-travel gate reads this beside VisitedCities.
    /// </summary>
    public static IReadOnlySet<int> MarkerCitiesFor(int questId)
    {
        var cities = new HashSet<int>();
        foreach (var marker in DistrictEvents.Values)
            if (marker.Number("quest_id") == questId && marker.Number("city_id") > 0)
                cities.Add(marker.Number("city_id"));
        foreach (var marker in WorldEvents.Values)
            if (marker.Number("quest_id") == questId && marker.Number("story_point") > 0)
                cities.Add(marker.Number("story_point"));
        return cities;
    }

    private static readonly IReadOnlySet<int> WorldMarkerQuests =
        WorldEvents.Values.Select(marker => marker.Number("quest_id")).ToHashSet();

    /// <summary>
    /// True when the quest stands at least one marker on a world map. SubSceneWorld rebuilds those
    /// markers only from InitWorldMapCity (an exploration sync), and its own event hooks are
    /// incremental: accept raises no hook at all, and the step/complete hooks key off the old
    /// CompletedStep (quest 452's ベルガルド门 stayed at 3/3). Any change to such a quest therefore
    /// has to refresh the world map.
    /// </summary>
    public static bool HasWorldMarkers(int questId) => WorldMarkerQuests.Contains(questId);

    public static DistrictStoryEntry? WorldStoryFor(int eventId, int step = 0) =>
        step > 0 && WorldStoryByStep.TryGetValue((eventId, step), out var exact)
            ? exact
            : WorldStory.TryGetValue(eventId, out var first) ? first : null;

    /// <summary>The declared world-map marker→beat links, for the slice audit in the test project.</summary>
    public static IEnumerable<KeyValuePair<int, DistrictStoryEntry>> WorldStoryEntries => WorldStory;

    /// <summary>The declared marker→beat links, for the slice audit in the test project.</summary>
    public static IEnumerable<KeyValuePair<int, DistrictStoryEntry>> DistrictStoryEntries => DistrictStory;

    /// <summary>The battle rows whose win the server resumes by pushing a follow-up beat.</summary>
    public static IEnumerable<int> AftermathTriggers => Aftermath.Keys;

    /// <summary>The panel a permanent marker opens, or null when its tap is not an action.</summary>
    public static CityTransitionEntry? CityTransitionFor(int triggerId) =>
        CityTransitions.GetValueOrDefault(triggerId);

    /// <summary>The taps a marker can dispatch; a conditional entry names the quest step it serves.</summary>
    public static IReadOnlyList<DistrictActionEntry> DistrictActionsFor(int eventId) =>
        DistrictActions.TryGetValue(eventId, out var actions) ? actions : [];

    /// <summary>Every declared tap-to-beat link, so the row set can be checked without playing it.</summary>
    public static IReadOnlyDictionary<int, DistrictStoryEntry> DistrictStories => DistrictStory;

    /// <summary>Every quest the package hands out through a predecessor rather than through a row.</summary>
    public static IEnumerable<StoryEntry> StoryEntries => Entries;

    /// <summary>The step hand-outs whose predecessor reached the named step.</summary>
    public static IEnumerable<StoryEntry> StoryEntriesAtStep(int questId, int step) =>
        Entries.Where(entry => entry.After == questId && entry.AfterStep == step);

    /// <summary>Every offer-only mainline quest, for the login repair pass.</summary>
    public static IEnumerable<StoryOffer> StoryOffers => Offers;

    /// <summary>The quests to offer as Startable once <paramref name="questId"/> closes.</summary>
    public static IEnumerable<StoryOffer> StoryOffersAfter(int questId) =>
        Offers.Where(offer => offer.After == questId);

    public static StoryOffer? StoryOfferFor(int questId) =>
        Offers.FirstOrDefault(offer => offer.Quest == questId);

    /// <summary>Every step-gated hand-out, for the login repair pass.</summary>
    public static IEnumerable<StoryEntry> StepStoryEntries =>
        Entries.Where(entry => entry.AfterStep > 0);

    /// <summary>
    /// The mainline chain the package never hands out with an accept row: each quest's browse row
    /// names the one before it, and the account is meant to take it from the journal's 接受 or from
    /// the step-0 marker the design ships for it. These are offered (Startable), not started.
    /// </summary>
    public static IEnumerable<StoryEntry> ChainStoryEntries =>
        Entries.Where(entry => entry.AfterStep == 0);

    /// <summary>The chain quest with this id, or null when the id is not one of them.</summary>
    public static StoryEntry? ChainEntryFor(int questId) =>
        Entries.FirstOrDefault(entry => entry.Quest == questId && entry.AfterStep == 0);

    /// <summary>
    /// A training stage's three star achievements in the order the panel draws them (1★, 2★, 3★).
    /// The row's `stage_achv` column is the only place these ids are named; the achievement table
    /// itself has no trigger for them, so the server marks them from the battle result.
    /// </summary>
    public static int[] StageAchievements(int stageId) =>
        (Training.TryGetValue(stageId, out var stage) ||
         ExplorationStages.TryGetValue(stageId, out stage)) &&
        stage.TryGetProperty("stage_achv", out var ids)
            ? ids.EnumerateArray().Select(value => value.GetInt32()).ToArray()
            : [];

    /// <summary>
    /// The exploration stages' star rows, one array per tier: the 1★ ids (stage_achv[0]) and the
    /// 3★ ids (stage_achv[2]). Only battle stages (type 1) carry stars -- the 宝箱 rows (type 2)
    /// never award one. 活动成就 421 攻略新探索地 (3201-3210) counts how many of the 1★ ids the
    /// account has achieved and 422 探索地评价 (3221-3230) the 3★ ids, which is the same ledger
    /// the stage's own battle result writes (GrantStageStars).
    /// </summary>
    public static readonly int[] ExplorationOneStarIds = ExplorationStarIds(0);
    public static readonly int[] ExplorationThreeStarIds = ExplorationStarIds(2);

    private static int[] ExplorationStarIds(int tier) => ExplorationStages.Values
        .Where(stage => stage.Number("type") == 1 &&
                        stage.TryGetProperty("stage_achv", out var ids) && ids.GetArrayLength() > tier)
        .Select(stage => stage.GetProperty("stage_achv")[tier].GetInt32())
        .Where(id => id != 0)
        .Distinct()
        .ToArray();

    /// <summary>
    /// Every stage-star id belonging to a chapter achievement group. Type-6 group rows ask for a
    /// total number of stars (check_count 45/60/90...), which is simply how many of these ids the
    /// account has achieved.
    /// </summary>
    public static readonly IReadOnlyDictionary<int, int[]> TrainingStarIdsByGroup = Training.Values
        .Where(stage => stage.Number("chapter_achv_group") != 0)
        .GroupBy(stage => stage.Number("chapter_achv_group"))
        .ToDictionary(group => group.Key,
            group => group.SelectMany(stage => stage.GetProperty("stage_achv").EnumerateArray()
                    .Select(value => value.GetInt32()))
                .Where(id => id != 0)
                .Distinct()
                .ToArray());

    /// <summary>The enemy a training stage's own row names, at the level that row's column gives.</summary>
    public sealed record TrainingBoard(int RoleId, int Level);

    /// <summary>
    /// The anchor of the stage's board, or null when it names nothing this server can play. The species
    /// comes from the export -- the training panel's icon joins to a design_role family and the export
    /// takes its lowest rung -- but the level is not the stage's to give: it is that row's own
    /// LevelManual column, which is what UIMonsterRecord.cs:61 plays the monster record at, and it is
    /// the level the WHOLE enemy column fights at because BattleInput carries one mob_lv (issue #13).
    /// The other members of the board are not this row's to name -- they come from the frames, in
    /// TrainingBattleCast -- so a stage whose icon contradicts its own row starts nothing, and the
    /// client would otherwise sit on a loading panel.
    /// </summary>
    public static TrainingBoard? TrainingBoardOf(int stageId)
    {
        if (!Training.TryGetValue(stageId, out var stage) ||
            !stage.TryGetProperty("cast", out var members)) return null;
        var board = members.EnumerateArray().Select(member =>
            new TrainingBoard(member.Number("role"), member.Number("level"))).ToList();
        return board.Count == 1 && BattleTiming.LevelManual(board[0].RoleId) == board[0].Level
            ? board[0] : null;
    }

    private static readonly IReadOnlyDictionary<int, JsonElement> GiftBoxes = MergeObjects("gifts");

    public static JsonElement Gifts(int id) => GiftBoxes[id];
    public static bool HasGift(int id) => GiftBoxes.ContainsKey(id);
    public static int Number(this JsonElement row, string name) => row.GetProperty(name).GetInt32();
    /// <summary>A column the export omits on rows that do not use it; absent reads as zero.</summary>
    public static int Optional(JsonElement row, string name) =>
        row.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetInt32() : 0;
    public static bool Flag(this JsonElement row, string name) => row.GetProperty(name).GetBoolean();
    public static string Text(this JsonElement row, string name) =>
        row.GetProperty(name).GetString() ?? "";
    /// <summary>A display string the export resolved into the row itself; absent reads as empty.</summary>
    public static string OptionalText(this JsonElement row, string name) =>
        row.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? "" : "";
    public static int[] Numbers(this JsonElement row, string name) =>
        row.GetProperty(name).EnumerateArray().Select(value => value.GetInt32()).ToArray();

    private static IReadOnlyDictionary<int, JsonElement> Index(string name) =>
        Index(Document, name);

    private static IReadOnlyDictionary<int, JsonElement> Index(JsonDocument document, string name) =>
        document.RootElement.TryGetProperty(name, out var property)
            ? property.EnumerateArray().ToDictionary(row => row.Number("id"))
            : new Dictionary<int, JsonElement>();

    /// <summary>
    /// One row set with the daily slice laid over it. The two files never name the same id today;
    /// laying daily last keeps a future overlap a data correction rather than a duplicate-key crash.
    /// </summary>
    private static IReadOnlyDictionary<int, JsonElement> Merge(string name)
    {
        var rows = Index(Document, name).ToDictionary(pair => pair.Key, pair => pair.Value);
        foreach (var pair in Index(DailyDocument, name)) rows[pair.Key] = pair.Value;
        return rows;
    }

    private static IReadOnlySet<int> MergeIds(string name)
    {
        var ids = new HashSet<int>();
        foreach (var document in new[] { Document, DailyDocument })
            if (document.RootElement.TryGetProperty(name, out var property))
                foreach (var value in property.EnumerateArray()) ids.Add(value.GetInt32());
        return ids;
    }

    private static IReadOnlyDictionary<int, JsonElement> MergeObjects(string name)
    {
        var rows = new Dictionary<int, JsonElement>();
        foreach (var document in new[] { Document, DailyDocument })
            if (document.RootElement.TryGetProperty(name, out var property))
                foreach (var entry in property.EnumerateObject())
                    rows[int.Parse(entry.Name, CultureInfo.InvariantCulture)] = entry.Value;
        return rows;
    }

    private static IReadOnlyDictionary<(int Quest, int Step), DailyStep> LoadDailySteps()
    {
        if (!DailyDocument.RootElement.TryGetProperty("daily_steps", out var rows))
            return new Dictionary<(int Quest, int Step), DailyStep>();
        var map = new Dictionary<(int Quest, int Step), DailyStep>();
        foreach (var row in rows.EnumerateArray())
        {
            var currencies = row.GetProperty("cost_currency").EnumerateArray()
                .Select(pair => (pair[0].GetInt32(), pair[1].GetInt32())).ToList();
            var items = row.GetProperty("cost_items").EnumerateArray()
                .Select(pair => (pair[0].GetInt32(), pair[1].GetInt32())).ToList();
            map[(row.Number("quest"), row.Number("step"))] = new DailyStep(
                row.Number("quest"), row.Number("step"), row.Number("target_step"),
                row.Number("trigger"), row.Number("advance"), row.Number("avg"),
                row.TryGetProperty("hint", out var hint) ? hint.GetInt32() : 0,
                row.TryGetProperty("greeting", out var greeting) ? greeting.GetInt32() : 0,
                row.Number("check"), currencies, items);
        }
        return map;
    }

    /// <summary>
    /// The story slice and its support content are two artifacts with different update schedules.
    /// Merge their top-level sections here; the section names are disjoint by contract, so a
    /// collision is a build error rather than a silent overwrite.
    ///
    /// The merge splices the two UTF-8 files and parses the result once. The 26 MB slice used to go
    /// through a JsonNode tree (parse, re-serialize, parse again) only to add content's three
    /// top-level sections; on the phone's Mono runtime that round-trip was ten-odd seconds of the
    /// first login, while the merged document is only ever read as a JsonDocument.
    /// </summary>
    private static JsonDocument LoadStory()
    {
        var mainline = ReadBytes("story-mainline.json");
        var content = ReadBytes("story-content.json");
        RejectSharedSections(mainline, content);
        return JsonDocument.Parse(Splice(mainline, content));
    }

    private static byte[] ReadBytes(string file)
    {
        var assembly = typeof(EarlyMainlineData).Assembly;
        using var stream = assembly.GetManifestResourceStream($"StarTrack.Server.Game.Data.{file}")
            ?? throw new InvalidOperationException($"design data {file} is missing.");
        using var buffer = new MemoryStream(capacity: (int)stream.Length);
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }

    /// <summary>
    /// Joins two top-level JSON objects as text: mainline's closing brace becomes a comma in front
    /// of content's body, and content's own outer braces are dropped. Both files are UTF-8, no BOM.
    /// </summary>
    private static byte[] Splice(byte[] mainline, byte[] content)
    {
        var mainEnd = LastIndexOfByte(mainline, (byte)'}');
        var contentOpen = Array.IndexOf(content, (byte)'{');
        var contentClose = LastIndexOfByte(content, (byte)'}');
        if (mainEnd < 0 || contentOpen < 0 || contentClose <= contentOpen)
            throw new InvalidOperationException("story design data is malformed.");

        var body = content.AsSpan(contentOpen + 1, contentClose - contentOpen - 1);
        var merged = new byte[mainEnd + 1 + body.Length + 1];
        mainline.AsSpan(0, mainEnd).CopyTo(merged);
        merged[mainEnd] = (byte)',';
        body.CopyTo(merged.AsSpan(mainEnd + 1));
        merged[^1] = (byte)'}';
        return merged;
    }

    private static int LastIndexOfByte(byte[] bytes, byte value)
    {
        for (var index = bytes.Length - 1; index >= 0; index--)
            if (bytes[index] == value) return index;
        return -1;
    }

    /// <summary>
    /// The disjoint-section contract, checked without building a DOM: a streaming reader walks
    /// mainline's top-level property names (Skip steps over each value) and compares them with
    /// content's.
    /// </summary>
    private static void RejectSharedSections(byte[] mainline, byte[] content)
    {
        using var contentDocument = JsonDocument.Parse(content);
        var contentNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in contentDocument.RootElement.EnumerateObject()) contentNames.Add(property.Name);
        if (contentNames.Count == 0) return;

        var reader = new Utf8JsonReader(mainline);
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject) return; // Parse reports the malformed JSON
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var name = reader.GetString();
            if (name is not null && contentNames.Contains(name))
                throw new InvalidOperationException(
                    $"story section {name} appears in both story-mainline.json and story-content.json");
            reader.Read();
            reader.Skip();
        }
    }

    private static JsonDocument Load(string file)
    {
        var assembly = typeof(EarlyMainlineData).Assembly;
        using var stream = assembly.GetManifestResourceStream($"StarTrack.Server.Game.Data.{file}")
            ?? throw new InvalidOperationException($"design data {file} is missing.");
        return JsonDocument.Parse(stream);
    }
}

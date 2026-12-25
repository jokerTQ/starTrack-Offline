using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 远征准备室: the one cabin task the client never keeps. <c>PlayerExpedition.Tasks</c> is replaced
/// by the sync frame and patched only from the start/get/cancel replies, so the finish stamp, the
/// crew that left, the paid luck toggles and the rate captured at dispatch all live in this save.
///
/// The rate/luck/drop formulas are the reference server's explicitly self-authored ones (the
/// original server logic is lost): team power max + 10% of the rest + ExpeditionLevel, completion
/// rate = level × 100 / sectionLV + ExpeditionSuccess clamped to 100, luck = paid + ExpeditionLuck,
/// big success chance = luck, and every itemdrop slot is an independent drop chance doubled on a
/// big success. The CN client only draws the resulting values, so these are server-only rules.
///
/// The four request/reply pairs are the client's own:
/// <list type="bullet">
/// <item>272 sync -> 528, a dictionary keyed by cabin slot; <c>"[]"</c> is the empty form its
/// handler special-cases;</item>
/// <item>273 start -> 529, <c>intargs[0]</c> is the slot and the JSON is one <c>Expedition</c>;</item>
/// <item>275 get -> 531, either one remaining-seconds int or the six report ints plus the two reward
/// lists;</item>
/// <item>276 cancel -> 532, <c>intargs[0]</c> is the slot;</item>
/// <item>278 allList -> 534, one world id and one JSON row list per argument bucket.</item>
/// </list>
/// A failure has no success flag on this channel, so it rides the client's own <c>error</c> cmd
/// (65535), which dispatches event 8 and lets every waiting panel clear.
/// </summary>
public sealed partial class GameSession
{
    private const uint ExpeditionSyncReq = 272;
    private const uint ExpeditionStartReq = 273;
    private const uint ExpeditionGetReq = 275;
    private const uint ExpeditionCancelReq = 276;
    private const uint ExpeditionAllListReq = 278;

    private const uint ExpeditionSyncReply = 528;
    private const uint ExpeditionStartReply = 529;
    private const uint ExpeditionGetReply = 531;
    private const uint ExpeditionCancelReply = 532;
    private const uint ExpeditionAllListReply = 534;
    private const uint ExpeditionErrorReply = 65535;

    private const int ExpeditionErrno = 1;

    /// <summary>The three 遠征準備室 families whose type-4 rooms dispatch expeditions.</summary>
    private static readonly HashSet<int> ExpeditionOrigins = [410, 420, 430];

    private const int ExpeditionCrewMax = 4;

    internal Random ExpeditionRng { get; set; } = Random.Shared;

    private static readonly int ExpeditionLevelBonus = 10;
    private static readonly int ExpeditionSuccessBonus = 11;
    private static readonly int ExpeditionLuckBonus = 9;

    public IReadOnlyList<SyncChannels.Reply> HandleExpeditionRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            var ints = rpc.UintArgs(1);
            return rpc.Cmd(ExpeditionSyncReq) switch
            {
                ExpeditionSyncReq => SyncExpeditions(),
                ExpeditionStartReq => StartExpedition(ints),
                ExpeditionGetReq => GetExpedition(ints, rpc.JsonArgs(0)),
                ExpeditionCancelReq => CancelExpedition(ints),
                ExpeditionAllListReq => ExpeditionPermits(),
                _ => [],
            };
        }
    }

    private IReadOnlyList<SyncChannels.Reply> SyncExpeditions()
    {
        var tasks = _progress.Airship.ShipCabins
            .Where(pair => pair.Value.Expedition is not null)
            .OrderBy(pair => pair.Key)
            .ToDictionary(
                pair => pair.Key.ToString(CultureInfo.InvariantCulture),
                pair => ExpeditionObject(pair.Value.Expedition!));
        return
        [
            new(RpcChannels.S2C_PlayerExpedition, ExpeditionSyncReply,
                Json: [tasks.Count == 0 ? "[]" : JsonSerializer.Serialize(tasks)]),
        ];
    }

    /// <summary>
    /// 273 <c>[slot, expeditionId, useMira, useItem]</c>. The crew is already in the cabin -- the
    /// panel's member slots are <c>CabinDataInfo.CrewList</c> -- so the request names no roles. The
    /// two toggles charge the row's own cost strings and add their luck columns; both are paid once
    /// at dispatch.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> StartExpedition(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var expeditionId = AirshipArg(ints, 1);
        var useMira = AirshipArg(ints, 2) != 0;
        var useItem = AirshipArg(ints, 3) != 0;
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            cabin.Expedition is not null ||
            !CabinAlive(cabin) ||
            AirshipTables.CabinFor(cabin.CabinId) is not { } cabinRow ||
            !ExpeditionOrigins.Contains(cabinRow.OriginId) ||
            cabin.Crew.Count is < 1 or > ExpeditionCrewMax ||
            cabin.ProduceLines.Count > 0 ||
            ExpeditionTables.RowFor(expeditionId) is not { } row ||
            !Permitted(cabin, row))
            return ExpeditionError("this expedition is not available");

        if (useMira && (row.costMira <= 0 || _progress.Mira < row.costMira))
            return ExpeditionError("not enough Mira");
        if (useItem && (row.costItem <= 0 || row.itemCount <= 0 ||
            ItemCount(row.costItem) < row.itemCount))
            return ExpeditionError("not enough expedition items");

        if (useMira) AddCurrency(16, -row.costMira);
        if (useItem) AddItem(row.costItem, -row.itemCount);

        var members = cabin.Crew.Order().ToHashSet();
        var bonus = AirshipBonus.Values(_progress, cabin);
        var level = TeamScore(members) + bonus.GetValueOrDefault(ExpeditionLevelBonus);
        var rate = CompletionRate(
            level, row.sectionLv, bonus.GetValueOrDefault(ExpeditionSuccessBonus));
        var task = new PlayerProgress.AirshipExpedition(
            row.Id, Now() + row.DurationSeconds, level,
            ExpeditionLuck(row, useMira, useItem, bonus.GetValueOrDefault(ExpeditionLuckBonus)),
            members, useMira, useItem, rate);
        cabin.Expedition = task;
        // The expedition owns the crew until it is collected: the panel greys production while a
        // task runs, so leaving lines behind would be state only the server could see.
        cabin.ProduceLines.Clear();

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerExpedition, ExpeditionStartReply,
                IntArgs: [(uint)slot],
                Json: [JsonSerializer.Serialize(ExpeditionObject(task))]),
        ];
    }

    /// <summary>
    /// 275 <c>[slot]</c>, string <c>[slot]</c>. A finished task pays its certain list plus every
    /// itemdrop slot whose independent rate roll succeeds, doubles those amounts on a big success,
    /// walks the row's EXP onto every member, and disappears. A task still out answers the one-int
    /// form, which the client turns into a "still away" toast.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> GetExpedition(
        IReadOnlyList<uint> ints, IReadOnlyList<string> strings)
    {
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            cabin.Expedition is not { } task)
            return ExpeditionError("no expedition here");
        var sid = strings.FirstOrDefault() ?? slot.ToString(CultureInfo.InvariantCulture);
        var remaining = task.RemainingSeconds(Now());
        if (remaining > 0)
            return
            [
                new(RpcChannels.S2C_PlayerExpedition, ExpeditionGetReply,
                    IntArgs: [(uint)remaining], Json: [sid]),
            ];

        if (ExpeditionTables.RowFor(task.ExpeditionId) is not { } row)
        {
            cabin.Expedition = null;
            return ExpeditionError("the expedition row is missing");
        }

        var bonus = AirshipTables.CabinFor(cabin.CabinId) is { } cabinRow &&
                    ExpeditionOrigins.Contains(cabinRow.OriginId)
            ? AirshipBonus.Values(_progress, cabin)
            : [];
        var rate = task.Rate >= 0
            ? task.Rate
            : CompletionRate(
                task.LevelValue, row.sectionLv, bonus.GetValueOrDefault(ExpeditionSuccessBonus));
        var big = ExpeditionRng.NextDouble() * 100 < Math.Min(100, task.LuckValue);
        var drops = big ? 2 : 1;
        var rewards = ExpeditionTables.RollDrops(row.dropId, rate, drops, ExpeditionRng);
        var report = new List<uint>
        {
            (uint)row.Id,
            (uint)task.LevelValue,
            (uint)task.LuckValue,
            (uint)rate,
            (uint)row.exp,
            big ? 1u : 0u,
        };
        foreach (var guaranteed in row.guaranteed)
        {
            report.Add((uint)guaranteed.id);
            report.Add((uint)guaranteed.count);
        }
        while (report.Count < 10) report.Add(0);
        foreach (var (id, amount) in rewards)
        {
            report.Add((uint)id);
            report.Add((uint)amount);
        }

        var replies = new List<SyncChannels.Reply>();
        foreach (var guaranteed in row.guaranteed)
            if (guaranteed.id > 0 && guaranteed.count > 0) AddItem(guaranteed.id, guaranteed.count);
        foreach (var (id, amount) in rewards) AddItem(id, amount);
        foreach (var pid in task.Members.Order()) GrantExpeditionXp(pid, row.exp, replies);

        cabin.Expedition = null;
        // 活动成就 425 【远征】攻略探索地 (3251-3260) counts a finished task being turned in; a task
        // still out (the early return above), a cancel (276) and a missing row never reach here.
        _progress.DailyAchievements.LifetimeExpeditions++;
        replies.InsertRange(0, ResourceReplies());
        replies.Add(new(RpcChannels.S2C_PlayerExpedition, ExpeditionGetReply,
            IntArgs: [.. report], Json: [sid]));
        return replies;
    }

    private IReadOnlyList<SyncChannels.Reply> CancelExpedition(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            cabin.Expedition is null)
            return ExpeditionError("no expedition here");
        cabin.Expedition = null;
        return
        [
            new(RpcChannels.S2C_PlayerExpedition, ExpeditionCancelReply,
                IntArgs: [(uint)slot]),
        ];
    }

    /// <summary>
    /// 远征许可口径 (this project's own rule): the original permit source is a 探索地 first-S
    /// clear, and the client package carries no table tying an expedition section to a 探索地 (or
    /// to a dungeon section). This server therefore gates by <b>地城探索 S rank</b>: an expedition
    /// difficulty tier (普通/困難/悪夢, see <see cref="ExpeditionTables.TierOf"/>) is permitted once
    /// the account holds an S rank in any non-training dungeon section of that difficulty —
    /// sections 8 and 101 are the training grounds and never grant a permit. The 534 list is the
    /// authority the client's PermitList is replaced with; the client's local
    /// UpdatePermitData(SectionMap) path can never hit, because its keys are 5010+ expedition
    /// section ids rather than dungeon section ids.
    /// </summary>
    private bool ExpeditionTierPermitted(int tier) =>
        tier > 0 && _progress.Dungeon.Sections.Any(pair =>
            pair.Value.Score == "S" &&
            DungeonTables.SectionFor(pair.Key) is { } section &&
            section.id is not (8 or 101) &&
            section.difficulty == tier);

    /// <summary>
    /// 278 no args. One bucket per world: the int is the world id and the string is a JSON array of
    /// the section rows the stage page draws: the ship rank's cabin gates plus the dungeon S-rank
    /// tier gate above.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ExpeditionPermits()
    {
        var permits = ExpeditionTables.PermittedRowsByWorld(CurrentShip.Rank, ExpeditionTierPermitted);
        return
        [
            new(RpcChannels.S2C_PlayerExpedition, ExpeditionAllListReply,
                IntArgs: [.. permits.Keys.Order().Select(world => (uint)world)],
                Json: [.. permits.OrderBy(pair => pair.Key)
                    .Select(pair => JsonSerializer.Serialize(pair.Value))]),
        ];
    }

    private bool Permitted(PlayerProgress.AirshipCabin cabin, ExpeditionTables.ExpeditionRow row)
    {
        var ship = CurrentShip;
        if (row.lockCabinLv > ship.Rank) return false;
        var permitted = ExpeditionTables.PermittedRowsByWorld(ship.Rank, ExpeditionTierPermitted);
        return permitted.TryGetValue(row.worldId, out var rows) &&
            rows.Any(id => ExpeditionTables.RowFor(id)?.sectionId == row.sectionId);
    }

    private static object ExpeditionObject(PlayerProgress.AirshipExpedition task)
    {
        var now = Now();
        return new
        {
            eid = task.ExpeditionId,
            left_time = task.RemainingSeconds(now),
            luck_v = task.LuckValue,
            level_v = task.LevelValue,
            members = task.Members.Order().ToDictionary(
                pid => pid.ToString(CultureInfo.InvariantCulture), _ => true),
        };
    }

    /// <summary>
    /// <c>RoleUtil.GetTeamScore</c>: the highest card plus ten percent of the rest, over the cabin's
    /// own crew and the composed stats the battle channel uses.
    /// </summary>
    private int TeamScore(IEnumerable<int> members)
    {
        var scores = new List<int>();
        foreach (var pid in members)
        {
            if (!_progress.OwnedRoles.Contains(pid)) continue;
            var stats = RoleStats.Compose(_progress, pid, _progress.RoleLevel(pid));
            scores.Add(RoleAttributes.Score(stats.AttributeOf));
        }
        if (scores.Count == 0) return 0;
        var highest = scores.Max();
        return highest + (int)Math.Floor((scores.Sum() - highest) * 0.1f);
    }

    /// <summary>
    /// <c>PlayerExpedition.GetLuckByUIDList</c> plus the two paid columns. Role luck is a client-synced
    /// counter that starts at 0 and has no server write path in this build.
    /// </summary>
    private static int ExpeditionLuck(
        ExpeditionTables.ExpeditionRow row, bool useMira, bool useItem, int cabinBonus)
    {
        // Every shipped role's luck is 0 until a server-side source for it exists; the cabin's
        // ExpeditionLuck (type 9) bonus is the only other term the bonus pipeline exposes.
        var luck = cabinBonus;
        if (useMira) luck += row.miraLuck;
        if (useItem) luck += row.itemLuck;
        return luck;
    }

    /// <summary>
    /// The report's 任务完成率. The row's <c>sectionLV</c> is the score the stage panel prints as
    /// recommended; a team at or above it completes 100%, below it the score/required ratio is the
    /// percentage. The original server's exact curve is not in the client, so this is the one derived
    /// number in the report and is kept in one place.
    /// </summary>
    private static int CompletionRate(int level, int required, int successBonus)
    {
        required = Math.Max(1, required);
        return Math.Clamp(level * 100 / required + successBonus, 0, 100);
    }

    private void GrantExpeditionXp(int pid, int exp, List<SyncChannels.Reply> replies)
    {
        if (exp <= 0 || !_progress.OwnedRoles.Contains(pid)) return;
        var design = _progress.DesignOf(pid);
        if (!BattleTiming.HasRole(design) || BattleTiming.LevelRowOfRole(design) == 0) return;
        var before = _progress.RoleLevel(pid);
        var (level, left) = BattleTiming.CurveOfRole(design)
            .AddXp(before, _progress.RoleXp(pid), exp);
        if (level > before)
            CarnivalTables.Credit(_progress, CarnivalTables.Counter.RoleLevelUp, level - before);
        _progress.Roles[pid] = new PlayerProgress.RoleGrowth(pid, level, left);
        replies.Add(RoleCardFor(pid, RoleLvChange));
        replies.Add(new(RpcChannels.S2C_PlayerLevel, LevelUpdate, IntArgs: [0],
            Json: [JsonSerializer.Serialize(RoleLevelFrame(pid))]));
    }

    private static IReadOnlyList<SyncChannels.Reply> ExpeditionError(string message) =>
    [
        new(RpcChannels.S2C_PlayerExpedition, ExpeditionErrorReply,
            IntArgs: [ExpeditionErrno], Json: [message]),
    ];
}

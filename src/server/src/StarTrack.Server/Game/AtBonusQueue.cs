using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The AT bonus window, modelled on PlayerBattle.ATBonusDatas.
///
/// A bonus belongs to a turn slot, not to a unit. HandleEndTurn (PlayerBattle.cs:1391) reads the
/// EndTurn's second string bucket into the BattleCmd that is closing, AddATBonusData (:1585) shifts
/// the window by one and pushes it on the back, and whoever acted is not part of that -- so a unit
/// that takes two turns in a row meets two different slots. The window's length never changes: it is
/// whatever BattleInput's at_bonus array seeded (PlayerBattle.cs:1617), and UIATBonus.InitAT puts one
/// icon per element on the panel's hot points, so a shorter seed list is a shorter strip of icons.
///
/// The row's Case names what the slot grants. The client only consumes NoDelay in its GetTarry
/// call sites; the server applies the rest:
///   Restore (case 1, icon 1101/1102/1103, num 10/50)  HP/EP/CP recovery at turn start
///   Damage (case 11, icon 1104)                       instant death on the next attack
///   Critical (case 12, icon 1106)                     the next attack is critical
///   Guard (case 13, icon 1108)                        the carrier's own attacks are guarded (0 dmg)
///   NoDelay (case 21, icon 1109)                      the action's tarry is zero
///
/// Which row the original server put into which slot is not in the shipped build: no design table
/// names a bonus for a battle. <see cref="DeclaredSlots"/> is the deterministic "no effect" window
/// tests and the authored replay use; <see cref="AtBonusQueue()"/> rolls a five-row window from
/// <see cref="Pool"/> for a live fight.
///
/// The pool is weighted, not uniform, and its numbers are the reference server's
/// (Akatsuki_Offline_1.0, battle.AT_BONUS_POOL): "nothing happens" (2) carries 45 of 98, each
/// restore/critical/guard slot a handful, and NoDelay (109) carries **0** -- the original does not
/// roll the turn-shortening slot at all, so a live window can never move a beat the way a uniform
/// draw could.
/// </summary>
public sealed class AtBonusQueue
{
    /// <summary>The deterministic window the authored replay uses: the case-None row only.</summary>
    public static readonly IReadOnlyList<int> DeclaredSlots = [2];

    /// <summary>One icon per AT strip slot; UIATBonus.InitAT draws one per seeded row.</summary>
    public static int WindowSize => BattleRules.AtBonus.Window;

    /// <summary>
    /// The weighted pool a live window rolls from: (at_bonus row id, weight). Case None (2) carries
    /// the bulk of it, and NoDelay (109) carries zero -- see the class note.
    /// </summary>
    private static readonly (int Id, int Weight)[] Pool =
        BattleRules.AtBonus.Pool.Select(pair => (pair[0], pair[1])).ToArray();

    private readonly IReadOnlyList<int> _slots;
    private readonly Random? _random;
    private readonly bool _allowDeath;
    /// <summary>
    /// An authored pool of at_bonus rows, or null for the server's weighted default. A board that
    /// declares one (the 三章 trainings' 【技力值回复】) rolls both its opening window and every later
    /// slot from these rows -- uniformly, because the board's description names the kind, not a rate.
    /// </summary>
    private readonly IReadOnlyList<int>? _poolIds;
    private readonly List<BattleTiming.AtBonus> _window = [];
    private BattleTiming.AtBonus? _previous;

    /// <summary>The turn slots closed out so far -- the position the window rotation is driven from.</summary>
    public int TurnSlots { get; private set; }

    /// <summary>A live fight: five rows rolled from the weighted pool, then a fresh roll per slot.</summary>
    /// <param name="allowDeath">
    /// False on a training board: the instant-death row is a story-fight hazard, and the training
    /// recording never shows it on the strip.
    /// </param>
    public AtBonusQueue(bool allowDeath = true)
        : this(Live(allowDeath))
    {
    }

    /// <summary>
    /// An authored-pool fight: the five-slot window and every later slot are drawn uniformly from
    /// <paramref name="poolIds"/>. The ids are validated by <see cref="BattleRosters"/> before they
    /// reach here, so a row the client cannot resolve never enters a strip.
    /// </summary>
    public static AtBonusQueue FromPool(IReadOnlyList<int> poolIds, bool allowDeath = true)
    {
        var ids = poolIds.Distinct().ToArray();
        if (ids.Length == 0) return new AtBonusQueue(allowDeath);
        var random = new BattleRandom((ulong)Random.Shared.NextInt64());
        return new AtBonusQueue(RollWindow(random, WindowSize, allowDeath, ids), random, allowDeath, ids);
    }

    private AtBonusQueue((IReadOnlyList<int> Slots, Random Random, bool AllowDeath,
        IReadOnlyList<int>? PoolIds) live)
        : this(live.Slots, live.Random, live.AllowDeath, live.PoolIds)
    {
    }

    private static (IReadOnlyList<int> Slots, Random Random, bool AllowDeath, IReadOnlyList<int>? PoolIds)
        Live(bool allowDeath)
    {
        // The queue's own stream, not the process-wide one: its state travels in the snapshot so
        // the strip's next slot is the same after a reconnect.
        var random = new BattleRandom((ulong)Random.Shared.NextInt64());
        return (RollWindow(random, WindowSize, allowDeath, null), random, allowDeath, null);
    }

    /// <summary>An explicit window, used by the scripted replay and by tests.</summary>
    public AtBonusQueue(IReadOnlyList<int> seedIds)
        : this(seedIds, null)
    {
    }

    private AtBonusQueue(IReadOnlyList<int> seedIds, Random? random, bool allowDeath = true,
        IReadOnlyList<int>? poolIds = null)
    {
        if (seedIds.Count == 0)
        {
            throw new InvalidOperationException(
                "an empty at_bonus seed leaves PlayerBattle.AddATBonusData indexing ATBonusDatas[0] on nothing");
        }
        if (BattleTiming.AtBonusIds.Count == 0)
        {
            throw new InvalidOperationException(
                "the at_bonus table is empty, so no turn slot can be rolled");
        }

        _slots = seedIds;
        _random = random;
        _allowDeath = allowDeath;
        _poolIds = poolIds;
        foreach (var id in seedIds) _window.Add(Row(id));
    }

    private static IReadOnlyList<int> RollWindow(Random random, int count, bool allowDeath,
        IReadOnlyList<int>? poolIds) =>
        BattleTiming.AtBonusIds.Count == 0
            ? [2]
            : Enumerable.Range(0, count).Select(_ => Roll(random, allowDeath, poolIds)).ToArray();

    /// <summary>
    /// One draw. An authored pool is uniform over its rows; without one it is the weighted
    /// <see cref="Pool"/>. A row the exported table does not carry is skipped rather than shipped:
    /// ATBonusData resolves everything through the design row, so an id the client cannot look up
    /// would leave a hole in the strip.
    /// </summary>
    private static int Roll(Random random, bool allowDeath, IReadOnlyList<int>? poolIds)
    {
        if (poolIds is { Count: > 0 })
        {
            var allowed = poolIds.Where(id => Allowed(id, allowDeath)).ToArray();
            return allowed.Length == 0 ? 2 : allowed[random.Next(allowed.Length)];
        }
        var total = 0;
        foreach (var (id, weight) in Pool)
            if (weight > 0 && Allowed(id, allowDeath)) total += weight;
        if (total <= 0) return 2;
        var pick = random.Next(total);
        foreach (var (id, weight) in Pool)
        {
            if (weight <= 0 || !Allowed(id, allowDeath)) continue;
            pick -= weight;
            if (pick < 0) return id;
        }
        return 2;
    }

    private static bool Allowed(int id, bool allowDeath) =>
        BattleTiming.AtBonusOf(id) is { } row && (allowDeath || !row.IsDeath);

    /// <summary><c>PlayerBattle.FirstATBonusData</c>: the row that just left the front, else the head.</summary>
    public BattleTiming.AtBonus First => _previous ?? _window[0];

    /// <summary>The slot the unit at the front is standing on -- the turn-start effect's row.</summary>
    public BattleTiming.AtBonus Head => _window[0];

    /// <summary>
    /// The ids this window was seeded with. A resumed fight rebuilds the queue from these instead of
    /// rolling a fresh strip; for a live queue they are the five rows the opening rolled.
    /// </summary>
    public IReadOnlyList<int> SeedIds => _slots;

    /// <summary>
    /// BattleInput's at_bonus array. The client's window length comes from here, so this and the
    /// EndTurn payloads below have to describe the same fight.
    /// </summary>
    public string SeedJson => "[" + string.Join(",", _slots.Select(Payload)) + "]";

    /// <summary>
    /// The window as it stands now, head first. A resumed 214 has to seed the client's strip with
    /// this rather than <see cref="SeedJson"/>: the initial five rows may have rotated several turns.
    /// </summary>
    internal string CurrentWindowJson =>
        "[" + string.Join(",", _window.Select(row => Payload(row.Id))) + "]";

    internal ulong? RandomState => _random is BattleRandom random ? random.State : null;

    internal AtBonusSnapshot SnapshotState() => new()
    {
        SeedIds = [.. _slots],
        WindowIds = _window.Select(row => row.Id).ToArray(),
        PreviousId = _previous?.Id,
        TurnSlots = TurnSlots,
        AllowDeath = _allowDeath,
        RandomState = RandomState,
        PoolIds = _poolIds?.ToArray() ?? [],
    };

    /// <summary>
    /// Rebuilds a queue from a snapshot. Future slots rotate deterministically from the stored seed
    /// until the RNG batch stores its own stream; the current head/previous/turn count are exact.
    /// </summary>
    internal static AtBonusQueue FromSnapshot(AtBonusSnapshot snapshot)
    {
        var random = snapshot.RandomState is { } state ? BattleRandom.FromState(state) : null;
        var queue = new AtBonusQueue(snapshot.SeedIds, random, snapshot.AllowDeath,
            snapshot.PoolIds.Length > 0 ? snapshot.PoolIds : null);
        queue._window.Clear();
        foreach (var id in snapshot.WindowIds) queue._window.Add(Row(id));
        queue._previous = snapshot.PreviousId is { } previous ? Row(previous) : null;
        queue.TurnSlots = snapshot.TurnSlots;
        return queue;
    }

    /// <summary>
    /// The action's cost after the slot the unit is standing on. This is <see cref="Head"/>, not
    /// <see cref="First"/>: the strip's head is the bonus the player sees for this turn, so RUSH
    /// (NoDelay) has to shorten this turn. Reading First applied every icon one turn late -- the
    /// reported "shows RUSH but the enemy acts next" bug.
    /// </summary>
    public float TarryFor(float costTarry) => Head.IsNoDelay ? 0f : costTarry;

    /// <summary>
    /// Closes one turn slot: rotate the next declared row (or a fresh roll) in and return EndTurn's
    /// second string bucket, the JSON the client deserializes into the closing BattleCmd's aTBonusData.
    /// </summary>
    public string ProduceTurnSlot()
    {
        var incoming = _random is null
            ? _slots[TurnSlots % _slots.Count]
            : Roll(_random, _allowDeath, _poolIds);
        TurnSlots++;
        Rotate(Row(incoming));
        return Payload(incoming);
    }

    /// <summary>AddATBonusData's shift: the head becomes the "previous", the new row goes on the back.</summary>
    private void Rotate(BattleTiming.AtBonus row)
    {
        _previous = _window[0];
        _window.RemoveAt(0);
        _window.Add(row);
    }

    private static BattleTiming.AtBonus Row(int id) => BattleTiming.AtBonusOf(id)
        ?? throw new InvalidOperationException($"at_bonus {id} is not in the exported design rows");

    /// <summary>
    /// The ATBonusData wire object: an id and the flag, and nothing the tables do not have. The flag
    /// is what ATBonusData.Activate reads: a row that fires when the slot opens (restore case 1,
    /// NoDelay case 21) is hidden as the turn starts, everything else stays until the slot closes.
    /// The reference server marks exactly those two cases.
    /// </summary>
    private static string Payload(int id)
    {
        var row = Row(id);
        return JsonSerializer.Serialize(new
        {
            id,
            on_turn_start = row.Case is BattleTiming.AtBonusCaseRestore or BattleTiming.AtBonusCaseNoDelay,
        });
    }
}

using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The server's AT timeline queue, mirroring the client's TimeLineCtrl so the two agree.
///
/// One act = the front unit spends its turn: its delay grows by CalcDelay(tarry, spd),
/// the queue re-sorts, and the result is normalised so the front sits at 0 -- exactly the
/// Accept -> SortAndPush -> UpDateDelay path the client runs for a main-skill attack.
/// The acted unit sorts last among equal delays, which is what the client's preview
/// achieves by giving the clone the largest tie key before the final sort.
///
/// The client adopts this through CheckNeedSync after every turn (it does not evolve
/// locally while is_main_skill is false), so the server is the only authority on the
/// numbers -- but the evolution still has to be the client's arithmetic, because turning
/// is_main_skill on (the AT-bonus work) makes it compute the same thing in parallel.
/// </summary>
public sealed class BattleTimeline
{
    private sealed record Slot(int Order, int Delay);

    private readonly List<Slot> _slots;

    /// <summary>Starts every unit at delay 0 in the given acting order.</summary>
    public BattleTimeline(params int[] ordersInStartOrder)
        : this(ordersInStartOrder.Select(order => (order, 0)))
    {
    }

    /// <summary>
    /// Seeds each unit's opening delay. An all-zero seed is the generic board; the prologue seeds the
    /// gaps the video opens on, because the order a fight starts in is staging the server owns -- no
    /// table carries a starting delay.
    /// </summary>
    public BattleTimeline(IEnumerable<(int Order, int Delay)> seeds)
    {
        // Stable sort, so equal delays keep the order the cast lists them in (board order).
        _slots = seeds.OrderBy(seed => seed.Delay)
            .Select(seed => new Slot(seed.Order, seed.Delay)).ToList();
    }

    /// <summary>The unit whose turn it is.</summary>
    public int Front => _slots[0].Order;

    public int DelayOf(int order) => _slots.First(slot => slot.Order == order).Delay;

    /// <summary>Whether this board still carries the unit at all.</summary>
    public bool Holds(int order) => _slots.Any(slot => slot.Order == order);

    /// <summary>
    /// A dead unit leaves the board: its card would otherwise keep sliding down the timeline, and
    /// the client only drops one when the entry is gone from timeline_infos.
    /// </summary>
    public void Remove(int order)
    {
        _slots.RemoveAll(slot => slot.Order == order);
        if (_slots.Count == 0) return;
        var min = _slots.Min(slot => slot.Delay);
        for (var i = 0; i < _slots.Count; i++)
        {
            _slots[i] = _slots[i] with { Delay = _slots[i].Delay - min };
        }
    }

    /// <summary>
    /// The front unit spends its turn on an action whose tarry is <paramref name="tarry"/>,
    /// at its own <paramref name="spd"/>.
    /// </summary>
    public void Act(float tarry, int spd)
    {
        var evolved = _slots[0].Delay + BattleTiming.CalcDelay(tarry, spd);

        // (delay, tie): the acted unit carries the largest tie key, everyone else keeps
        // its queue position -- a total order, so ties resolve deterministically.
        var keys = new List<(int Delay, int Tie, int Order)> { (evolved, int.MaxValue, _slots[0].Order) };
        for (var i = 1; i < _slots.Count; i++)
        {
            keys.Add((_slots[i].Delay, i, _slots[i].Order));
        }
        keys.Sort((a, b) => a.Delay != b.Delay
            ? a.Delay.CompareTo(b.Delay)
            : a.Tie.CompareTo(b.Tie));

        // Normalise: the new front is the smallest delay, so subtracting it keeps the
        // front at 0 and the rest at their relative gaps.
        var min = keys[0].Delay;
        _slots.Clear();
        foreach (var key in keys)
        {
            _slots.Add(new Slot(key.Order, key.Delay - min));
        }
    }

    /// <summary>Matches the client's stamp-all-affected, sort-once delay update.</summary>
    public void ChangeDelay(int order, int delta) => ChangeDelay([order], delta);

    public void ChangeDelay(IReadOnlyCollection<int> orders, int delta, int? actingOrder = null)
    {
        if (delta == 0) return;
        var affected = orders.ToHashSet();
        var keys = _slots.Select((slot, index) =>
        {
            var moved = affected.Contains(slot.Order)
                ? slot with { Delay = Math.Max(0, slot.Delay + delta) }
                : slot;
            var tie = slot.Order == actingOrder ? 10000
                : affected.Contains(slot.Order) ? 10000 + index + (actingOrder is null ? 0 : 1)
                : index;
            return (Slot: moved, Tie: tie);
        }).ToList();
        keys.Sort((a, b) => a.Slot.Delay != b.Slot.Delay
            ? a.Slot.Delay.CompareTo(b.Slot.Delay)
            : a.Tie.CompareTo(b.Tie));
        _slots.Clear();
        foreach (var key in keys) _slots.Add(key.Slot);
    }

    /// <summary>
    /// TimeLineCtrl.SBreak (:178-186): the speller's slot drops to -1 and the queue re-sorts, then
    /// TimeLineCtrl.SortAndPush normalises the front back to 0. That is how an S BREAK interrupts a
    /// beat it does not own -- the interrupted unit keeps its slot, shifted by the one the speller
    /// jumped over, and acts next once the S-craft's own tarry has been added to the speller's slot.
    /// </summary>
    public void SBreak(int order)
    {
        var index = _slots.FindIndex(slot => slot.Order == order);
        if (index < 0) return;
        // The client's comparer is (Delay, ID) and its IDs are the queue positions, so ties keep
        // their current order -- the same tie key Act uses.
        var keys = _slots.Select((slot, at) =>
            (Order: slot.Order, Delay: at == index ? -1 : slot.Delay, Tie: at)).ToList();
        keys.Sort((a, b) => a.Delay != b.Delay
            ? a.Delay.CompareTo(b.Delay)
            : a.Tie.CompareTo(b.Tie));
        var min = keys[0].Delay;
        _slots.Clear();
        foreach (var key in keys) _slots.Add(new Slot(key.Order, key.Delay - min));
    }

    /// <summary>
    /// TimeLineCtrl.Resurrect: a revived unit re-enters at CalcDelay(20, spd) and sorts. The client
    /// gives the new entry the largest ID, so it lands after every equal delay; no normalisation.
    /// </summary>
    public void Resurrect(int order, int delay)
    {
        if (_slots.Any(slot => slot.Order == order)) return;
        var insert = _slots.FindLastIndex(slot => slot.Delay <= delay) + 1;
        _slots.Insert(insert, new Slot(order, delay));
    }

    /// <summary>The live queue for a battle snapshot: order and remaining delay, front first.</summary>
    internal IReadOnlyList<(int Order, int Delay)> SnapshotSlots() =>
        _slots.Select(slot => (slot.Order, slot.Delay)).ToList();

    /// <summary>Puts a snapshot's queue back. The caller has already rebuilt the cast and units.</summary>
    internal void RestoreSlots(IEnumerable<(int Order, int Delay)> slots)
    {
        _slots.Clear();
        _slots.AddRange(slots.Select(slot => new Slot(slot.Order, slot.Delay)));
    }

    /// <summary>The timeline_infos payload 218/226/StartBattle carry.</summary>
    public string ToJson()
    {
        var infos = new Dictionary<int, object>();
        for (var i = 0; i < _slots.Count; i++)
        {
            infos[_slots[i].Order] = new { order = _slots[i].Order, id = i + 1, delay = _slots[i].Delay };
        }
        return JsonSerializer.Serialize(new { timeline_infos = infos });
    }
}

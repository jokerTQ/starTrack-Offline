namespace StarTrack.Server.Game;

/// <summary>Where a fight stands relative to the client's beat hand-shake.</summary>
public enum BattlePhase
{
    /// <summary>StartBattle sent, the client has not asked for the opening skill yet.</summary>
    Opening,
    /// <summary>The opening skill ran; the next 109 opens a beat.</summary>
    AwaitingTurnStart,
    /// <summary>109 answered with 211; the client is choosing or the action is being performed.</summary>
    AwaitingAction,
    /// <summary>The action resolved; the next 109 opens the following beat.</summary>
    AwaitingNextBeat,
    /// <summary>202 sent; the result panel is waiting for 107/204/102.</summary>
    Finished,
}

/// <summary>
/// The mutable half of one battle, versioned so a later persistence batch can store it as JSON.
/// Everything a resumed script cannot rebuild from the cast and the account's save lives here:
/// unit pools/positions, timeline delays, the rolled AT window and the status pool's tick counters.
/// </summary>
public sealed class BattleSnapshot
{
    public int Version { get; init; } = 1;
    public BattlePhase Phase { get; init; }
    /// <summary>The 211 reply already sent for <see cref="BattlePhase.AwaitingAction"/>.</summary>
    public string? PendingTurnStartJson { get; init; }

    public bool Started { get; init; }
    public bool Victory { get; init; }
    public bool Defeat { get; init; }
    public bool Finished { get; init; }
    public bool Sbreaking { get; init; }
    public bool TutorialPushed { get; init; }

    public int? AtBonusRestored { get; init; }
    public int? SbreakSpeller { get; init; }
    public bool AurasReady { get; init; }

    /// <summary>The xorshift states behind the formula and hit streams, when a live fight owns them.</summary>
    public ulong? MainRandomState { get; init; }
    public ulong? HitRandomState { get; init; }

    public List<UnitSnapshot> Units { get; init; } = [];
    public List<TimelineSlotSnapshot> Timeline { get; init; } = [];
    public AtBonusSnapshot AtBonus { get; init; } = new();
    public List<StatusPoolSnapshot> Statuses { get; init; } = [];
    public List<WrittenSnapshot> Written { get; init; } = [];
    public List<AuraSnapshot> Auras { get; init; } = [];
    public List<int> AuraStatusIds { get; init; } = [];
    public List<MqCountSnapshot> MqCounts { get; init; } = [];
    public Dictionary<int, int> SepithBonus { get; init; } = [];
}

public sealed record UnitSnapshot(
    int Order, int RoleId, bool Enemy, int Hp, int Ep, int Cp, bool Fell, int Beat,
    bool TurnClosed, bool TurnStarted, bool NextCritical, bool TurnGuarded,
    bool NextInstantDeath, int PinchInstantDeathChance,
    int? Chant, int[]? ChantTargets, int? ChantX, int? ChantY, int X, int Y);

public sealed record TimelineSlotSnapshot(int Order, int Delay);

public sealed class AtBonusSnapshot
{
    public int[] SeedIds { get; init; } = [];
    public int[] WindowIds { get; init; } = [];
    public int? PreviousId { get; init; }
    public int TurnSlots { get; init; }
    public bool AllowDeath { get; init; } = true;
    public ulong? RandomState { get; init; }
    /// <summary>An authored at_bonus pool; empty means the server's weighted default.</summary>
    public int[] PoolIds { get; init; } = [];
}

public sealed record StatusPoolSnapshot(int Order, string Uid, List<StatusEntrySnapshot> Entries);

public sealed record StatusEntrySnapshot(
    int Id, int Case, int[] Params, int Flags, int TickCounter,
    int? SourceOrder, AttrEffectSnapshot? Attr, bool Sticky = false,
    int EventCounter = 0, int EventCounterCap = 0, bool EventCounterVisible = false);

public sealed record AttrEffectSnapshot(string Attribute, bool Add, int TypeAt, int ValueAt);

public sealed record WrittenSnapshot(int Order, string Attribute, int Value);

public sealed record AuraSnapshot(int Order, bool Active);

public sealed record MqCountSnapshot(int Order, int Key, int Count);

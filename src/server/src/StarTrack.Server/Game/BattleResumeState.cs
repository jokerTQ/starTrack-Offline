namespace StarTrack.Server.Game;

/// <summary>
/// The opening-only battle resume record batch 0 keeps in memory.
///
/// The official client already owns the resume protocol: 214 carries RoleData + BattleInput +
/// BattleInfo, the general sync's checkpoint 17 routes login to the exploration scene, and the
/// exploration reconnect flag makes the client ask for 144 once the district is up. This record is
/// what lets the server answer that 144 with the opening state of the fight the player left.
///
/// It is deliberately limited to the opening: the first 109 clears it. Per-action snapshots are the
/// next batch, and keeping this window short means a reconnect can never rewind an action the
/// server already resolved.
/// </summary>
public sealed record BattleResumeState
{
    /// <summary>How long an abandoned opening stays resumable. Chosen with the 24h plan.</summary>
    public static readonly TimeSpan ResumableFor = TimeSpan.FromHours(24);

    /// <summary>The story row that handed the client the board, so 107 can settle the same fight.</summary>
    public required GameSession.BattleHandoff Handoff { get; init; }

    /// <summary>The exact BattleInput the first session sent with 201.</summary>
    public required string InputJson { get; init; }

    /// <summary>
    /// DataSegment&lt;List&lt;RoleData&gt;&gt; body: the party and the enemies as one flat list,
    /// players first. The opening has full HP, so this is also the state 214 restores.
    /// </summary>
    public required string RoleJson { get; init; }

    /// <summary>
    /// The AT window seed the first session rolled. Rebuilding the script with this seed keeps the
    /// timeline and the AT strip identical; a fresh random window would show a different strip.
    /// </summary>
    public required int[] AtBonusSeedIds { get; init; }

    /// <summary>
    /// The action-level state. Batch 0 records have none (opening only); a record with a snapshot is
    /// restored onto a freshly started script before 214 is built.
    /// </summary>
    public BattleSnapshot? Snapshot { get; init; }

    public BattlePhase Phase { get; init; } = BattlePhase.Opening;

    /// <summary>The training stage, or 0 for a story fight.</summary>
    public int TrainingId { get; init; }

    /// <summary>连续接战's wave cursor and falls banked from earlier waves, so a resumed run continues the same wave.</summary>
    public int ActivityWaveIndex { get; init; }
    public int ActivityFallen { get; init; }

    /// <summary>The first-clear quest a training victory still owes its 107.</summary>
    public int PendingTrainingQuest { get; init; }

    /// <summary>The 211 reply already sent for <see cref="BattlePhase.AwaitingAction"/>.</summary>
    public string? PendingTurnStartJson { get; init; }

    /// <summary>The 202 payload (win flag, reward object, attack infos) once the fight finished.</summary>
    public string[]? EndBattleJson { get; init; }

    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    public bool Expired(DateTime utcNow) => utcNow - CreatedAtUtc > ResumableFor;
}

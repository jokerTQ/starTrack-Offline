namespace StarTrack.Server.Game;

/// <summary>
/// 地城探索 ledger: one record per <c>dgn_section_info</c> the account has entered.
///
/// The client's section list (<c>262</c>) is rebuilt from <see cref="PlayerProgress.Dungeon"/> on every
/// request, and the 远征 permit gate (<see cref="GameSession.Expedition"/>) reads the same records:
/// a section's first S rank is what opens a difficulty tier of expedition permits.
/// </summary>
public sealed class DungeonProgress
{
    /// <summary>Keyed by the <c>dgn_section_info</c> row id; a section never entered has no entry.</summary>
    public Dictionary<int, DungeonSectionRecord> Sections { get; set; } = new();
}

/// <summary>
/// What one dungeon section remembers, in the client's own InstanceListData vocabulary:
/// <c>Clear</c> = flag 9, <c>Score</c> = flag 11 ("S"/"A"/"B"/"C"/"D", best ever),
/// <c>BestScore</c> = the underlying score the rank came from.
/// </summary>
public sealed class DungeonSectionRecord
{
    public bool Clear { get; set; }
    public string Score { get; set; } = "";
    public int BestScore { get; set; }
    public int ClearCount { get; set; }
}
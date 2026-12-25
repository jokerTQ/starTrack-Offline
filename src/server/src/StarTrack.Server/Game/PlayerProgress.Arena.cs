namespace StarTrack.Server.Game;

/// <summary>
/// 武斗大会's persisted ledger. One blob on <see cref="PlayerProgress.Arena"/> so the whole mode
/// (season, daily attempts, team, opponent list, history, shop limits) round-trips as one JSON column.
/// </summary>
public sealed class ArenaProgress
{
    /// <summary>The season key (reset Thursday's local date, yyyy-MM-dd); "" = never opened.</summary>
    public string Week { get; set; } = "";

    /// <summary>True once the account pressed 参赛 (528) this season; drives honorScore &gt; 0.</summary>
    public bool Entered { get; set; }

    /// <summary>0-based rank among the ladder; the panel prints rank + 1.</summary>
    public int Rank { get; set; }
    public int Score { get; set; }
    public int LastRank { get; set; }
    public int LastScore { get; set; }

    /// <summary>Medals the last rollover paid for the previous season (0 = none).</summary>
    public int LastReward { get; set; }

    public int WonSelf { get; set; }
    public int LostSelf { get; set; }
    public int WonDefense { get; set; }
    public int LostDefense { get; set; }

    /// <summary>The 06:00 daily cycle key the daily counters below belong to.</summary>
    public string Day { get; set; } = "";
    public int FreeBattlesLeft { get; set; }
    public int WinsToday { get; set; }
    public int BattlesToday { get; set; }
    /// <summary>How many BC retries today's player already bought (index into the paid ladder).</summary>
    public int PaidBattlesBought { get; set; }

    /// <summary>BP for refreshing the opponent list, and the epoch of the last BP tick.</summary>
    public int Bp { get; set; }
    public long BpAt { get; set; }

    /// <summary>Refresh counter this week; seeds the opponent offset nudge and the shop version salt.</summary>
    public int RefreshCount { get; set; }

    /// <summary>The 武斗编队: own instance pids in slot order 1..4.</summary>
    public List<int> Team { get; set; } = [];
    public int TeamPower { get; set; }

    public List<ArenaOpponent> Opponents { get; set; } = [];
    public List<ArenaRecord> Records { get; set; } = [];

    /// <summary>Reward blocks already claimed this season, keyed "page:lower".</summary>
    public List<string> Claimed { get; set; } = [];

    /// <summary>The 武斗商店 shelf limits for this week; rebuilt when the week changes.</summary>
    public List<ArenaShopRow> Shop { get; set; } = [];

    // 图鉴·战绩 slots 12-14 (武術大会試合 / 武術大会勝利 / 最高排名). Lifetime, never rolled by the
    // weekly season reset: the journal is the account's whole history, not this season's.
    /// <summary>Every settled arena battle (win, loss or retreat).</summary>
    public int TotalBattles { get; set; }

    /// <summary>Settled arena wins.</summary>
    public int TotalWins { get; set; }

    /// <summary>Best (lowest) 1-based ladder rank ever held while entered; 0 = never entered.</summary>
    public int BestRank { get; set; }
}

/// <summary>One name on the opponent list (also the snapshot a history row keeps).</summary>
public sealed class ArenaOpponent
{
    public string Uid { get; set; } = "";
    public string Name { get; set; } = "";
    public int Level { get; set; }
    public int Power { get; set; }
    public int Rank { get; set; }
    public int Score { get; set; }

    /// <summary>
    /// 0 untouched; &gt; 0 defeated (the client hides the battle button); -1 / -2 lost once/twice and
    /// still rematchable; -3 locked until the list refreshes (client hides at &lt; -2).
    /// </summary>
    public int WinCnt { get; set; }

    /// <summary>The four design role ids of the opponent's team.</summary>
    public List<int> Roles { get; set; } = [];
}

/// <summary>One row of 战绩 (history).</summary>
public sealed class ArenaRecord
{
    /// <summary>1 = win, 0 = loss (the client's FightRecord.result).</summary>
    public int Result { get; set; }
    public int Delta { get; set; }
    public int ScoreAfter { get; set; }
    public bool Retreat { get; set; }
    public int At { get; set; }
    public ArenaOpponent Opponent { get; set; } = new();
    public int MyPower { get; set; }
    public List<int> MyRoles { get; set; } = [];
    public List<int> MyPids { get; set; } = [];
    public string MyUid { get; set; } = "";
    public string MyName { get; set; } = "";
    public int MyLevel { get; set; }
}

/// <summary>One row of the 武斗商店 shelf with its remaining weekly limit.</summary>
public sealed class ArenaShopRow
{
    public int Band { get; set; }
    public int Index { get; set; }
    public int Item { get; set; }
    public int Count { get; set; }
    public int Cost { get; set; }
    public int CostId { get; set; }
    public int Limit { get; set; }
}
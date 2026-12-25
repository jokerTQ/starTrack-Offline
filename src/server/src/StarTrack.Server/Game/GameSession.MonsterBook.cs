using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 图鉴: which monsters the account has met, which ones it has analyzed, and what it has done to
/// them.
///
/// Three requests, all fired by the login sync. <c>ServerRpc.PlayerMonsterBookServerCmd</c> only
/// ever gets 256 (已遇表), 257 (观察表) and 258 (战绩), and the enum has no fourth member
/// (MonsterBookRpcServerCmd.cs), so there is no way for a press to add a watch or a kill. The
/// battle channel is what writes both: a fight's enemies go into the meet map, and the analyze
/// skill (StatusCase.Observe, 1285) puts its target into the watch map. The pushes below are then
/// the only way the journal learns anything mid-session.
///
/// The three payloads are three different shapes, all read positionally:
///
///   512/513 want <c>{"data":{…}}</c> plus a segment count in intargs[0], and both handlers keep
///       appending string buckets until that count reads 1 (PlayerMonsterBook.cs:116-168). One message
///       with intargs[0] = 1 is the whole segment, which is what these maps fit into.
///   514/515 are bare int pairs [id, level] / [id] and index intargs[0]/[1] without checking, so a
///       short push would throw inside dispatch.
///   516/517 are a bare JSON array of exactly 15 ints; a list of any other length is dropped in silence
///       (CombatRecordData.cs:75-122), so the slots are placed by name rather than counted.
/// </summary>
public sealed partial class GameSession
{
    private const uint MeetListReq = 256;
    private const uint WatchListReq = 257;
    private const uint CombatInfoReq = 258;
    private const uint MeetListReply = 512;
    private const uint WatchListReply = 513;
    private const uint MeetChanged = 514;
    private const uint WatchChanged = 515;
    private const uint CombatAllReply = 516;
    private const uint CombatPartReply = 517;

    /// <summary>
    /// CombatRecordData's 15 slots, in its own order:
    /// 0 累積戦闘回数, 1 一般戦闘回数, 2 強行突破, 3 戦闘勝利, 4 ダンジョン攻略, 5 ボス撃破,
    /// 6 奇襲攻撃, 7 先制攻撃, 8 奇襲被害, 9 S-Break発動, 10 回避反撃, 11 アーツ解除,
    /// 12 武術大会試合, 13 武術大会勝利, 14 最高排名.
    /// </summary>
    private const int CombatSlots = 15;
    private const int TotalCombatTimes = 0;
    private const int CommonCombatTimes = 1;
    private const int VictoryTimes = 3;
    private const int SBreakTimes = 9;
    private const int ArenaTimes = 12;
    private const int ArenaWins = 13;
    private const int ArenaHighRank = 14;

    public IReadOnlyList<SyncChannels.Reply> HandleMonsterBookRequest(RpcMessage rpc) => rpc.Cmd() switch
    {
        // The segment header is the count of messages that follow, and the reader only ever compares it
        // against 1, so a map this small ships as one segment that names itself as the last.
        MeetListReq => [BookList(MeetListReply, MeetListJson())],
        WatchListReq => [BookList(WatchListReply, WatchListJson())],
        CombatInfoReq => [new SyncChannels.Reply(
            RpcChannels.S2C_PlayerMonsterBook, CombatAllReply, Json: [CombatRecordJson()])],
        _ => [],
    };

    /// <summary>
    /// Marks the enemies a board just put on the field as 已遇, counts the battle in 战绩, and pushes
    /// the deltas.
    ///
    /// The ids are BattleInput's own <c>mob_ids</c>, which is the whole reason this can be recorded here
    /// rather than guessed: the journal resolves a page off the role table with the same call the battle
    /// uses to build the enemy side, so the id needs no translation (UIMonsterRecord.cs:63-64 against
    /// PlayerBattle.cs:1473-1483). 1,283 of the 图鉴's pages are monster rows, and only the 134 whose
    /// Param1 is 1 open from a meet alone and count toward the 记录数 (UIMonsterRecord.cs:66-73,
    /// PlayerMonsterBook.cs:370-384) -- the other 1,149 want a watch, which the analyze skill now
    /// writes.
    ///
    /// The meet value is the encounter count, which is what the client's <c>MonsterBookMeetData</c>
    /// holds; the 514 handler adds to <c>recordNumber</c> only when its map does not already hold the
    /// key (PlayerMonsterBook.cs:176-180), so re-pushing a higher count is safe. Counted when the
    /// board is handed over rather than when it settles, because composing the enemy side is the event
    /// the server can name: an account that loads a board and quits has still met what stands on it.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> RecordEncounters(IEnumerable<int> mobIds)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            _progress.CombatTimes++;
            _progress.CombatCommon++;
            replies.Add(CombatPush(TotalCombatTimes, CommonCombatTimes));
            foreach (var mobId in mobIds.Distinct().OrderBy(id => id))
            {
                if (mobId <= 0) continue;
                _progress.MonsterBookMeet[mobId] = _progress.MonsterBookMeet.GetValueOrDefault(mobId) + 1;
                replies.Add(MeetPush(mobId, _progress.MonsterBookMeet[mobId]));
            }
            return replies;
        }
    }

    /// <summary>
    /// The 观察 table's writer: the analyze skill (StatusCase.Observe) calls this for its target.
    /// PlayerMonsterBook.IsWatched keys on the role id -- UIMonsterRecord.SetRecord passes the
    /// booktabs Param (the role id) and BattleUnit.Property.Data.id is the design role id -- and the
    /// first write answers with the 515 push that makes the battle watch panel reveal its cards.
    /// </summary>
    internal SyncChannels.Reply? WatchMonster(int roleId)
    {
        lock (_progress)
        {
            if (roleId <= 0 || _progress.MonsterBookWatch.ContainsKey(roleId)) return null;
            _progress.MonsterBookWatch[roleId] = true;
            return new SyncChannels.Reply(RpcChannels.S2C_PlayerMonsterBook, WatchChanged,
                IntArgs: [(uint)roleId]);
        }
    }

    /// <summary>
    /// Counts a settled win and pushes the 战绩 delta, so an open journal updates without a relog.
    /// 累積/一般 already moved when the board was handed over; a win only adds 戦闘勝利.
    /// </summary>
    private void RecordBattleWin(List<SyncChannels.Reply> replies, int enemies)
    {
        _progress.CombatVictories++;
        // The carnival's 打倒N名敌人 counts the enemy half of the cast the board was staffed from,
        // the same ids CreditKills booked. A win is the only kill event this replay emits (#32).
        CarnivalTables.Credit(_progress, CarnivalTables.Counter.EnemiesDefeated, enemies);
        replies.Add(CombatPush(VictoryTimes));
    }

    /// <summary>
    /// The 战绩 counter the battle engine reports through OpeningBattleScript.CombatStat: slot 9 is
    /// S-Break発動. Returns the 517 delta so it can ride the same batch as the action.
    /// </summary>
    internal SyncChannels.Reply? RecordCombatStat(int slot)
    {
        lock (_progress)
        {
            switch (slot)
            {
                case SBreakTimes: _progress.CombatSBreaks++; break;
                default: return null;
            }
            return CombatPush(slot);
        }
    }

    private static SyncChannels.Reply MeetPush(int mobId, int meet) =>
        new(RpcChannels.S2C_PlayerMonsterBook, MeetChanged, IntArgs: [(uint)mobId, (uint)meet]);

    private static SyncChannels.Reply CombatPush(params int[] slots)
    {
        var delta = new int[CombatSlots];
        foreach (var slot in slots) delta[slot] = 1;
        return new SyncChannels.Reply(RpcChannels.S2C_PlayerMonsterBook, CombatPartReply,
            Json: [JsonSerializer.Serialize(delta)]);
    }

    /// <summary>
    /// 战绩 deltas 12/13/14 (武術大会試合 / 武術大会勝利 / 最高排名): the client adds the first two
    /// and overwrites the third when non-zero (CombatRecordData.AddData). <paramref name="bestRank"/>
    /// is the 1-based best rank carried only on the push that lowered it.
    /// </summary>
    private static SyncChannels.Reply ArenaCombatPush(int times, int wins, int bestRank)
    {
        var delta = new int[CombatSlots];
        delta[ArenaTimes] = times;
        delta[ArenaWins] = wins;
        delta[ArenaHighRank] = bestRank;
        return new SyncChannels.Reply(RpcChannels.S2C_PlayerMonsterBook, CombatPartReply,
            Json: [JsonSerializer.Serialize(delta)]);
    }

    private static SyncChannels.Reply BookList(uint cmd, string data) =>
        new(RpcChannels.S2C_PlayerMonsterBook, cmd, IntArgs: [1], Json: [data]);

    /// <summary>LuaTableConverter reads the map as a JSON object keyed by the id, so the keys are strings.</summary>
    private string MeetListJson() =>
        """{"data":{""" + string.Join(",", _progress.MonsterBookMeet.OrderBy(pair => pair.Key)
            .Select(pair => $"\"{pair.Key}\":{pair.Value}")) + "}}";

    private string WatchListJson() =>
        """{"data":{""" + string.Join(",", _progress.MonsterBookWatch.Keys.Order()
            .Select(id => $"\"{id}\":true")) + "}}";

    private string CombatRecordJson()
    {
        var counters = new int[CombatSlots];
        counters[TotalCombatTimes] = _progress.CombatTimes;
        counters[CommonCombatTimes] = _progress.CombatCommon;
        counters[VictoryTimes] = _progress.CombatVictories;
        counters[SBreakTimes] = _progress.CombatSBreaks;
        // 武斗大会: lifetime across seasons, the same ledger the 517 delta pushes read.
        counters[ArenaTimes] = _progress.Arena.TotalBattles;
        counters[ArenaWins] = _progress.Arena.TotalWins;
        counters[ArenaHighRank] = _progress.Arena.BestRank;
        return JsonSerializer.Serialize(counters);
    }
}

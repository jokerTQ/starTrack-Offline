using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using StarTrack.Server.Persistence;

namespace StarTrack.Server.Game;

/// <summary>Mutable player progress shared by connections for one account.</summary>
public sealed class PlayerProgress
{
    public sealed class QuestProgress(int id)
    {
        public int Id { get; } = id;
        // QuestStatus: Pending=3, Completed=4.
        public int Status { get; set; }
        public int CompletedStep { get; set; }
        public int PendingStep { get; set; }

        /// <summary>
        /// Kills credited to the live pending step, mob role id -> count. QuestPendingStepData's
        /// killed_mobs map, so it belongs to one step and is dropped when that step ends: the client
        /// never accumulates it itself, it only reads what the server pushes with UpdateStep.
        /// </summary>
        public Dictionary<int, int> KilledMobs { get; } = new();
    }

    /// <summary>
    /// One login bonus group's claim record. The reward of every claimed day is a mail, so the only
    /// state a group needs is how far it has walked and when it last claimed.
    /// </summary>
    public sealed class LoginBonusProgress(int group)
    {
        public int Group { get; } = group;

        /// <summary>Days already claimed; the next claim pays day <c>DaysClaimed + 1</c>.</summary>
        public int DaysClaimed { get; set; }

        /// <summary>Local date of the last claim, "yyyy-MM-dd": one claim per calendar day.</summary>
        public string? LastClaimDate { get; set; }
    }

    /// <summary>
    /// One mail in the account's mailbox. FormatId is the design mail row the client renders (sender,
    /// subject and content come from its local tables for type 1), and GiftBoxId is what receiving it
    /// pays out. Read means the attachment was taken, which is also what makes a second receive a
    /// no-op; the client never tells the server that a mail was merely opened.
    /// </summary>
    public sealed class MailEntry(string uid, int mailId, int giftBoxId, long timestamp)
    {
        public string Uid { get; } = uid;
        public int MailId { get; } = mailId;
        public int GiftBoxId { get; } = giftBoxId;
        public long Timestamp { get; } = timestamp;
        public bool Read { get; set; }
    }

    /// <summary>
    /// One character's导力器, in the shape Orbment itself holds: a layout id, a rank per socket and a
    /// bag cell per filled socket. The keys are the client's socket numbers, 1..6, and the master rides
    /// on the cell in <see cref="MasterQuartzSid"/>.
    /// </summary>
    public sealed class OrbmentProgress(int roleId)
    {
        public int RoleId { get; } = roleId;
        public int LayoutId { get; set; }

        /// <summary>A socket missing here is locked; GetSlotRank reads 0 for it.</summary>
        public Dictionary<int, int> SlotRanks { get; } = new();

        /// <summary>Bag cell in the master socket, 0 when it is empty.</summary>
        public int MasterQuartzSid { get; set; }

        /// <summary>Socket -> bag cell. Both halves of a filled socket move together.</summary>
        public Dictionary<int, int> SlotQuartzSids { get; } = new();

        public int? SocketOf(int sid)
        {
            if (MasterQuartzSid == sid && sid != 0) return MasterSocket;
            foreach (var (slot, cellSid) in SlotQuartzSids)
                if (cellSid == sid) return slot;
            return null;
        }

        public int SidOf(int socket) =>
            socket == MasterSocket ? MasterQuartzSid : SlotQuartzSids.GetValueOrDefault(socket);

        public void SetSocket(int socket, int sid)
        {
            if (socket == MasterSocket) MasterQuartzSid = sid;
            else SlotQuartzSids[socket] = sid;
        }

        public void ClearSocket(int socket)
        {
            if (socket == MasterSocket) MasterQuartzSid = 0;
            else SlotQuartzSids.Remove(socket);
        }

        /// <summary>Orbment.GetSlotRank: a socket missing from the map was never unlocked.</summary>
        public int SlotRank(int socket) => SlotRanks.GetValueOrDefault(socket);

        public bool IsLocked(int socket) => SlotRank(socket) <= 0;

        private const int MasterSocket = 0;
    }

    /// <summary>
    /// One character's 装备. RoleData carries the client-side copy in three fields this mirrors: the
    /// innate weapon and armor ids from its role row (with their upgrade levels), and one worn
    /// EquipmentItem per slot. The two are separate systems on the client: equipment[0..1] are
    /// equipment ids upgraded by command 35, while equipment_item values are *item* ids from bag 2.
    /// </summary>
    public sealed class RoleEquipment(int roleId)
    {
        public int RoleId { get; } = roleId;

        /// <summary>EquipmentType index: 0 weapon, 1 armor. Values are R_DesignEquipmentRow ids.</summary>
        public int[] Innate { get; } = new int[EquipmentTables.TypeCount];
        public int[] Levels { get; } = new int[EquipmentTables.TypeCount];

        /// <summary>EquipmentItemType (1..4) -> worn item. A missing slot is empty.</summary>
        public Dictionary<int, WornEquipment> Worn { get; } = new();

        public int InnateId(int type) => type is >= 0 and < EquipmentTables.TypeCount ? Innate[type] : 0;

        public int InnateLevel(int type) =>
            type is >= 0 and < EquipmentTables.TypeCount ? Levels[type] : 0;

        public void SetInnate(int type, int equipmentId, int level)
        {
            if (type is < 0 or >= EquipmentTables.TypeCount) return;
            Innate[type] = equipmentId;
            Levels[type] = level;
        }
    }

    /// <summary>
    /// One item worn in a role's four slots. The item id is the bag identity, while level, xp and
    /// equipped times live here because the client never mutates them itself: the upgrade and wear
    /// replies only fire events, and the numbers arrive in the next role push.
    /// </summary>
    public sealed class WornEquipment(int itemId, string uid, int level, int xp, int equippedTimes)
    {
        public int ItemId { get; set; } = itemId;
        public string Uid { get; set; } = uid;

        /// <summary>EnhancedItem level as an offset from lv_min; EquipmentItem.GetAttrs reads it.</summary>
        public int Level { get; set; } = level;

        /// <summary>Experience inside the current level, 0 before the first 工房 upgrade.</summary>
        public int Xp { get; set; } = xp;

        /// <summary>Remaining free wears; -1 is the UI's infinity.</summary>
        public int EquippedTimes { get; set; } = equippedTimes;
    }

    /// <summary>
    /// The workshop level and experience of a bag identity. The bag serves one cell per item id, so
    /// every copy of that id shares this state, in the same way it already shares a wear count.
    /// </summary>
    public sealed class ItemEnhancement(int level, int xp)
    {
        public int Level { get; set; } = level;
        public int Xp { get; set; } = xp;
    }

    /// <summary>
    /// One quartz in the bag. A cell outlives its socket: inserting moves it into the socket bag and
    /// removing moves it back, and a sale tombstones it with item 0 so the next backpack push can erase
    /// the slot, because Orbment holds the sid and a dangling reference reads as a null quartz the
    /// socket editor then dereferences.
    /// </summary>
    public sealed class QuartzCell(int sid, int itemId, int bag)
    {
        public int Sid { get; } = sid;
        public int ItemId { get; set; } = itemId;

        /// <summary>Client bag: 8 while socketed, 3 (storage) while loose.</summary>
        public int Bag { get; set; } = bag;

        /// <summary>
        /// The bag the client was last told about, 0 when it has never seen the cell. PlayerBackpack only
        /// drops a cell from its lists when a push names that slot with item 0, so a move has to emit the
        /// leaving bag as well as the arriving one. Not saved: a fresh login answers the full backpack
        /// sync, which rebuilds every bag from scratch.
        /// </summary>
        public int PushedBag { get; set; }
    }

    /// <summary>
    /// One character's level track, in the two numbers the Level frame carries. The level is also what
    /// SetRoleGrow composes its stats at, so the panel and the battle can never disagree about it.
    /// </summary>
    public sealed class RoleGrowth(int roleId, int level, int xp)
    {
        public int RoleId { get; } = roleId;
        public int Level { get; set; } = level;
        public int Xp { get; set; } = xp;
    }

    /// <summary>
    /// One guild facility, in the two numbers the sync frame carries per group plus whether the tech
    /// is currently turned on. Level 0 is the locked card 车间 shows as a silhouette: the client only
    /// raises those when the guild itself levels up, so the server has to hold the opened state or a
    /// reconnect would re-lock techs the player has already been using.
    /// </summary>
    public sealed class GuildBuildState(int level, int xp)
    {
        public int Level { get; set; } = level;

        /// <summary>Experience inside the current rung; the row's needXp is what ends it.</summary>
        public int Xp { get; set; } = xp;

        /// <summary>Set from the sync frame's key list, never from the build object itself.</summary>
        public bool Active { get; set; }
    }

    /// <summary>
    /// This account's view of its guild. The authoritative guild record (members, ranks, bulletin,
    /// ladder, active techs, titles) lives in <c>SocialStore</c> so every member account shares it;
    /// this save only keeps the membership projection mirrored back on each guild request plus the
    /// account's own daily donation quota.
    /// </summary>
    public sealed class GuildProgress
    {
        public bool HasGuild { get; set; }

        /// <summary>Stable per account; see <c>GameSession.GuildUidOf</c>.</summary>
        public string Uid { get; set; } = "";

        public string Name { get; set; } = "";
        public string AdText { get; set; } = "";
        public string QQ { get; set; } = "";
        public string Comment { get; set; } = "";
        public int Area { get; set; }

        /// <summary>Epoch seconds of the last bulletin edit, which 公会布告栏 prints as its date.</summary>
        public int EditTime { get; set; }

        public int UpdateTime { get; set; }

        /// <summary>Keyed by guild_level group: the guild itself at 1, then the 13 车间 techs.</summary>
        public Dictionary<int, GuildBuildState> Builds { get; } = new();

        /// <summary>Keyed by guild_build_equip group, split into the client's three tabs by the table.</summary>
        public Dictionary<int, GuildBuildState> Equip { get; } = new();

        /// <summary>rank_label 1..6, which the member list and the rank buttons both read.</summary>
        public Dictionary<int, string> RankLabels { get; } = new();

        /// <summary>Local date the quota below is measured against, "yyyy-MM-dd" like the sign-in.</summary>
        public string DonationDate { get; set; } = "";

        /// <summary>Batches donated today; the wire carries what is left, not what was spent.</summary>
        public int DonationsUsed { get; set; }

        /// <summary>GuildInfo.Level is <c>builds[1].level</c> on the client, so it is derived here too.</summary>
        public int Level => Builds.GetValueOrDefault(1)?.Level ?? 1;

        public int Xp => Builds.GetValueOrDefault(1)?.Xp ?? 0;

        /// <summary>Disband: back to the guild-less state the sync answers with a bare 0.</summary>
        public void Reset()
        {
            HasGuild = false;
            Uid = "";
            Name = "";
            AdText = "";
            QQ = "";
            Comment = "";
            Area = 0;
            EditTime = 0;
            UpdateTime = 0;
            Builds.Clear();
            Equip.Clear();
            RankLabels.Clear();
            DonationDate = "";
            DonationsUsed = 0;
        }
    }

    /// <summary>
    /// One cabin the account owns. The slot is the dictionary key rather than a field, because moving
    /// a cabin rewrites exactly that key and the client re-keys its own two maps from the reply.
    /// </summary>
    public sealed class AirshipCabin(int cabinId, int level, int expireStamp)
    {
        /// <summary><c>R_DesignCabinRow</c> id; an upgrade walks the family's own ladder.</summary>
        public int CabinId { get; set; } = cabinId;

        /// <summary>The client writes this from the upgrade reply and reads it nowhere, but it is
        /// still part of the cabin's wire shape, so it is stored rather than invented per sync.</summary>
        public int Level { get; set; } = level;

        /// <summary>Epoch seconds a timed cabin runs out at; 0 means the family has no life timer.</summary>
        public int ExpireStamp { get; set; } = expireStamp;

        /// <summary>Role pids assigned to this cabin. The client keys its crew_list by uid string.</summary>
        public HashSet<int> Crew { get; } = [];

        /// <summary>Unlocked cabin_technology row ids.</summary>
        public HashSet<int> Techs { get; } = [];

        /// <summary>
        /// Produce lines keyed by the client's 1-based line index. A line exists from the moment
        /// production starts until it is harvested or cancelled; <see cref="AirshipProduceLine.FinishStamp"/>
        /// is the only clock, so a restart or a panel reopened hours later reads the same countdown.
        /// </summary>
        public Dictionary<int, AirshipProduceLine> ProduceLines { get; } = [];

        /// <summary>The one expedition this cabin's crew is out on, or null.</summary>
        public AirshipExpedition? Expedition { get; set; }
    }

    /// <summary>
    /// A dispatched 远征. The client's <c>Expedition</c> object carries the same four wire values;
    /// the finish stamp and the paid toggles stay server-side so a restart still knows when the team
    /// returns and which luck bonuses were bought.
    /// </summary>
    public sealed class AirshipExpedition(
        int expeditionId, int finishStamp, int levelValue, int luckValue,
        HashSet<int> members, bool usedMira, bool usedItem, int rate = -1)
    {
        public int ExpeditionId { get; } = expeditionId;
        public int FinishStamp { get; set; } = finishStamp;
        public int LevelValue { get; } = levelValue;
        public int LuckValue { get; } = luckValue;
        public HashSet<int> Members { get; } = members;
        public bool UsedMira { get; } = usedMira;
        public bool UsedItem { get; } = usedItem;

        /// <summary>达成率 captured at dispatch; an old save without it recomputes at claim time.</summary>
        public int Rate { get; } = rate;

        public int RemainingSeconds(int now) => Math.Max(0, FinishStamp - now);
    }

    public sealed class AirshipProduceLine(int recipeId, int totalSeconds, int finishStamp, int count)
    {
        /// <summary><c>cabin_recipe</c> row id, which is the first int of the client's line list.</summary>
        public int RecipeId { get; } = recipeId;

        /// <summary>Seconds the batch would take at start time; the client's progress bar total.</summary>
        public int TotalSeconds { get; } = totalSeconds;

        /// <summary>Epoch seconds the batch completes at.</summary>
        public int FinishStamp { get; set; } = finishStamp;

        /// <summary>Batches requested through the panel's stack counter.</summary>
        public int Count { get; } = count;

        public int RemainingSeconds(int now) => Math.Max(0, FinishStamp - now);
    }

    /// <summary>
    /// 飞艇与舱室: the one subsystem whose state the client does not own. The ship rank, which gates
    /// are open, and every cabin's slot, id and remaining life all arrive from the server, and the
    /// client only patches them from the reply of the action it just sent.
    /// </summary>
    public sealed class AirshipProgress
    {
        /// <summary>Current rung of the 100-row ship ladder; <c>LookupUpgradeData</c> must have it.</summary>
        public int ShipRank { get; set; }

        /// <summary>Gate slots 1..18 that have been bought open; the client counts them to pick the
        /// next one, so they are always a prefix of the ladder.</summary>
        public HashSet<int> UnlockedGates { get; } = [];

        /// <summary>Cabins mounted on the ship, keyed by gate slot.</summary>
        public Dictionary<int, AirshipCabin> ShipCabins { get; } = [];

        /// <summary>Cabins in the hold, keyed by the hold slot the client removes them by.</summary>
        public Dictionary<int, AirshipCabin> StorageCabins { get; } = [];

        /// <summary>
        /// <c>UICabinUtil.GetPlayerCabinOwnCount</c>: copies of the whole family, ship and hold
        /// together, which is what <c>have_limit</c> is measured against.
        /// </summary>
        public int CopiesOfOrigin(int originId) =>
            ShipCabins.Values.Concat(StorageCabins.Values)
                .Count(cabin => AirshipTables.CabinFor(cabin.CabinId)?.OriginId == originId);

        /// <summary>
        /// The first free hold slot. The client keys its storage map by whatever the reply names and
        /// never caps it, so the smallest positive number keeps a save compact and stable.
        /// </summary>
        public int NextStorageSlot()
        {
            var slot = 1;
            while (StorageCabins.ContainsKey(slot)) slot++;
            return slot;
        }
    }

    /// <summary>
    /// The 无限之塔 half of the account. Two things here are all the server really owns. The teams,
    /// because a group only reaches the 无限之塔 list when the sync names it: <c>CheckTowerOpen</c>
    /// answers "open" for a group <c>IsGroupOpend</c> knows -- which is <c>Teams.ContainsKey</c> -- and
    /// otherwise falls through to a cron date that ended in 2020 and returns "do not show this at all".
    /// And the key pool, because <c>PlayerEnergy.GetEnergy</c> reads 0 for an id it was never synced,
    /// so an unsynced 4096 looks exactly like an empty one.
    /// </summary>
    public sealed class TowerProgress
    {
        /// <summary>Group -> role uids, front slots first; <c>PlayerEndlessTower.Teams</c> in all but name.</summary>
        public Dictionary<int, List<string>> Teams { get; } = new();

        /// <summary>Group -> the eight deployment ints (four x,y pairs) the formation panel edits.</summary>
        public Dictionary<int, List<int>> Deployments { get; } = new();

        /// <summary>Keys left the last time the pool was spent or topped up -- what the accrual walks from.</summary>
        public int KeyCount { get; set; }

        /// <summary>Epoch seconds <see cref="KeyCount"/> was measured at; 0 until the first sync seeds it.</summary>
        public int KeyStamp { get; set; }

        /// <summary>
        /// The pool's first reading, once. The keys are an ordinary energy row, so an account that has
        /// never opened the tower still starts at <c>energy_default</c> rather than at nothing -- and
        /// the stamp has to be written in the same breath, because the accrual is measured from it and
        /// an unstamped pool would read the whole epoch since 1970 as refill time.
        /// </summary>
        public void EnsureSeeded(int energyDefault, int now)
        {
            if (KeyStamp != 0) return;
            KeyCount = energyDefault;
            KeyStamp = now;
        }
    }

    /// <summary>
    /// 挑战: the account's side of the damage race. The panel reads all of it from the sync -- the
    /// remaining free attempts, the best and cumulative damage, and how many daily rewards are
    /// waiting -- and the server is the only place any of it can live.
    ///
    /// <see cref="BattlesLeft"/> is the wire's <c>battleCnt</c>, which the panel prints as
    /// <c>{0}/3</c> and treats as "free attempts remaining": at 0 its battle button offers a paid
    /// attempt instead. <see cref="Day"/> is the local 06:00 cycle key those attempts were last
    /// rolled over on, so a sync after 06:00 restores the daily ledger without a scheduler.
    /// </summary>
    public sealed class ChallengeProgress
    {
        public const int DailyBattles = 3;

        /// <summary>Best single-battle damage today; the ranking's <c>hs</c> column and the panel's 成绩.</summary>
        public int HighScore { get; set; }

        /// <summary>Damage dealt today, which the share-reward list compares against.</summary>
        public int TotalDamage { get; set; }

        /// <summary>Daily rewards waiting to be claimed; 0 keeps the panel's reward button disabled.</summary>
        public int RewardsGot { get; set; }

        /// <summary>Free attempts left today; the wire's <c>battleCnt</c>.</summary>
        public int BattlesLeft { get; set; } = DailyBattles;

        /// <summary>Paid attempts already bought today, indexing the schedule's BC ladder.</summary>
        public int PaidCount { get; set; }

        /// <summary>Damage the guild's members dealt today; the wire's <c>guildTotal</c>.</summary>
        public int GuildTotal { get; set; }

        /// <summary>Highest 世界目标 lower bound already claimed today, 0 before the first claim.</summary>
        public int ClaimedWorldLower { get; set; }

        /// <summary>Highest 公会目标 lower bound already claimed today, 0 before the first claim.</summary>
        public int ClaimedGuildLower { get; set; }

        /// <summary>Local 06:00 cycle key the ledger above belongs to; empty before the first sync.</summary>
        public string Day { get; set; } = "";

        /// <summary>Roll the daily ledger over when the 06:00 cycle changed; idempotent otherwise.</summary>
        public void EnsureDay(string today)
        {
            if (Day == today) return;
            Day = today;
            BattlesLeft = DailyBattles;
            PaidCount = 0;
            HighScore = 0;
            TotalDamage = 0;
            GuildTotal = 0;
            RewardsGot = 0;
            ClaimedWorldLower = 0;
            ClaimedGuildLower = 0;
        }
    }

    /// <summary>
    /// One <c>progressive_data</c> row's account-side half. The client ships the sequence itself and
    /// only asks how far along the account is, then reads <c>GetData(id).Count</c> as the index for its
    /// next price -- so a row that is absent from the sync is not "no progress" but null, which the
    /// tower panel papers over with <c>?? 0</c> and other callers would throw on.
    /// </summary>
    public sealed class ProgressiveCounter(int count, int lastUpdate)
    {
        public int Count { get; set; } = count;

        /// <summary>Epoch seconds of the last step, which is the wire's <c>last_update</c>.</summary>
        public int LastUpdate { get; set; } = lastUpdate;
    }

    /// <summary>
    /// One notification in the notifier panel. Id is an R_DesignNotificationRow id the client renders
    /// its text and icon from, Time is only used to sort the list newest-first and Read drops the
    /// unread dot. A removed row is gone rather than tombstoned, because the client's own dictionary
    /// has no placeholder to keep.
    /// </summary>
    public sealed class NotificationEntry(int id, int time)
    {
        public int Id { get; } = id;
        public int Time { get; set; } = time;
        public bool Read { get; set; }
    }

    public Dictionary<int, QuestProgress> Quests { get; } = new();

    /// <summary>
    /// The local daily-cycle boundary (see <c>EarlyMainlineData.DailyCycleKey</c>) the quest ledger
    /// belongs to. Empty on a save written before daily quests existed; the first login seeds it.
    /// </summary>
    public string DailyQuestCycle { get; set; } = "";

    /// <summary>
    /// Tutorial rows the account has been shown, keyed the way the client's own dictionary is
    /// (`PlayerGeneral.Tutorial`, page id -> 1). The client only ever reports the entry page of a
    /// panel's book through 272, so a book's follow-up pages are recorded here as they are pushed.
    /// This is what the general sync hands back to stop a panel from replaying its book, and it is
    /// the only server-side record of the guide's 说明书 half.
    /// </summary>
    public HashSet<int> SeenTutorials { get; } = new();

    /// <summary>
    /// Team board index (1..5) -> the eight ints the 阵形编成 page edits, four x,y pairs on the 7x6
    /// grid `EditDeployment` draws. The client holds this as `List&lt;List&lt;int&gt;&gt;` indexed by
    /// `TeamSelect - 1`, so a board with no row here is synced with the client's own default rather
    /// than a short list -- `GetDeployment(teamIndex)` indexes without a length check.
    /// </summary>
    public Dictionary<int, int[]> Deployments { get; } = new();

    /// <summary>The slots one team board holds on each of its two 编成 rows (starters, supports).</summary>
    public const int TeamSlots = 4;

    /// <summary>
    /// One saved team preset, the two uid rows the 编成 page edits for one team dropdown entry:
    /// starters on top and 辅佐 support slots below. Values are pids into <see cref="OwnedRoles"/>,
    /// 0 for an empty slot.
    /// </summary>
    public sealed class TeamPreset
    {
        public int[] Starters { get; set; } = new int[TeamSlots];
        public int[] Supports { get; set; } = new int[TeamSlots];
    }

    /// <summary>
    /// The five team boards the 编成 dropdown switches between, keyed 1..5 like the client's
    /// TeamSelect / 263. A team with no entry here has never been saved: team 1 reads as the story
    /// cast (GameSession.DefaultTeamPids), teams 2..5 as empty boards.
    /// </summary>
    public Dictionary<int, TeamPreset> Teams { get; } = new();

    /// <summary>
    /// The active team board (1..5): 263 selects it, 258 writes it, 266 stores its 布阵 row and
    /// battles field it. Account state so a relogin opens on the same board the player left.
    /// </summary>
    public int TeamSelect { get; set; } = 1;

    /// <summary>The preset for one team, created empty on first use.</summary>
    public TeamPreset TeamOf(int team)
    {
        if (!Teams.TryGetValue(team, out var preset)) Teams[team] = preset = new TeamPreset();
        return preset;
    }

    /// <summary>Writes one team's two rows, padding short lists with empty slots.</summary>
    public void SetTeamSlots(int team, IEnumerable<int> starters, IEnumerable<int>? supports = null)
    {
        var preset = TeamOf(team);
        preset.Starters = Slots(starters);
        preset.Supports = Slots(supports);
        static int[] Slots(IEnumerable<int>? ids)
        {
            var slots = new int[TeamSlots];
            if (ids is null) return slots;
            var slot = 0;
            foreach (var id in ids)
                if (slot < TeamSlots) slots[slot++] = id;
            return slots;
        }
    }

    /// <summary>
    /// One team board's 布阵 row. A board that was never saved reads as the client's own default --
    /// the same numbers every fresh account is synced with, and the row every battle layout falls
    /// back to.
    /// </summary>
    public int[] DeploymentOf(int team) =>
        Deployments.TryGetValue(team, out var row) ? row : StarterData.DefaultDeployment;

    /// <summary>
    /// The four support pids in the active team's bottom 编成 row, slot for slot with the starters.
    /// They are not battle units: each gives its paired starter 20% of its HP/EP/STR/DEF/ATS/ADF
    /// and its support passives. 0 is an empty slot.
    ///
    /// The client refuses a second card of one role family anywhere on the same board
    /// (EditTeamRule.HasSameGroupInTeam reads TeamRoles, both starter and support rows). Older saves
    /// were written before this server compared role groups, so this read clears any support that
    /// repeats a starter's family or an earlier support's family; the panel and battle then read
    /// the same legal row.
    /// </summary>
    public int[] SupportSlots() => SupportSlots(TeamSelect);

    /// <summary>One team board's support row, filtered against that board's own starter families.</summary>
    public int[] SupportSlots(int team)
    {
        if (!Teams.TryGetValue(team, out var preset) || preset.Supports.Length < TeamSlots)
            return new int[TeamSlots];
        var slots = preset.Supports.Take(TeamSlots).ToArray();
        var families = new HashSet<int>();
        foreach (var pid in preset.Starters.Take(TeamSlots))
            if (pid > 0) families.Add(RoleFamily(pid));
        for (var slot = 0; slot < slots.Length; slot++)
        {
            if (slots[slot] <= 0) continue;
            if (!families.Add(RoleFamily(slots[slot]))) slots[slot] = 0;
        }
        return slots;
    }

    // Nacht is the local starter; Chloe is awarded by quest 101's reward trigger.
    //
    // The set holds *instances*, not design rows. The bag can carry the same character twice -- the
    // client's RolePool is keyed by a per-instance pid, its uid is that pid's string, and only a team
    // refuses the same uid twice (EditTeamRule.cs:165). The first copy keeps the design id as its pid
    // so every save, team row and orbment written before duplicates existed still names the same uid;
    // a later copy gets a synthetic pid from <see cref="SyntheticRolePid"/>. The design row itself
    // -- what every table lookup needs -- is <see cref="DesignOf"/>.
    public HashSet<int> OwnedRoles { get; } = [StarterData.StarterRoleId];

    /// <summary>Instance pid -> design role id. An unlisted pid is its own design row.</summary>
    public Dictionary<int, int> RoleDesigns { get; } =
        new() { [StarterData.StarterRoleId] = StarterData.StarterRoleId };

    /// <summary>The first pid a duplicate can take; every shipped role id is far below it.</summary>
    public const int SyntheticRolePid = 1_000_000_000;

    /// <summary>The design row behind an instance. A pid this map never saw reads as its own id.</summary>
    public int DesignOf(int pid) => RoleDesigns.TryGetValue(pid, out var design) ? design : pid;

    /// <summary>
    /// The client's "same character" key for an instance: its role group, or the design row for a
    /// non-player fallback. Star rungs and costumes of one character share this.
    /// </summary>
    public int RoleFamily(int pid) => AdvanceTables.FamilyOf(DesignOf(pid));

    /// <summary>
    /// 辅佐编成 (kizuna): the form leader pid -> ordered 辅佐官 pids. A role can hold up to
    /// kizuna_unlock[rarity] members; each member gives the leader its 战力's kizuna_base_addition
    /// percentage and can activate the combo rows in kizuna_group. The client's rules keep the graph
    /// one level deep and one leader per member; <see cref="RoleKizunaMembers"/> filters whatever a
    /// legacy or hand-edited archive could carry, and <see cref="SanitizeKizuna"/> rewrites the raw
    /// map after loading a save.
    /// </summary>
    public Dictionary<int, List<int>> KizunaMembers { get; } = new();

    /// <summary>One leader's valid members, in saved order, capped by its rarity.</summary>
    public IReadOnlyList<int> RoleKizunaMembers(int pid)
    {
        if (!OwnedRoles.Contains(pid) || BattleTiming.NonRegular(DesignOf(pid))) return [];
        if (!KizunaMembers.TryGetValue(pid, out var raw) || raw.Count == 0) return [];
        var design = DesignOf(pid);
        var limit = KizunaTables.UnlockCount(BattleTiming.RarityOf(design));
        if (limit <= 0) return [];
        var result = new List<int>();
        var families = new HashSet<int> { RoleFamily(pid) };
        foreach (var member in raw)
        {
            if (result.Count >= limit) break;
            if (member == pid || !OwnedRoles.Contains(member) ||
                BattleTiming.NonRegular(DesignOf(member))) continue;
            if (!families.Add(RoleFamily(member))) continue;
            // A member cannot itself lead a kizuna group (KizunaRule.CheckIsFiltered rejects it).
            if (KizunaMembers.TryGetValue(member, out var own) && own.Count > 0) continue;
            result.Add(member);
        }
        return result;
    }

    /// <summary>The leader this role is assigned to as a 辅佐官, or 0 when it is not one.</summary>
    public int KizunaAssistOf(int pid)
    {
        if (!OwnedRoles.Contains(pid)) return 0;
        foreach (var leader in KizunaMembers.Keys.OrderBy(key => key))
        {
            if (leader == pid) continue;
            if (RoleKizunaMembers(leader).Contains(pid)) return leader;
        }
        return 0;
    }

    public bool IsKizunaMember(int pid) => KizunaAssistOf(pid) != 0;

    public bool HasKizunaMembers(int pid) => RoleKizunaMembers(pid).Count > 0;

    /// <summary>Replaces one leader's member list; an empty list removes the leader's row.</summary>
    public void SetKizunaMembers(int leader, IEnumerable<int> members)
    {
        var list = members.ToList();
        if (list.Count == 0) KizunaMembers.Remove(leader);
        else KizunaMembers[leader] = list;
    }

    /// <summary>
    /// Drops stale entries from the raw map after a save is loaded: retired pids, non-regular rows,
    /// same-family duplicates, roles that both lead and serve, and extra leaders claiming a member.
    /// A valid save is unchanged; this only gives old or hand-edited data the same reading the client
    /// filters give it.
    /// </summary>
    public void SanitizeKizuna()
    {
        if (KizunaMembers.Count == 0) return;
        var raw = KizunaMembers.ToDictionary(pair => pair.Key, pair => pair.Value.ToList());
        var clean = new Dictionary<int, List<int>>();
        var claimed = new HashSet<int>();
        foreach (var leader in raw.Keys.OrderBy(key => key))
        {
            if (!OwnedRoles.Contains(leader) || BattleTiming.NonRegular(DesignOf(leader))) continue;
            var limit = KizunaTables.UnlockCount(BattleTiming.RarityOf(DesignOf(leader)));
            if (limit <= 0) continue;
            var families = new HashSet<int> { RoleFamily(leader) };
            var list = new List<int>();
            foreach (var member in raw[leader])
            {
                if (list.Count >= limit) break;
                if (member == leader || !OwnedRoles.Contains(member) || claimed.Contains(member)) continue;
                if (BattleTiming.NonRegular(DesignOf(member))) continue;
                if (raw.TryGetValue(member, out var own) && own.Count > 0) continue;
                if (!families.Add(RoleFamily(member))) continue;
                list.Add(member);
                claimed.Add(member);
            }
            if (list.Count > 0) clean[leader] = list;
        }
        KizunaMembers.Clear();
        foreach (var (leader, members) in clean) KizunaMembers[leader] = members;
    }

    /// <summary>The instance that arrived first for a design row, or the design id when none did.</summary>
    public int PidOf(int designId) =>
        OwnedRoles.Where(pid => DesignOf(pid) == designId).DefaultIfEmpty(designId).Min();

    /// <summary>Whether the bag holds at least one copy of this design row.</summary>
    public bool OwnsRole(int designId) => OwnedRoles.Any(pid => DesignOf(pid) == designId);

    /// <summary>Every owned instance's pid and design row, ascending by pid.</summary>
    public IEnumerable<(int Pid, int Design)> RoleInstances =>
        OwnedRoles.OrderBy(pid => pid).Select(pid => (pid, DesignOf(pid)));

    /// <summary>
    /// Puts one copy of a design row in the bag and returns its pid. The first copy takes the design
    /// id as its pid; every later copy takes the next free synthetic one. A duplicate is a character
    /// of its own -- its own level, build and lock -- because that is what the client's pid-keyed pool
    /// models and what 喂号/进阶 consume.
    /// </summary>
    public int AddRole(int designId)
    {
        if (designId > 0 && designId < SyntheticRolePid &&
            !OwnedRoles.Contains(designId) && !RoleDesigns.ContainsKey(designId))
        {
            OwnedRoles.Add(designId);
            RoleDesigns[designId] = designId;
            return designId;
        }

        var pid = OwnedRoles.Count == 0 ? SyntheticRolePid : Math.Max(SyntheticRolePid, OwnedRoles.Max() + 1);
        while (OwnedRoles.Contains(pid) || RoleDesigns.ContainsKey(pid)) pid++;
        OwnedRoles.Add(pid);
        RoleDesigns[pid] = designId;
        return pid;
    }

    /// <summary>Retires one instance, whatever its pid is.</summary>
    public void RemoveRole(int pid)
    {
        OwnedRoles.Remove(pid);
        RoleDesigns.Remove(pid);
        RoleAvatars.Remove(pid);
        // 辅佐编成 follows the roster: a retired leader loses its members, and a retired 辅佐官 is
        // removed from its leader's list. The guards elsewhere refuse retiring a kizuna-linked role,
        // so this is the safety net for any path that still does.
        KizunaMembers.Remove(pid);
        foreach (var leader in KizunaMembers.Keys.ToList())
        {
            var list = KizunaMembers[leader];
            list.Remove(pid);
            if (list.Count == 0) KizunaMembers.Remove(leader);
        }
    }

    /// <summary>
    /// How far each owned character has been trained, keyed by instance pid -- the same int its Level
    /// frame and its RoleData uid use. A character with no row here is the copy it arrived as; read it
    /// through <see cref="RoleLevel"/> and <see cref="RoleXp"/> rather than treating "no row" as level 0.
    /// </summary>
    public Dictionary<int, RoleGrowth> Roles { get; } = new();

    /// <summary>
    /// The level a character is at. An untrained one is the copy it arrived as, and the level it arrives
    /// at is where its own curve starts -- 1 for a trainable role, 30 for the fixed-level award rows.
    /// </summary>
    public int RoleLevel(int pid)
    {
        var starting = BattleTiming.StartingLevel(DesignOf(pid));
        if (!Roles.TryGetValue(pid, out var growth)) return starting;
        // A legacy save materialised level 0 for a card it had never trained. Treat only that
        // sentinel as absent; a fixed-level reward row may legitimately carry a lower stored level.
        return growth.Level > 0 ? growth.Level : starting;
    }

    /// <summary>Experience inside the current level; 0 until a training run puts some there.</summary>
    public int RoleXp(int roleId) => Roles.TryGetValue(roleId, out var growth) ? growth.Xp : 0;

    /// <summary>
    /// Extra appearances a 换装觉醒 unlocked for one instance, avatar id -> avatar level. The
    /// instance's current design row is not stored here: RoleData.InitAvatar treats it as unlocked
    /// at level 0, and UIAvatarMenu does the same through the design row's own avatar id. Only the
    /// other costumes in the switch group need a ledger row, because the material that unlocked
    /// them is consumed and its design row leaves the roster.
    /// </summary>
    public Dictionary<int, Dictionary<int, int>> RoleAvatars { get; } = new();

    /// <summary>The unlocked appearance level, or -1 when the avatar is still locked.</summary>
    public int RoleAvatarLevel(int pid, int avatarId)
    {
        if (RoleAvatars.TryGetValue(pid, out var avatars) && avatars.TryGetValue(avatarId, out var level))
            return level;
        return AdvanceTables.RoleOf(DesignOf(pid))?.avatar_id == avatarId ? 0 : -1;
    }

    public IReadOnlyDictionary<int, int> RoleAvatarExtras(int pid) =>
        RoleAvatars.TryGetValue(pid, out var avatars) ? avatars : new Dictionary<int, int>();

    /// <summary>Unlocks one appearance at its starting avatar level. Idempotent.</summary>
    public void UnlockRoleAvatar(int pid, int avatarId)
    {
        if (avatarId == 0) return;
        if (!RoleAvatars.TryGetValue(pid, out var avatars))
            RoleAvatars[pid] = avatars = new Dictionary<int, int>();
        avatars.TryAdd(avatarId, 0);
    }

    /// <summary>
    /// The 战技 ledger, keyed by craftGroup and not by character -- the client's own store is
    /// `PlayerRole._craftGroups`, a Dictionary&lt;craftGroup, Craft&gt; that every role of that group reads
    /// through SetCraft (PlayerRole.cs:1900-1910). Two copies of one character therefore share their
    /// skill levels, and so do the base and costume rows that name the same group.
    ///
    /// Only what is *above* the base is written here: a skill at its first level needs no entry,
    /// because Craft.GetCrafts falls back to the id `craft_learning` names.
    /// </summary>
    public Dictionary<int, List<int>> Crafts { get; } = new();

    /// <summary>The ledger for one craft group; an untouched group is empty, not missing.</summary>
    public IReadOnlyList<int> CraftOf(int craftGroup) =>
        Crafts.TryGetValue(craftGroup, out var skills) ? skills : [];

    /// <summary>
    /// The 潜力 ledger, keyed by instance pid then attrID. RoleData.attr_bonus is exactly this map, and
    /// RoleAttributeBonusRuleForm.GetConvertValue turns each point into `indicate × point` of the stat.
    /// </summary>
    public Dictionary<int, Dictionary<int, int>> AttrBonuses { get; } = new();

    public int AttrBonusOf(int pid, int attrId) =>
        AttrBonuses.TryGetValue(pid, out var points) ? points.GetValueOrDefault(attrId) : 0;

    /// <summary>
    /// One 星石 instance. A stone is an item of class 16, and the client keeps it as its own object
    /// (`PlayerStarStone._starStoneDataList`, keyed by the backpack uid) rather than a stack count -- so
    /// a grant becomes a bag cell, the way a quartz does, and every move has to be pushed.
    ///
    /// `Sid` is that uid's slot half (`Entry` spells the uid `"{bag}:{sid}"`); it is allocated once and
    /// carried through every move, exactly like a quartz cell's.
    /// </summary>
    public sealed class StarStoneProgress(int sid)
    {
        public int Sid { get; } = sid;
        public int ItemId { get; set; }
        public int DesignId { get; set; }
        public int Bag { get; set; } = StarStoneTables.Bag;
        public int Level { get; set; }
        public int Xp { get; set; }
        /// <summary>The stat lines this stone rolled at creation (attrID -> value). Never re-rolled.</summary>
        public Dictionary<int, int> Attrs { get; } = new();

        /// <summary>The instance whose plate holds it, 0 while it sits in the bag.</summary>
        public int InsertedRole { get; set; }
    }

    public Dictionary<int, StarStoneProgress> StarStones { get; } = new();

    /// <summary>
    /// A new loose stone: its level starts where its own track starts (0 for every shipped row) and its
    /// stat lines are rolled once here, from the item's rank. Storing the roll is what lets the client
    /// read it back on every sync instead of the server re-rolling a different stone each time.
    /// </summary>
    public StarStoneProgress AddStarStone(int itemId, int designId, Random random)
    {
        var sid = StarStones.Count == 0 ? 1 : StarStones.Keys.Max() + 1;
        var design = StarStoneTables.StoneOf(designId);
        var track = StarStoneTables.TrackOf(design?.level_group ?? 0);
        var stone = new StarStoneProgress(sid)
        {
            ItemId = itemId,
            DesignId = designId,
            Bag = StarStoneTables.Bag,
            Level = track?.lv_min ?? 1,
        };
        var rank = StarStoneTables.ItemOf(itemId)?.rarity ?? 1;
        foreach (var (attrId, value) in StarStoneTables.Roll(rank, random)) stone.Attrs[attrId] = value;
        StarStones[sid] = stone;
        return stone;
    }

    /// <summary>
    /// 星盘 state for one instance: which LINE groups are open, and which one the panel is showing.
    ///
    /// The client holds the same five-field StarPlateData per uid (`PlayerStarPlate._starPlateDataList`)
    /// and never asks for it -- there is no request command, only change and open -- so this is what the
    /// server pushes. The sockets and their stones are the star_stone ledger's business, not this one's.
    /// Keyed by pid, not by role group: two copies of one character each have their own plate.
    /// </summary>
    public sealed class StarPlateProgress(int roleId)
    {
        public int RoleId { get; } = roleId;
        public int RoleGroup { get; set; }
        public int ChooseSlot { get; set; }
        public HashSet<int> OpenSlots { get; } = [];
        /// <summary>Socket -> stone sid. The client's `star_stone_list` is the same map, spelled with uids.</summary>
        public Dictionary<int, int> Sockets { get; } = new();
    }

    public Dictionary<int, StarPlateProgress> StarPlates { get; } = new();

    /// <summary>The plate for one instance, created empty on first use.</summary>
    public StarPlateProgress StarPlateOf(int pid, int roleGroup)
    {
        if (!StarPlates.TryGetValue(pid, out var plate))
            StarPlates[pid] = plate = new StarPlateProgress(pid) { RoleGroup = roleGroup };
        return plate;
    }

    /// <summary>
    /// One point onto an attribute, capped where the rule row caps it. RoleUtil.AttrBonusUpgradeSimulation
    /// (:126-160) is the client's own reading: a point that would pass maxPoint is clamped, not dropped.
    /// </summary>
    public void AddAttrBonus(int pid, int attrId, int point)
    {
        var rule = GrowthTables.AttrRuleOf(attrId);
        if (rule is null || point == 0) return;
        if (!AttrBonuses.TryGetValue(pid, out var points))
            AttrBonuses[pid] = points = new Dictionary<int, int>();
        points[attrId] = Math.Clamp(points.GetValueOrDefault(attrId) + point, 0, rule.max);
    }

    /// <summary>
    /// The characters the player has locked. One key per locked uid, not a field of the growth row:
    /// locking is the one grey-out of 解雇/喂号/归还 whose state the server can hold by itself, and an
    /// untrained character can still be locked.
    /// </summary>
    public HashSet<int> LockedRoles { get; } = [];

    /// <summary>PlayerRole.SetLocked writes this through 260; TrainingRule/DisbandRule/RoleReturnRule refuse on it.</summary>
    public bool IsRoleLocked(int roleId) => LockedRoles.Contains(roleId);

    public Dictionary<int, int> Items { get; } = new();

    /// <summary>
    /// Ordinary stacks parked in the warehouse (BackpackType.Storage). One stack per item id, the
    /// same shape Items uses; quartz cells keep their own loose-cell bag, so they are not here.
    /// </summary>
    public Dictionary<int, int> StorageItems { get; } = new();

    /// <summary>
    /// Paid expansions of the dungeon bag: one per purchase, each one slot. Capped by
    /// <see cref="BackpackRows.BackpackBuyLimit"/>, which is what the client's capacity shop reads.
    /// </summary>
    public int BackpackBuys { get; set; }

    /// <summary>Paid expansions of the warehouse, five slots each, capped by BackpackRows.</summary>
    public int StorageBuys { get; set; }

    /// <summary>
    /// The warehouse's two numbers, in the two fields the client keeps them in: 520 replaces
    /// <c>PlayerRole._maxNumber</c> whole (PlayerRole.cs:569), so this is that base, and
    /// <c>_additionalNumber</c> is a grant this server has no source for yet but still has to keep and
    /// sync, because both of the client's formulas add it in.
    /// </summary>
    public int RoleMaxNumber { get; set; } = StarterData.RoleWarehouseNumber;
    public int RoleAdditionalNumber { get; set; }

    /// <summary>PlayerRole.MaxNumber: the denominator the role panel prints its 队员数 against.</summary>
    public int RoleWarehouseSize => RoleAdditionalNumber + RoleMaxNumber;

    /// <summary>PlayerRole.MaxCapacity: the 300 a warehouse ends at, plus the same grant on top.</summary>
    public int RoleWarehouseCeiling => RoleAdditionalNumber + RoleWarehouseCeilingNumber;

    /// <summary>
    /// PlayerRole.IsRoleOverflow: strictly over, so the pull that walks past the size is the one the
    /// original allowed -- the panel only refuses once the roster is already past its 上限.
    /// </summary>
    public bool IsRoleWarehouseOverflow => OwnedRoles.Count > RoleWarehouseSize;

    /// <summary>The ceiling hardcoded in PlayerRole.cs:87, which no design table carries.</summary>
    private const int RoleWarehouseCeilingNumber = 300;

    /// <summary>Keyed by role id, which is also the uid the client indexes PlayerOrbment by.</summary>
    public Dictionary<int, OrbmentProgress> Orbments { get; } = new();

    /// <summary>Keyed by role id; a character without a row has no innate gear to send.</summary>
    public Dictionary<int, RoleEquipment> Equipment { get; } = new();

    /// <summary>
    /// Remaining wear counts for bag copies of enhanced items, keyed by item id. Worn copies carry
    /// their own count; this is the state a copy leaves behind when it goes back into the bag.
    /// </summary>
    public Dictionary<int, int> ItemWearCounts { get; } = new();

    /// <summary>
    /// 工房 level and experience of bag copies, keyed by item id. A worn copy carries the same pair
    /// and hands it back on unequip; a missing entry is a never-upgraded copy at level 0, xp 0.
    /// </summary>
    public Dictionary<int, ItemEnhancement> ItemEnhancements { get; } = new();
    public Dictionary<int, QuartzCell> QuartzCells { get; } = new();
    public Dictionary<int, int> ExtraCurrencies { get; } = Enumerable.Range(32, 7).ToDictionary(id => id, _ => 0);

    /// <summary>
    /// Lifetime entries per training/exploration stage. It only grows: the 每日/每周 achievements'
    /// baselines subtract it, so clearing it on a day boundary would erase their history.
    /// </summary>
    public Dictionary<int, int> TrainingEntrance { get; } = new();

    /// <summary>
    /// Today's entries per stage, which is what the client draws as 「今日次数限制 n/3」. Emptied
    /// when <see cref="TrainingEntranceCycle"/> moves to a new local day.
    /// </summary>
    public Dictionary<int, int> TrainingEntranceDay { get; } = new();

    /// <summary>The local 06:00 cycle <see cref="TrainingEntranceDay"/> belongs to ("" = never set).</summary>
    public string TrainingEntranceCycle { get; set; } = "";
    public Dictionary<int, int> TrainingReward { get; } = new();

    /// <summary>
    /// 每日/每周/每月成就's clocks and counters. The achievements themselves live in
    /// <see cref="Achievements"/>, but the periodic ladders (探索/战斗训练/素材/世界讨伐/觉醒 …)
    /// need a per-window reading; the lifetime ledgers this class reads only grow, so the baselines
    /// are what make "this window" subtractable. The blob is the one this class is persisted as, so
    /// adding a counter here does not need a save-format bump -- an old save reads it as zero.
    /// </summary>
    public sealed class DailyAchievementProgress
    {
        /// <summary>The local 06:00 boundary the current counters belong to.</summary>
        public string Cycle { get; set; } = "";

        /// <summary>Lifetime stage-run totals captured when this cycle opened.</summary>
        public int ExplorationBaseline { get; set; }
        public int TrainingBaseline { get; set; }

        /// <summary>Lifetime material acquisitions captured when this cycle opened.</summary>
        public int MaterialsBaseline { get; set; }

        /// <summary>Lifetime material acquisitions; only positive AddItem calls move it.</summary>
        public int MaterialsCollected { get; set; }

        /// <summary>Lifetime airship production actions and the cycle's starting value.</summary>
        public int ProductionCount { get; set; }
        public int ProductionBaseline { get; set; }

        /// <summary>The local Monday-06:00 boundary the weekly counters belong to.</summary>
        public string WeekCycle { get; set; } = "";

        /// <summary>Lifetime counters captured when the weekly window opened.</summary>
        public int WeekSBreakBaseline { get; set; }
        public int WeekTrainingBaseline { get; set; }
        public int WeekExplorationBaseline { get; set; }
        public int WeekEnemyBaseline { get; set; }
        public int WeekLevelUpBaseline { get; set; }

        /// <summary>Weekly counters that only the action sites move.</summary>
        public int WeekChallengeBattles { get; set; }
        public int WeekChallengeDamage { get; set; }
        public int WeekAwakenings { get; set; }
        public int WeekGacha4 { get; set; }
        public int WeekGacha1 { get; set; }

        /// <summary>指名召集: 介绍信 exchanged for a 咪西 at the character exchange shop.</summary>
        public int WeekMishyRecruits { get; set; }
        public int WeekDailyQuests { get; set; }
        public int WeekDailyAchievements { get; set; }

        /// <summary>The local first-of-month-06:00 boundary the monthly counters belong to.</summary>
        public string MonthCycle { get; set; } = "";

        /// <summary>Monthly counters (there are no lifetime baselines behind them).</summary>
        public int MonthAwakenings { get; set; }
        public int MonthAwakenFailures { get; set; }
        public int MonthAwakenRarity2 { get; set; }
        public int MonthAwakenRarity3 { get; set; }
        public int MonthAwakenRarity4 { get; set; }
        public int MonthAwakenRarity5 { get; set; }
        public int MonthMishy { get; set; }
        public int MonthStoneProductions { get; set; }
        public int MonthWeeklyAchievements { get; set; }

        /// <summary>
        /// 活动成就 (achv root 2) lifetime counters. Unlike the daily/weekly/monthly fields above
        /// these never reset with a window: they count 角色训练 sessions (411), successful 角色觉醒
        /// (412), claimed 远征 (425) and 世界讨伐 attempts / best single-fight damage / summed
        /// damage (454). An old save has none of the fields and reads them as zero.
        /// </summary>
        public int LifetimeRoleTrainings { get; set; }
        public int LifetimeAwakenings { get; set; }
        public int LifetimeExpeditions { get; set; }
        public int LifetimeChallengeBattles { get; set; }
        public int LifetimeChallengeBestDamage { get; set; }
        public int LifetimeChallengeTotalDamage { get; set; }

        /// <summary>
        /// 434 船舱内设备设置 (3331-3338) counts 「进行N种」: the distinct cabin_technology ids ever
        /// installed on any cabin, so a tech re-installed after a rebuild is still one kind.
        /// </summary>
        public List<int> AirshipTechsInstalled { get; set; } = [];

        /// <summary>
        /// One-shot marker for the marker-seeded visited ledger repair. New accounts start at the
        /// current version; an old save has no field and deserializes as 0.
        /// </summary>
        public int VisitedLedgerRepairVersion { get; set; }
    }

    public DailyAchievementProgress DailyAchievements { get; set; } =
        new() { VisitedLedgerRepairVersion = 1 };

    /// <summary>武斗大会: season, daily attempts, team, opponent list, history and shop limits.</summary>
    public ArenaProgress Arena { get; set; } = new();

    /// <summary>行动力购买: the daily cycle and how many 游击士币 purchases it has charged.</summary>
    public ApBuyProgress ApBuy { get; set; } = new();

    /// <summary>地城探索: per-section clear flag, best rank and score.</summary>
    public DungeonProgress Dungeon { get; set; } = new();

    /// <summary>Keyed by the design group id; a group without an entry has never been claimed.</summary>
    public Dictionary<int, LoginBonusProgress> LoginBonuses { get; } = new();

    /// <summary>
    /// Sold quantity of every limited shop product, keyed by the design product row id. Unlimited
    /// rows (Amount -1) are never counted: the client ignores their sold entry entirely.
    /// </summary>
    public Dictionary<int, int> ShopSold { get; } = new();

    /// <summary>
    /// The 特售商店 shelf as JSON: version, remaining refreshes, auto-refresh cycle and the eight
    /// rows. The client has no market design table, so this string is the only copy of the stock.
    /// </summary>
    public string MarketState { get; set; } = "";

    /// <summary>
    /// Purchases of every 商城 row, keyed by the design goods row id. The count is lifetime rather
    /// than per-reset because the client stores <c>reset_type</c> on <c>GoodsData</c> and reads it
    /// back nowhere, so the only rule this server can state for a limited row is the one it can prove.
    /// </summary>
    public Dictionary<int, int> MallBought { get; } = new();

    /// <summary>Epoch seconds of the last free-AP claim per limited_reward row.</summary>
    public Dictionary<int, int> FreeApReceived { get; } = new();

    /// <summary>Epoch seconds each achievement was unlocked; the panel's point total is derived.</summary>
    public Dictionary<int, int> Achievements { get; } = new();

    /// <summary>Epoch seconds each achievement reward was claimed; absent means still unclaimed.</summary>
    public Dictionary<int, int> AchievementClaims { get; } = new();

    /// <summary>
    /// Epoch seconds the 新人嘉年华 clock was started; 0 is "not started". The client sends Start the
    /// first time the panel opens and Sync every time after, so this is the only difference between
    /// the two frames on the account's side.
    /// </summary>
    public int CarnivalStartTime { get; set; }

    /// <summary>
    /// Type-1 request ids and type-2 day ids the account has claimed. The client only asks whether a
    /// key exists (<c>BeginnerCarnivalUtil.IsRequestRewardReceived</c>), and it is the server's record
    /// that stops a second claim.
    /// </summary>
    public Dictionary<int, int> CarnivalReceived { get; } = new();

    /// <summary>
    /// Cumulative action counts the carnival achievements read, keyed by
    /// <see cref="CarnivalTables.Counter"/>. They are counts of events (level-ups, unlocks, kills),
    /// not snapshots of the state those events produced -- a counter that went backwards would pay a
    /// goal twice, so only the action sites increment it.
    /// </summary>
    public Dictionary<int, int> CarnivalCounters { get; } = new();

    /// <summary>
    /// Pulls each recruitment box has taken, the pity claim included. The panel mirrors this map as
    /// GachaData's box_limited: it greys a button out with it and drops a finished box from the 支援 book,
    /// so it is the counter the client trusts rather than one it rebuilds from its own rolls.
    /// </summary>
    public Dictionary<int, int> GachaPulls { get; } = new();

    /// <summary>
    /// Per box, the next single-pull number a progress-price ladder starts at. Absent means the
    /// client's own default of 1; a successful pull writes the next number and cmd 17 carries it so
    /// the panel's printed price moves with the server's charge.
    /// </summary>
    public Dictionary<int, int> GachaProgress { get; } = new();

    /// <summary>
    /// Per box, the Beijing calendar day (yyyyMMdd) of the last daily half-price pull. The client's
    /// daily button reads the same set from GachaData.daily_gacha; a new day simply makes the stored
    /// number stop comparing equal, which is the same reset the client does on its own clock.
    /// </summary>
    public Dictionary<int, int> GachaDaily { get; } = new();

    /// <summary>
    /// Perfect-recruitment boxes whose ten-pull has been bought. They are no longer offered; the
    /// official panel also hides them locally after the pay-ack, but a relogin has to read this set
    /// or the same box would come back and could be bought twice.
    /// </summary>
    public HashSet<int> GachaPerfect { get; } = [];

    /// <summary>
    /// Per perfect-recruitment box, the ten role ids of the last unbought preview. The client's
    /// dummy result page is memory-only, so this is the copy that lets every page entry show the
    /// same ten until the player rerolls or pays; paying clears the entry.
    /// </summary>
    public Dictionary<int, List<int>> GachaPreview { get; } = [];

    /// <summary>
    /// Per box, how many copies of each role that box has handed out: the bag a collect-them-all box
    /// draws without replacement from, and the numbers the 角色一览 page shows as 残り N. A probability
    /// box stays out of here because the client does not record its rolls either.
    /// </summary>
    public Dictionary<int, Dictionary<int, int>> GachaHistory { get; } = new();

    /// <summary>Every role the account has drawn, which is what drops the NEW badge off a result card.</summary>
    public HashSet<int> GachaEver { get; } = new();

    /// <summary>
    /// Linked trigger rows whose effects have already landed. A link is a server-fired row the client
    /// never asked for by id, so its own action groups cannot tell a replay from a first run: the
    /// guild-report giftbox would pay out again on every re-request. Recording the row here makes a
    /// link one-shot without touching the requested row, which still has to stay re-requestable.
    /// </summary>
    public HashSet<int> SettledTriggers { get; } = [];

    /// <summary>
    /// 图鉴's 已遇 map, mob role id -> meet level. The key is the same id the board's BattleInput
    /// <c>mob_ids</c> carries: the journal turns one into a card with <c>RoleForm.GetRow(id)</c> and
    /// <c>GetMobClone(id, level)</c> (UIMonsterRecord.cs:63-64), which is what SetBattleRole does to
    /// build the enemy side, so a monster the server composed is already keyed the way the client reads
    /// it. Only level 1 is ever asked for, so the value is the encounter count and a single meet is 1.
    /// </summary>
    public Dictionary<int, int> MonsterBookMeet { get; } = new();

    /// <summary>
    /// 图鉴's 观察 set, keyed by the same mob role id. The analyze skill (StatusCase.Observe) writes
    /// one, and PlayerMonsterBook.IsWatched is what reveals the battle watch panel's
    /// 属性有効率/状態変化有効率/ドロップ cards and counts toward 情報記録数.
    /// </summary>
    public Dictionary<int, bool> MonsterBookWatch { get; } = new();

    /// <summary>
    /// The battle counters this server can name. CombatTimes is 累積戦闘回数, CombatCommon the
    /// 一般戦闘回数, CombatVictories 戦闘勝利 and CombatSBreaks S-Break発動 -- four of the fifteen
    /// slots CombatRecordData reads; the rest need a battle classification this replay does not have.
    /// </summary>
    public int CombatTimes { get; set; }
    public int CombatCommon { get; set; }
    public int CombatVictories { get; set; }
    public int CombatSBreaks { get; set; }

    /// <summary>Newest last: the client sorts its own list, and the server never reorders.</summary>
    public List<MailEntry> Mails { get; } = new();

    /// <summary>The account's own guild, or the shape one takes the moment it is founded.</summary>
    public GuildProgress Guild { get; } = new();

    /// <summary>The 无限之塔 teams and the key pool they spend.</summary>
    public TowerProgress Tower { get; } = new();

    /// <summary>The ship ladder, its open gates and the cabins on board and in the hold.</summary>
    public AirshipProgress Airship { get; } = new();

    /// <summary>The challenge ladder: best/cumulative damage and the daily attempt allowance.</summary>
    public ChallengeProgress Challenge { get; } = new();

    /// <summary>Keyed by <c>progressive_data</c> row id; see <see cref="ProgressiveCounter"/>.</summary>
    public Dictionary<int, ProgressiveCounter> Progressives { get; } = new();

    /// <summary>Keyed by the notification table row the client draws; see <see cref="NotificationEntry"/>.</summary>
    public Dictionary<int, NotificationEntry> Notifications { get; } = new();

    /// <summary>Monotonic mailbox uid, formatted as a decimal string for the wire.</summary>
    public long NextMailUid { get; set; } = 1;

    // Shared across sockets so reconnects cannot start overlapping training runs.
    public Guid? TrainingOwner { get; set; }

    /// <summary>
    /// The opening of a story fight a socket left before the first 109. It is shared across sockets
    /// like TrainingOwner, but deliberately absent from PlayerProgressSnapshot: batch 0 keeps it in
    /// memory, and the live-socket owner of a battle is not account state.
    /// </summary>
    public BattleResumeState? BattleResume { get; set; }
    public int ActionAp { get; set; } = EnergyTables.ActionRow.EnergyDefault;

    /// <summary>The display cap the client draws the pool against; scales with <see cref="PlayerLevel"/>.</summary>
    public int ActionApCap => EnergyTables.ActionCapFor(PlayerLevel);

    /// <summary>
    /// Epoch seconds the action-point pool was last banked at, with any part of the way to the next
    /// point carried in the difference from now. Zero means the pool has never been banked: a fresh
    /// account still holds its row's default, and an archive from before the pool accrued starts its
    /// countdown at the first load rather than at 1970.
    /// </summary>
    public int ActionApStamp { get; set; }

    /// <summary>
    /// Starts the countdown for an archive that spent AP before the pool accrued its own clock. A
    /// fresh account at full AP needs nothing -- the first spend stamps the pool -- and an account
    /// at or over the display cap accrues nothing until it spends down.
    /// </summary>
    public void SeedActionApStamp(int now)
    {
        if (ActionApStamp == 0 && ActionAp < ActionApCap) ActionApStamp = now;
    }

    public int Cash { get; set; }
    public int Mira { get; set; }
    public int PlayerLevel { get; set; } = 1;
    public int PlayerXp { get; set; }

    /// <summary>The city and map whose district the player is standing in. The login exploration
    /// sync and every "return to the city" frame read this pair; the story's SwitchCity rows write
    /// it. Defaults are the prologue's Crossbell pair, which is also what an old archive had.</summary>
    public int CityId { get; set; } = 101;
    public int MapId { get; set; } = 101;

    /// <summary>
    /// Every city/map pair the account has stood in. The exploration sync rebuilds the client's
    /// city_list/map_list from this ledger, so travelling back and then relogging cannot drop an
    /// already-unlocked city from the list.
    /// </summary>
    public HashSet<int> VisitedCities { get; } = [101];
    public HashSet<int> VisitedMaps { get; } = [101];

    /// <summary>
    /// The 行动代号 the profile's 保存 -> 确定 settled on, empty until the naming beat is answered.
    /// The general sync is the only place the client reads it back from.
    /// </summary>
    public string PlayerName { get; set; } = "";

    /// <summary>
    /// How many times the name has been changed. The client's profile locks the name field and hides
    /// 保存 once this is not 0, so a name is set exactly once.
    /// </summary>
    public int NameChangeCount { get; set; }
}

/// <summary>
/// One GM console save export file. The payload is the same snapshot JSON a save_snapshot mark
/// carries; Sha256 covers its UTF-8 bytes so a truncated or hand-edited file is rejected instead
/// of overwriting a live account with a half-parsed aggregate.
/// </summary>
public sealed class SaveTransferFile
{
    public const int CurrentSchema = 1;

    public int Schema { get; set; }
    public string Game { get; set; } = "";
    public string Account { get; set; } = "";
    public long ExportedAt { get; set; }
    public int SnapshotFormat { get; set; }
    public int PlayerLevel { get; set; }
    public int Quests { get; set; }
    public int Roles { get; set; }
    public string Sha256 { get; set; } = "";
    public string Payload { get; set; } = "";
}

/// <summary>
/// The account-keyed progress every connection for that account shares, backed by the save
/// database so a restart does not rewind the story.
/// </summary>
public sealed class PlayerProgressStore(ProgressRepository repository, ILogger<PlayerProgressStore> logger)
{
    private sealed class Entry(PlayerProgress progress)
    {
        public PlayerProgress Progress { get; } = progress;
        public bool Loaded { get; set; }

        /// <summary>Fingerprint of what is durably in the database right now, not of what was last offered.</summary>
        public string? Written { get; set; }

        /// <summary>Serialized save_battle payload already written for this account.</summary>
        public string? WrittenBattle { get; set; }

        public bool Warned { get; set; }

        /// <summary>
        /// Held for the whole of a connection's RPC batch. PlayerProgress is not thread-safe and two
        /// sockets for one account share it, so without this a second tester can corrupt the first
        /// one's dictionaries mid-snapshot -- see issue #3.
        /// </summary>
        public SemaphoreSlim Gate { get; } = new(1, 1);
    }

    private readonly ConcurrentDictionary<string, Entry> _players = new(StringComparer.Ordinal);

    /// <summary>
    /// Credentials for the no-database mode. A dev host that switched persistence off cannot also be
    /// asked to forget passwords, or every reconnect in a single run would re-claim the account.
    /// </summary>
    private readonly ConcurrentDictionary<string, (string Salt, string Hash)> _memoryCredentials = new(StringComparer.Ordinal);

    private readonly object _loadGate = new();

    /// <summary>
    /// Serializes the check-and-claim of one 行动代号 across accounts. A socket holds only its own
    /// account gate while naming itself, so two accounts naming themselves at once would otherwise
    /// both read the name as free.
    /// </summary>
    private readonly object _nameGate = new();

    /// <summary>
    /// The lock a connection has to hold while it routes for this account.
    /// </summary>
    public SemaphoreSlim GateFor(string account) => EntryFor(account).Gate;

    /// <summary>
    /// Verifies the password, or claims the name on its first sign-in. Null means refused: the caller
    /// replies without a session, so a rejected login can neither read nor write that account.
    /// </summary>
    public async Task<PlayerProgress?> SignInAsync(string account, string password, CancellationToken ct)
    {
        if (password.Length == 0) return null;

        var key = Key(account);
        var stored = repository.IsEnabled
            ? await repository.FindCredentialAsync(key, ct).ConfigureAwait(false)
            : _memoryCredentials.TryGetValue(key, out var cached) ? cached : null;

        if (stored is null)
        {
            var credential = AccountCredentials.Create(password);
            if (repository.IsEnabled)
                await repository.SaveCredentialAsync(key, credential.Salt, credential.Hash, ct).ConfigureAwait(false);
            else
                _memoryCredentials[key] = credential;
            logger.LogInformation("account {Account} claimed at first sign-in", key);
        }
        else if (!AccountCredentials.Matches(password, stored.Value.Salt, stored.Value.Hash))
        {
            logger.LogWarning("refused sign-in for {Account}: password does not match", key);
            return null;
        }

        return GetOrCreate(account);
    }

    private Entry EntryFor(string account) =>
        _players.GetOrAdd(Key(account), static _ => new Entry(new PlayerProgress()));

    /// <summary>
    /// The account as it is keyed. The wire hands the name over with surrounding whitespace, and two
    /// spellings of one account would otherwise mean two progress objects and two gates.
    /// </summary>
    private static string Key(string account) => NormalizeAccount(account);

    /// <summary>
    /// The login form can be submitted empty, and the wire carries the name raw. Everything that
    /// keys, gates or saves a session has to agree on the one spelling -- including the session's
    /// own <c>Account</c>, or an empty name would play as anonymous and never be written.
    /// </summary>
    public static string NormalizeAccount(string account) =>
        string.IsNullOrWhiteSpace(account) ? "anonymous" : account.Trim();

    /// <summary>
    /// A detached copy of one saved account for a read-only rehearsal. It never enters the live
    /// account table, so a preview can neither observe a connection's half-finished batch nor
    /// advance the save it was loaded from. <see cref="SeedDerived"/> is the same rising a login
    /// does, so the orbment/equipment the stat composition reads is present exactly as in a fight.
    /// </summary>
    public PlayerProgress PreviewProgress(PlayerProgressSnapshot snapshot)
    {
        var progress = new PlayerProgress();
        snapshot.ApplyTo(progress);
        SeedDerived(progress);
        return progress;
    }

    public PlayerProgress GetOrCreate(string account)
    {
        var key = Key(account);
        var entry = _players.GetOrAdd(key, static _ => new Entry(new PlayerProgress()));
        if (entry.Loaded) return entry.Progress;

        lock (_loadGate)
        {
            if (entry.Loaded) return entry.Progress;
            var saved = repository.Load(key);
            saved?.ApplyTo(entry.Progress);
            SeedDerived(entry.Progress);
            // A brand-new account is fingerprinted against its own seeded state so that nothing is
            // written until the player actually changes something.
            entry.Written = Fingerprint(entry.Progress);
            entry.WrittenBattle = SerializeBattle(entry.Progress.BattleResume);
            entry.Loaded = true;
        }

        return entry.Progress;
    }

    /// <summary>
    /// Claims a 行动代号 for one account, returning false when another account already holds it --
    /// in this process's live accounts or in the save database. The check and the write on
    /// <paramref name="progress"/> happen under one lock, so a concurrent claim on another socket
    /// sees either the free name before this claim or the written name after it, never both free.
    /// </summary>
    public bool TryClaimPlayerName(string account, PlayerProgress progress, string name)
    {
        var key = Key(account);
        lock (_nameGate)
        {
            foreach (var (owner, entry) in _players)
                if (owner != key && entry.Progress.PlayerName == name) return false;
            if (repository.PlayerNameExists(name, key)) return false;
            progress.PlayerName = name;
            return true;
        }
    }

    /// <summary>
    /// Raises everything a save does not carry because it is derived from the design rows: a
    /// character's 导力器 and innate 装备, the tower's key pool, and the AP accrual stamp.
    /// Both the first load and a rollback go through here, so a restored account is seeded exactly
    /// like a loaded one.
    /// </summary>
    private static void SeedDerived(PlayerProgress progress)
    {
        OrbmentState.EnsureOwned(progress);
        EquipmentState.EnsureOwned(progress);
        // The 无限之塔 keys are an energy row, so an account that has never opened the tower still
        // holds energy_default of them -- seeded here rather than on the first sync because the
        // stamp is a clock reading, and letting the fingerprint absorb it is what keeps a login
        // from turning into a save.
        var now = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        progress.Tower.EnsureSeeded(
            EnergyTables.RowFor(EndlessTowerTables.EnergyType).EnergyDefault, now);
        // The same reading for the action-point pool: an account that spent AP under a server
        // that never accrued any starts its countdown here instead of staying empty for good.
        progress.SeedActionApStamp(now);
    }

    /// <summary>
    /// The account's current aggregate for a mark. A live session keeps its newest changes in memory
    /// until the batch ends, so this reads the shared object instead of the database -- and holds the
    /// account gate so it cannot catch a batch halfway through.
    /// </summary>
    public async Task<PlayerProgressSnapshot> CaptureSnapshotAsync(string account, CancellationToken ct)
    {
        var key = Key(account);
        var entry = EntryFor(key);
        await entry.Gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            GetOrCreate(key);
            return PlayerProgressSnapshot.From(entry.Progress);
        }
        finally
        {
            entry.Gate.Release();
        }
    }

    /// <summary>
    /// Rolls one account back to a mark, in the shared aggregate and then on disk. The account gate
    /// is what makes this safe while the client is still connected: a batch has either finished and
    /// flushed before the rollback, or it waits and then sees the restored state.
    /// </summary>
    public async Task RestoreSnapshotAsync(
        string account, PlayerProgressSnapshot snapshot, CancellationToken ct)
    {
        var key = Key(account);
        var entry = EntryFor(key);
        await entry.Gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            snapshot.ApplyTo(entry.Progress);
            SeedDerived(entry.Progress);
            var restored = PlayerProgressSnapshot.From(entry.Progress);
            await repository.SaveAsync(key, restored, ct).ConfigureAwait(false);
            entry.Loaded = true;
            // Without this the next poll would compare against the pre-rollback fingerprint and
            // rewrite the very state the rollback just removed.
            entry.Written = restored.Fingerprint();
            entry.Warned = false;
            logger.LogInformation("rolled back progress for {Account}", key);
        }
        finally
        {
            entry.Gate.Release();
        }
    }

    /// <summary>
    /// GM 控制台「存档」页的写 mark（<c>save put</c>）：把当前账号的整份存档拍成一条
    /// save_snapshot 记录。跟 <see cref="CaptureSnapshotAsync"/> 的区别只在 gate：GM 通道本身就在
    /// 连接批处理的 account gate 里跑，这里再等一次会自己卡死自己，所以要求调用方已经拿着 gate。
    /// 同名 label 的旧 mark 先删掉，这样一个槽位永远只对应一条记录。
    /// </summary>
    public async Task<SaveSnapshotRow> PutMarkUnderGateAsync(
        string account, string label, CancellationToken ct)
    {
        var key = Key(account);
        var entry = EntryFor(key);
        GetOrCreate(key);
        foreach (var old in await repository.ListSnapshotsAsync(key, ct).ConfigureAwait(false))
        {
            if (string.Equals(old.Label, label, StringComparison.Ordinal))
                await repository.DeleteSnapshotAsync(old.Id, key, ct).ConfigureAwait(false);
        }
        var snapshot = PlayerProgressSnapshot.From(entry.Progress);
        var row = await repository.CreateSnapshotAsync(key, label, snapshot, ct).ConfigureAwait(false);
        logger.LogInformation("GM mark {Mark} ({Label}) saved for {Account}", row.Id, label, key);
        return row;
    }

    /// <summary>
    /// GM 控制台「读档」页的 rollback（<c>save load</c>）：语义与 <see cref="RestoreSnapshotAsync"/>
    /// 完全一致（含指纹重置），同样要求调用方已持有 account gate。返回 null 表示成功，
    /// 否则是一条可以直接显示在控制台里的原因。
    /// </summary>
    public async Task<string?> LoadMarkUnderGateAsync(string account, long markId, CancellationToken ct)
    {
        var key = Key(account);
        var entry = EntryFor(key);
        var detail = await repository.LoadSnapshotAsync(markId, key, ct).ConfigureAwait(false);
        if (!detail.Found) return $"mark {markId} not found";
        if (!detail.Readable || detail.Snapshot is null) return $"mark {markId} is in an unreadable format";
        detail.Snapshot.ApplyTo(entry.Progress);
        SeedDerived(entry.Progress);
        var restored = PlayerProgressSnapshot.From(entry.Progress);
        await repository.SaveAsync(key, restored, ct).ConfigureAwait(false);
        entry.Loaded = true;
        // Same reason as RestoreSnapshotAsync: without moving the fingerprint the next poll would
        // treat the old in-memory state as newer than disk and write the rollback away.
        entry.Written = restored.Fingerprint();
        entry.Warned = false;
        logger.LogInformation("GM console rolled {Account} back to mark {Mark}", key, markId);
        return null;
    }

    // ---- GM 控制台「导入 / 导出存档」----------------------------------------------------------
    // 和 put/load 一样运行在 GM 通道已持有的 account gate 里，所以直接读写 entry.Progress。
    // 导出把当前 aggregate 的 snapshot JSON 包上账号/时间/校验和写进 Saves:TransferDir；
    // 导入读回同一个 envelope、校验 sha256，再走与 save load 相同的 ApplyTo/SeedDerived/指纹重置。

    private static string TransferSha256(string payload) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();

    private static string SafeTransferToken(string account)
    {
        var token = new StringBuilder(account.Length);
        foreach (var ch in account)
            token.Append(char.IsLetterOrDigit(ch) || ch is '-' or '_' ? ch : '_');
        return token.Length == 0 ? "account" : token.ToString();
    }

    private static string? NewestTransferFile(string dir)
    {
        if (!Directory.Exists(dir)) return null;
        return new DirectoryInfo(dir).GetFiles("*.json", SearchOption.TopDirectoryOnly)
            .OrderByDescending(file => file.LastWriteTimeUtc)
            .ThenByDescending(file => file.Name, StringComparer.Ordinal)
            .FirstOrDefault()?.FullName;
    }

    /// <summary>
    /// GM 控制台「导出存档」：把当前账号的整份存档写成 Saves:TransferDir 下的一个 JSON 文件，
    /// 返回完整路径供控制台显示。调用方必须已经持有 account gate。
    /// </summary>
    public async Task<string> ExportTransferUnderGateAsync(string account, CancellationToken ct)
    {
        var dir = repository.TransferDirectory;
        if (string.IsNullOrWhiteSpace(dir))
            throw new InvalidOperationException("Saves:TransferDir is not configured");
        var key = Key(account);
        GetOrCreate(key);
        var entry = EntryFor(key);
        var snapshot = PlayerProgressSnapshot.From(entry.Progress);
        var payload = ProgressRepository.SerializeSnapshotPayload(snapshot);
        var file = new SaveTransferFile
        {
            Schema = SaveTransferFile.CurrentSchema,
            Game = "StarTrack-Offline",
            Account = key,
            ExportedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            SnapshotFormat = ProgressRepository.SnapshotPayloadFormat,
            PlayerLevel = snapshot.PlayerLevel,
            Quests = snapshot.Quests.Count,
            Roles = snapshot.OwnedRoles.Count,
            Sha256 = TransferSha256(payload),
            Payload = payload,
        };
        Directory.CreateDirectory(dir);
        var name = $"StarTrack-save-{SafeTransferToken(key)}-{DateTime.Now:yyyyMMdd-HHmmssfff}.json";
        var path = Path.Combine(dir, name);
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(file), ct).ConfigureAwait(false);
        logger.LogInformation("exported save for {Account} to {Path}", key, path);
        return path;
    }

    /// <summary>
    /// GM 控制台「导入存档」：fileName 为空取 TransferDir 里最新的 .json，否则按文件名取；
    /// 校验成功后覆盖当前账号并返回文件名，失败返回一句可以直接显示的原因。调用方必须已经
    /// 持有 account gate。
    /// </summary>
    public async Task<(bool Ok, string Message)> ImportTransferUnderGateAsync(
        string account, string? fileName, CancellationToken ct)
    {
        var dir = repository.TransferDirectory;
        if (string.IsNullOrWhiteSpace(dir))
            return (false, "Saves:TransferDir is not configured");
        string path;
        if (string.IsNullOrWhiteSpace(fileName))
        {
            var newest = NewestTransferFile(dir);
            if (newest is null) return (false, $"no exported save in {dir}");
            path = newest;
        }
        else
        {
            var requested = fileName.Trim();
            var safe = Path.GetFileName(requested);
            if (safe.Length == 0 || !string.Equals(safe, requested, StringComparison.Ordinal))
                return (false, "file name must not contain a path");
            path = Path.Combine(dir, safe);
            if (!File.Exists(path)) return (false, $"'{safe}' not found in {dir}");
        }

        SaveTransferFile? file;
        try
        {
            var text = await File.ReadAllTextAsync(path, ct).ConfigureAwait(false);
            file = JsonSerializer.Deserialize<SaveTransferFile>(text);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return (false, "cannot read export file: " + ex.Message);
        }
        if (file is null || file.Schema != SaveTransferFile.CurrentSchema)
            return (false, "not a StarTrack Offline save export");
        if (string.IsNullOrEmpty(file.Payload) || file.SnapshotFormat <= 0)
            return (false, "export file has no snapshot payload");
        if (!string.Equals(TransferSha256(file.Payload), file.Sha256, StringComparison.OrdinalIgnoreCase))
            return (false, "export file checksum mismatch");
        var snapshot = ProgressRepository.ParseSnapshotPayload(file.Payload, file.SnapshotFormat);
        if (snapshot is null)
            return (false, $"unsupported snapshot format {file.SnapshotFormat}");

        var key = Key(account);
        GetOrCreate(key);
        var entry = EntryFor(key);
        snapshot.ApplyTo(entry.Progress);
        SeedDerived(entry.Progress);
        var restored = PlayerProgressSnapshot.From(entry.Progress);
        if (repository.IsEnabled)
        {
            await repository.SaveAsync(key, restored, ct).ConfigureAwait(false);
            entry.Loaded = true;
        }
        // Same reason as LoadMarkUnderGateAsync: move the written fingerprint or the next poll
        // rewrites the pre-import state over the import.
        entry.Written = restored.Fingerprint();
        entry.Warned = false;
        var name = Path.GetFileName(path);
        logger.LogInformation("imported save {File} into {Account}", name, key);
        return (true, name);
    }

    /// <summary>GM 控制台「存档」页列槽位用；不碰内存里的 aggregate，不需要 gate。</summary>
    public Task<IReadOnlyList<SaveSnapshotRow>> ListMarksAsync(string account, CancellationToken ct) =>
        repository.ListSnapshotsAsync(Key(account), ct);

    /// <summary>GM 控制台「存档」页删 mark 用。</summary>
    public Task<bool> DeleteMarkAsync(string account, long markId, CancellationToken ct) =>
        repository.DeleteSnapshotAsync(markId, Key(account), ct);

    /// <summary>
    /// Writes only when the aggregate differs from what is on disk. The client polls read-only
    /// channels every few seconds -- tens of thousands of those per session -- and none of them
    /// may turn into a save.
    /// </summary>
    public Task FlushIfChangedAsync(string account, PlayerProgress progress, CancellationToken ct) =>
        WriteAsync(account, progress, force: false, ct);

    /// <summary>Unconditional write, for the last chance a disconnect gives before the session dies.</summary>
    public Task FlushAsync(string account, PlayerProgress progress, CancellationToken ct) =>
        WriteAsync(account, progress, force: true, ct);

    private static string SerializeBattle(BattleResumeState? battle) =>
        battle is null ? "" : JsonSerializer.Serialize(battle);

    /// <summary>
    /// Saves only the live fight's resume row (save_battle). Called after battle turn RPCs, whose
    /// only persistent change is the action snapshot; a full snapshot/rewrite here costs seconds
    /// on the offline Android runtime. Returns false when no save_player row exists yet, so the
    /// caller can fall back to a normal full flush.
    /// </summary>
    public async Task<bool> SaveBattleOnlyIfChangedAsync(string account, PlayerProgress progress, CancellationToken ct)
    {
        if (!repository.IsEnabled) return true;
        var key = Key(account);
        if (!_players.TryGetValue(key, out var entry)) return true;
        var battle = progress.BattleResume;
        var signature = SerializeBattle(battle);
        if (entry.WrittenBattle == signature) return true;
        var saved = await repository.SaveBattleAsync(key, battle, ct).ConfigureAwait(false);
        if (!saved) return false;
        entry.WrittenBattle = signature;
        return true;
    }

    private async Task WriteAsync(string account, PlayerProgress progress, bool force, CancellationToken ct)
    {
        if (!repository.IsEnabled) return;
        var key = Key(account);
        if (!_players.TryGetValue(key, out var entry)) return;

        var snapshot = PlayerProgressSnapshot.From(progress);
        var fingerprint = snapshot.Fingerprint();
        if (!force && fingerprint == entry.Written) return;

        try
        {
            await repository.SaveAsync(key, snapshot, ct).ConfigureAwait(false);
            entry.Written = fingerprint;
            entry.WrittenBattle = SerializeBattle(progress.BattleResume);
            logger.LogInformation("saved progress for {Account}", key);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The session must never see a disk problem, and Written stays untouched so the next
            // batch retries. One warning per account: a full disk would otherwise log per poll.
            if (!entry.Warned)
            {
                entry.Warned = true;
                logger.LogWarning(ex, "could not save progress for {Account}; will keep retrying", key);
            }
        }
    }

    /// <summary>
    /// Every account with a save, expressed as the social directory row other accounts see. Live
    /// accounts are read under their gate; accounts nobody has opened since boot are rebuilt from
    /// their snapshot through the same preview path a rehearsal uses.
    /// </summary>
    public async Task<IReadOnlyList<SocialProfile>> ListSocialProfilesAsync(CancellationToken ct)
    {
        if (!repository.IsEnabled) return [];
        var rows = await repository.ListAccountsAsync(ct).ConfigureAwait(false);
        var profiles = new List<SocialProfile>();
        foreach (var row in rows)
        {
            var key = Key(row.Account);
            if (_players.TryGetValue(key, out var live) && live.Loaded && live.Gate.Wait(0))
            {
                try
                {
                    profiles.Add(SocialProfile.From(live.Progress, key));
                }
                finally
                {
                    live.Gate.Release();
                }
                continue;
            }
            var snapshot = repository.Load(key);
            if (snapshot is null) continue;
            profiles.Add(SocialProfile.From(PreviewProgress(snapshot), key));
        }
        SocialStore.OverlayProfiles(profiles);
        return profiles;
    }

    /// <summary>
    /// The account's current party as ranking/roster RoleData JSON. The live account is read under
    /// its non-blocking gate; an offline account goes through the same preview path as the social
    /// directory, so its equipment and orbment are derived exactly as at login.
    /// </summary>
    public string TeamSnapshotJson(string account)
    {
        var key = Key(account);
        if (_players.TryGetValue(key, out var live) && live.Loaded && live.Gate.Wait(0))
        {
            try
            {
                return TeamSnapshot.Json(live.Progress, live.Progress.TeamSelect);
            }
            finally
            {
                live.Gate.Release();
            }
        }
        var snapshot = repository.Load(key);
        if (snapshot is null) return "[[],[]]";
        var preview = PreviewProgress(snapshot);
        return TeamSnapshot.Json(preview, preview.TeamSelect);
    }

    /// <summary>
    /// The account's remaining guild donation batches today. Each member account keeps its own
    /// quota; live accounts are read under their non-blocking gate, offline ones from their save.
    /// </summary>
    public uint GuildDonationRemaining(string account, string today)
    {
        var key = Key(account);
        if (_players.TryGetValue(key, out var live) && live.Loaded && live.Gate.Wait(0))
        {
            try
            {
                return GameSession.GuildDonationRemaining(live.Progress.Guild, today);
            }
            finally
            {
                live.Gate.Release();
            }
        }
        var snapshot = repository.Load(key);
        if (snapshot is null) return (uint)GameSession.GuildDonationQuota;
        return GameSession.GuildDonationRemaining(PreviewProgress(snapshot).Guild, today);
    }

    /// <summary>
    /// Derives a new account from an existing save: the same progress under a new login, a new
    /// 行动代号 and (optionally) a different 米拉 balance, so the multi-account social channels
    /// (friends, chat, ranking, tutor) have other players without a second client. Refuses when the
    /// target account already exists or another account already holds the chosen name.
    /// </summary>
    public async Task<(bool Ok, string Error)> CloneAccountAsync(
        string source, string target, string playerName, string password, int? miraOverride, CancellationToken ct)
    {
        var sourceKey = Key(source);
        var targetKey = Key(target);
        var name = playerName.Trim();
        if (targetKey.Length == 0 || targetKey == "anonymous") return (false, "目标账号名无效");
        if (targetKey == sourceKey) return (false, "目标账号不能与来源相同");
        if (name.Length == 0) return (false, "需要新的行动代号");
        if (password.Length == 0) password = "titan";

        if (repository.IsEnabled)
        {
            var rows = await repository.ListAccountsAsync(ct).ConfigureAwait(false);
            if (rows.Any(row => row.Account == targetKey)) return (false, $"账号 {targetKey} 已存在");
        }
        if (_players.TryGetValue(targetKey, out var existing) && existing.Loaded &&
            existing.Progress.PlayerName.Length > 0)
            return (false, $"账号 {targetKey} 已存在");

        PlayerProgressSnapshot sourceSnapshot;
        var sourceEntry = EntryFor(sourceKey);
        await sourceEntry.Gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            GetOrCreate(sourceKey);
            sourceSnapshot = PlayerProgressSnapshot.From(sourceEntry.Progress);
        }
        finally
        {
            sourceEntry.Gate.Release();
        }
        if (sourceSnapshot.OwnedRoles.Count == 0) return (false, $"来源账号 {sourceKey} 没有存档");

        lock (_nameGate)
        {
            foreach (var (owner, entry) in _players)
                if (owner != targetKey && entry.Progress.PlayerName == name)
                    return (false, $"行动代号「{name}」已被占用");
            if (repository.PlayerNameExists(name, targetKey))
                return (false, $"行动代号「{name}」已被占用");
        }

        // 新账号只改身份与（可选）米拉：来源的推进进度原样带过去，改名次数记成 1 让端上不再弹起名页。
        var clone = sourceSnapshot with
        {
            PlayerName = name,
            NameChangeCount = Math.Max(1, sourceSnapshot.NameChangeCount),
            Mira = miraOverride ?? sourceSnapshot.Mira,
        };

        var targetEntry = EntryFor(targetKey);
        await targetEntry.Gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            clone.ApplyTo(targetEntry.Progress);
            SeedDerived(targetEntry.Progress);
            var restored = PlayerProgressSnapshot.From(targetEntry.Progress);
            if (repository.IsEnabled)
                await repository.SaveAsync(targetKey, restored, ct).ConfigureAwait(false);
            targetEntry.Loaded = true;
            targetEntry.Written = restored.Fingerprint();
            targetEntry.Warned = false;

            var credential = AccountCredentials.Create(password);
            if (repository.IsEnabled)
                await repository.SaveCredentialAsync(targetKey, credential.Salt, credential.Hash, ct)
                    .ConfigureAwait(false);
            else
                _memoryCredentials[targetKey] = credential;

            SocialStore.Publish(SocialProfile.From(targetEntry.Progress, targetKey));
        }
        finally
        {
            targetEntry.Gate.Release();
        }

        logger.LogInformation("cloned progress from {Source} to {Target} as {Name}", sourceKey, targetKey, name);
        return (true, "");
    }

    private static string Fingerprint(PlayerProgress progress) => PlayerProgressSnapshot.From(progress).Fingerprint();
}

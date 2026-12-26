using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The persisted half of a player, flattened into ordered rows so the same shape maps onto the
/// save tables one to one.
/// </summary>
/// <remarks>
/// TrainingOwner is deliberately absent: that Guid names whichever live socket owns a training run,
/// and <see cref="GameSession.ExecuteTraining"/> refuses every training while it is set, so a save
/// carrying one would lock the account out of training for good.
/// </remarks>
public sealed record PlayerProgressSnapshot(
    int ActionAp,
    int Cash,
    int Mira,
    int PlayerLevel,
    int PlayerXp,
    int RoleMaxNumber,
    int RoleAdditionalNumber,
    IReadOnlyList<PlayerProgressSnapshot.QuestRow> Quests,
    IReadOnlyList<int> OwnedRoles,
    IReadOnlyList<PlayerProgressSnapshot.RoleDesignRow> RoleDesigns,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> Items,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> ExtraCurrencies,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> TrainingEntrance,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> TrainingReward,
    IReadOnlyList<PlayerProgressSnapshot.LoginBonusRow> LoginBonuses,
    IReadOnlyList<PlayerProgressSnapshot.MailRow> Mails,
    long NextMailUid,
    IReadOnlyList<PlayerProgressSnapshot.OrbmentRow> Orbments,
    IReadOnlyList<PlayerProgressSnapshot.InnateEquipmentRow> InnateEquipment,
    IReadOnlyList<PlayerProgressSnapshot.WornEquipmentRow> WornEquipment,
    IReadOnlyList<PlayerProgressSnapshot.ItemWearRow> ItemWearCounts,
    IReadOnlyList<PlayerProgressSnapshot.ItemEnhancementRow> ItemEnhancements,
    IReadOnlyList<PlayerProgressSnapshot.QuartzRow> QuartzCells,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> ShopSold,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> FreeApReceived,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> Achievements,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> AchievementClaims,
    IReadOnlyList<PlayerProgressSnapshot.NotificationRow> Notifications,
    IReadOnlyList<PlayerProgressSnapshot.QuestKillRow> QuestKills,
    IReadOnlyList<PlayerProgressSnapshot.RoleGrowthRow> RoleGrowth,
    IReadOnlyList<int> LockedRoles,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> GachaPulls,
    IReadOnlyList<PlayerProgressSnapshot.GachaRoleRow> GachaHistory,
    IReadOnlyList<int> GachaEver,
    IReadOnlyList<PlayerProgressSnapshot.MonsterRow> MonsterBook,
    int CombatTimes,
    int CombatVictories,
    PlayerProgressSnapshot.GuildRow? Guild,
    IReadOnlyList<PlayerProgressSnapshot.GuildBuildRow> GuildBuilds,
    IReadOnlyList<PlayerProgressSnapshot.GuildRankRow> GuildRanks,
    IReadOnlyList<PlayerProgressSnapshot.TowerSlotRow> TowerRoles,
    IReadOnlyList<PlayerProgressSnapshot.TowerCoordRow> TowerCoords,
    int TowerKeys,
    int TowerKeyStamp,
    IReadOnlyList<PlayerProgressSnapshot.ProgressiveRow> Progressives,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> MallBought,
    int AirshipRank,
    IReadOnlyList<int> AirshipGates,
    IReadOnlyList<PlayerProgressSnapshot.AirshipCabinRow> AirshipCabins,
    int CarnivalStartTime,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> CarnivalReceived,
    IReadOnlyList<PlayerProgressSnapshot.CountRow> CarnivalCounters,
    int ChallengeHighScore,
    int ChallengeTotalDamage,
    int ChallengeRewardsGot,
    int ChallengeBattlesLeft,
    string ChallengeDay,
    int ActionApStamp,
    string PlayerName,
    int NameChangeCount,
    IReadOnlyList<int> SettledTriggers,
    IReadOnlyList<int> SeenTutorials,
    IReadOnlyList<PlayerProgressSnapshot.DeploymentRow> Deployments,
    IReadOnlyList<PlayerProgressSnapshot.CraftRow> Crafts,
    IReadOnlyList<PlayerProgressSnapshot.AttrBonusRow> AttrBonuses,
    IReadOnlyList<PlayerProgressSnapshot.StarPlateRow> StarPlates,
    IReadOnlyList<PlayerProgressSnapshot.StarStoneRow> StarStones,
    int CombatCommon = 0,
    int CombatSBreaks = 0,
    int CityId = 101,
    int MapId = 101,
    string DailyQuestCycle = "",
    IReadOnlyList<int>? VisitedCities = null,
    IReadOnlyList<int>? VisitedMaps = null,
    string Market = "",
    string DailyAchievement = "",
    BattleResumeState? BattleResume = null,
    IReadOnlyList<PlayerProgressSnapshot.CountRow>? StorageItems = null,
    IReadOnlyList<PlayerProgressSnapshot.CountRow>? GachaProgress = null,
    IReadOnlyList<PlayerProgressSnapshot.CountRow>? GachaDaily = null,
    int BackpackBuys = 0,
    int StorageBuys = 0,
    IReadOnlyList<PlayerProgressSnapshot.RoleAvatarRow>? RoleAvatars = null,
    int ChallengePaidCount = 0,
    int ChallengeGuildTotal = 0,
    int ChallengeClaimedWorldLower = 0,
    int ChallengeClaimedGuildLower = 0,
    IReadOnlyList<int>? GachaPerfect = null,
    IReadOnlyList<PlayerProgressSnapshot.CountRow>? TrainingEntranceDay = null,
    string TrainingEntranceCycle = "",
    IReadOnlyList<PlayerProgressSnapshot.KizunaRow>? Kizuna = null,
    IReadOnlyList<PlayerProgressSnapshot.TeamSlotRow>? Teams = null,
    int TeamSelect = 1,
    string Arena = "",
    string ApBuy = "",
    string Dungeon = "",
    IReadOnlyList<PlayerProgressSnapshot.GachaPreviewRow>? GachaPreview = null)
{
    public sealed record QuestRow(int Id, int Status, int CompletedStep, int PendingStep);

    /// <summary>
    /// One monster the account has met and/or analyzed. Meet is the encounter count the 图鉴's
    /// 已遇表 stores; Watched is the analyze flag the battle watch panel gates its cards on.
    /// </summary>
    public sealed record MonsterRow(int MobId, int Meet, bool Watched = false);

    /// <summary>
    /// The guild's own row, or null while the account has none. The roster is not here because it is
    /// not state: the only member is the account itself, at the only rank, so the sync rebuilds it.
    /// </summary>
    public sealed record GuildRow(
        string Uid, string Name, string AdText, string QQ, string Comment,
        int Area, int EditTime, int UpdateTime, string DonationDate, int DonationsUsed);

    /// <summary>
    /// One facility. Type is the client's BuildType -- 0 for the 车间 ladder, 1..3 for the three 装备
    /// tabs -- which is also which of GuildInfo's four dictionaries the sync writes it into. Active
    /// only means anything on a 车间 row: the equipment tabs have no 发动 button.
    /// </summary>
    public sealed record GuildBuildRow(int Group, int Type, int Level, int Xp, bool Active);

    /// <summary>One of the six custom rank titles, keyed 1..6 like the client's rank_label.</summary>
    public sealed record GuildRankRow(int Rank, string Label);

    /// <summary>
    /// One filled slot of one tower group's board. Slot is the index in the uid list the client pops
    /// whole, which is what makes the front four the fighting row and the rest its reserve.
    /// </summary>
    public sealed record TowerSlotRow(int Group, int Slot, string Uid);

    /// <summary>
    /// One number of one group's deployment row -- four interleaved x,y pairs, the length the client
    /// pads and trims to whatever it is sent.
    /// </summary>
    public sealed record TowerCoordRow(int Group, int Pos, int Value);

    /// <summary>
    /// One number of one team board's 布阵 row. Team is the client's 1-based board index and Pos is
    /// the slot in its eight-int row (four interleaved x,y pairs), so the table is the same shape as
    /// the tower's and a missing (team, pos) simply falls back to the default row.
    /// </summary>
    public sealed record DeploymentRow(int Team, int Pos, int Value);

    /// <summary>
    /// One slot of one team board's two 编成 rows. Team is the client's 1-based board index, Row 0
    /// is the starter row and Row 1 the 辅佐 support row, Pid 0 is an empty slot. A team absent from
    /// the rows has never been saved.
    /// </summary>
    public sealed record TeamSlotRow(int Team, int Row, int Slot, int Pid);

    /// <summary>How far one <c>progressive_data</c> ladder has walked, and when it last moved.</summary>
    public sealed record ProgressiveRow(int Id, int Count, int LastUpdate);

    /// <summary>
    /// One owned cabin, wherever it sits. Stored is which of the client's two maps the slot belongs
    /// to: false is the ship's gate slot, true the hold.
    /// </summary>
    public sealed record AirshipCabinRow(
        int Slot, bool Stored, int CabinId, int Level, int ExpireStamp,
        string CrewJson = "", string TechJson = "", string ProduceJson = "",
        string ExpeditionJson = "");

    public sealed record AirshipProduceLineRow(
        int Line, int RecipeId, int TotalSeconds, int FinishStamp, int Count);

    public sealed record AirshipExpeditionRow(
        int ExpeditionId, int FinishStamp, int LevelValue, int LuckValue,
        IReadOnlyList<int> Members, bool UsedMira, bool UsedItem);

    /// <summary>One mob credited to one quest's live pending step: the journal's killed/count pair.</summary>
    public sealed record QuestKillRow(int QuestId, int MobId, int Count);

    /// <summary>How far 喂号 has walked one character. Absent from the archive means still Lv1.</summary>
    public sealed record RoleGrowthRow(int RoleId, int Level, int Xp);

    /// <summary>One extra costume unlocked by 换装觉醒: one instance pid, one avatar id, its level.</summary>
    public sealed record RoleAvatarRow(int RoleId, int AvatarId, int Level);

    /// <summary>One 辅佐官 slot: the leader, the order slot and the member instance pid.</summary>
    public sealed record KizunaRow(int RoleId, int Pos, int MemberId);

    /// <summary>
    /// One craft group's ledger. Only the skills that sit above their first level are written: the
    /// client fills every other group member in from `craft_learning` (Craft.GetCrafts, Craft.cs:103).
    /// </summary>
    public sealed record CraftRow(int Group, IReadOnlyList<int> Skills);

    /// <summary>One 潜力 point: RoleData.attr_bonus[AttrId] = Point for one instance.</summary>
    public sealed record AttrBonusRow(int RoleId, int AttrId, int Point);

    /// <summary>
    /// One instance's 星盘: its role group, the LINE it is showing, and the LINEs it has paid to open.
    /// A plate with nothing open still needs its row, because the panel's own default is "no LINE" and
    /// the role group is what tells the server which LINEs exist at all.
    /// </summary>
    public sealed record StarPlateRow(
        int RoleId, int RoleGroup, int ChooseSlot,
        IReadOnlyList<int> OpenSlots, IReadOnlyList<int[]> Sockets);

    /// <summary>One 星石 instance. The sid is its bag slot, and the uid the client keys it by is derived from it.</summary>
    public sealed record StarStoneRow(
        int Sid, int ItemId, int DesignId, int Bag, int Level, int Xp,
        int InsertedRole, string Attrs);

    /// <summary>
    /// One instance whose pid is not its design id -- a duplicate character. Only those rows are
    /// written; a pid absent here reads as its own design row, which is every save from before the
    /// bag could hold two copies of one character.
    /// </summary>
    public sealed record RoleDesignRow(int Pid, int Design);

    /// <summary>How many copies one box has handed out of one role: the bag's taken ledger.</summary>
    public sealed record GachaRoleRow(int BoxId, int RoleId, int Amount);

    /// <summary>One slot of an unbought perfect-recruitment preview: ten rows per previewed box.</summary>
    public sealed record GachaPreviewRow(int BoxId, int Pos, int RoleId);

    public sealed record CountRow(int Id, int Amount);

    /// <summary>How far one login bonus group has walked, and the date of its last claim.</summary>
    public sealed record LoginBonusRow(int Group, int DaysClaimed, string? LastClaimDate);

    /// <summary>One notifier row: the design id the client draws, its arrival time and its read flag.</summary>
    public sealed record NotificationRow(int Id, int Time, bool Read);

    /// <summary>One mailbox entry. GiftBoxId is what receiving it pays.</summary>
    public sealed record MailRow(
        string Uid, int MailId, int GiftBoxId, long Timestamp, bool Read);

    /// <summary>One character's sockets. The master rides on MasterSid, the other six on Sockets.</summary>
    public sealed record OrbmentRow(int RoleId, int LayoutId, int MasterSid, IReadOnlyList<SocketRow> Sockets);

    /// <summary>An innate weapon or armor: Type is EquipmentType, Id an R_DesignEquipmentRow id.</summary>
    public sealed record InnateEquipmentRow(int RoleId, int Type, int Id, int Level);

    /// <summary>A worn item. Slot is EquipmentItemType; ItemId is the bag identity.</summary>
    public sealed record WornEquipmentRow(
        int RoleId, int Slot, int ItemId, string Uid, int Level, int Xp, int EquippedTimes);

    /// <summary>Remaining free wears of a bag copy of an enhanced item.</summary>
    public sealed record ItemWearRow(int ItemId, int EquippedTimes);

    /// <summary>The 工房 level and experience a bag identity hands to its next wear.</summary>
    public sealed record ItemEnhancementRow(int ItemId, int Level, int Xp);

    /// <summary>A socket the player has touched: its rank, and the cell in it when one is filled.</summary>
    public sealed record SocketRow(int Socket, int Rank, int Sid);

    /// <summary>One quartz cell. PushedBag is what the client was last told, so it does not belong here.</summary>
    public sealed record QuartzRow(int Sid, int ItemId, int Bag);

    public static PlayerProgressSnapshot From(PlayerProgress progress) => new(
        progress.ActionAp,
        progress.Cash,
        progress.Mira,
        progress.PlayerLevel,
        progress.PlayerXp,
        progress.RoleMaxNumber,
        progress.RoleAdditionalNumber,
        progress.Quests.Values.OrderBy(q => q.Id)
            .Select(q => new QuestRow(q.Id, q.Status, q.CompletedStep, q.PendingStep)).ToList(),
        progress.OwnedRoles.OrderBy(id => id).ToList(),
        progress.RoleDesigns.Where(pair => pair.Key != pair.Value).OrderBy(pair => pair.Key)
            .Select(pair => new RoleDesignRow(pair.Key, pair.Value)).ToList(),
        CountRows(progress.Items),
        CountRows(progress.ExtraCurrencies),
        CountRows(progress.TrainingEntrance),
        CountRows(progress.TrainingReward),
        progress.LoginBonuses.Values.OrderBy(group => group.Group)
            .Select(group => new LoginBonusRow(group.Group, group.DaysClaimed, group.LastClaimDate)).ToList(),
        progress.Mails
            .Select(mail => new MailRow(mail.Uid, mail.MailId, mail.GiftBoxId, mail.Timestamp, mail.Read))
            .ToList(),
        progress.NextMailUid,
        progress.Orbments.Values.OrderBy(o => o.RoleId).Select(OrbmentRowFrom).ToList(),
        progress.Equipment.Values
            .SelectMany(record => Enumerable.Range(0, EquipmentTables.TypeCount)
                .Where(type => record.InnateId(type) != 0)
                .Select(type => new InnateEquipmentRow(
                    record.RoleId, type, record.InnateId(type), record.InnateLevel(type))))
            .OrderBy(row => row.RoleId).ThenBy(row => row.Type).ToList(),
        progress.Equipment.Values
            .SelectMany(record => record.Worn.Select(pair => new WornEquipmentRow(
                record.RoleId, pair.Key, pair.Value.ItemId, pair.Value.Uid,
                pair.Value.Level, pair.Value.Xp, pair.Value.EquippedTimes)))
            .OrderBy(row => row.RoleId).ThenBy(row => row.Slot).ToList(),
        progress.ItemWearCounts.OrderBy(pair => pair.Key)
            .Select(pair => new ItemWearRow(pair.Key, pair.Value)).ToList(),
        progress.ItemEnhancements.OrderBy(pair => pair.Key)
            .Select(pair => new ItemEnhancementRow(pair.Key, pair.Value.Level, pair.Value.Xp)).ToList(),
        progress.QuartzCells.Values.Where(c => c.ItemId != 0).OrderBy(c => c.Sid)
            .Select(c => new QuartzRow(c.Sid, c.ItemId, c.Bag)).ToList(),
        CountRows(progress.ShopSold),
        CountRows(progress.FreeApReceived),
        CountRows(progress.Achievements),
        CountRows(progress.AchievementClaims),
        progress.Notifications.Values.OrderBy(entry => entry.Id)
            .Select(entry => new NotificationRow(entry.Id, entry.Time, entry.Read)).ToList(),
        progress.Quests.Values
            .SelectMany(quest => quest.KilledMobs.Select(pair =>
                new QuestKillRow(quest.Id, pair.Key, pair.Value)))
            .OrderBy(row => row.QuestId).ThenBy(row => row.MobId).ToList(),
        // Only a character a training run has touched has a track; everyone else is still the copy it
        // arrived as, which is what the absence of a row means on the way back in.
        progress.Roles.Values.OrderBy(growth => growth.RoleId)
            .Select(growth => new RoleGrowthRow(growth.RoleId, growth.Level, growth.Xp)).ToList(),
        progress.LockedRoles.Order().ToList(),
        CountRows(progress.GachaPulls),
        progress.GachaHistory.OrderBy(box => box.Key)
            .SelectMany(box => box.Value.OrderBy(role => role.Key)
                .Select(role => new GachaRoleRow(box.Key, role.Key, role.Value))).ToList(),
        progress.GachaEver.Order().ToList(),
        progress.MonsterBookMeet.Keys.Union(progress.MonsterBookWatch.Keys).OrderBy(id => id)
            .Select(id => new MonsterRow(id,
                progress.MonsterBookMeet.GetValueOrDefault(id),
                progress.MonsterBookWatch.ContainsKey(id))).ToList(),
        progress.CombatTimes,
        progress.CombatVictories,
        progress.Guild.HasGuild ? GuildRowFrom(progress.Guild) : null,
        GuildBuildRows(progress.Guild),
        progress.Guild.RankLabels.OrderBy(title => title.Key)
            .Select(title => new GuildRankRow(title.Key, title.Value)).ToList(),
        // The tower board and its coordinates are two lists the client keeps side by side rather than
        // one row per slot: eight uid slots against four x,y pairs, so neither can be the other's index.
        progress.Tower.Teams.OrderBy(pair => pair.Key)
            .SelectMany(pair => pair.Value.Select((uid, slot) => new TowerSlotRow(pair.Key, slot, uid)))
            .ToList(),
        progress.Tower.Deployments.OrderBy(pair => pair.Key)
            .SelectMany(pair => pair.Value.Select((value, pos) => new TowerCoordRow(pair.Key, pos, value)))
            .ToList(),
        progress.Tower.KeyCount,
        progress.Tower.KeyStamp,
        progress.Progressives.OrderBy(pair => pair.Key)
            .Select(pair => new ProgressiveRow(pair.Key, pair.Value.Count, pair.Value.LastUpdate)).ToList(),
        CountRows(progress.MallBought),
        progress.Airship.ShipRank,
        progress.Airship.UnlockedGates.Order().ToList(),
        [
            .. progress.Airship.ShipCabins.OrderBy(pair => pair.Key).Select(pair =>
                CabinRowFrom(pair.Key, false, pair.Value)),
            .. progress.Airship.StorageCabins.OrderBy(pair => pair.Key).Select(pair =>
                CabinRowFrom(pair.Key, true, pair.Value)),
        ],
        progress.CarnivalStartTime,
        CountRows(progress.CarnivalReceived),
        CountRows(progress.CarnivalCounters),
        progress.Challenge.HighScore,
        progress.Challenge.TotalDamage,
        progress.Challenge.RewardsGot,
        progress.Challenge.BattlesLeft,
        progress.Challenge.Day,
        progress.ActionApStamp,
        progress.PlayerName,
        progress.NameChangeCount,
        progress.SettledTriggers.Order().ToList(),
        progress.SeenTutorials.Order().ToList(),
        progress.Deployments.OrderBy(pair => pair.Key)
            .SelectMany(pair => pair.Value.Select(
                (value, pos) => new DeploymentRow(pair.Key, pos, value)))
            .ToList(),
        progress.Crafts.OrderBy(pair => pair.Key)
            .Select(pair => new CraftRow(pair.Key, pair.Value.Order().ToList())).ToList(),
        progress.AttrBonuses.OrderBy(pair => pair.Key)
            .SelectMany(pair => pair.Value.OrderBy(attr => attr.Key)
                .Select(attr => new AttrBonusRow(pair.Key, attr.Key, attr.Value))).ToList(),
        progress.StarPlates.OrderBy(pair => pair.Key)
            .Select(pair => new StarPlateRow(
                pair.Value.RoleId, pair.Value.RoleGroup, pair.Value.ChooseSlot,
                pair.Value.OpenSlots.Order().ToList(),
                pair.Value.Sockets.OrderBy(socket => socket.Key)
                    .Select(socket => new[] { socket.Key, socket.Value }).ToList())).ToList(),
        progress.StarStones.Values.Where(stone => stone.ItemId != 0).OrderBy(stone => stone.Sid)
            .Select(stone => new StarStoneRow(
                stone.Sid, stone.ItemId, stone.DesignId, stone.Bag, stone.Level, stone.Xp,
                stone.InsertedRole,
                JsonSerializer.Serialize(stone.Attrs.OrderBy(pair => pair.Key)
                    .ToDictionary(pair => pair.Key.ToString(), pair => pair.Value)))).ToList(),
        progress.CombatCommon,
        progress.CombatSBreaks,
        progress.CityId,
        progress.MapId,
        progress.DailyQuestCycle,
        progress.VisitedCities.Order().ToList(),
        progress.VisitedMaps.Order().ToList(),
        progress.MarketState,
        JsonSerializer.Serialize(progress.DailyAchievements),
        progress.BattleResume,
        CountRows(progress.StorageItems),
        CountRows(progress.GachaProgress),
        CountRows(progress.GachaDaily),
        progress.BackpackBuys,
        progress.StorageBuys,
        progress.RoleAvatars.OrderBy(pair => pair.Key)
            .SelectMany(pair => pair.Value.OrderBy(avatar => avatar.Key)
                .Select(avatar => new RoleAvatarRow(pair.Key, avatar.Key, avatar.Value))).ToList(),
        progress.Challenge.PaidCount,
        progress.Challenge.GuildTotal,
        progress.Challenge.ClaimedWorldLower,
        progress.Challenge.ClaimedGuildLower,
        progress.GachaPerfect.Order().ToList(),
        CountRows(progress.TrainingEntranceDay),
        progress.TrainingEntranceCycle,
        progress.KizunaMembers.OrderBy(pair => pair.Key)
            .SelectMany(pair => progress.RoleKizunaMembers(pair.Key)
                .Select((member, pos) => new KizunaRow(pair.Key, pos, member))).ToList(),
        progress.Teams.OrderBy(pair => pair.Key)
            .SelectMany(pair => pair.Value.Starters.Select((pid, slot) => new TeamSlotRow(pair.Key, 0, slot, pid))
                .Concat(pair.Value.Supports.Select((pid, slot) => new TeamSlotRow(pair.Key, 1, slot, pid))))
            .ToList(),
        progress.TeamSelect,
        JsonSerializer.Serialize(progress.Arena ?? new ArenaProgress()),
        JsonSerializer.Serialize(progress.ApBuy ?? new ApBuyProgress()),
        JsonSerializer.Serialize(progress.Dungeon ?? new DungeonProgress()),
        progress.GachaPreview.OrderBy(pair => pair.Key)
            .SelectMany(pair => pair.Value.Select((roleId, pos) =>
                new GachaPreviewRow(pair.Key, pos, roleId))).ToList());

    /// <summary>
    /// Overwrites every persisted field, so the save stays the single source of truth: a row the
    /// player no longer has disappears instead of surviving as a leftover of an older archive.
    /// </summary>
    public void ApplyTo(PlayerProgress progress)
    {
        progress.ActionAp = ActionAp;
        progress.Cash = Cash;
        progress.Mira = Mira;
        progress.PlayerLevel = PlayerLevel;
        progress.PlayerXp = PlayerXp;
        progress.RoleMaxNumber = RoleMaxNumber;
        progress.RoleAdditionalNumber = RoleAdditionalNumber;

        progress.Quests.Clear();
        foreach (var row in Quests)
        {
            // QuestStatus.Startable (2) is the client's 接受 button, not a quest in hand. Keeping
            // such a row made every ContainsKey read -- accept, step hand-outs, tutorial gates --
            // treat the quest as already taken, so it can never be started.
            if (row.Status == 2) continue;
            progress.Quests[row.Id] = new PlayerProgress.QuestProgress(row.Id)
            {
                Status = row.Status,
                CompletedStep = row.CompletedStep,
                PendingStep = row.PendingStep,
            };
        }
        // The ledger rides on whichever step was pending when the account was saved; a step that has
        // ended never leaves a row behind, because CreditKills and CompleteQuestStep clear it.
        foreach (var kill in QuestKills)
            if (progress.Quests.TryGetValue(kill.QuestId, out var quest))
                quest.KilledMobs[kill.MobId] = kill.Count;

        progress.OwnedRoles.Clear();
        progress.RoleDesigns.Clear();
        foreach (var id in OwnedRoles)
        {
            progress.OwnedRoles.Add(id);
            // A pid the archive does not map is its own design row: the first copy's convention, and
            // the only reading a save from before duplicates existed can have.
            progress.RoleDesigns[id] = id;
        }
        foreach (var row in RoleDesigns) progress.RoleDesigns[row.Pid] = row.Design;
        progress.Roles.Clear();
        foreach (var growth in RoleGrowth)
            progress.Roles[growth.RoleId] = new PlayerProgress.RoleGrowth(
                growth.RoleId, growth.Level, growth.Xp);
        progress.RoleAvatars.Clear();
        foreach (var row in RoleAvatars ?? [])
        {
            if (!progress.RoleAvatars.TryGetValue(row.RoleId, out var avatars))
                progress.RoleAvatars[row.RoleId] = avatars = new Dictionary<int, int>();
            avatars[row.AvatarId] = row.Level;
        }
        progress.LockedRoles.Clear();
        foreach (var roleId in LockedRoles) progress.LockedRoles.Add(roleId);
        progress.KizunaMembers.Clear();
        foreach (var group in (Kizuna ?? []).GroupBy(row => row.RoleId))
            progress.KizunaMembers[group.Key] = group.OrderBy(row => row.Pos)
                .Select(row => row.MemberId).ToList();
        progress.SanitizeKizuna();
        progress.Crafts.Clear();
        foreach (var row in Crafts ?? []) progress.Crafts[row.Group] = row.Skills.ToList();
        progress.AttrBonuses.Clear();
        foreach (var row in AttrBonuses ?? [])
        {
            if (!progress.AttrBonuses.TryGetValue(row.RoleId, out var points))
                progress.AttrBonuses[row.RoleId] = points = new Dictionary<int, int>();
            points[row.AttrId] = row.Point;
        }
        progress.StarPlates.Clear();
        foreach (var row in StarPlates ?? [])
        {
            var plate = new PlayerProgress.StarPlateProgress(row.RoleId) { RoleGroup = row.RoleGroup, ChooseSlot = row.ChooseSlot };
            foreach (var slot in row.OpenSlots) plate.OpenSlots.Add(slot);
            foreach (var socket in row.Sockets ?? [])
                if (socket.Length >= 2) plate.Sockets[socket[0]] = socket[1];
            progress.StarPlates[row.RoleId] = plate;
        }
        progress.StarStones.Clear();
        foreach (var row in StarStones ?? [])
        {
            var stone = new PlayerProgress.StarStoneProgress(row.Sid)
            {
                ItemId = row.ItemId,
                DesignId = row.DesignId,
                Bag = row.Bag,
                Level = row.Level,
                Xp = row.Xp,
                InsertedRole = row.InsertedRole,
            };
            if (!string.IsNullOrEmpty(row.Attrs))
                foreach (var (attrId, value) in JsonSerializer.Deserialize<Dictionary<string, int>>(row.Attrs) ?? [])
                    if (int.TryParse(attrId, out var id)) stone.Attrs[id] = value;
            progress.StarStones[row.Sid] = stone;
        }
        Fill(progress.Items, Items);
        Fill(progress.StorageItems, StorageItems ?? []);
        Fill(progress.GachaProgress, GachaProgress ?? []);
        Fill(progress.GachaDaily, GachaDaily ?? []);
        progress.GachaPerfect.Clear();
        foreach (var id in GachaPerfect ?? []) progress.GachaPerfect.Add(id);
        progress.GachaPreview.Clear();
        foreach (var group in (GachaPreview ?? []).GroupBy(row => row.BoxId))
            progress.GachaPreview[group.Key] = group.OrderBy(row => row.Pos)
                .Select(row => row.RoleId).ToList();
        progress.BackpackBuys = BackpackBuys;
        progress.StorageBuys = StorageBuys;
        Fill(progress.ExtraCurrencies, ExtraCurrencies);
        Fill(progress.TrainingEntrance, TrainingEntrance);
        Fill(progress.TrainingEntranceDay, TrainingEntranceDay ?? []);
        progress.TrainingEntranceCycle = TrainingEntranceCycle;
        Fill(progress.TrainingReward, TrainingReward);

        progress.LoginBonuses.Clear();
        foreach (var group in LoginBonuses)
            progress.LoginBonuses[group.Group] = new PlayerProgress.LoginBonusProgress(group.Group)
            {
                DaysClaimed = group.DaysClaimed,
                LastClaimDate = group.LastClaimDate,
            };

        progress.Mails.Clear();
        foreach (var mail in Mails)
            progress.Mails.Add(new PlayerProgress.MailEntry(
                mail.Uid, mail.MailId, mail.GiftBoxId, mail.Timestamp) { Read = mail.Read });
        progress.NextMailUid = NextMailUid;

        progress.QuartzCells.Clear();
        foreach (var cell in QuartzCells)
            progress.QuartzCells[cell.Sid] = new PlayerProgress.QuartzCell(cell.Sid, cell.ItemId, cell.Bag);

        progress.Orbments.Clear();
        foreach (var orbment in Orbments)
        {
            var record = new PlayerProgress.OrbmentProgress(orbment.RoleId)
            {
                LayoutId = orbment.LayoutId,
                MasterQuartzSid = orbment.MasterSid,
            };
            foreach (var socket in orbment.Sockets)
            {
                if (socket.Rank > 0) record.SlotRanks[socket.Socket] = socket.Rank;
                if (socket.Sid != 0) record.SlotQuartzSids[socket.Socket] = socket.Sid;
            }
            progress.Orbments[orbment.RoleId] = record;
        }

        // After both halves are in place, so a socket reference can decide whether a cell is socketed
        // and sid allocation continues past every saved cell instead of reusing one.
        MigrateQuartz(progress);

        progress.Equipment.Clear();
        foreach (var row in InnateEquipment)
        {
            if (!progress.Equipment.TryGetValue(row.RoleId, out var record))
                progress.Equipment[row.RoleId] = record = new PlayerProgress.RoleEquipment(row.RoleId);
            record.SetInnate(row.Type, row.Id, row.Level);
        }
        foreach (var row in WornEquipment)
        {
            if (!progress.Equipment.TryGetValue(row.RoleId, out var record))
                progress.Equipment[row.RoleId] = record = new PlayerProgress.RoleEquipment(row.RoleId);
            record.Worn[row.Slot] = new PlayerProgress.WornEquipment(
                row.ItemId, row.Uid, row.Level, row.Xp, row.EquippedTimes);
        }

        progress.ItemWearCounts.Clear();
        foreach (var row in ItemWearCounts) progress.ItemWearCounts[row.ItemId] = row.EquippedTimes;

        progress.ItemEnhancements.Clear();
        foreach (var row in ItemEnhancements)
            progress.ItemEnhancements[row.ItemId] = new PlayerProgress.ItemEnhancement(row.Level, row.Xp);

        Fill(progress.ShopSold, ShopSold);
        Fill(progress.FreeApReceived, FreeApReceived);
        Fill(progress.Achievements, Achievements);
        Fill(progress.AchievementClaims, AchievementClaims);

        progress.Notifications.Clear();
        foreach (var notification in Notifications)
            progress.Notifications[notification.Id] = new PlayerProgress.NotificationEntry(
                notification.Id, notification.Time) { Read = notification.Read };

        Fill(progress.GachaPulls, GachaPulls);
        progress.GachaHistory.Clear();
        foreach (var roll in GachaHistory)
        {
            if (!progress.GachaHistory.TryGetValue(roll.BoxId, out var ledger))
                progress.GachaHistory[roll.BoxId] = ledger = new Dictionary<int, int>();
            ledger[roll.RoleId] = roll.Amount;
        }
        progress.GachaEver.Clear();
        foreach (var roleId in GachaEver) progress.GachaEver.Add(roleId);

        progress.MonsterBookMeet.Clear();
        progress.MonsterBookWatch.Clear();
        foreach (var monster in MonsterBook)
        {
            if (monster.Meet > 0) progress.MonsterBookMeet[monster.MobId] = monster.Meet;
            if (monster.Watched) progress.MonsterBookWatch[monster.MobId] = true;
        }
        progress.CombatTimes = CombatTimes;
        progress.CombatCommon = CombatCommon;
        progress.CombatVictories = CombatVictories;
        progress.CombatSBreaks = CombatSBreaks;
        progress.CityId = CityId == 0 ? 101 : CityId;
        progress.MapId = MapId == 0 ? 101 : MapId;
        progress.VisitedCities.Clear();
        foreach (var city in VisitedCities ?? []) progress.VisitedCities.Add(city);
        progress.VisitedCities.Add(progress.CityId);
        progress.VisitedMaps.Clear();
        foreach (var map in VisitedMaps ?? []) progress.VisitedMaps.Add(map);
        progress.VisitedMaps.Add(progress.MapId);

        // A save without a guild row means the account has none -- it disbanded, or never created one --
        // so the live state is cleared instead of keeping whatever the previous run had built.
        progress.Guild.Reset();
        if (Guild is { } header)
        {
            var guild = progress.Guild;
            guild.HasGuild = true;
            guild.Uid = header.Uid;
            guild.Name = header.Name;
            guild.AdText = header.AdText;
            guild.QQ = header.QQ;
            guild.Comment = header.Comment;
            guild.Area = header.Area;
            guild.EditTime = header.EditTime;
            guild.UpdateTime = header.UpdateTime;
            guild.DonationDate = header.DonationDate;
            guild.DonationsUsed = header.DonationsUsed;
        }
        foreach (var build in GuildBuilds)
        {
            var ladder = build.Type == 0 ? progress.Guild.Builds : progress.Guild.Equip;
            ladder[build.Group] = new PlayerProgress.GuildBuildState(
                build.Level, build.Xp) { Active = build.Active };
        }
        foreach (var title in GuildRanks) progress.Guild.RankLabels[title.Rank] = title.Label;

        // A save from before the tower has no rows at all, and the group's team then arrives the way a
        // new account's does: from the first sync, which seeds it off the account's own main team. The
        // key pool needs no such repair because the loader seeds it against the row's default.
        progress.Tower.Teams.Clear();
        progress.Tower.Deployments.Clear();
        foreach (var slot in TowerRoles)
        {
            if (!progress.Tower.Teams.TryGetValue(slot.Group, out var members))
                progress.Tower.Teams[slot.Group] = members = [];
            members.Add(slot.Uid);
        }
        foreach (var coord in TowerCoords)
        {
            if (!progress.Tower.Deployments.TryGetValue(coord.Group, out var values))
                progress.Tower.Deployments[coord.Group] = values = [];
            values.Add(coord.Value);
        }
        progress.Tower.KeyCount = TowerKeys;
        progress.Tower.KeyStamp = TowerKeyStamp;

        progress.Progressives.Clear();
        foreach (var step in Progressives)
            progress.Progressives[step.Id] = new PlayerProgress.ProgressiveCounter(
                step.Count, step.LastUpdate);

        Fill(progress.MallBought, MallBought);

        progress.Airship.ShipRank = AirshipRank;
        progress.Airship.UnlockedGates.Clear();
        foreach (var slot in AirshipGates) progress.Airship.UnlockedGates.Add(slot);
        progress.Airship.ShipCabins.Clear();
        progress.Airship.StorageCabins.Clear();
        foreach (var row in AirshipCabins)
        {
            var cabin = new PlayerProgress.AirshipCabin(row.CabinId, row.Level, row.ExpireStamp);
            foreach (var pid in DeserializeIds(row.CrewJson)) cabin.Crew.Add(pid);
            foreach (var tech in DeserializeIds(row.TechJson)) cabin.Techs.Add(tech);
            foreach (var line in DeserializeProduceLines(row.ProduceJson))
                cabin.ProduceLines[line.Line] =
                    new PlayerProgress.AirshipProduceLine(
                        line.RecipeId, line.TotalSeconds, line.FinishStamp, line.Count);
            if (DeserializeExpedition(row.ExpeditionJson) is { } expedition)
                cabin.Expedition = new PlayerProgress.AirshipExpedition(
                    expedition.ExpeditionId, expedition.FinishStamp, expedition.LevelValue,
                    expedition.LuckValue, expedition.Members.ToHashSet(),
                    expedition.UsedMira, expedition.UsedItem);
            if (row.Stored) progress.Airship.StorageCabins[row.Slot] = cabin;
            else progress.Airship.ShipCabins[row.Slot] = cabin;
        }

        progress.CarnivalStartTime = CarnivalStartTime;
        Fill(progress.CarnivalReceived, CarnivalReceived);
        Fill(progress.CarnivalCounters, CarnivalCounters);

        progress.Challenge.HighScore = ChallengeHighScore;
        progress.Challenge.TotalDamage = ChallengeTotalDamage;
        progress.Challenge.RewardsGot = ChallengeRewardsGot;
        progress.Challenge.BattlesLeft = ChallengeBattlesLeft;
        progress.Challenge.Day = ChallengeDay;
        progress.Challenge.PaidCount = ChallengePaidCount;
        progress.Challenge.GuildTotal = ChallengeGuildTotal;
        progress.Challenge.ClaimedWorldLower = ChallengeClaimedWorldLower;
        progress.Challenge.ClaimedGuildLower = ChallengeClaimedGuildLower;
        progress.ActionApStamp = ActionApStamp;
        progress.DailyQuestCycle = DailyQuestCycle;
        progress.MarketState = Market;
        progress.DailyAchievements = string.IsNullOrEmpty(DailyAchievement)
            ? new PlayerProgress.DailyAchievementProgress()
            : JsonSerializer.Deserialize<PlayerProgress.DailyAchievementProgress>(DailyAchievement)
              ?? new PlayerProgress.DailyAchievementProgress();
        progress.PlayerName = PlayerName;
        progress.NameChangeCount = NameChangeCount;
        progress.SettledTriggers.Clear();
        foreach (var id in SettledTriggers) progress.SettledTriggers.Add(id);
        progress.SeenTutorials.Clear();
        foreach (var id in SeenTutorials) progress.SeenTutorials.Add(id);
        progress.Deployments.Clear();
        progress.Teams.Clear();
        foreach (var row in Deployments)
        {
            // Snapshots before format 27 kept the two 编成 rows in the deployment map's keys 0 and 6;
            // read them as team 1's preset so an old mark keeps its lineup.
            if (row.Team == LegacyStarterBoard || row.Team == LegacySupportBoard)
            {
                if (row.Pos < 0 || row.Pos >= PlayerProgress.TeamSlots) continue;
                var legacy = progress.TeamOf(1);
                (row.Team == LegacyStarterBoard ? legacy.Starters : legacy.Supports)[row.Pos] = row.Value;
                continue;
            }
            if (row.Team < 1 || row.Team > StarterData.TeamBoards) continue;
            if (!progress.Deployments.TryGetValue(row.Team, out var deployment))
                progress.Deployments[row.Team] = deployment = new int[StarterData.DefaultDeployment.Length];
            if (row.Pos >= 0 && row.Pos < deployment.Length) deployment[row.Pos] = row.Value;
        }
        foreach (var row in Teams ?? [])
        {
            if (row.Team < 1 || row.Team > StarterData.TeamBoards) continue;
            if (row.Row is not (0 or 1) || row.Slot < 0 || row.Slot >= PlayerProgress.TeamSlots) continue;
            var preset = progress.TeamOf(row.Team);
            (row.Row == 0 ? preset.Starters : preset.Supports)[row.Slot] = row.Pid;
        }
        progress.TeamSelect = TeamSelect is >= 1 and <= StarterData.TeamBoards ? TeamSelect : 1;
        progress.Arena = string.IsNullOrEmpty(Arena)
            ? new ArenaProgress()
            : JsonSerializer.Deserialize<ArenaProgress>(Arena) ?? new ArenaProgress();
        progress.ApBuy = string.IsNullOrEmpty(ApBuy)
            ? new ApBuyProgress()
            : JsonSerializer.Deserialize<ApBuyProgress>(ApBuy) ?? new ApBuyProgress();
        progress.Dungeon = string.IsNullOrEmpty(Dungeon)
            ? new DungeonProgress()
            : JsonSerializer.Deserialize<DungeonProgress>(Dungeon) ?? new DungeonProgress();
        progress.BattleResume = BattleResume;
        GameSession.RepairVisitedLedger(progress);
    }

    /// <summary>Deployment-map keys snapshots before format 27 used for the two 编成 rows.</summary>
    private const int LegacyStarterBoard = 0;
    private const int LegacySupportBoard = 6;

    /// <summary>
    /// Ordering is what makes this stable enough to compare: the fingerprint decides whether a
    /// batch of read-only polling deserves a write, so two identical states must never hash apart.
    /// </summary>
    public string Fingerprint() => JsonSerializer.Serialize(this);

    private static AirshipCabinRow CabinRowFrom(
        int slot, bool stored, PlayerProgress.AirshipCabin cabin) => new(
        slot, stored, cabin.CabinId, cabin.Level, cabin.ExpireStamp,
        JsonSerializer.Serialize(cabin.Crew.Order()),
        JsonSerializer.Serialize(cabin.Techs.Order()),
        JsonSerializer.Serialize(cabin.ProduceLines.OrderBy(pair => pair.Key)
            .Select(pair => new AirshipProduceLineRow(
                pair.Key, pair.Value.RecipeId, pair.Value.TotalSeconds,
                pair.Value.FinishStamp, pair.Value.Count))),
        cabin.Expedition is { } expedition
            ? JsonSerializer.Serialize(new AirshipExpeditionRow(
                expedition.ExpeditionId, expedition.FinishStamp, expedition.LevelValue,
                expedition.LuckValue, expedition.Members.Order().ToList(),
                expedition.UsedMira, expedition.UsedItem))
            : "");

    private static AirshipExpeditionRow? DeserializeExpedition(string json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        try
        {
            return JsonSerializer.Deserialize<AirshipExpeditionRow>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static IReadOnlyList<AirshipProduceLineRow> DeserializeProduceLines(string json)
    {
        if (string.IsNullOrEmpty(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<AirshipProduceLineRow>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static IReadOnlyList<int> DeserializeIds(string json)
    {
        if (string.IsNullOrEmpty(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<int>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static List<CountRow> CountRows(Dictionary<int, int> source) =>
        source.OrderBy(pair => pair.Key).Select(pair => new CountRow(pair.Key, pair.Value)).ToList();

    private static GuildRow GuildRowFrom(PlayerProgress.GuildProgress guild) => new(
        guild.Uid, guild.Name, guild.AdText, guild.QQ, guild.Comment,
        guild.Area, guild.EditTime, guild.UpdateTime, guild.DonationDate, guild.DonationsUsed);

    /// <summary>
    /// Both halves of GuildInfo flattened into rows. An equipment group's tab is its own hundred --
    /// 101 is the first 武器 -- which is also the BuildType the sync writes it under, so the row needs
    /// no second mapping to come back out of the archive in the right dictionary.
    /// </summary>
    private static List<GuildBuildRow> GuildBuildRows(PlayerProgress.GuildProgress guild) =>
        [
            .. guild.Builds.OrderBy(pair => pair.Key).Select(pair => new GuildBuildRow(
                pair.Key, 0, pair.Value.Level, pair.Value.Xp, pair.Value.Active)),
            .. guild.Equip.OrderBy(pair => pair.Key).Select(pair => new GuildBuildRow(
                pair.Key, pair.Key / 100, pair.Value.Level, pair.Value.Xp, false)),
        ];

    private static OrbmentRow OrbmentRowFrom(PlayerProgress.OrbmentProgress orbment) => new(
        orbment.RoleId, orbment.LayoutId, orbment.MasterQuartzSid,
        // A socket can be unlocked and empty, so the row space is the union of the two maps.
        orbment.SlotRanks.Keys.Union(orbment.SlotQuartzSids.Keys).Order()
            .Select(socket => new SocketRow(
                socket, orbment.SlotRank(socket), orbment.SlotQuartzSids.GetValueOrDefault(socket)))
            .ToList());

    private static void Fill(Dictionary<int, int> target, IReadOnlyList<CountRow> rows)
    {
        target.Clear();
        foreach (var row in rows) target[row.Id] = row.Amount;
    }

    /// <summary>
    /// Repairs the two shapes that predate quartz cells. A quartz granted by a gift or a shop sat in
    /// Items as a stack, which the socket editor could not insert and UIStorage could not sell; it
    /// becomes the same number of loose cells in storage. A loose cell carried bag 2, the dungeon bag,
    /// which UIStorage never reads; every unsocketed cell moves to bag 3, and a cell an orbment still
    /// points at is pinned back into bag 8 so the client can resolve its socket reference.
    /// </summary>
    private static void MigrateQuartz(PlayerProgress progress)
    {
        foreach (var cell in progress.QuartzCells.Values)
            cell.Bag = OrbmentState.HolderOf(progress, cell.Sid) is not null
                ? OrbmentTables.SocketedQuartzBag
                : OrbmentTables.LooseQuartzBag;

        foreach (var (itemId, amount) in progress.Items.ToList())
        {
            if (OrbmentTables.QuartzForItem(itemId) is null) continue;
            progress.Items.Remove(itemId);
            for (var i = 0; i < amount; i++)
                OrbmentState.AddCell(progress, itemId, OrbmentTables.LooseQuartzBag);
        }
    }
}

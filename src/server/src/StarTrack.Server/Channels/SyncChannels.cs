using StarTrack.Proto;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Channels;

/// <summary>
/// The Player* subsystem channels that SceneSync blocks on, answered from one table.
///
/// SyncUtil.SyncWithServer walks GetSyncCmds() in order and spins on each op's IsDone, so any
/// channel we fail to answer stops the whole login. Two shapes matter: the generated
/// Player*ClientCmd classes pop their arguments by bucket position, so a reply has to carry every
/// bucket its signature declares (empty arrays are legal buckets, missing ones throw during
/// dispatch); and the subsystems that declare a ulong pop that id and use it to call Done() on
/// the pending AsyncOp, which is what actually unblocks the sync loop.
/// </summary>
public static class SyncChannels
{
    /// <summary>
    /// One outbound reply. CmdIsSint32 marks the two channels whose generated class declares the
    /// command as an int rather than a uint, and Json/Json2 are the elements of string buckets
    /// zero and one. EchoId answers the request that is being handled; ZeroId is for a frame that
    /// rides on another channel's request (a notification push, say), where echoing that request's
    /// id would hand the client an async op of the wrong type -- see PushNotification.
    /// </summary>
    public sealed record Reply(
        int Channel,
        uint Cmd,
        uint[]? IntArgs = null,
        int[]? SintArgs = null,
        string[]? Json = null,
        string[]? Json2 = null,
        bool EchoId = false,
        bool CmdIsSint32 = false,
        IReadOnlyList<string[]>? StringBuckets = null,
        bool ZeroId = false);

    // Currency Update only lands on a type already in the wallet, and the prologue reward is
    // Cash + Mira, so those two have to be seeded at login.
    private const string CurrencyData =
        """{"currencies":{"1":{"type":1,"amount_r":0,"amount_v":0},"16":{"type":16,"amount_r":0,"amount_v":0}}}""";
    private const string ExplorationData = """{"city_list":{"101":true},"map_list":{"101":true}}""";
    // No items yet. The per-type capacity/quantity map the UI indexes is the reply's *second*
    // string, not these keys, so an empty slot map is what a fresh account should get.
    private const string BackpackData = """{"backpack_type":{}}""";
    // SetBackpackInfo maps the reply's second string: entry i is backpack type i+1, and each entry
    // must hold [capacity, quantity, buyCapacityLimit, buyCapacity] -- list[1..3] are all read
    // unguarded, so a short list throws inside dispatch and stalls the sync.
    private const string BackpackInfoData =
        """[[100,0,0,0],[100,0,0,0],[100,0,0,0],[100,0,0,0],[100,0,0,0],[100,0,0,0],[100,0,0,0],[100,0,0,0]]""";

    private const string QuestData = """{"quests":{}}""";
    // levels is keyed by uid. The two unique tracks use hardcoded uids in LevelDefine, and the role
    // track is keyed by the starter's uid -- the same number its RoleData entry is keyed by.
    private const string LevelTemplate =
        """{"levels":{"d1e613d6-ae76-4002-8429-f3c188a936a8":{"id":1,"type":1,"uid":"d1e613d6-ae76-4002-8429-f3c188a936a8","lv":1,"xp":0},"7a7bad35-be9d-4980-b98b-77779d83cd94":{"id":1,"type":16,"uid":"7a7bad35-be9d-4980-b98b-77779d83cd94","lv":1,"xp":0},"__STARTER__":{"id":1,"type":32,"uid":"__STARTER__","lv":1,"xp":0}}}""";
    private static readonly string LevelData =
        LevelTemplate.Replace("__STARTER__", Game.StarterData.StarterRoleId.ToString());
    private const string StatusData = """{"pools":{}}""";

    // checkpoint_id must be an int, not null: CheckpointId is an enum and Newtonsoft throws on a
    // null enum, which rejects the whole payload and leaves PlayerGeneral's sync event
    // undispatched. tutorial is JSON inside a JSON string and is equally unforgiving. The frame
    // itself is built by GameSession.GeneralSyncData now that the name is account state; these two
    // stay here because the guild roster keys its dictionary on the uid and names the player with
    // the same default until the naming beat answers.
    public const string GeneralUid = "1";
    public const string GeneralName = "tester";

    private static readonly Dictionary<int, Func<RpcMessage, IReadOnlyList<Reply>>> Answers = new()
    {
        // The airship is the one subsystem whose state the client does not own: the sync frame, the
        // ship rank, the open gates and every cabin all live server-side and arrive from Handle. This
        // entry only binds the channel, because the gate routes nothing that is not in this table.
        [RpcChannels.C2S_PlayerAirship] = _ => [],
        // 武斗大会: every Arena command reads the account's season/daily ledger in Handle; this entry
        // only binds the channel.
        [RpcChannels.C2S_PlayerArena] = _ => [],
        [RpcChannels.C2S_PlayerBackpack] = r => r.Cmd(81) switch
        {
            81 => [new Reply(RpcChannels.S2C_PlayerBackpack, 82,
                IntArgs: [0, 1], Json: [BackpackData, BackpackInfoData], EchoId: true)],
            115 => [new Reply(RpcChannels.S2C_PlayerBackpack, 116,
                IntArgs: [0, 0], Json: [], EchoId: true)],
            _ => [],
        },
        [RpcChannels.C2S_PlayerCurrency] = r => r.Cmd(256) switch
        {
            256 => [S2C(RpcChannels.S2C_PlayerCurrency, 512, Json: CurrencyData)],
            // Sync_Incentive_Record. The flag is the first sint32 and 0 is the "no data" branch
            // PandoraManager reads the record off, which is what the recharge pages null-check.
            // The int list is sint32 on this channel, not uint32.
            260 => [new Reply(RpcChannels.S2C_PlayerCurrency, 516,
                SintArgs: [0], Json: ["{}"])],
            _ => [],
        },
        // PlayerEnergy only ever sends Sync (cmd 256), and Handle answers that from the live session
        // so the payload comes from the exported energy rows.
        [RpcChannels.C2S_PlayerEnergy] = _ => [],
        // Expedition's handler wants the literal empty array, not an object.
        [RpcChannels.C2S_PlayerExpedition] = r => r.Cmd(272) switch
        {
            272 => [S2C(RpcChannels.S2C_PlayerExpedition, 528, Json: "[]")],
            _ => [],
        },
        [RpcChannels.C2S_PlayerExploration] = r => r.Cmd(16) switch
        {
            // HandleServerSync pops map, city, reconnect -- note the opposite order to
            // HandleSwitchCity, which pops city then map.
            16 => [S2C(RpcChannels.S2C_PlayerExploration, 3, IntArgs: [101, 101, 0], Json: ExplorationData)],
            _ => [],
        },
        // Gacha resolves its pending op off the reply command, and its dispatcher returns early
        // unless the first int argument is zero. Every frame now comes off the exported rows in Handle,
        // so this entry only binds the channel.
        [RpcChannels.C2S_PlayerGacha] = _ => [],
        // PlayerGeneral is answered from the account (the name and the rename count live in the
        // save); this entry only binds the channel, because the gate routes nothing not in the table.
        [RpcChannels.C2S_PlayerGeneral] = _ => [],
        // The guild answers its own sync, create, donate, edit and roster requests off the account's
        // guild in Handle; this entry only binds the channel. Status 0 -- "not in a guild" -- is what
        // the sync answers while there is nothing to send, because every other frame dereferences
        // MyGuild inside dispatch.
        [RpcChannels.C2S_PlayerGuild] = _ => [],
        // Level, Orbment, Quest, Status and Role arrive through DataSegment, which wants a
        // segment-count header first and then exactly that many data messages. "[]" is poison
        // here: RecoverData skips the deserializer and the caller dereferences a null Data.
        [RpcChannels.C2S_PlayerLevel] = r => Segmented(RpcChannels.S2C_PlayerLevel, 512, LevelData, r, 256),
        // Every orbment command is answered off the session, both the sync and the five that change
        // state, so this entry only exists to bind the channel.
        [RpcChannels.C2S_PlayerOrbment] = _ => [],
        // 星盘 has no request command of its own: the client only ever sends change/open, and answers
        // both by re-pushing the plate. This entry only binds the channel.
        [RpcChannels.C2S_PlayerStarPlate] = _ => [],
        // 星石 likewise: insert/takeOut/strengthen, answered by re-pushing the plate and the stone.
        [RpcChannels.C2S_PlayerStarStone] = _ => [],
        [RpcChannels.C2S_PlayerQuest] = r => Segmented(RpcChannels.S2C_PlayerQuest, 512, QuestData, r, 256),
        [RpcChannels.C2S_PlayerStatus] = r => Segmented(RpcChannels.S2C_PlayerStatus, 512, StatusData, r, 256),
        [RpcChannels.C2S_PlayerRole] = r => Segmented(
            RpcChannels.S2C_PlayerRole, 513, Game.StarterData.RoleSync, r, 257,
            extra: Game.StarterData.TeamOrder),
        // Free-AP windows are answered off the session; this entry only binds the channel.
        [RpcChannels.C2S_PlayerLimitedReward] = _ => [],
        // The 图鉴 answers from the account's own meet map in Handle; this entry only binds the channel.
        [RpcChannels.C2S_PlayerMonsterBook] = _ => [],
        // Every shop command is answered from the account's own sold counts in Handle; this entry
        // only binds the channel, because the gate routes nothing that is not in this table.
        [RpcChannels.C2S_PlayerShop] = _ => [],
        // The special store's shelf is account state the client has no table for, so sync, refresh
        // and buy all read it from the session; this entry only binds the channel.
        [RpcChannels.C2S_PlayerMarket] = _ => [],
        // The exchange shop answers 273 with the account's own valid rows and 272 from Handle; this
        // entry only binds the channel, because the gate routes nothing that is not in this table.
        [RpcChannels.C2S_PlayerRoleShop] = _ => [],
        // 好友 / 聊天室 / 排行榜 / 邀请与推荐 are answered from the shared cross-account world in
        // Handle (HandleSocialRequestAsync); these entries exist only to bind the channels, because
        // the gate routes nothing that is not in this table.
        [RpcChannels.C2S_PlayerFriend] = _ => [],
        [RpcChannels.C2S_PlayerReferee] = _ => [],
        [RpcChannels.C2S_PlayerRanking] = _ => [],
        // Mail is answered from the account's mailbox in Handle; this entry exists only to bind the
        // channel, because the gate routes nothing that is not in this table.
        [RpcChannels.C2S_PlayerMail] = _ => [],
        // The mall's catalogue is the sync payload itself, and its purchase counts are account state, so
        // both are answered from the session in Handle; this entry exists only to bind the channel.
        [RpcChannels.C2S_PlayerMall] = _ => [],
        [RpcChannels.C2S_PlayerLoginBonus] = _ => [],
        // Notification is answered from the account's own queue in Handle; this entry only binds the
        // channel, because the gate routes nothing that is not in this table.
        [RpcChannels.C2S_PlayerNotification] = _ => [],
        // 征服: sync/new-round/recommend are answered from the exported ladder; the battle, team
        // edit and reward are refused while the enemy roster is missing. This entry only binds it.
        [RpcChannels.C2S_PlayerConquering] = _ => [],
        // Both tower channels answer from the account's own team, key pool and purchase ladder in
        // Handle; these entries only bind them, because the gate routes nothing that is not in this
        // table.
        [RpcChannels.C2S_PlayerProgressiveData] = _ => [],
        [RpcChannels.C2S_PlayerEndlessTower] = _ => [],
        // 新人嘉年华: the clock, the received table and the claim ledger are account state, so the
        // three commands are answered from the session. This entry only binds the channel, because
        // the gate routes nothing that is not in this table.
        [RpcChannels.C2S_PlayerBeginnerCarnival] = _ => [],
        // 副本: list/enter/exit are answered from the imported dgn tables; the event-dungeon public
        // list supplies the select panel's instance rows. The GM channel is the test entry (the
        // client's own _btnDungeon binding is not present in this build's quick bar).
        [RpcChannels.C2S_PlayerDungeon] = _ => [],
        [RpcChannels.C2S_PlayerEventDungeon] = _ => [],
        // 挑战: sync/reward/rankings are account state; the fight is refused while the package has no
        // enemy roster. This entry only binds the channel.
        [RpcChannels.C2S_PlayerChallenge] = _ => [],
        // 聊天室: global channel polling/sending, private messages and 电报房 rooms all live in the
        // shared social world, answered in Handle via HandleChatRoomRequest.
        [RpcChannels.C2S_PlayerChatRoom] = _ => [],
        // 联战 (共斗): rooms, teams and start all live in the cross-account RaidStore and are answered
        // in Handle (HandleRaidRequestAsync); this entry only binds the channel.
        [RpcChannels.C2S_PlayerRaid] = _ => [],
    };

    public static IEnumerable<RpcChannel> Bind() =>
        Answers.Select(pair => new RpcChannel(pair.Key, (conn, rpc, ct) =>
            Handle(conn, pair.Value, rpc, ct)));

    private static IReadOnlyList<Reply> UpdateLocation(ClientConnection conn, RpcMessage rpc)
    {
        // UpdateLocation sends [map, city] in the same uint32 array the command uses bucket 1 for.
        var args = rpc.UintArgs(1);
        return conn.Session.LocationReport(
            args.Count > 1 ? (int)args[1] : 0,
            args.Count > 0 ? (int)args[0] : 0);
    }

    private static async Task Handle(
        ClientConnection conn, Func<RpcMessage, IReadOnlyList<Reply>> answer,
        RpcMessage rpc, CancellationToken ct)
    {
        // The daily cycle is retired before the answer is computed. A 06:00 crossover is therefore
        // visible on the client's next poll, not only at the next reconnect; the frames ride this
        // request's batch as pushes.
        var replies = new List<Reply>();
        if (conn.Session.Account.Length > 0) replies.AddRange(conn.Session.DailyResetPushes());
        // 好友 / 聊天室 / 排行榜 / 邀请与推荐 read and write the shared cross-account world, so they
        // are answered through the async social handler instead of the static table below.
        var answered = rpc.Index is RpcChannels.C2S_PlayerFriend or RpcChannels.C2S_PlayerChatRoom
            or RpcChannels.C2S_PlayerReferee or RpcChannels.C2S_PlayerRanking
            ? await conn.Session.HandleSocialRequestAsync(rpc, ct)
            : rpc.Index == RpcChannels.C2S_PlayerRaid
                ? await conn.Session.HandleRaidRequestAsync(rpc, ct)
                : rpc.Index == RpcChannels.C2S_PlayerChallenge
                    ? await conn.Session.HandleChallengeRequestAsync(rpc, ct)
                    : rpc.Index == RpcChannels.C2S_PlayerGuild
                        ? await conn.Session.HandleGuildRequestAsync(rpc, ct)
                        : conn.Session switch
        {
            // The exploration sync answers from the account's city/map pair; the static table below
            // would reset a save the story moved to 柏斯.
            _ when rpc.Index == RpcChannels.C2S_PlayerExploration && rpc.Cmd(16) == 16 =>
                [conn.Session.ExplorationSyncReply(), .. conn.Session.LivGuideRefresh(force: true)],
            // World-map travel report: uint32[1] is the map and uint32[2] the city.
            _ when rpc.Index == RpcChannels.C2S_PlayerExploration && rpc.Cmd(16) == 96 =>
                UpdateLocation(conn, rpc),
            // The daily-quest prompt's 确定: the client sends only the city id and waits for the
            // SwitchCity reply that makes it enter that city.
            _ when rpc.Index == RpcChannels.C2S_PlayerExploration && rpc.Cmd(16) == 48 =>
                conn.Session.HandleSwitchCity((int)rpc.Arg(1)),
            // PanelShowNpcInfo's row click carries the district_event row id in uint32[1].
            _ when rpc.Index == RpcChannels.C2S_PlayerExploration && rpc.Cmd(16) == 32 =>
                conn.Session.HandleDistrictEvent((int)rpc.Arg(1)),
            // PanelWorldEventInfo sends 128 with the world_event row id in uint32[1]; the client's
            // receiver is ExplorationRpcClientCmd.WorldEventCheck (7), so the answer rides cmd 7.
            _ when rpc.Index == RpcChannels.C2S_PlayerExploration && rpc.Cmd(16) == 128 =>
                conn.Session.HandleWorldEvent((int)rpc.Arg(1)),
            // 144 = ExplorationRpcServerCmd.Reconnected. The exploration sync set
            // PlayerExploration.IsReconnected, and SubSceneDistrict sends this once the district is
            // up. The answer is the 214 resume on the battle channel; a push, so it carries id 0.
            _ when rpc.Index == RpcChannels.C2S_PlayerExploration && rpc.Cmd(16) == 144 =>
                conn.Session.ResumeBattle(),
            _ when rpc.Index == RpcChannels.C2S_PlayerQuest && rpc.Cmd() is 257 or 258 =>
                conn.Session.HandleEarlyQuestRequest(rpc.Cmd(), (int)rpc.Arg(1)),
            _ when rpc.Index == RpcChannels.C2S_PlayerLevel && rpc.Cmd(256) == 256 =>
                Segmented(RpcChannels.S2C_PlayerLevel, 512, conn.Session.LevelSyncData(), rpc, 256),
            _ when rpc.Index == RpcChannels.C2S_PlayerQuest && rpc.Cmd(256) == 256 =>
                [.. Segmented(RpcChannels.S2C_PlayerQuest, 512, conn.Session.QuestSyncData(), rpc, 256),
                 .. conn.Session.LivGuideRefresh(force: true)],
            // 275 = RequestServerChangeName, the 保存 -> 确定 click of the naming beat. The reply is
            // SetName_Reply: UICardProfile.ChangeNameCallBack only accepts one int (2 is its error
            // branch) and two strings, and reads an empty first string as success -- that branch is
            // what makes the client send its own 95099 marker. The request carries the chosen name in
            // string bucket 0, and the session saves it, answers, and settles the beat.
            _ when rpc.Index == RpcChannels.C2S_PlayerGeneral && rpc.Cmd(275) == 275 =>
                conn.Session.HandleNameChange(rpc.JsonArgs(0).FirstOrDefault()),
            // 272 is the panel-open tutorial report (OnTutorialByPanelName): one tutorial page id in
            // uint32[0]. The 编成 page is the one the server acts on -- it opens the formation guide
            // that the recruit result deliberately leaves for a later signal.
            _ when rpc.Index == RpcChannels.C2S_PlayerGeneral && rpc.Cmd(272) == 272 =>
                conn.Session.ReportPanelTutorial((uint)rpc.Arg(1)),
            // The general sync carries the name and the rename count, so it is read from the account
            // rather than from the constant every earlier build answered with.
            _ when rpc.Index == RpcChannels.C2S_PlayerGeneral && rpc.Cmd(256) == 256 =>
                [S2C(RpcChannels.S2C_PlayerGeneral, 512, Json: conn.Session.GeneralSyncData())],
            _ when rpc.Index == RpcChannels.C2S_PlayerEnergy && rpc.Cmd(256) == 256 =>
                [S2C(RpcChannels.S2C_PlayerEnergy, 512, Json: conn.Session.EnergySyncData())],
            _ when rpc.Index == RpcChannels.C2S_PlayerCurrency && rpc.Cmd(256) == 256 =>
                [S2C(RpcChannels.S2C_PlayerCurrency, 512, Json: conn.Session.CurrencySyncData())],
            _ when rpc.Index == RpcChannels.C2S_PlayerLoginBonus =>
                conn.Session.HandleLoginBonusRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerMail =>
                conn.Session.HandleMailRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerLimitedReward =>
                conn.Session.HandleLimitedRewardRequest(rpc),
            // The guild is account state (level, techs, donation quota) plus a roster derived from the
            // shared social directory; it is answered by the async guild handler above.
            // 飞艇: the ship ladder, the gate ladder and every cabin's slot, family rung and remaining
            // life are account state, and the client's sync frame is the only copy of them.
            _ when rpc.Index == RpcChannels.C2S_PlayerAirship =>
                conn.Session.HandleAirshipRequest(rpc),
            // 远征: the dispatched task, its finish stamp and the paid luck toggles are account
            // state; the client's sync only receives the remaining time.
            _ when rpc.Index == RpcChannels.C2S_PlayerExpedition =>
                conn.Session.HandleExpeditionRequest(rpc),
            // The tower sync is what puts the group on the 无限之塔 list at all, and its keys are a
            // live energy pool rather than a stored number -- both read the account.
            _ when rpc.Index == RpcChannels.C2S_PlayerEndlessTower =>
                conn.Session.HandleTowerRequest(rpc),
            // The one counter the tower prices its key purchase off. Its sync is a login blocker, and
            // an update request has to be answered even for a row nobody has stepped on.
            _ when rpc.Index == RpcChannels.C2S_PlayerProgressiveData =>
                conn.Session.HandleProgressiveRequest(rpc),
            // The notifier queue is account state, and the panel's three edits all answer with an
            // Update frame the client applies from (PlayerNotification.cs:86-118).
            _ when rpc.Index == RpcChannels.C2S_PlayerNotification =>
                conn.Session.HandleNotificationRequest(rpc),
            // The 图鉴 reads the account's own meet map, which the battle channel extends with the very
            // ids it puts into BattleInput's mob_ids.
            _ when rpc.Index == RpcChannels.C2S_PlayerMonsterBook =>
                conn.Session.HandleMonsterBookRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerShop =>
                conn.Session.HandleShopRequest(rpc),
            // 特售商店: the shelf, its refresh budget and every price are account/market state, none
            // of which the client ships a table for.
            _ when rpc.Index == RpcChannels.C2S_PlayerMarket =>
                conn.Session.HandleMarketRequest(rpc),
            // 武斗大会: the client ships the panel but no season table, so the ledger, the weekly
            // ladder, the 4v4 battle hand-off and the 武斗商店 (market 2) all answer from the session.
            _ when rpc.Index == RpcChannels.C2S_PlayerArena =>
                conn.Session.HandleArenaRequest(rpc),
            // goods_dic is not a status report: MallData.SetData rebuilds every page from it, so this
            // frame is what decides which rows the player can see at all -- and the buy count in it is
            // the only stock figure the server owns.
            _ when rpc.Index == RpcChannels.C2S_PlayerMall =>
                conn.Session.HandleMallRequest(rpc),
            // 273 is the panel's whole catalogue and 272 names the character it is buying, so both
            // have to be read against the account's roster rather than from a constant table.
            _ when rpc.Index == RpcChannels.C2S_PlayerRoleShop =>
                conn.Session.HandleRoleShopRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerGacha =>
                conn.Session.HandleGachaRequest(rpc),
            // 新人嘉年华: Start/Sync/Receive all read the account's clock and its received table.
            _ when rpc.Index == RpcChannels.C2S_PlayerBeginnerCarnival =>
                conn.Session.HandleBeginnerCarnivalRequest(rpc),
            // 副本: the event list feeds PanelDungeonSelect, the dungeon handler answers list/enter/
            // exit/game-start; the GM channel is the test-only entry for the missing quick-bar button.
            _ when rpc.Index == RpcChannels.C2S_PlayerEventDungeon =>
                conn.Session.HandleEventDungeonRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerDungeon =>
                conn.Session.HandleDungeonRequest(rpc),
            // 征服: the panel's sync, wave ladder and recommend reply; the battle is fail-closed.
            _ when rpc.Index == RpcChannels.C2S_PlayerConquering =>
                conn.Session.HandleConqueringRequest(rpc),
            // 挑战: the panel's sync, its season reward claim and its rankings all read the account.
            _ when rpc.Index == RpcChannels.C2S_PlayerChallenge =>
                conn.Session.HandleChallengeRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(257) == 257 =>
                Segmented(RpcChannels.S2C_PlayerRole, 513, conn.Session.RoleSyncData(), rpc, 257,
                    extra: conn.Session.TeamOrderData()),
            // 锁定 carries its batch as one JSON dictionary in strargs and no int at all
            // (PlayerRole.cs:940-942), so its cmd only shows up as uint32[0].
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 260 =>
                conn.Session.HandleRoleSetLocked(rpc),
            // 编成 set-order and board select both latch or switch client state; the set-order's
            // 258 is the one HandleServerEditTeam(514) has to clear (PlayerRole.cs:810-836).
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 258 =>
                conn.Session.HandleRoleEditTeam(rpc),
            // 259 is the team drag's "take this character off the airship" report. The client
            // opened its minor Loading before sending, so 515 must answer even a malformed frame.
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 259 =>
                conn.Session.HandleRoleOnOffShip(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 263 =>
                conn.Session.HandleRoleSelectTeam(rpc),
            // 布阵储存 latches RoleRpcClickFlag.TeamDeployment before it sends 266, and the answer is
            // what lets the 编成 panel switch pages or close (PlayerRole.cs:978-985, PanelRole.cs:487-500).
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 266 =>
                conn.Session.HandleRoleDeploy(rpc),
            // 辅佐编成: ModifyKizunaMember latches RoleRpcClickFlag.ModifyKizunaMember and only 524
            // clears the panel's loading (PlayerRole.cs:610-649, :780-790).
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 268 =>
                conn.Session.HandleRoleModifyKizuna(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(257) == 261 =>
                conn.Session.HandleRoleTrain(rpc),
            // 觉醒 and 究极觉醒 share one request; the base row's own columns pick the ladder.
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(257) == 262 =>
                conn.Session.HandleRoleAdvance(rpc),
            // 更换造型: one avatar id in uint32[1], the pid in string bucket 0.
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(257) == 270 =>
                conn.Session.HandleRoleAvatarChange(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(257) == 264 =>
                conn.Session.HandleRoleExpand(rpc),
            // 解雇 sends no second bucket, so its cmd only shows up as uint32[0].
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 265 =>
                conn.Session.HandleRoleDisband(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 272 =>
                conn.Session.HandleRoleAllDisband(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerRole && rpc.Cmd(0) == 274 =>
                conn.Session.HandleRoleReturn(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerOrbment && rpc.Cmd(256) == 256 =>
                [.. Segmented(RpcChannels.S2C_PlayerOrbment, 512, conn.Session.OrbmentSyncData(), rpc, 256),
                 .. conn.Session.StarPlateSyncPushes()],
            _ when rpc.Index == RpcChannels.C2S_PlayerOrbment =>
                conn.Session.HandleOrbmentRequest(rpc),
            // 星盘 rides on the 导力器 sync's answer: the plates go out once the dispatcher is up and
            // before the player can open 角色详情.
            _ when rpc.Index == RpcChannels.C2S_PlayerStarPlate =>
                conn.Session.HandleStarPlateRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerStarStone =>
                conn.Session.HandleStarStoneRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerBackpack && rpc.Cmd() is 3 or 25 or 27 or 29 or 33 or 35 =>
                conn.Session.HandleBackpackRequest(rpc),
            _ when rpc.Index == RpcChannels.C2S_PlayerBackpack && rpc.Cmd(81) == 81 =>
                [new Reply(RpcChannels.S2C_PlayerBackpack, 82,
                    IntArgs: [0, 1], Json: [conn.Session.BackpackData(includeTombstones: false), conn.Session.BackpackInfoData()], EchoId: true)],
            _ => answer(rpc),
        };
        replies.AddRange(answered);
        // A master-quartz grant is recorded by AddItem (the one funnel every grant path crosses)
        // and flushed here, after the bag/quest frames, so its carousel is decoupled from the
        // story/reward row that happened to hand the quartz over.
        replies.AddRange(conn.Session.TakeMasterQuartzBanners());
        // Login repair queues client-only follow-up scenes (quest 156's six-shop AVG). They ride after
        // the requested sync frame so the trigger handler already has the repaired quest state.
        replies.AddRange(conn.Session.TakeReadyAfterPushes());

        foreach (var reply in replies)
        {
            var id = rpc.Uint64.Count > 0 && rpc.Uint64[0].Count > 0 ? rpc.Uint64[0][0] : 0UL;
            await conn.Send(MessageType.Rpc,
                new ClientMessage { RpcPack = { Build(ForRequest(reply, rpc.Index), id) } }, ct);
        }
    }

    /// <summary>
    /// Only the reply that answers the request may echo its id. Every other frame in the batch is a
    /// push riding on somebody else's request, and the id would name that request's async op, which
    /// the pushing channel's generated reader then looks up as its own op type -- a null `as T`, and
    /// the Done() after it throws inside the client's handler (AsyncOpManager.cs:114,
    /// PlayerNotification.cs:143). Zero is the client's unmanaged id, so it resolves nothing and the
    /// frame still parses.
    /// </summary>
    internal static Reply ForRequest(Reply reply, int requestChannel) =>
        reply.EchoId && reply.Channel != RpcChannelPairs.ReplyOf(requestChannel)
            ? reply with { EchoId = false, ZeroId = true }
            : reply;

    internal static RpcMessage Build(Reply r, ulong id)
    {
        var rpc = new RpcMessage { Index = r.Channel };
        if (r.CmdIsSint32)
        {
            rpc.PushSint32((int)r.Cmd);
        }
        else
        {
            rpc.PushUint32(r.Cmd);
        }

        if (r.EchoId)
        {
            rpc.PushUint64(id);
        }
        else if (r.ZeroId)
        {
            // The generated readers pop the id unconditionally (RpcUtil.pop_uint64 indexes bucket 0),
            // so a frame that must not name a pending op still carries one: zero, the client's own
            // unmanaged marker (AsyncOpManager._UNMANAGED_ID).
            rpc.PushUint64(0);
        }

        // Every declared array bucket has to exist or the generated RT class throws while
        // popping, but popping is by index, so a bucket a channel never reads costs nothing.
        // Pushing both types unconditionally is what lets one builder serve uint32, sint32 and
        // mixed signatures alike.
        rpc.PushUint32Array(r.IntArgs ?? []);
        rpc.PushSint32Array(r.SintArgs ?? []);

        if (r.StringBuckets is not null)
        {
            // Channels whose generated reader pops each string bucket by index (the GM reply
            // reads the command, its inputs and its outputs from buckets 0/1/2) cannot use the
            // Json/Json2 pair, which only fills buckets 0 and 1.
            foreach (var bucket in r.StringBuckets) rpc.PushJsonArray(bucket);
        }
        else
        {
            rpc.PushJsonArray(r.Json ?? []);
            if (r.Json2 is not null)
            {
                rpc.PushJsonArray(r.Json2);
            }
        }

        return rpc;
    }

    private static Reply S2C(int channel, uint cmd, uint[]? IntArgs = null, string? Json = null) =>
        new(channel, cmd, IntArgs, Json: Json is null ? [] : [Json]);

    /// <summary>
    /// DataSegment wants a bare segment-count header first and then exactly that many data
    /// messages; a third message throws in Recover().
    /// </summary>
    private static IReadOnlyList<Reply> Segmented(
        int channel, uint cmd, string data, RpcMessage r, uint requestCmd, string? extra = null)
    {
        if (r.Cmd(requestCmd) != requestCmd)
        {
            return [];
        }

        return
        [
            new Reply(channel, cmd, Json: ["1"]),
            extra is null
                ? new Reply(channel, cmd, Json: [data])
                : new Reply(channel, cmd, Json: [data, extra]),
        ];
    }

    internal static uint Cmd(this RpcMessage rpc, uint fallback = 0) =>
        rpc.Uint32.Count > 0 && rpc.Uint32[0].Count > 0
            ? rpc.Uint32[0][0]
            : rpc.Sint32.Count > 0 && rpc.Sint32[0].Count > 0
                ? (uint)rpc.Sint32[0][0]
                : fallback;

    internal static uint Arg(this RpcMessage rpc, int bucket) =>
        rpc.Uint32.Count > bucket && rpc.Uint32[bucket].Count > 0 ? rpc.Uint32[bucket][0] : 0u;

    /// <summary>
    /// One array bucket as the generated class hands it to its handler: PlayerOrbmentClientCmdRT pops
    /// uint32[1] whole, and the handlers index it without checking, so a short list throws.
    /// </summary>
    internal static IReadOnlyList<uint> UintArgs(this RpcMessage rpc, int bucket) =>
        rpc.Uint32.Count > bucket ? rpc.Uint32[bucket] : [];

    /// <summary>
    /// One sint32 bucket, for the channels whose generated class pushes its args signed -- the tower
    /// sends a count and a wipe-out flag through the same slot, and a plain uint read would turn a
    /// negative into a huge one the handler then prices against.
    /// </summary>
    internal static IReadOnlyList<int> SintArgs(this RpcMessage rpc, int bucket) =>
        rpc.Sint32.Count > bucket ? rpc.Sint32[bucket] : [];

    internal static IReadOnlyList<string> JsonArgs(this RpcMessage rpc, int bucket) =>
        rpc.String.Count > bucket
            ? [.. rpc.String[bucket].Select(System.Text.Encoding.UTF8.GetString)]
            : [];
}

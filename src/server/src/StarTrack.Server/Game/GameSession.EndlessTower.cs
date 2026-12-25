using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 无限之塔: the one tower the CN client ships, from the sync that puts it on the list through the
/// fight a floor starts, the payout it settles and the purchase that tops its key pool up.
///
/// The list is the surprising part. <c>PanelEndlessTowerList.CheckTowerOpen</c> answers "closed, show
/// the open date" only while the cron row's own date still lies ahead -- and that date is 2020-03-11,
/// so for this build every other path returns -1, meaning the group is not drawn at all. The one thing
/// that makes a tower appear is <c>IsGroupOpend(group)</c>, which is literally <c>Teams.ContainsKey</c>
/// and is only ever set by the sync's first string, so the team is keyed even when it holds nobody.
///
/// Progress is not the server's to report. The panel walks the group's rows in sort order and stops at
/// the first quest <c>QuestUtil.IsBrowsable</c> fails, and every floor after the first carries exactly
/// one browse condition: the floor before it is Completed. A floor this table does not carry therefore
/// never opens -- its predecessor's quest never completes -- which is how "the first 100 floors" is a
/// data decision rather than a client patch.
///
/// The fight itself. The client's <c>StageStartReply</c> only closes the panel: nothing in it loads a
/// battle scene, so <c>a_battle_enable</c> is a label, not a launcher, and the row's group/scene say
/// nothing about who stands on the board (<c>mob_group</c> has no member column -- issue #13). The
/// server answers 0 and pushes <c>BattleShowLoading</c>, the client's 117 asks for the frame, and
/// <see cref="Channels.BattleChannel.StartBattle"/> fields the roster this file resolves from the one
/// board source, <c>tower:{floor}</c> in <see cref="BoardLibrary.Resolve"/>.
///
/// The team is eight slots in the panel (<c>GetTeamRolesSeparate</c> splits at index 4) but only the
/// front four ever stand on a board: <c>SetBattleRole</c> marks every member of <c>TeamRoles[1]</c>
/// <c>appear=false</c>, so the back row is the substitute list the panel edits, not a second wave. The
/// server repeats that: the cast fields the first four, and the payload it hands back is four wide, so
/// the board the client draws and the one the script simulates cannot disagree about who is present.
///
/// Rewards are paid here, never by the client. The panel draws them from its own design data -- the
/// first-clear report reads the quest's <c>trigger_on_reward</c> box, the floor card lists the row's
/// three prize columns -- but the money, items and rolls are the server's. A floor pays its listed
/// prize on every clear, its first-clear box once per account, and a sweep pays only the wipe-out box
/// (which is where the unidentified weapon/armour ladder lives from floor 80 on).
/// </summary>
public sealed partial class GameSession
{
    /// <summary>EndlessTowerRpcReqCmd. The tower is one of the channels whose command is a sint32.</summary>
    private const uint TowerStartReq = 1;
    private const uint TowerSyncReq = 2;
    private const uint TowerBuyKeyReq = 3;
    private const uint TowerEditTeamReq = 4;

    /// <summary>
    /// EndlessTowerRpcRplyCmd, the ids ReceieveServerRpc dispatches on. 255 is absent because nothing
    /// here can mean it: it is the "the tower is not open for you" answer, and the sync always names a
    /// team for the one group the client ships, which is the whole of what makes it open.
    /// </summary>
    private const uint TowerStageStartReply = 4097;
    private const uint TowerSyncReply = 4098;
    private const uint TowerBuyKeyReply = 4099;
    private const uint TowerEditTeamReply = 4100;

    /// <summary>
    /// EndlessTowerErrorNo, the codes TowerErrorHandler knows. 1 is the locked floor the browse chain
    /// refuses, 3 the empty key pool (the client turns it into its purchase dialog), 12 a board nobody
    /// authored, 13 a floor with no sweep box, 15 a sweep without its three stars, and 6/7 the
    /// purchase's own refusals. 2/4/5/9/10/14/16 describe server internals with no counterpart here;
    /// 11/17 are the client's gates before it ever asks.
    /// </summary>
    private const int TowerErrSuccess = 0;
    private const int TowerErrInvalidId = 1;
    private const int TowerErrKeyNotEnough = 3;
    private const int TowerErrIllegalPrice = 6;
    private const int TowerErrCanNotWithdraw = 7;
    private const int TowerErrTriggerFail = 12;
    private const int TowerErrCanNotWipeOut = 13;
    private const int TowerErrAchvNotEnough = 15;

    /// <summary>
    /// Defines/PubConsts.cs:139 -- the client's own default deployment row, four x,y pairs. Both
    /// <c>SetTeamDeployments</c> and the panel's <c>GetTeamDeployments</c> pad or trim to exactly this
    /// length, so a reply that hands back anything else is a team the panel redraws on its own.
    /// </summary>
    private static readonly int[] DefaultDeployments = [4, 0, 2, 0, 0, 0, 6, 0];

    /// <summary>UIFormation's tower board is its eight slots, front four then back four
    /// (GetTeamRolesSeparate splits the uid list at index 4), so that is the team cap.</summary>
    private const int TowerTeamSlots = 8;

    /// <summary>
    /// Who actually stands on the board: the first four slots. The client marks every member of
    /// <c>TeamRoles[1]</c> <c>appear=false</c>, so a back-row member is a substitute the panel keeps
    /// and the battle never fields -- and the server has no swap action to bring one in mid-fight.
    /// </summary>
    private const int TowerPartyCap = 4;

    /// <summary>The floor StartStage armed. Non-zero between ShowLoading and the result's 107.</summary>
    private int _pendingTowerFloor;

    /// <summary>The floor a StartBattle is answering, or 0 when the next fight is not the tower's.</summary>
    internal bool TowerBattlePending
    {
        get { lock (_progress) return _pendingTowerFloor != 0; }
    }

    internal int PendingTowerFloor
    {
        get { lock (_progress) return _pendingTowerFloor; }
    }

    public IReadOnlyList<SyncChannels.Reply> HandleTowerRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            var ints = rpc.SintArgs(1);
            var text = rpc.JsonArgs(0);
            return rpc.Cmd(TowerSyncReq) switch
            {
                TowerSyncReq => SyncTower(),
                TowerStartReq => StartStage(ints),
                TowerBuyKeyReq => BuyKey(ints),
                TowerEditTeamReq => EditTeam(ints, text),
                _ => [],
            };
        }
    }

    /// <summary>
    /// Sync(2). Three strings, in the order <c>SyncReply</c> pops them: teams keyed by group, the cron
    /// ids still owing (none, because the tower's row does not repeat), and the deployment rows. The
    /// event this dispatches is the one login waits on, so it is answered even for a server that has
    /// nothing to report about a tower.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> SyncTower()
    {
        var tower = SeedTower();
        return
        [
            new(RpcChannels.S2C_PlayerEndlessTower, TowerSyncReply,
                SintArgs: [],
                Json:
                [
                    JsonSerializer.Serialize(tower.Teams.ToDictionary(
                        pair => pair.Key.ToString(CultureInfo.InvariantCulture), pair => pair.Value)),
                    "[]",
                    JsonSerializer.Serialize(tower.Deployments.ToDictionary(
                        pair => pair.Key.ToString(CultureInfo.InvariantCulture), pair => pair.Value)),
                ],
                CmdIsSint32: true),
        ];
    }

    /// <summary>
    /// StartStage(1) <c>[towerId, wipeOut]</c>: open the floor, or sweep it.
    ///
    /// Four gates, in the order the client applies them and in the order that keeps a refusal free:
    /// the floor has to be in this table and unlocked by the browse chain (1); a sweep needs the
    /// floor's three stars (15) and a box to pay (13); the board has to be composable (12) -- nothing
    /// is spent before that, because a key taken for a fight nobody can field is a lost key; and the
    /// pool has to cover the floor's cost (3, the client's 钥匙不足).
    ///
    /// A run seeds the floor's quest as Pending. That is not bookkeeping: the client's own
    /// <c>GetStatusWithoutTriggerCheck</c> sees a quest it was never handed, finds the 2020 date the
    /// row carries expired, and draws the floor <c>Unstartable</c> -- and the next floor's browse row
    /// reads this one as Completed, so nothing past the first would ever open.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> StartStage(IReadOnlyList<int> ints)
    {
        var towerId = IntAt(ints, 0);
        var wipeOut = IntAt(ints, 1);

        if (EndlessTowerTables.FloorOf(towerId) is not { } floor || !FloorIsOpen(floor))
            return TowerRefuse(TowerStageStartReply, TowerErrInvalidId, towerId, wipeOut);

        if (wipeOut != 0)
        {
            if (!floor.StageAchvs.All(star => _progress.Achievements.ContainsKey(star)))
                return TowerRefuse(TowerStageStartReply, TowerErrAchvNotEnough, towerId, wipeOut);
            if (floor.WipeOutGift == 0)
                return TowerRefuse(TowerStageStartReply, TowerErrCanNotWipeOut, towerId, wipeOut);
        }
        else if (TowerCast(floor) is null)
        {
            // No authored board: 12 is the client's own code for it, and the pool is untouched.
            return TowerRefuse(TowerStageStartReply, TowerErrTriggerFail, towerId, wipeOut);
        }

        var tower = SeedTower();
        var (keys, _) = KeyPool(tower);
        if (keys < floor.CostKey)
            return TowerRefuse(TowerStageStartReply, TowerErrKeyNotEnough, towerId, wipeOut);

        tower.KeyCount = keys - floor.CostKey;
        tower.KeyStamp = Now();

        return wipeOut != 0 ? Sweep(floor) : EnterFloor(floor);
    }

    /// <summary>
    /// A run: the floor's quest opens, the floor is armed for the next 117, and the client is told to
    /// load. The 4097 must come first -- <c>StageStartReply</c> closes the panel on the error code it
    /// carries -- and the quest frame rides with it so the panel's floor state is already current when
    /// the loading screen covers the scene change.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> EnterFloor(EndlessTowerTables.Floor floor)
    {
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerEndlessTower, TowerStageStartReply,
                SintArgs: [TowerErrSuccess, floor.Id, 0], Json: [], CmdIsSint32: true),
        };
        // A floor already in the save keeps whatever state it has: Completed means a re-run, and the
        // panel is the only thing that reads it.
        if (!_progress.Quests.ContainsKey(floor.Quest)) StartQuest(floor.Quest, replies);
        _pendingTowerFloor = floor.Id;
        replies.Add(KeyEnergyReply());
        replies.Add(new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]));
        return replies;
    }

    /// <summary>
    /// A sweep: the box is rolled like the battle it stands in for, and the result travels as the
    /// <c>GiftBoxResultInfo</c> JSON <c>OnWipeOutReward</c> deserializes out of strArgs[0]. The panel
    /// then reports it through the same <c>ShowRewardReport</c> a rush uses, so the shape here is
    /// exactly the training rush's <c>{currency, item, role}</c>.
    ///
    /// The floor's listed prize is not paid again: the sweep box already carries its own 米拉, and the
    /// official box is what the panel's sweep card advertises.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> Sweep(EndlessTowerTables.Floor floor)
    {
        var (currencies, items, roles) = RollGift($"tower:{floor.Id}",
            EndlessTowerTables.GiftSlots(floor.WipeOutGift), 1, Random.Shared);
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerEndlessTower, TowerStageStartReply,
                SintArgs: [TowerErrSuccess, floor.Id, 1],
                Json: [JsonSerializer.Serialize(new { currency = currencies, item = items, role = roles })],
                CmdIsSint32: true),
        };
        var grantedItems = false;
        ApplyRolled(currencies, items, roles, replies, ref grantedItems);
        if (grantedItems) replies.Add(BackpackReply());
        replies.Add(KeyEnergyReply());
        return replies;
    }

    /// <summary>
    /// BuyKey(3) <c>[towerId, count, wipeOut]</c>. The panel gets here by computing the deficit against
    /// its own local pool, pricing it at <c>GetSequenceData(progressId, bought)</c> per key and
    /// comparing the total against 魔石 -- so the server repeats all three steps rather than trusting
    /// the number it was sent, and refuses with 7 when the wallet cannot pay, which is the code the
    /// client turns into its 充值 prompt.
    ///
    /// A refusal moves nothing. The pool, the wallet and the ladder row are all written only after the
    /// last gate, because the client re-prices off a balance it has not yet been told changed.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> BuyKey(IReadOnlyList<int> ints)
    {
        var towerId = IntAt(ints, 0);
        var count = IntAt(ints, 1);
        var wipeOut = IntAt(ints, 2);

        if (EndlessTowerTables.FloorOf(towerId) is null)
            return TowerRefuse(TowerBuyKeyReply, TowerErrInvalidId, count, wipeOut);
        if (count <= 0) return TowerRefuse(TowerBuyKeyReply, TowerErrIllegalPrice, count, wipeOut);

        var total = EndlessTowerTables.KeyPrice(ProgressiveCount(EndlessTowerTables.ProgressiveId)) * count;
        if (_progress.Cash < total)
            return TowerRefuse(TowerBuyKeyReply, TowerErrCanNotWithdraw, count, wipeOut);

        var tower = SeedTower();
        var row = EnergyTables.RowFor(EndlessTowerTables.EnergyType);
        var (keys, _) = KeyPool(tower);
        var progressive = OwnedProgressive(EndlessTowerTables.ProgressiveId);
        AddCurrency(EndlessTowerTables.PriceCurrency, -total);
        tower.KeyCount = Math.Clamp(keys + count, 0, row.ClampMax);
        tower.KeyStamp = Now();
        progressive.Count++;
        progressive.LastUpdate = Now();

        return
        [
            new(RpcChannels.S2C_PlayerEndlessTower, TowerBuyKeyReply,
                SintArgs: [TowerErrSuccess, count, wipeOut], Json: [], CmdIsSint32: true),
            CurrencyReply(EndlessTowerTables.PriceCurrency),
            KeyEnergyReply(),
            ProgressiveReply(ProgressiveUpdateReply, ProgressiveValue(EndlessTowerTables.ProgressiveId)),
        ];
    }

    /// <summary>
    /// EditTeam(4) <c>[group, ...deployments]</c> plus the member uids. The reply carries no group --
    /// <c>EditTeamRply</c> writes both lists into <c>PanelEndlessTower.OpenGroupId</c> -- so what comes
    /// back has to be the team the server actually kept, or a rejected uid would sit in the client's
    /// board while the run uses the one the server stored. The same rule the 编队 panel applies to the
    /// main team holds here: nobody who is not owned, one card per role family, eight at most.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> EditTeam(IReadOnlyList<int> ints, IReadOnlyList<string> text)
    {
        var group = IntAt(ints, 0);
        if (!EndlessTowerTables.HasGroup(group))
            return TowerRefuse(TowerEditTeamReply, TowerErrInvalidId, group, 0);
        var tower = SeedTower();

        var seenFamilies = new HashSet<int>();
        var members = text
            .Where(uid => !string.IsNullOrEmpty(uid))
            .Where(uid => int.TryParse(uid, NumberStyles.Integer, CultureInfo.InvariantCulture, out var roleId) &&
                          _progress.OwnedRoles.Contains(roleId) &&
                          seenFamilies.Add(_progress.RoleFamily(roleId)))
            .Distinct(StringComparer.Ordinal)
            .Take(TowerTeamSlots)
            .ToList();
        var deployments = NormalizeDeployments(ints.Skip(1));

        tower.Teams[group] = members;
        tower.Deployments[group] = deployments;
        return
        [
            new(RpcChannels.S2C_PlayerEndlessTower, TowerEditTeamReply,
                SintArgs: [TowerErrSuccess],
                Json:
                [
                    JsonSerializer.Serialize(members),
                    JsonSerializer.Serialize(deployments),
                ],
                CmdIsSint32: true),
        ];
    }

    /// <summary>
    /// The board this floor fields, from the one source every fight reads: the operator overlay
    /// (<c>work/battle-rosters.json</c>) first, then the embedded library. The floor row wins over the
    /// roster's own group/scene because the client builds its banner and CP from those, and a hot
    /// edit of the floor must not leave the board behind on the old scene.
    ///
    /// Null means nobody authored this floor -- the fight is refused before a key is spent, and the
    /// client shows its own 12.
    /// </summary>
    internal OpeningBattleCast.Cast? TowerCast(EndlessTowerTables.Floor floor)
    {
        if (BoardLibrary.Resolve($"tower:{floor.Id}") is not { Enemies.Length: > 0 } roster) return null;
        var party = TowerParty(floor.Group);
        if (party.Count == 0) return null;
        var levels = party.ToDictionary(pid => pid, pid => _progress.RoleLevel(pid));
        var cast = BoardLibrary.BuildCast(
            roster with { MobGroup = floor.MobGroup, Scene = floor.Scene },
            party, levels, "", designOf: _progress.DesignOf);
        var deployments = _progress.Tower.Deployments.TryGetValue(floor.Group, out var row)
            ? (IReadOnlyList<int>)row
            : DefaultDeployments;
        return WithOwnedKits(OpeningBattleCast.WithDeploymentAndParty(cast, deployments, roster.Party));
    }

    /// <summary>The board the armed floor answers with, or null when no floor is armed.</summary>
    internal OpeningBattleCast.Cast? TowerCast() =>
        _pendingTowerFloor != 0 ? TowerCast(EndlessTowerTables.FloorOf(_pendingTowerFloor)!) : null;

    /// <summary>The front four of the tower board, as instance pids the account still owns.</summary>
    private IReadOnlyList<int> TowerParty(int group)
    {
        if (!SeedTower().Teams.TryGetValue(group, out var uids)) return [];
        return uids
            .Select(uid => int.TryParse(uid, NumberStyles.Integer, CultureInfo.InvariantCulture, out var pid)
                ? pid
                : 0)
            .Where(pid => pid != 0 && _progress.OwnedRoles.Contains(pid))
            .Take(TowerPartyCap)
            .ToList();
    }

    /// <summary>
    /// The result of a tower fight, on the 107 that closes it.
    ///
    /// Stars come from the shared rule (<see cref="GrantStageStars"/>): a clear is 1★, at most one
    /// fallen keeps 2★, nobody fallen earns 3★. 扫荡 reads those same three achievements, so a floor
    /// can only be swept after a clean win -- which is the client's own condition, repeated here.
    ///
    /// The first clear pays the floor's box and closes its quest; a re-run pays only the listed prize.
    /// A wipe or a retreat pays nothing and releases the floor, because a lost run still has to leave
    /// the next 117 free to be a story fight.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> FinishTowerBattle()
    {
        lock (_progress)
        {
            if (_pendingTowerFloor == 0)
                return [new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndReward)];
            var floor = EndlessTowerTables.FloorOf(_pendingTowerFloor);
            if (floor is null || !OpeningBattle.TryFinish())
            {
                _pendingTowerFloor = 0;
                return [new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndReward)];
            }

            var cast = OpeningBattle.Cast;
            var firstClear = !IsQuestCompleted(floor.Quest);
            var replies = new List<SyncChannels.Reply>();
            GrantStageStars(floor.StageAchvs, OpeningBattle.FallenPartyCount());
            if (firstClear && floor.FirstReward != 0) PayTowerGift(floor.FirstReward, replies);
            PayFloorRewards(floor, replies);
            // The quest has to exist before it can close: a floor opened by the browse chain alone
            // never seeded one, and CompleteQuest only closes a quest the save already holds.
            if (!_progress.Quests.ContainsKey(floor.Quest)) StartQuest(floor.Quest, replies);
            // The first clear's box is paid above (the training path's arrangement), so the quest's
            // own trigger_on_reward must not pay it a second time -- and tower quest rows are not in
            // the story export anyway, so this is belt and braces.
            CompleteQuest(floor.Quest, replies, pushReward: false, payReward: false);
            if (cast is not null)
                CreditKills(cast.Enemies.Select(enemy => enemy.RoleId).ToList(), replies);
            RecordBattleWin(replies, cast?.Enemies.Count() ?? 0);
            // The result panel returns to the panel that opened it; the 107 has to be last only in
            // the sense that everything above is already applied when the client closes it.
            replies.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndReward));
            _pendingTowerFloor = 0;
            return replies;
        }
    }

    /// <summary>102/107 on a tower board that was never won: the floor is released, nothing is paid.</summary>
    public void AbandonTowerBattle()
    {
        lock (_progress)
        {
            _pendingTowerFloor = 0;
            _progress.BattleResume = null;
        }
        _battleResumePending = false;
    }

    /// <summary>
    /// The floor's listed prize, on every clear. The three columns are
    /// <c>RewardReportItemType</c> -- 0 Level, 1 Role, 2 Item, 3 Currency, 4 Energy -- and NOT the
    /// giftbox's 1/2/3, which is why the mapping lives here and not in the table class.
    /// </summary>
    private void PayFloorRewards(EndlessTowerTables.Floor floor, List<SyncChannels.Reply> replies)
    {
        var items = false;
        foreach (var reward in floor.Rewards)
        {
            if (reward.id <= 0 || reward.amount <= 0) continue;
            switch (reward.type)
            {
                case 0:
                    // Level: the row's exp column. No shipped floor uses it.
                    if (GrantPlayerXp(reward.amount)) replies.Add(ActionEnergyUpdate());
                    replies.Add(LevelReply());
                    break;
                case 1:
                    GrantRole(reward.id, reward.amount, replies, announceJoin: true);
                    break;
                case 2:
                    AddItem(reward.id, reward.amount);
                    items = true;
                    break;
                case 3:
                    AddCurrency(reward.id, reward.amount);
                    replies.Add(CurrencyReply(reward.id));
                    break;
                case 4:
                    ApplyEnergy(reward.amount, replies);
                    break;
            }
        }
        if (items) replies.Add(BackpackReply());
    }

    /// <summary>
    /// A tower giftbox, paid from the table's own slots. Every shipped first-clear box is fixed
    /// currency/item, but a slot of type 4 (an <c>itemdrop</c> pool -- where the unidentified weapon
    /// ladder lives) still has to be rolled rather than added up, so it goes through the same
    /// <see cref="GameSession.RollGift"/> a training rush uses.
    /// </summary>
    private void PayTowerGift(int box, List<SyncChannels.Reply> replies)
    {
        var slots = EndlessTowerTables.GiftSlots(box);
        if (slots.Count == 0) return;
        var items = false;
        var pools = slots.Where(slot => slot.Type == 4).ToList();
        foreach (var (type, id, amount) in slots.Where(slot => slot.Type != 4))
            ApplyGiftEntry(type, id, amount, replies, ref items);
        if (pools.Count > 0)
        {
            var (currencies, rolled, roles) = RollGift($"tower:gift:{box}", pools, 1, Random.Shared);
            ApplyRolled(currencies, rolled, roles, replies, ref items);
        }
        if (items) replies.Add(BackpackReply());
    }

    /// <summary>
    /// Books a rolled payout: the frames a currency/item/role grant owes the client. The item flag
    /// rides across entries because a box with several item rows is still one 145 push at the end.
    /// </summary>
    private void ApplyRolled(Dictionary<int, int> currencies, Dictionary<int, int> items,
        Dictionary<int, int> roles, List<SyncChannels.Reply> replies, ref bool itemFlag)
    {
        foreach (var (id, amount) in currencies)
        {
            AddCurrency(id, amount);
            replies.Add(CurrencyReply(id));
        }
        foreach (var (id, amount) in items)
        {
            AddItem(id, amount);
            itemFlag = true;
        }
        foreach (var (id, amount) in roles)
            GrantRole(id, amount, replies, announceJoin: true, createType: RoleCreateGiftBox);
    }

    /// <summary>
    /// The tower group, once. Its team starts as the account's own main team -- the same regular roles
    /// the 编队 panel is already showing, cut to the eight slots the tower board has -- because an empty
    /// one is a 战力 of nothing and a run that would compose no roles at all.
    /// </summary>
    private PlayerProgress.TowerProgress SeedTower()
    {
        var tower = _progress.Tower;
        var group = EndlessTowerTables.Group;
        if (!tower.Teams.ContainsKey(group))
        {
            tower.Teams[group] = [.. StarterData.TeamRows(TeamRoster, _progress.DesignOf, _progress.SupportSlots())[0].Take(TowerTeamSlots)];
            tower.Deployments[group] = [.. DefaultDeployments];
        }
        return tower;
    }

    /// <summary>
    /// SetTeamDeployments's own normalisation: drop an unpaired last coordinate, then pad the rest of
    /// the row from the default. Doing it here is what makes the echo and the stored team agree.
    /// </summary>
    private static List<int> NormalizeDeployments(IEnumerable<int> sent)
    {
        var coords = sent.ToList();
        if (coords.Count % 2 > 0) coords.RemoveAt(coords.Count - 1);
        for (var i = coords.Count; i < DefaultDeployments.Length; i++)
            coords.Add(DefaultDeployments[i]);
        return [.. coords.Take(DefaultDeployments.Length)];
    }

    /// <summary>
    /// The floor gate, reduced to what the client's browse trigger actually tests: floor one has no
    /// condition at all and every later one asks for the floor before it to be Completed. The export
    /// asserts that shape for every row it writes rather than assuming it.
    /// </summary>
    private bool FloorIsOpen(EndlessTowerTables.Floor floor) =>
        floor.RequiresQuest == 0 || IsQuestCompleted(floor.RequiresQuest);

    /// <summary>
    /// The pool as <c>Energy.Refresh</c> would read it right now: keys accrue one per
    /// <c>autofill_param</c> seconds toward the display cap and stop there, and the residual is the
    /// countdown the panel prints. Reading never advances the stored value, so a poll of the panel
    /// cannot turn into a save.
    /// </summary>
    private (int Keys, int Bias) KeyPool(PlayerProgress.TowerProgress tower)
    {
        var row = EnergyTables.RowFor(EndlessTowerTables.EnergyType);
        // A pool with no stamp has never been spent from, so it still holds what its row says an
        // untouched one starts at. Reading that is not the same as inventing a start time: the accrual
        // below would measure from 1970 and hand back a full pool for an account that never had one.
        if (tower.KeyStamp == 0) return (row.EnergyDefault, 0);
        // Refresh returns without moving anything for a pool that is already at its display cap or
        // whose row refills on a schedule rather than by the second.
        if (row.autofill_type != 0 || tower.KeyCount >= row.CapDefault) return (tower.KeyCount, 0);
        var param = int.Parse(row.autofill_param, CultureInfo.InvariantCulture);
        var span = Math.Max(0, Now() - tower.KeyStamp);
        var keys = tower.KeyCount + span / param;
        return keys >= row.CapDefault
            ? (row.CapDefault, 0)
            : (keys, span % param);
    }

    /// <summary>
    /// The pool as <c>PlayerEnergy</c> wants its row: the count accrued up to right now and the residual
    /// second the panel prints beside it. Shared by the login sync and the post-purchase push, because
    /// both are the same reading of the same stored pair.
    /// </summary>
    internal object KeyEnergyFrame()
    {
        var row = EnergyTables.RowFor(EndlessTowerTables.EnergyType);
        var (keys, bias) = KeyPool(_progress.Tower);
        return new
        {
            type = row.Id,
            energy = keys,
            energy_cap = row.CapDefault,
            refresh_time_bias = bias,
            autofill_enabled = true,
        };
    }

    private SyncChannels.Reply KeyEnergyReply() =>
        new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate, Json: [JsonSerializer.Serialize(KeyEnergyFrame())]);

    private static int IntAt(IReadOnlyList<int> ints, int index) => index < ints.Count ? ints[index] : 0;

    /// <summary>
    /// <c>[errorNo, towerId, wipeOut]</c> is the shape every tower reply starts with, and the handler
    /// indexes all three unguarded -- 3 additionally reads the id and the flag to rebuild the purchase
    /// dialog the panel was about to open.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> TowerRefuse(uint reply, int errorNo, int towerId, int wipeOut) =>
        [new(RpcChannels.S2C_PlayerEndlessTower, reply,
            SintArgs: [errorNo, towerId, wipeOut], Json: [], CmdIsSint32: true)];
}
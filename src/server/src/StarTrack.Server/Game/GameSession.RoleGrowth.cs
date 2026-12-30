using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The 训练 feed: what burning characters on one character costs, and what it leaves behind.
///
/// PlayerRole.CalcTrainingResult is the whole rule, and it is one table lookup and one walk. Each
/// consumed character is read out of role_training by *its own* training group at *its own* level:
/// its xp joins the pool and its currency joins the price. The base character's Level frame then
/// spends that pool against its own curve, level by level. The client runs the same calculation to
/// draw the preview before it asks, so a server that priced or paid differently would have the panel
/// promise a level the account then does not arrive at -- and the panel's numbers come out of the
/// pushes below, not out of the reply, because nothing in the client re-reads a table after it.
///
/// Consuming is permanent, so every check runs before the first number moves. The one state decision
/// the client cannot tell us is what happens to the character's build: its socketed quartz cells go
/// back to the storage bag the inventory reads and its worn items back to the bag as the stack they
/// came from. Nothing is created and nothing is destroyed -- the account keeps every item it had, in
/// the bags a character with no RoleData can still be shown from.
/// </summary>
public sealed partial class GameSession
{
    private const uint TrainRoleReq = 261;
    private const uint TrainRoleReply = 517;
    private const uint RoleEditTeam = 514;
    private const uint RoleEditTeamReq = 258;
    // PlayerRole.OnOffShip (259) is sent when a team drag confirms taking a character off the
    // airship. The client latches RoleRpcClickFlag.OnOffShip and only HandleServerOnOffShip (515)
    // clears it; silence leaves UIFormation/EditTeam on their minor Loading forever.
    private const uint RoleOnOffShipReq = 259;
    private const uint RoleOnOffShipAnswer = 515;
    private const uint RoleSelectTeamReq = 263;
    private const uint RoleSelectTeamReply = 519;
    // RoleRpcClientCmd.ChangeBehavior (PlayerRole.HandleServerChangeBehavior).
    private const uint RoleChangeBehavior = 564;
    private const uint RoleDeployReq = 266;
    // RoleRpcClientCmd.TeamDeployment (RoleRpcClientCmd.cs:14). The request is 266; the answer is
    // 522 -- answering 266 back never reaches HandleServerTeamDeployment (PlayerRole.cs:209/:582),
    // so RoleRpcClickFlag.TeamDeployment stays latched and 布阵储存 leaves the page on its minor
    // Loading forever.
    private const uint RoleDeployReply = 522;
    private const uint RoleRemove = 562;
    private const uint RoleLvChange = 563;
    // RoleRpcClientCmd.SyncCraft. One craft group's ledger, replaced whole.
    private const uint SyncCraft = 565;
    private const uint LevelCreate = 514;
    private const uint LevelRemove = 515;

    /// <summary>
    /// SetTeamOrder latches RoleRpcClickFlag.EditTeam before it sends and only HandleServerEditTeam
    /// (514) clears it (PlayerRole.cs:810-836, :478-494), so an unanswered 258 leaves the 编成 panel
    /// on a Loading that never ends. The request is one team's two rows and no index, so the reply
    /// is addressed to the account's active board (263 selected it).
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleEditTeam(RpcMessage rpc)
    {
        if (rpc.Cmd() != RoleEditTeamReq) return [];
        var before = RoleBehaviors();
        var rows = TeamOrderEcho(rpc.JsonArgs(0).FirstOrDefault() ?? "");
        var after = RoleBehaviors();
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerRole, RoleEditTeam, IntArgs: [(uint)_progress.TeamSelect],
                Json: [JsonSerializer.Serialize(rows)]),
        };
        foreach (var pid in before.Keys.Union(after.Keys).Order())
        {
            var oldBehavior = before.GetValueOrDefault(pid);
            var newBehavior = after.GetValueOrDefault(pid);
            if (oldBehavior == newBehavior) continue;
            replies.Add(BehaviorReply(pid, newBehavior));
        }
        return replies;
    }

    /// <summary>SelectTeam's answer is what switches the active board the next 258/266 works on.</summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleSelectTeam(RpcMessage rpc)
    {
        if (rpc.Cmd() != RoleSelectTeamReq) return [];
        var select = (int)rpc.Arg(1);
        if (select is >= 1 and <= StarterData.TeamBoards) _progress.TeamSelect = select;
        return [new(RpcChannels.S2C_PlayerRole, RoleSelectTeamReply, IntArgs: [(uint)_progress.TeamSelect])];
    }

    /// <summary>
    /// 259 OnOffShip: <c>{"&lt;pid&gt;": 0}</c>. UIFormation/EditTeam send this after their job
    /// confirmation when a drag pulls a role out of a ship cabin; they opened a minor Loading and
    /// only event 5 (answered by S2C 515) closes it. The cabin assignment is cleared here, before
    /// the team save, or the same role would still be reported busy by <see cref="RoleBehaviors"/>.
    /// A malformed frame still gets 515: the latch must clear even when there is nothing to remove.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleOnOffShip(RpcMessage rpc)
    {
        if (rpc.Cmd() != RoleOnOffShipReq) return [];
        Dictionary<int, int>? changes = null;
        try
        {
            changes = JsonSerializer.Deserialize<Dictionary<int, int>>(
                rpc.JsonArgs(0).FirstOrDefault() ?? "");
        }
        catch (JsonException)
        {
        }

        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerRole, RoleOnOffShipAnswer),
        };
        if (changes is null) return replies;
        foreach (var (pid, behavior) in changes.OrderBy(pair => pair.Key))
        {
            // RoleBehavior.None is the only value the team panels send. IdleCabin/Production/
            // Expedition carry a cabin slot the request does not name, so they stay untouched.
            if (behavior != 0) continue;
            var removed = false;
            foreach (var cabin in _progress.Airship.ShipCabins.Values)
            {
                if (!cabin.Crew.Remove(pid)) continue;
                removed = true;
                cabin.ProduceLines.Clear();
                if (cabin.Expedition is { } expedition && expedition.Members.Contains(pid))
                    cabin.Expedition = null;
            }
            // The team save's 514 will follow; this frame lets the cabin and role cards repaint
            // immediately instead of carrying the old 11/12/15 until the next role sync.
            if (removed) replies.Add(BehaviorReply(pid, 0));
        }
        return replies;
    }

    /// <summary>
    /// 布阵储存. Deploy latches RoleRpcClickFlag.TeamDeployment before it sends 266 and only
    /// HandleServerTeamDeployment clears it (PlayerRole.cs:978-985, :582-590), so an unanswered press
    /// leaves the panel on its minor Loading: EditDeployment.CheckRpcReceived never runs, which is also
    /// the gate PanelRole's page switch and close both wait on (PanelRole.cs:487-500). The frame names
    /// only the attackers the board holds -- one member is two ints -- and HandleServerTeamDeployment
    /// replaces the client's whole row with what comes back, so the reply has to be four pairs wide or
    /// the next Reset indexes past the end of it (EditDeployment.cs:873-886). The tail keeps the last
    /// accepted row, and a cell off the 7x6 grid keeps the row instead of moving a member nowhere.
    ///
    /// The row belongs to the board 263 selected and is written straight into the save: the client
    /// only ever holds it in memory (`PlayerRole._deployment`), so a session that did not persist it
    /// would hand the panel the default row back on the next login.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleDeploy(RpcMessage rpc)
    {
        if (rpc.Cmd() != RoleDeployReq) return [];
        var team = _progress.TeamSelect;
        var sent = rpc.UintArgs(1);
        var current = _progress.DeploymentOf(team);
        var pairs = Math.Min(sent.Count / 2, current.Length / 2);
        // The grid is 7 wide by 6 deep (EditDeployment._deployRoleCount = 42).
        var valid = true;
        for (var pair = 0; pair < pairs; pair++)
            valid &= sent[pair * 2] <= 6 && sent[pair * 2 + 1] <= 5;
        var row = (int[])current.Clone();
        if (valid)
            for (var pair = 0; pair < pairs; pair++)
            {
                row[pair * 2] = (int)sent[pair * 2];
                row[pair * 2 + 1] = (int)sent[pair * 2 + 1];
            }
        _progress.Deployments[team] = row;
        return [new(RpcChannels.S2C_PlayerRole, RoleDeployReply,
            IntArgs: [.. row.Select(value => (uint)value)])];
    }

    /// <summary>
    /// The board the client drew is echoed back slot for slot, minus what cannot be fielded: a uid
    /// the account does not own, or a 非正规 row EditTeamRule refuses on the drag itself
    /// (StarterData.TeamRows). A malformed frame still answers with the roster's own rows -- silence
    /// would re-latch the panel.
    /// </summary>
    private string?[][] TeamOrderEcho(string request)
    {
        string[][]? rows;
        try
        {
            rows = JsonSerializer.Deserialize<string[][]>(request);
        }
        catch (JsonException)
        {
            return TeamRowsFor(_progress.TeamSelect);
        }
        if (rows is not { Length: > 0 }) return TeamRowsFor(_progress.TeamSelect);

        var seen = new HashSet<int>();
        var families = new HashSet<int>();
        var clean = new string?[2][];
        for (var row = 0; row < 2; row++)
        {
            clean[row] = new string?[PlayerProgress.TeamSlots];
            if (row >= rows.Length) continue;
            for (var slot = 0; slot < PlayerProgress.TeamSlots && slot < rows[row].Length; slot++)
                if (int.TryParse(rows[row][slot], out var uid) &&
                    _progress.OwnedRoles.Contains(uid) &&
                    !BattleTiming.NonRegular(_progress.DesignOf(uid)) &&
                    // EditTeamRule.GetAddToTeamStatus refuses a 辅佐官 on the team.
                    !_progress.IsKizunaMember(uid) &&
                    // EditTeamRule.HasSameGroupInTeam: one card per role family on the whole board.
                    families.Add(_progress.RoleFamily(uid)) &&
                    seen.Add(uid))
                    clean[row][slot] = rows[row][slot];
        }
        // The client's SetTeamOrder is the only statement of who is on the board; save the two rows
        // on the active team's preset so the other four boards keep their own members and a later
        // login or battle reads the same lineup.
        var preset = _progress.TeamOf(_progress.TeamSelect);
        var starters = new int[PlayerProgress.TeamSlots];
        for (var slot = 0; slot < starters.Length && slot < clean[0].Length; slot++)
            if (clean[0][slot] is { } uid && int.TryParse(uid, out var pid)) starters[slot] = pid;
        preset.Starters = starters;
        var supports = new int[PlayerProgress.TeamSlots];
        for (var slot = 0; slot < supports.Length && slot < clean[1].Length; slot++)
            if (clean[1][slot] is { } uid && int.TryParse(uid, out var pid)) supports[slot] = pid;
        preset.Supports = supports;
        return clean;
    }

    /// <summary>
    /// A refusal is still an answer: TrainRole latches RoleRpcClickFlag before it sends and only
    /// HandleServerTrainRole clears it, so a silent one would leave the confirm button dead until the
    /// account logged in again. intargs[0] != 1 is the client's own failure branch -- PanelTraining
    /// plays the miss effect and puts the panel back.
    /// </summary>
    private static readonly IReadOnlyList<SyncChannels.Reply> TrainRefused =
        [new(RpcChannels.S2C_PlayerRole, TrainRoleReply, IntArgs: [0])];

    /// <summary>strargs[0] is one comma-joined list: the trained character first, then each feed.</summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleTrain(RpcMessage rpc) =>
        rpc.Cmd() != TrainRoleReq ? [] : Train(rpc.JsonArgs(0).FirstOrDefault() ?? "", Random.Shared);

    internal IReadOnlyList<SyncChannels.Reply> Train(string request, Random random)
    {
        var uids = request.Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (uids.Length < 2 || !int.TryParse(uids[0], out var baseId) || !_progress.OwnedRoles.Contains(baseId))
            return TrainRefused;
        // A character with no level row has no curve to walk, and guessing one would pay a level the
        // client reads off a different table.
        if (BattleTiming.LevelRowOfRole(_progress.DesignOf(baseId)) == 0) return TrainRefused;

        var feeds = new List<int>();
        foreach (var uid in uids[1..])
        {
            // The feed list greys out a locked character before it greys out an unconsumable one
            // (UIRoleList.cs:324 then :336, TrainingRule.cs:225), and the 178 context-6 rows (51-59, 71-79,
            // 81-86, 92-98 and the mob families from 11635 on) show the second gate is not redundant: they
            // are dismissable and role_training prices them, but they are not burnable.
            if (!int.TryParse(uid, out var feed) || feed == baseId ||
                !_progress.OwnedRoles.Contains(feed) || feeds.Contains(feed) ||
                _progress.IsRoleLocked(feed) ||
                _progress.IsKizunaMember(feed) || _progress.HasKizunaMembers(feed) ||
                !RoleConsumeTables.Consumable(_progress.DesignOf(feed), RoleConsumeTables.Train))
                return TrainRefused;
            feeds.Add(feed);
        }

        var price = new Dictionary<int, int>();
        var gained = 0;
        foreach (var feed in feeds)
        {
            // A uid the design export cannot name has no row to price and no xp to hand over, so the
            // only honest answer is that nothing happens -- not a character retired for free.
            var design = _progress.DesignOf(feed);
            if (!BattleTiming.HasRole(design)) return TrainRefused;
            var (xp, type, amount) = BattleTiming.TrainingCostOf(
                BattleTiming.TrainingGroupOf(design), _progress.RoleLevel(feed));
            gained += xp;
            if (type != 0) price[type] = price.GetValueOrDefault(type) + amount;
        }
        foreach (var (type, amount) in price)
            if (CurrencyBalance(type) < amount) return TrainRefused;

        var (level, left) = BattleTiming.CurveOfRole(_progress.DesignOf(baseId))
            .AddXp(_progress.RoleLevel(baseId), _progress.RoleXp(baseId), gained);

        // 新人嘉年华 counts level-ups, not training sessions: one feed that walks three levels is
        // three goes toward 提升角色等级N次.
        var before = _progress.RoleLevel(baseId);
        if (level > before)
            CarnivalTables.Credit(_progress, CarnivalTables.Counter.RoleLevelUp, level - before);

        // The two ledgers 训练 writes besides the level. They are read off the *feed*, and the feed is
        // gone by the time the replies are built, so both run before Consume.
        var craftGroup = BattleTiming.CraftGroupOf(_progress.DesignOf(baseId));
        var craftBefore = _progress.CraftOf(craftGroup).ToList();
        ApplyFeedLedgers(baseId, feeds, random);

        foreach (var (type, amount) in price) AddCurrency(type, -amount);
        _progress.Roles[baseId] = new PlayerProgress.RoleGrowth(baseId, level, left);
        // 活动成就 411 角色训练 (3101-3110) counts successful Train calls, not the level-ups they
        // walk; every refusal above returned before the ledger changed.
        _progress.DailyAchievements.LifetimeRoleTrainings++;

        var replies = new List<SyncChannels.Reply>();
        foreach (var feed in feeds) replies.AddRange(Consume(feed));
        // The level has to reach the client before the reply does: PanelTraining reads the base
        // character's RoleData again once the success effect finishes, and 563 is the push that
        // replaces it without also playing the "a new character arrived" animation.
        replies.Add(RoleCardFor(baseId, RoleLvChange));
        // 565 replaces one craft group's ledger whole (PlayerRole.HandleServerSyncCraft), and it is the
        // only frame that moves a 战技 level: the 563 card's own `crafts` is recomputed client-side from
        // this store, so a level that only rode on the card would be invisible.
        if (craftGroup != 0 && !craftBefore.SequenceEqual(_progress.CraftOf(craftGroup)))
            replies.Add(new(RpcChannels.S2C_PlayerRole, SyncCraft, Json:
            [
                JsonSerializer.Serialize(new
                {
                    craft_group = craftGroup,
                    crafts = _progress.CraftOf(craftGroup),
                }),
            ]));
        replies.Add(new(RpcChannels.S2C_PlayerLevel, LevelUpdate, IntArgs: [0],
            Json: [JsonSerializer.Serialize(RoleLevelFrame(baseId))]));
        replies.AddRange(ResourceReplies());
        if (feeds.Count > 0)
        {
            // The team the removed characters were in has to be re-sent: nothing else calls
            // Team.SyncTeamOrder, so a uid the account no longer owns would stay in the starter row.
            replies.Add(TeamOrderReply());
        }
        replies.Add(new(RpcChannels.S2C_PlayerRole, TrainRoleReply, IntArgs: [1]));
        return replies;
    }

    /// <summary>
    /// Writes the exp a story win paid onto the characters that fought it.
    ///
    /// The reward row the script ships is what the result panel draws, and the panel animates from the
    /// BattleUnit's own Level copy -- so a server that only sends that row has played a level-up nobody
    /// paid for. UITeamMenu.SetAttributeInfo then reads the live RoleData for the diff it prints beside
    /// the cut-in, and the next login sync sends the same card: leave the walk undone and the panel
    /// promises LV3 while the account keeps the LV1 stats, and the next board pays the same exp again.
    ///
    /// So the number is taken out of the row the panel was drawn from and walked against the
    /// character's own curve exactly the way 喂号 walks it. Only an owned member of the player side has
    /// a track to walk: a story guest is a temporary RoleData that never enters the roster.
    /// </summary>
    private void CreditStoryXp(OpeningBattleCast.Cast cast, List<SyncChannels.Reply> replies)
    {
        foreach (var member in cast.All.Where(member => member.Player && member.Owned))
        {
            var gained = RewardXp(cast.Reward, member.Order);
            var pid = PlayerPid(member);
            var design = _progress.DesignOf(pid);
            // No curve to walk means no level to arrive at: the same gate Train puts on a base card.
            if (gained == 0 || !BattleTiming.HasRole(design) ||
                BattleTiming.LevelRowOfRole(design) == 0) continue;
            var (level, left) = BattleTiming.CurveOfRole(design)
                .AddXp(_progress.RoleLevel(pid), _progress.RoleXp(pid), gained);
            var before = _progress.RoleLevel(pid);
            if (level > before)
                CarnivalTables.Credit(_progress, CarnivalTables.Counter.RoleLevelUp, level - before);
            _progress.Roles[pid] = new PlayerProgress.RoleGrowth(pid, level, left);
            replies.Add(RoleCardFor(pid, RoleLvChange));
            replies.Add(new(RpcChannels.S2C_PlayerLevel, LevelUpdate, IntArgs: [0],
                Json: [JsonSerializer.Serialize(RoleLevelFrame(pid))]));
        }
    }

    /// <summary>The per-member character exp a training/exploration/activity battle win pays.</summary>
    private const int StageRoleXp = 68;

    /// <summary>
    /// The result row's exps map for a training/exploration/activity clear, matching what
    /// <see cref="CreditStageRoleXp"/> will add to each owned party member: CN06's training result
    /// shows +68 on the level-3 members, so the same amount is drawn and credited.
    /// </summary>
    private Dictionary<string, object[]> StageRoleExps(IReadOnlyList<int> party, IReadOnlyDictionary<int, int> levels)
    {
        return party.Select((pid, order) =>
        {
            var level = levels[pid];
            var design = _progress.DesignOf(pid);
            var eligible = _progress.OwnedRoles.Contains(pid) && BattleTiming.HasRole(design) &&
                BattleTiming.LevelRowOfRole(design) != 0;
            var newLv = eligible
                ? BattleTiming.CurveOfRole(design).AddXp(level, _progress.RoleXp(pid), StageRoleXp).Item1
                : level;
            // Support/guest rows stay at +0, matching the LV1 支援 rows CN06 shows as EXP 0.
            return (order, row: new { old_lv = level, new_lv = newLv, exp = eligible ? StageRoleXp : 0 });
        }).ToDictionary(entry => entry.order.ToString(), entry => new object[]
        {
            entry.row,
            new { old_lv = 0, new_lv = 0, exp = 0 },
        });
    }

    /// <summary>
    /// Writes the exp a training/exploration/activity win paid onto the party's own characters.
    /// The result panel animates from the BattleUnit's level toward the row StageRoleExps drew, so
    /// the account has to walk the same curve and push the updated card/level frame or the next
    /// battle starts from the old level.
    /// </summary>
    private void CreditStageRoleXp(IReadOnlyList<int> party, List<SyncChannels.Reply> replies)
    {
        foreach (var pid in party)
        {
            if (!_progress.OwnedRoles.Contains(pid)) continue;
            var design = _progress.DesignOf(pid);
            if (!BattleTiming.HasRole(design) || BattleTiming.LevelRowOfRole(design) == 0) continue;
            var beforeLevel = _progress.RoleLevel(pid);
            var beforeXp = _progress.RoleXp(pid);
            var (level, left) = BattleTiming.CurveOfRole(design)
                .AddXp(beforeLevel, beforeXp, StageRoleXp);
            if (level == beforeLevel && left == beforeXp) continue;
            if (level > beforeLevel)
                CarnivalTables.Credit(_progress, CarnivalTables.Counter.RoleLevelUp, level - beforeLevel);
            _progress.Roles[pid] = new PlayerProgress.RoleGrowth(pid, level, left);
            replies.Add(RoleCardFor(pid, RoleLvChange));
            replies.Add(new(RpcChannels.S2C_PlayerLevel, LevelUpdate, IntArgs: [0],
                Json: [JsonSerializer.Serialize(RoleLevelFrame(pid))]));
        }
    }

    /// <summary>
    /// Reward.exps[order][0].exp -- the character's own row of that order's pair. [1] is the master
    /// quartz's, and no character this server staffs has one equipped.
    /// </summary>
    private static int RewardXp(string reward, int order)
    {
        using var parsed = JsonDocument.Parse(reward);
        return parsed.RootElement.GetProperty("exps").TryGetProperty(order.ToString(), out var rows)
            ? rows[0].GetProperty("exp").GetInt32() : 0;
    }

    /// <summary>Retires one consumed character: its build back to the bags, its frame and card gone.</summary>
    private IEnumerable<SyncChannels.Reply> Consume(int pid)
    {
        if (_progress.Orbments.TryGetValue(pid, out var orbment))
        {
            foreach (var sid in new[] { orbment.MasterQuartzSid }.Concat(orbment.SlotQuartzSids.Values))
                if (sid != 0 && OrbmentCell(sid) is { } cell) cell.Bag = OrbmentTables.LooseQuartzBag;
            _progress.Orbments.Remove(pid);
        }
        if (_progress.Equipment.TryGetValue(pid, out var equipment))
        {
            foreach (var worn in equipment.Worn.Values) ReturnToBag(worn);
            _progress.Equipment.Remove(pid);
        }
        _progress.RemoveRole(pid);
        _progress.Roles.Remove(pid);
        // 潜力 belongs to the instance, so it goes with it. 战技 does not: the ledger is the craft
        // group's, and the next copy of the same character inherits it, exactly like the client's.
        _progress.AttrBonuses.Remove(pid);
        _progress.StarPlates.Remove(pid);
        // The lock is state of a character the account has, and 562 retires this one for good.
        _progress.LockedRoles.Remove(pid);
        return
        [
            // 562 takes a JSON list of role ids, not one uid; 515 takes the Level frame's uid string.
            new(RpcChannels.S2C_PlayerRole, RoleRemove, Json: [$"[{pid}]"]),
            new(RpcChannels.S2C_PlayerLevel, LevelRemove, Json: [pid.ToString()]),
        ];
    }

    private int CurrencyBalance(int type) => type switch
    {
        1 => _progress.Cash,
        16 => _progress.Mira,
        _ => _progress.ExtraCurrencies.GetValueOrDefault(type),
    };
}

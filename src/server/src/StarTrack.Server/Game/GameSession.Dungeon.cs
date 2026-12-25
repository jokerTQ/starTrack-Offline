using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 地城探索: the section list, the enter hand-off, floor builds, the interact loop (mob fights,
/// salvage, break boxes, entrances), floor changes, the reward settlement and the exit ack.
///
/// Wire shapes (all dungeon replies ride <c>S2C_PlayerDungeon</c> with a **sint32** command word,
/// which is why every reply here sets <c>CmdIsSint32</c>):
///
///   GET_LIST 6  -> 262  sint32[instance id], string 0 = InstanceListData[]
///   ENTER    0  -> 256  sint32[instance id, 0], string 0 = SectionFloorInfo, string 1 = RoleData[][]
///   INTERACT 2  -> 258  sint32[uid, unitType, isLock, status] (also starts a mob battle with 229)
///                  salvage: 515 first (reward cache), then 258
///                  break box: 278 sint32[uid, 6, isLock, status], strings [code, type, sid]
///                  entrance: 257 next floor (strings[0] = SectionFloorInfo) then 258; on the last
///                              floor 258 then 259 reward
///   EXIT 5 / RETREAT 7 -> 261 sint32[0]
///   START 18 / BEGIN_TRIGGER 22 -> 276 sint32[0]
///   TRIGGER_INTERACT_CACHE 24 -> 533 sint32[0]
///   TIME_CTRL 21 -> 768 sint32[7, 0] (SyncTime has no client-side payload)
///   USE_ITEM 8  sint32[slotId, itemId, mount], string 0 = target uid
///               -> 264 sint32[0], string 0 = RoleUpdateByStatusSync[] (hp / ep as RoleAttribute 1 / 3)
///                  + 145 backpack (the stack shrank) + errno 50 when the stack is short
///   USE_SKILL 16 sint32[skillId], string 0 = [[casterUid], [casteeUid, ...]]
///               -> 272 sint32[0], string 0 = RoleUpdate[] (one per fielded member, null = untouched)
///   TEAM_ORDER_MODIFY 23 sint32 = indices into the flattened team list
///               -> 532 echo of the same ints (the client rebuilds its team order from them)
///   CHECK_SKILL_ID 33 -> 289 sint32[0], string 0 = "[]" (no active dungeon buffs -> the status panel)
///   after a won mob fight: 514 RemoveInteract, strings[0] = [[uid, 1, 0, 1]]
///   after a floor run settles: 259 reward, then 260 sint32[instance id] strings[0] = InstanceListData
///   errors -> 2457 sint32[errno]
///
/// 地城里的 HP/EP 口径: the enter payload hands the client the same RoleData the 561 push carries
/// (full HP/EP), so the server keeps its own copy of the fielded party's HP/EP/ATS for the run
/// (<see cref="DungeonMember"/>) and the 264/272 replies write it back into the client's TeamRoles.
/// The floors' fights still start from the account's full battle copy (`AuthoredCast`), so this
/// state is the menu's ledger: an item or art changes exactly what the panel shows.
///
/// Floors: see <see cref="DungeonFloors"/> for the self-made section→layout mapping (the client
/// package ships the layouts but not the list that ties them to <c>dgn_section_info</c> rows) and
/// the deterministic mob-group rosters. Kind-7 dynamic anchors the operator turned into kind 1
/// (mob) or 2 (salvage) in the floor overlay travel as SectionFloorInfo "6" dynamic objects
/// (uid/sid/kind/key all carrying the anchor's own uid), which is what the client's
/// <c>ImportDynamicObjs</c> swaps onto that layout node before building dolls; anchors left at
/// kind 7 are not sent and stay inert. The kind-1/2/4/6 nodes shipped in the layout are what the
/// player meets otherwise.
///
/// Reward口径 (this project's own numbers; the client package carries no dungeon reward table):
///   score = kills×10 + salvage×5 + break boxes×2 + 10 when the run used no continue and no retreat,
///           capped at 100; S ≥ 100, A ≥ 70, B ≥ 50, C ≥ 30, else D.
///   Mira   = 100 × difficulty + ap × 5 on a clear (plus 12 + sid%7×4 per salvage), paid into
///            currency 16. A defeat or retreat shows the penalty settlement (gameType 2) and pays 0.
///   The ledger keeps the best score/rank ever; first S rank is the 远征 permit gate.
///   Enemy level = <see cref="DungeonConfig.LevelOf"/>: the section's explicit per-floor list when
///            the overlay sets one, else 8 + difficulty×12 + floor index×2 (+3 on the last/boss floor).
///   Break boxes: a smash rolls the section difficulty's pool (<see cref="DungeonConfig.RollBreakBox"/>),
///            pays the chosen giftbox row's slots and answers 278 with that row's id and break-box type
///            so the client's floating text and the payout are the same row; an empty roll stays
///            type/sid "0" (no FX). Boxes still count 2 points toward the rank either way.
/// </summary>
public sealed partial class GameSession
{
    private const uint DungeonEnterRequest = 0;
    private const uint DungeonInteractRequest = 2;
    private const uint DungeonExitRequest = 5;
    private const uint DungeonListRequest = 6;
    private const uint DungeonRetreatRequest = 7;
    private const uint DungeonUseItemRequest = 8;
    private const uint DungeonUseSkillRequest = 16;
    private const uint DungeonGameStartRequest = 18;
    private const uint DungeonTimeCtrlRequest = 21;
    private const uint DungeonBeginTriggerRequest = 22;
    private const uint DungeonTeamOrderRequest = 23;
    private const uint DungeonTriggerInteractCacheRequest = 24;
    private const uint DungeonCheckSkillRequest = 33;

    private const uint DungeonEnterReply = 256;
    private const uint DungeonNextFloorReply = 257;
    private const uint DungeonInteractReply = 258;
    private const uint DungeonRewardReply = 259;
    private const uint DungeonUpdateSectionReply = 260;
    private const uint DungeonExitReply = 261;
    private const uint DungeonListReply = 262;
    private const uint DungeonRoleStatusReply = 264;
    private const uint DungeonSkillReply = 272;
    private const uint DungeonGameStartReply = 276;
    private const uint DungeonBreakBoxReply = 278;
    private const uint DungeonCheckSkillReply = 289;
    private const uint DungeonRemoveInteractReply = 514;
    private const uint DungeonSalvageReply = 515;
    private const uint DungeonTeamOrderReply = 532;
    private const uint DungeonTriggerInteractCachedReply = 533;
    private const uint DungeonTimeCtrlReply = 768;
    private const uint DungeonErrorReply = 2457;

    // RpcErrCode (the client's ErrorHandler switch).
    private const int DungeonWrongSection = 2;
    private const int DungeonUnknownInteract = 8;
    private const int DungeonNotInGame = 17;
    private const int DungeonMobDead = 21;
    private const int DungeonUseItemFailed = 23;
    private const int DungeonSalvageOutOfUse = 24;
    private const int DungeonEnergyNotEnough = 35;
    private const int DungeonBanItem = 40;
    private const int DungeonBanArt = 41;
    private const int DungeonItemNotEnough = 50;

    // RoleAttribute ids the 264 status sync addresses (RoleAttribute.Hp = 1, Ep = 3).
    private const int DungeonRoleHpAttribute = 1;
    private const int DungeonRoleEpAttribute = 3;

    // The shared 5001 group supplies the generic CP columns and combat banner; 221 is the board
    // the challenge and arena fights already load.
    internal const int DungeonMobGroup = 5001;
    internal const int DungeonScene = 221;

    // InteractiveKind from the client's NodeDataParser; kind 7 (dynamic anchor) is never interacted.
    private const int DungeonMobKind = 1;
    private const int DungeonSalvageKind = 2;
    private const int DungeonGateKind = 3;
    private const int DungeonEntranceKind = 4;
    private const int DungeonBreakBoxKind = 6;

    private int _dungeonInstanceId;
    private int _dungeonSectionId;
    private IReadOnlyList<DungeonFloors.Floor>? _dungeonFloors;
    private int _dungeonFloorIndex;
    private readonly Dictionary<int, HashSet<(int Kind, int Uid)>> _dungeonUsed = new();
    private int _dungeonMobsTotal;
    private int _dungeonMobsKilled;
    private int _dungeonSalvageTotal;
    private int _dungeonSalvageOpened;
    private int _dungeonBreakBoxes;
    private bool _dungeonBattlePending;
    private int _dungeonPendingMobUid;
    private bool _dungeonRewardSent;
    private List<DungeonMember>? _dungeonParty;

    /// <summary>
    /// One fielded character's in-dungeon ledger. The client's PartyDungeon panel reads HP and EP out
    /// of the TeamRoles RoleData, so an item or a dungeon art is only visible if the server both
    /// applies the effect here and writes the new numbers back through 264 / 272.
    /// </summary>
    private sealed class DungeonMember
    {
        public int Pid;
        public int MaxHp;
        public int MaxEp;
        public int Ats;
        public int Hp;
        public int Ep;
        public bool Alive = true;
    }

    /// <summary>Rolls the floor fights' drops and break boxes; tests substitute a fixed seed.</summary>
    internal Random DungeonRng { get; set; } = Random.Shared;

    /// <summary>True while a floor mob's fight is armed and the battle channel has not settled it.</summary>
    public bool DungeonBattlePending => _dungeonBattlePending;

    /// <summary>The section whose run is loaded, or 0 outside a run (tests read it).</summary>
    internal int DungeonSectionId => _dungeonFloors is null ? 0 : _dungeonSectionId;

    /// <summary>The 1-based floor number of the loaded run, or 0 outside a run.</summary>
    internal int DungeonFloorNumber => _dungeonFloors is null ? 0 : _dungeonFloorIndex + 1;

    /// <summary>The run's party ledger (HP/EP/ATS per fielded member), or null outside a run (tests read it).</summary>
    internal IReadOnlyList<(int Pid, int Hp, int MaxHp, int Ep, int MaxEp)> DungeonPartyLedger =>
        _dungeonParty is null
            ? []
            : _dungeonParty.Select(member => (member.Pid, member.Hp, member.MaxHp, member.Ep, member.MaxEp)).ToList();

    public IReadOnlyList<SyncChannels.Reply> HandleDungeonRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            var ints = rpc.SintArgs(1);
            var strs = rpc.JsonArgs(0);
            return rpc.Cmd() switch
            {
                DungeonListRequest => [DungeonList(AtSint(ints, 0))],
                DungeonEnterRequest => EnterDungeon(AtSint(ints, 0), AtSint(ints, 1)),
                DungeonInteractRequest => DungeonInteract(ints),
                DungeonExitRequest => [ExitDungeon()],
                DungeonRetreatRequest => [ExitDungeon()],
                DungeonUseItemRequest => DungeonUseItem(ints, strs),
                DungeonUseSkillRequest => DungeonUseSkill(ints, strs),
                DungeonGameStartRequest => [DungeonReply(DungeonGameStartReply, [0])],
                DungeonBeginTriggerRequest => [DungeonReply(DungeonGameStartReply, [0])],
                DungeonTeamOrderRequest => DungeonTeamOrder(ints),
                DungeonTriggerInteractCacheRequest => [DungeonReply(DungeonTriggerInteractCachedReply, [0])],
                DungeonCheckSkillRequest => [DungeonReply(DungeonCheckSkillReply, [0], "[]")],
                DungeonTimeCtrlRequest => [DungeonReply(DungeonTimeCtrlReply, [7, 0])],
                _ => [],
            };
        }
    }

    private static int AtSint(IReadOnlyList<int> args, int index) =>
        args.Count > index ? args[index] : 0;

    /// <summary>
    /// 6 <c>[instance id]</c>. The select panel already knows which instance it clicked; this reply
    /// names that instance and the section rows the contiguous event mapping assigns to it. Cleared
    /// sections carry flag 9 and their best rank in flag 11 from the account's dungeon ledger.
    /// </summary>
    private SyncChannels.Reply DungeonList(int instanceId)
    {
        var eventRow = DungeonTables.EventForInstance(instanceId);
        var sections = eventRow is null ? [] : DungeonTables.SectionsOf(eventRow.id);
        var json = JsonSerializer.Serialize(sections.Select(section => DungeonSectionJson(section.id)));
        return DungeonReply(DungeonListReply, [instanceId], json);
    }

    private Dictionary<string, object> DungeonSectionJson(int sectionId)
    {
        _progress.Dungeon.Sections.TryGetValue(sectionId, out var record);
        return new Dictionary<string, object>
        {
            ["1"] = sectionId,
            ["8"] = true,
            ["9"] = record?.Clear ?? false,
            ["10"] = false,
            ["11"] = record?.Score ?? "",
            ["42"] = 0,
        };
    }

    /// <summary>
    /// 0 <c>[instance id, section id]</c>. The section has to belong to the event's instance, have a
    /// layout set and the account has to pay its `ap_ticket`; a refusal is 2457 with the client's
    /// own errno, so the panel clears its loading lock instead of switching to a scene the server
    /// will not serve. The reply carries the first floor of the section's layout.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> EnterDungeon(int instanceId, int sectionId)
    {
        var eventRow = DungeonTables.EventForInstance(instanceId);
        if (eventRow is null || DungeonTables.SectionsOf(eventRow.id).All(section => section.id != sectionId))
            return [DungeonError(DungeonWrongSection)];
        if (DungeonTables.SectionFor(sectionId) is not { } section)
            return [DungeonError(DungeonWrongSection)];
        var floors = DungeonFloors.OfSection(sectionId);
        if (floors.Count == 0)
            return [DungeonError(DungeonWrongSection)];
        if (!PayActionAp(section.ap))
            return [DungeonError(DungeonEnergyNotEnough)];

        _dungeonInstanceId = instanceId;
        _dungeonSectionId = sectionId;
        _dungeonFloors = floors;
        _dungeonFloorIndex = 0;
        _dungeonUsed.Clear();
        _dungeonMobsTotal = floors.Sum(floor => floor.OfKind(DungeonMobKind).Count());
        _dungeonSalvageTotal = floors.Sum(floor => floor.OfKind(DungeonSalvageKind).Count());
        _dungeonMobsKilled = 0;
        _dungeonSalvageOpened = 0;
        _dungeonBreakBoxes = 0;
        _dungeonBattlePending = false;
        _dungeonPendingMobUid = 0;
        _dungeonRewardSent = false;
        _dungeonParty = BuildDungeonParty();

        return
        [
            new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate,
                Json: [JsonSerializer.Serialize(ActionEnergyFrame())]),
            DungeonReply(DungeonEnterReply, [instanceId, 0], DungeonFloorJson(0), DungeonPartyJson()),
        ];
    }

    /// <summary>
    /// SectionFloorInfo as its converter reads it: 1 section, 2 floor index **0-based** (the client's
    /// PanelDungeon draws FloorId+1, so sending 1-based here titled 1009's six floors -2..-7), 3 layout
    /// name, 4 board scene, 12 last-floor flag, 7 mob role ids for the preload list, 6 dynamic
    /// objects (anchors the overlay turned into mobs/salvages, see <see cref="DungeonDynamicObjs"/>),
    /// 99 born uid, 38 break-box ambush mobs (empty).
    /// </summary>
    private string DungeonFloorJson(int floorIndex)
    {
        var floors = _dungeonFloors!;
        var floor = floors[floorIndex];
        var preload = floor.OfKind(DungeonMobKind)
            .SelectMany(node => DungeonFloors.RosterOf(node.Sid)).Distinct().ToArray();
        return JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["1"] = _dungeonSectionId,
            ["2"] = floorIndex,
            ["3"] = floor.Name,
            ["4"] = DungeonScene,
            ["12"] = floorIndex == floors.Count - 1 ? 1 : 0,
            ["7"] = preload,
            ["6"] = DungeonDynamicObjs(floor),
            ["99"] = floor.Born,
            ["38"] = Array.Empty<object>(),
        });
    }

    /// <summary>
    /// SectionFloorInfo "6": the client's <c>SectionFloorInfoConverter.ParseInteractObjs</c> reads
    /// each element as {"21": uid, "22": sid, "23": kind, "24": key} and keys the dictionary by
    /// "24"; <c>ResHolder.ImportDynamicObjs</c> looks a layout node up by its own uid and replaces
    /// that node's Interact with the entry (mobile/salvage only, both preload their model). A floor
    /// node counts as a dynamic object when the embedded layout has a kind-7 anchor of the same uid
    /// and the current (possibly overlaid) floor carries it as kind 1 (mob) or 2 (salvage); the
    /// anchor's own uid is reused for all three id fields so the interact the client sends back
    /// resolves through <see cref="DungeonFloors.Floor.NodeOf"/> just like a shipped mob/salvage node.
    /// </summary>
    private static object[] DungeonDynamicObjs(DungeonFloors.Floor floor)
    {
        List<object>? dynamic = null;
        foreach (var node in floor.Nodes)
        {
            if (node.Kind is not (DungeonMobKind or DungeonSalvageKind)) continue;
            if (!DungeonFloors.IsEmbeddedAnchor(floor.Name, node.Uid)) continue;
            (dynamic ??= []).Add(new Dictionary<string, object>
            {
                ["21"] = node.Uid,
                ["22"] = node.Sid,
                ["23"] = node.Kind,
                ["24"] = node.Uid,
            });
        }
        return dynamic is null ? [] : [.. dynamic];
    }

    /// <summary>
    /// 2 <c>[uid, unitType, x, y, spType]</c>. One interaction node of the current floor. The
    /// client's interact reply only knows kinds 2/3/4/6 (kind 1 mobs are removed by 514 after the
    /// battle), so each kind has its own answer here.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonInteract(IReadOnlyList<int> ints)
    {
        var uid = AtSint(ints, 0);
        var kind = AtSint(ints, 1);
        if (_dungeonFloors is null || _dungeonRewardSent)
            return [DungeonError(DungeonNotInGame)];
        var floor = _dungeonFloors[_dungeonFloorIndex];
        var node = floor.NodeOf(kind, uid);
        if (node is null)
            return [DungeonError(DungeonUnknownInteract)];
        return kind switch
        {
            DungeonMobKind => DungeonAttackMob(uid),
            DungeonSalvageKind => DungeonOpenSalvage(node),
            DungeonEntranceKind => DungeonUseEntrance(uid),
            DungeonBreakBoxKind => DungeonOpenBreakBox(node),
            DungeonGateKind => [DungeonReply(DungeonInteractReply, [uid, kind, 0, 1])],
            _ => [DungeonError(DungeonUnknownInteract)],
        };
    }

    /// <summary>
    /// A mob attack arms the floor fight and pushes 229 ShowLoading; the client answers with 117 and
    /// the battle channel reads the cast through <see cref="DungeonCast"/>. A mob already struck
    /// down is errno 21; a second interact while the first fight is still loading is answered
    /// without a status change (the client's interact reply ignores unitType 1).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonAttackMob(int uid)
    {
        if (_dungeonBattlePending)
            return [DungeonReply(DungeonInteractReply, [uid, DungeonMobKind, 0, 0])];
        if (DungeonIsUsed(_dungeonFloorIndex, DungeonMobKind, uid))
            return [DungeonError(DungeonMobDead)];
        _dungeonBattlePending = true;
        _dungeonPendingMobUid = uid;
        return [new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1])];
    }

    /// <summary>
    /// Salvage: 515 caches the reward for the salvage uid (string args: salvage id, gift box JSON,
    /// empty buff list), then 258 plays the open animation; the client's animation finish handler
    /// reads the cache and shows the reward panel. The reward itself is paid here.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonOpenSalvage(DungeonFloors.FloorNode node)
    {
        var uid = int.Parse(node.Uid, CultureInfo.InvariantCulture);
        if (DungeonIsUsed(_dungeonFloorIndex, DungeonSalvageKind, uid))
            return [DungeonError(DungeonSalvageOutOfUse)];
        DungeonMarkUsed(_dungeonFloorIndex, DungeonSalvageKind, uid);
        _dungeonSalvageOpened++;
        var mira = 12 + node.Sid % 7 * 4;
        AddCurrency(16, mira);
        var gift = DungeonGiftJson(new Dictionary<int, int> { [16] = mira });
        return
        [
            DungeonReply(DungeonSalvageReply, [uid],
                node.Sid.ToString(CultureInfo.InvariantCulture), gift, ""),
            DungeonReply(DungeonInteractReply, [uid, DungeonSalvageKind, 0, 1]),
            CurrencyReply(16),
        ];
    }

    /// <summary>
    /// Break box: 278 with code "1" plays the box's open animation. The box rolls the section
    /// difficulty's pool (<see cref="DungeonConfig.RollBreakBox"/>): the winning entry names a real
    /// client giftbox row, whose id and break-box type travel back as strings[1]/[2] so the client's
    /// <c>OnBreakBoxShowFX</c> finds the row and floats its text while this handler pays the very same
    /// slots (currency 16 -> <see cref="AddCurrency"/> + 513, items -> <see cref="AddItem"/> + 145).
    /// An empty roll (the pool's <c>gift: 0</c> entry) stays type/sid "0", which draws no FX. A second
    /// hit answers code "0", which the client treats as unlock-only.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonOpenBreakBox(DungeonFloors.FloorNode node)
    {
        var uid = int.Parse(node.Uid, CultureInfo.InvariantCulture);
        if (DungeonIsUsed(_dungeonFloorIndex, DungeonBreakBoxKind, uid))
            return [DungeonReply(DungeonBreakBoxReply, [uid, DungeonBreakBoxKind, 0, 1], "0", "0", "0")];
        DungeonMarkUsed(_dungeonFloorIndex, DungeonBreakBoxKind, uid);
        _dungeonBreakBoxes++;
        var difficulty = Math.Max(1, DungeonTables.SectionFor(_dungeonSectionId)?.difficulty ?? 1);
        var drop = DungeonConfig.RollBreakBox(difficulty, DungeonRng);
        if (drop is null)
            return [DungeonReply(DungeonBreakBoxReply, [uid, DungeonBreakBoxKind, 0, 1], "1", "0", "0")];
        var replies = new List<SyncChannels.Reply>
        {
            DungeonReply(DungeonBreakBoxReply, [uid, DungeonBreakBoxKind, 0, 1],
                "1",
                drop.BreakType.ToString(CultureInfo.InvariantCulture),
                drop.Id.ToString(CultureInfo.InvariantCulture)),
        };
        var currencies = new SortedSet<int>();
        var items = false;
        foreach (var slot in drop.Slots)
        {
            if (slot.amount <= 0 || slot.id <= 0) continue;
            if (slot.type == 1)
            {
                AddCurrency(slot.id, slot.amount);
                currencies.Add(slot.id);
            }
            else if (slot.type == 2)
            {
                AddItem(slot.id, slot.amount);
                items = true;
            }
        }
        foreach (var currency in currencies) replies.Add(CurrencyReply(currency));
        if (items) replies.Add(BackpackReply());
        return replies;
    }

    /// <summary>
    /// Entrance (the layout's stair/door node): 257 first (strings[0] = next floor's
    /// SectionFloorInfo, int args [1 = interact-triggered, instance id]) and then 258 status true so
    /// the entrance animation finishes into the client's CheckGoToNextFloor. On the last floor there
    /// is no 257: 258 plays, then 259 reward settles the run.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonUseEntrance(int uid)
    {
        if (_dungeonRewardSent)
            return [DungeonError(DungeonNotInGame)];
        var replies = new List<SyncChannels.Reply>
        {
            DungeonReply(DungeonInteractReply, [uid, DungeonEntranceKind, 0, 1]),
        };
        if (_dungeonFloorIndex + 1 < _dungeonFloors!.Count)
        {
            _dungeonFloorIndex++;
            // 257 has to precede 258: the entrance animation's finish handler reads the new floor.
            replies.Insert(0, DungeonReply(DungeonNextFloorReply, [1, _dungeonInstanceId],
                DungeonFloorJson(_dungeonFloorIndex)));
            return replies;
        }
        replies.AddRange(DungeonSettleRun(gameType: 1, perfect: true));
        return replies;
    }

    /// <summary>
    /// Builds the armed floor fight for the battle channel. Each mob group's roster comes from
    /// <see cref="DungeonFloors.RosterOf"/>; the enemy level is this project's own difficulty
    /// curve — <c>8 + difficulty×12 + floor×2</c>, plus 3 on a section's last (boss) floor — because
    /// the rosters are drawn from real monster rows whose own level_manual differs (and the earlier
    /// hard-coded pool put 96-level monsters on the difficulty-1 training ground). Stats still come
    /// from the engine's monster-growth path, the same PvE caliber every story/training enemy fights
    /// with. Tiles come from the training board's enemy cells; the party is the account's own team via
    /// <see cref="AuthoredCast"/>.
    /// </summary>
    internal OpeningBattleCast.Cast? DungeonCast()
    {
        if (!_dungeonBattlePending || _dungeonFloors is null) return null;
        var floor = _dungeonFloors[_dungeonFloorIndex];
        var node = floor.NodeOf(DungeonMobKind, _dungeonPendingMobUid);
        if (node is null) return null;
        var roles = DungeonFloors.RosterOf(node.Sid);
        if (roles.Count == 0) return null;
        var difficulty = Math.Max(1, DungeonTables.SectionFor(_dungeonSectionId)?.difficulty ?? 1);
        var level = DungeonConfig.LevelOf(_dungeonSectionId, _dungeonFloorIndex, _dungeonFloors.Count, difficulty);
        var cells = TrainingBattleCast.CellsFor(roles);
        var enemies = new BattleRosters.Enemy[roles.Count];
        for (var index = 0; index < roles.Count; index++)
            enemies[index] = new BattleRosters.Enemy(roles[index], level,
                cells[index].X, cells[index].Y, 1, [], [], 1);
        var roster = new BattleRosters.Roster(
            $"dungeon:{_dungeonSectionId}:{_dungeonFloorIndex}:{node.Uid}",
            DungeonMobGroup, DungeonScene, level, enemies, Source: "dungeon-floors");
        var cast = AuthoredCast(roster);
        if (cast is null) return null;
        var (hp, ep) = DungeonPartyShares();
        return OpeningBattleCast.WithPartyPools(cast, hp, ep);
    }

    /// <summary>
    /// 107 on the dungeon battle. A win marks the mob dead and pushes 514 RemoveInteract (the
    /// client's remove handler only reads strings[0], a JSON list of [uid, unitType, isLock,
    /// status]). A loss or retreat settles the run with gameType 2 so the client's complete panel
    /// plays the penalty screen and then leaves through cmd 5.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> CompleteDungeonBattle(bool won, bool retreated)
    {
        if (!_dungeonBattlePending || _dungeonFloors is null) return [];
        _dungeonBattlePending = false;
        var mobUid = _dungeonPendingMobUid;
        _dungeonPendingMobUid = 0;
        if (!won)
            return DungeonSettleRun(gameType: 2, perfect: false);

        DungeonMarkUsed(_dungeonFloorIndex, DungeonMobKind, mobUid);
        _dungeonMobsKilled++;
        DungeonSyncLedgerFromBattle();
        var replies = new List<SyncChannels.Reply>
        {
            DungeonReply(DungeonRemoveInteractReply, [],
                JsonSerializer.Serialize(new[] { new[] { mobUid, DungeonMobKind, 0, 1 } })),
        };
        // The fight's survivors carry their wounds back into the run's ledger; 264 repaints the
        // panel's HP/EP bars so an item or a heal art made right after the fight has something to heal.
        if (_dungeonParty is { Count: > 0 }) replies.Add(DungeonStatusReply([.. _dungeonParty]));
        var node = _dungeonFloors[_dungeonFloorIndex].NodeOf(DungeonMobKind, mobUid);
        IReadOnlyList<int> roles = node is null ? [] : DungeonFloors.RosterOf(node.Sid);
        if (roles.Count > 0) CreditKills(roles.ToList(), replies);
        RecordBattleWin(replies, roles.Count);
        return replies;
    }

    /// <summary>
    /// Ends the run: computes score/rank (see the class doc for the口径), updates the ledger,
    /// pays Mira on a clear, and returns 259 reward + 260 section update + the currency frame.
    /// gameType 1 = clear, 2 = penalty (defeat/retreat; nothing is paid or recorded).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonSettleRun(int gameType, bool perfect)
    {
        if (_dungeonFloors is null || _dungeonRewardSent) return [];
        _dungeonRewardSent = true;
        _dungeonBattlePending = false;
        _dungeonPendingMobUid = 0;
        var section = DungeonTables.SectionFor(_dungeonSectionId);
        var resultId = section?.result ?? 0;
        var airshipXp = 0;
        var mira = 0;
        var rank = "";
        if (gameType == 1 && section is not null)
        {
            var score = DungeonScore(perfect);
            rank = DungeonRankOf(score);
            mira = 100 * Math.Max(1, section.difficulty) + section.ap * 5;
            airshipXp = section.exp;
            AddCurrency(16, mira);
            if (!_progress.Dungeon.Sections.TryGetValue(section.id, out var record))
                _progress.Dungeon.Sections[section.id] = record = new DungeonSectionRecord();
            record.Clear = true;
            record.ClearCount++;
            if (score > record.BestScore)
            {
                record.BestScore = score;
                record.Score = rank;
            }
        }
        var replies = new List<SyncChannels.Reply>
        {
            DungeonReply(DungeonRewardReply,
                [resultId, _dungeonSectionId, gameType, 0, 0, 0, airshipXp, mira],
                rank,
                DungeonResultJson(mira, perfect: gameType == 1 && perfect),
                DungeonGiftJson(mira > 0 ? new Dictionary<int, int> { [16] = mira } : NoDungeonReward),
                DungeonGiftJson(NoDungeonReward)),
        };
        if (gameType == 1)
        {
            replies.Add(DungeonReply(DungeonUpdateSectionReply, [_dungeonInstanceId],
                JsonSerializer.Serialize(DungeonSectionJson(_dungeonSectionId))));
            replies.Add(CurrencyReply(16));
        }
        return replies;
    }

    private int DungeonScore(bool perfect)
    {
        var score = _dungeonMobsKilled * 10 + _dungeonSalvageOpened * 5 + _dungeonBreakBoxes * 2
            + (perfect ? 10 : 0);
        return Math.Min(100, score);
    }

    private static string DungeonRankOf(int score) =>
        score >= 100 ? "S" : score >= 70 ? "A" : score >= 50 ? "B" : score >= 30 ? "C" : "D";

    /// <summary>
    /// ResultData as the client's complete panel reads it: 50 mobs [total, killed], 51 salvage
    /// [total, opened], 52 quest, 53 boss, 54 continue, 55 perfect [1, flag], 56 trap interacts,
    /// 60 lost items, 91/92/93 currency/item/role reward tables.
    /// </summary>
    private string DungeonResultJson(int mira, bool perfect)
    {
        var data = new Dictionary<string, object>
        {
            ["50"] = new[] { _dungeonMobsTotal, _dungeonMobsKilled },
            ["51"] = new[] { _dungeonSalvageTotal, _dungeonSalvageOpened },
            ["52"] = new[] { 0, 0 },
            ["53"] = new[] { 0, 0 },
            ["54"] = new[] { 0, 0 },
            ["55"] = new[] { 1, perfect ? 1 : 0 },
            ["56"] = new[] { 0, 0 },
            ["60"] = Array.Empty<int[]>(),
            ["91"] = mira > 0 ? new Dictionary<string, int> { ["16"] = mira } : new Dictionary<string, int>(),
            ["92"] = new Dictionary<string, int>(),
            ["93"] = new Dictionary<string, int>(),
        };
        return JsonSerializer.Serialize(data);
    }

    private static readonly Dictionary<int, int> NoDungeonReward = [];

    /// <summary>GiftBoxResultInfo wire shape: {"currency":{id:n},"item":{id:n},"role":{id:n}}.</summary>
    private static string DungeonGiftJson(IReadOnlyDictionary<int, int> currencies) =>
        JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["currency"] = currencies.ToDictionary(pair => pair.Key.ToString(CultureInfo.InvariantCulture),
                pair => pair.Value),
            ["item"] = new Dictionary<string, int>(),
            ["role"] = new Dictionary<string, int>(),
        });

    /// <summary>Unloads the run and acknowledges 5/7 with 261 sint32[0].</summary>
    private SyncChannels.Reply ExitDungeon()
    {
        _dungeonFloors = null;
        _dungeonFloorIndex = 0;
        _dungeonSectionId = 0;
        _dungeonInstanceId = 0;
        _dungeonBattlePending = false;
        _dungeonPendingMobUid = 0;
        _dungeonRewardSent = false;
        _dungeonParty = null;
        _dungeonUsed.Clear();
        return DungeonReply(DungeonExitReply, [0]);
    }

    private bool DungeonIsUsed(int floorIndex, int kind, int uid) =>
        _dungeonUsed.TryGetValue(floorIndex, out var used) && used.Contains((kind, uid));

    private void DungeonMarkUsed(int floorIndex, int kind, int uid)
    {
        if (!_dungeonUsed.TryGetValue(floorIndex, out var used))
            _dungeonUsed[floorIndex] = used = [];
        used.Add((kind, uid));
    }

    /// <summary>
    /// Carries a won floor fight's survivors into the run's ledger as a share of each side's pool:
    /// the battle copy can be a few points higher because it adds star-plate effects (RoleStats.cs),
    /// so the battle's HpOf/EpOf are read as a fraction of the battle's own MaxHpOf/MaxEpOf and
    /// written back at the same fraction of the panel's MaxHp/MaxEp. Clamping raw values instead
    /// would round every survivor up to full after the first fight. A unit the fight left at 0 HP
    /// stays fallen until a revive item or revival art brings it back.
    /// </summary>
    private void DungeonSyncLedgerFromBattle()
    {
        if (_dungeonParty is null) return;
        for (var order = 0; order < _dungeonParty.Count; order++)
        {
            var member = _dungeonParty[order];
            var battleMaxHp = Math.Max(1, DungeonBattle.MaxHpOf(order));
            var battleMaxEp = Math.Max(0, DungeonBattle.MaxEpOf(order));
            var hp = (int)MathF.Round(DungeonBattle.HpOf(order) * (float)member.MaxHp / battleMaxHp);
            var ep = battleMaxEp > 0
                ? (int)MathF.Round(DungeonBattle.EpOf(order) * (float)member.MaxEp / battleMaxEp)
                : 0;
            member.Hp = Math.Clamp(hp, 0, member.MaxHp);
            member.Ep = Math.Clamp(ep, 0, member.MaxEp);
            member.Alive = member.Hp > 0;
        }
    }

    /// <summary>
    /// The ledger's HP/EP as the per-mille shares <see cref="OpeningBattleCast.WithPartyPools"/>
    /// opens the fight with, so the wounds and spent EP of the run are the ones the battle shows.
    /// A fallen member enters at 0 HP; a pool with no maximum keeps the battle's own full value.
    /// </summary>
    private (List<int> Hp, List<int> Ep) DungeonPartyShares()
    {
        var hp = new List<int>();
        var ep = new List<int>();
        if (_dungeonParty is null) return (hp, ep);
        foreach (var member in _dungeonParty)
        {
            hp.Add(!member.Alive || member.MaxHp <= 0
                ? 0
                : Math.Clamp((int)MathF.Round(member.Hp * 1000f / member.MaxHp), 0, 1000));
            ep.Add(member.MaxEp <= 0
                ? -1
                : Math.Clamp((int)MathF.Round(member.Ep * 1000f / member.MaxEp), 0, 1000));
        }
        return (hp, ep);
    }

    /// <summary>
    /// The run's HP/EP ledger, composed exactly the way the client composes its RoleData from the
    /// enter payload (RoleStats.Compose = the account panel's numbers), so the bars start full and
    /// the replies below never disagree with what the panel already draws.
    /// </summary>
    private List<DungeonMember> BuildDungeonParty()
    {
        var party = new List<DungeonMember>();
        foreach (var pid in TrainingParty())
        {
            var stats = RoleStats.Compose(_progress, pid, _progress.RoleLevel(pid));
            var maxHp = Math.Max(1, stats.MaxHp);
            var maxEp = Math.Max(0, stats.MaxEp);
            party.Add(new DungeonMember
            {
                Pid = pid,
                MaxHp = maxHp,
                MaxEp = maxEp,
                Ats = Math.Max(0, stats.Ats),
                Hp = maxHp,
                Ep = maxEp,
                Alive = true,
            });
        }
        return party;
    }

    private DungeonMember? DungeonMemberOf(string? uid) =>
        _dungeonParty is not null &&
        int.TryParse(uid, NumberStyles.Integer, CultureInfo.InvariantCulture, out var pid)
            ? _dungeonParty.FirstOrDefault(member => member.Pid == pid)
            : null;

    /// <summary>
    /// 8 <c>[slotId, itemId, mount]</c> + string target uid. The dungeon bag is the client's
    /// ClientBackpackType.DungeonNormal = bag 2 = the plain item stacks, whose slot id is
    /// <c>PlainItemSlotBase + item id</c>, so a mismatched pair is refused before any lookup. Only
    /// the rows <see cref="DungeonItems"/> lands (heal HP / EP) have an effect; anything else is the
    /// client's errno 23 「此道具无法使用」. Success shrinks the stack (145) and answers 264 with the
    /// target's new HP/EP so the panel bars move.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonUseItem(IReadOnlyList<int> ints, IReadOnlyList<string> strs)
    {
        if (_dungeonFloors is null || _dungeonRewardSent || _dungeonParty is null)
            return [DungeonError(DungeonNotInGame)];
        var slotId = AtSint(ints, 0);
        var itemId = AtSint(ints, 1);
        var mount = Math.Clamp(AtSint(ints, 2), 1, 99);
        if (itemId <= 0 || slotId != EquipmentTables.PlainItemSlotBase + itemId)
            return [DungeonError(DungeonBanItem)];
        var held = _progress.Items.GetValueOrDefault(itemId);
        if (held < mount)
            return [DungeonError(DungeonItemNotEnough, "",
                itemId.ToString(CultureInfo.InvariantCulture),
                held.ToString(CultureInfo.InvariantCulture))];
        if (DungeonItems.Of(itemId) is not { } effect)
            return [DungeonError(DungeonUseItemFailed, itemId.ToString(CultureInfo.InvariantCulture))];
        var target = DungeonMemberOf(strs.FirstOrDefault());
        if (target is null)
            return [DungeonError(DungeonUseItemFailed, effect.Name)];
        var uses = 0;
        for (var i = 0; i < mount; i++)
        {
            if (!DungeonApplyItemEffect(effect, target)) break;
            uses++;
        }
        if (uses == 0)
            return [DungeonError(DungeonUseItemFailed, effect.Name)];
        AddItem(itemId, -uses);
        return
        [
            DungeonStatusReply(target),
            BackpackReply(),
        ];
    }

    private static bool DungeonApplyItemEffect(DungeonItems.Effect effect, DungeonMember target)
    {
        var changed = false;
        if (effect.Revive && !target.Alive)
        {
            target.Alive = true;
            changed = true;
        }
        if (!target.Alive) return changed;
        var heal = effect.Hp + (int)MathF.Round(target.MaxHp * (effect.HpPercent / 100f));
        if (heal > 0 && target.Hp < target.MaxHp)
        {
            target.Hp = Math.Min(target.MaxHp, target.Hp + heal);
            changed = true;
        }
        if (effect.Ep > 0 && target.Ep < target.MaxEp)
        {
            target.Ep = Math.Min(target.MaxEp, target.Ep + effect.Ep);
            changed = true;
        }
        return changed;
    }

    /// <summary>
    /// 264 REPLY_ROLE_STATUS_UPDATE: <c>RoleUpdateByStatusSync[]</c> keyed by uid, with the new
    /// values under their RoleAttribute ids (1 = Hp, 3 = Ep). The client writes each new_value into
    /// the role's attribute map and dispatches event 9, which is what repaints PanelDungeon's bars.
    /// </summary>
    private SyncChannels.Reply DungeonStatusReply(params DungeonMember[] members)
    {
        var rows = members.Distinct().Select(member => new Dictionary<string, object>
        {
            ["uid"] = member.Pid.ToString(CultureInfo.InvariantCulture),
            ["role_update"] = new Dictionary<string, object>
            {
                [DungeonRoleHpAttribute.ToString(CultureInfo.InvariantCulture)] = new Dictionary<string, object>
                {
                    ["difference"] = 0,
                    ["new_value"] = member.Hp,
                },
                [DungeonRoleEpAttribute.ToString(CultureInfo.InvariantCulture)] = new Dictionary<string, object>
                {
                    ["difference"] = 0,
                    ["new_value"] = member.Ep,
                },
            },
        }).ToArray();
        return DungeonReply(DungeonRoleStatusReply, [0], JsonSerializer.Serialize(rows));
    }

    /// <summary>
    /// 16 <c>[skillId]</c> + string JSON <c>[[casterUid], [casteeUid, ...]]</c>. Only the eight rows of
    /// <see cref="DungeonSkills"/> (the client's dungeon menu lists nothing else) are castable. The
    /// cost comes off the caster's EP; the heal uses the battle engine's own art heal formula
    /// (<c>power/100 × ATS × BattleRules.Healing.AtsPercent/100</c>); a revive row restores a fallen
    /// member first, and 322 (power 0) fills the bar. The answer is 272 with one RoleUpdate per
    /// fielded member (null = untouched) so the client's UpdateTeamRoles rewrites the same numbers.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonUseSkill(IReadOnlyList<int> ints, IReadOnlyList<string> strs)
    {
        if (_dungeonFloors is null || _dungeonRewardSent || _dungeonParty is null)
            return [DungeonError(DungeonNotInGame)];
        var skillId = AtSint(ints, 0);
        if (DungeonSkills.Of(skillId) is not { } skill)
            return [DungeonError(DungeonBanArt)];
        List<List<string>>? groups;
        try
        {
            groups = JsonSerializer.Deserialize<List<List<string>>>(strs.FirstOrDefault() ?? "");
        }
        catch (JsonException)
        {
            groups = null;
        }
        if (groups is null || groups.Count == 0 || groups[0].Count == 0)
            return [DungeonError(DungeonBanArt)];
        var caster = DungeonMemberOf(groups[0][0]);
        if (caster is null || !caster.Alive || caster.Ep < skill.cost)
            return [DungeonError(DungeonBanArt)];
        var targets = new List<DungeonMember>();
        if (groups.Count > 1)
            foreach (var uid in groups[1])
                if (DungeonMemberOf(uid) is { } target && !targets.Contains(target))
                    targets.Add(target);
        if (targets.Count == 0)
            return [DungeonError(DungeonBanArt)];

        var heal = skill.FullHeal
            ? 0
            : Math.Max(1, (int)MathF.Round(
                skill.power / 100f * caster.Ats * BattleRules.Healing.AtsPercent / 100f));
        caster.Ep = Math.Max(0, caster.Ep - skill.cost);
        var touched = new HashSet<DungeonMember> { caster };
        foreach (var target in targets)
        {
            if (!target.Alive)
            {
                if (!skill.Revive) continue;
                target.Alive = true;
            }
            target.Hp = skill.FullHeal ? target.MaxHp : Math.Min(target.MaxHp, target.Hp + heal);
            touched.Add(target);
        }
        var updates = _dungeonParty
            .Select(member => touched.Contains(member)
                ? new Dictionary<string, int> { ["hp"] = member.Hp, ["ep"] = member.Ep }
                : null)
            .ToList();
        return [DungeonReply(DungeonSkillReply, [0], JsonSerializer.Serialize(updates))];
    }

    /// <summary>
    /// 23 TEAM_ORDER_MODIFY: the client sends indices into its flattened (fielded + waiting) team
    /// list and rebuilds its own TeamRoles from the 532 echo, so the reply must carry the very same
    /// ints. The server mirrors the new order onto the run's ledger so a later 272's positional
    /// RoleUpdate array lines up with the client's reordered team.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DungeonTeamOrder(IReadOnlyList<int> ints)
    {
        if (_dungeonParty is not null && ints.Count > 0)
        {
            var named = new HashSet<int>();
            var reordered = new List<DungeonMember>(_dungeonParty.Count);
            foreach (var index in ints)
            {
                if (reordered.Count >= 4) break;
                if (index < 0 || index >= _dungeonParty.Count || !named.Add(index)) continue;
                reordered.Add(_dungeonParty[index]);
            }
            for (var index = 0; index < _dungeonParty.Count; index++)
                if (!named.Contains(index)) reordered.Add(_dungeonParty[index]);
            if (reordered.Count == _dungeonParty.Count) _dungeonParty = reordered;
        }
        return [DungeonReply(DungeonTeamOrderReply, ints.ToArray())];
    }

    /// <summary>
    /// The four characters the account fields, each one's whole RoleData. `EnterDungeonHandler`
    /// deserializes `strargs[1]` as <c>List&lt;RoleData&gt;[]</c>, so the payload is one team wrapped
    /// in the team list -- the same role object the 561 push carries, not the role-sync envelope.
    /// </summary>
    private string DungeonPartyJson()
    {
        var team = new JsonArray();
        foreach (var roleId in TrainingParty())
        {
            var (orbment, quartz) = OrbmentState.CardArrays(_progress, roleId);
            var (equipment, equipmentLevels) = EquipmentState.InnateArrays(_progress, roleId);
            var payload = JsonNode.Parse(StarterData.RoleUpdateFor(
                roleId, orbment, quartz, equipment, equipmentLevels,
                EquipmentState.WornItemsJson(_progress, roleId), _progress.RoleLevel(roleId),
                _progress.IsRoleLocked(roleId), _progress.DesignOf,
                behavior: RoleBehaviorFor(roleId),
                kizuna: RoleStats.KizunaCardOf(_progress, roleId)))!;
            team.Add(payload["roles_data"]![roleId.ToString()]!.DeepClone());
        }
        // PanelDungeon.UpdateTeamInfoPanel reads teamRoles[0] and [1] without checking, so the
        // payload always carries both rows: the fielded four and an empty waiting team.
        return new JsonArray(team, new JsonArray()).ToJsonString();
    }

    private static SyncChannels.Reply DungeonReply(
        uint cmd, int[] ints, params string[] json) =>
        new(RpcChannels.S2C_PlayerDungeon, cmd, SintArgs: ints, Json: json, CmdIsSint32: true);

    private static SyncChannels.Reply DungeonError(int errno, params string[] json) =>
        DungeonReply(DungeonErrorReply, [errno], json);
}
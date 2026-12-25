using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 飞艇与舱室: the ship ladder, the gate ladder, and the cabins that live on one and in the other.
///
/// This is the one subsystem whose state the client does not own. <c>PlayerAirship.HandleServerSync</c>
/// replaces its whole <c>_cabinList</c>, <c>_cabinStorage</c>, <c>_unLockList</c> and <c>_shipRank</c>
/// from the sync frame, and every later action only patches the one entry its reply names
/// (PlayerAirship.cs:670-977). So the frame built here is not a status report but the only copy of the
/// truth, and the gates below are the rules the player is clicking against -- the client drew the
/// catalogue from its own copy of the same design rows, which means a request that disagrees with those
/// rows is a client out of step, not a price to honour.
///
/// Three shapes are the client's, not a preference:
///
///   * the sync's second int is the ship rank and it is handed straight into
///     <c>LookupUpgradeData[_shipRank]</c> (PlayerAirship.cs:683), so a rank the table does not have is a
///     KeyNotFound during login rather than a missing rung;
///   * <c>unlock_list</c> is keyed by gate slot 1..18, and the client asks for the next gate as
///     <c>GetUnlookGabinGateCount() + 1</c> (CabinGate.cs:189), so the open set is always a prefix of the
///     ladder and a jump is not a request the panel can make;
///   * <c>CabinDataInfo.SetNoti</c> walks <c>ProduceLine</c> without a null check
///     (CabinDataInfo.cs:165-179), so every cabin payload carries all five maps even when empty.
///
/// D-Craft backing is the only command left refused: the CN tables only give the eight type-5 test
/// cabins an Exploration addition and their value 60002 names no cabin_recipe row, so there is no
/// live skill to start. The client's own CheckBacking poll stays silent for the reason at the bottom
/// of the switch; 远征 lives in GameSession.Expedition.cs.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>AirshipRpcServerCmd: the requests this file answers.</summary>
    private const uint AirshipSyncReq = 16;
    private const uint AirshipMoveToStorageReq = 48;
    private const uint AirshipMoveToShipReq = 64;
    private const uint AirshipBuyReq = 80;
    private const uint AirshipSaleReq = 96;
    private const uint AirshipUnlockReq = 112;
    private const uint AirshipUpgradeCabinReq = 272;
    private const uint AirshipUpgradeShipReq = 288;
    private const uint AirshipStartProduceReq = 304;
    private const uint AirshipHarvestProductReq = 320;
    private const uint AirshipSkipProductReq = 336;
    private const uint AirshipCheckProduceReq = 352;
    private const uint AirshipCancelProductReq = 368;
    private const uint AirshipQuickProductReq = 400;
    private const uint AirshipHarvestAllProduceReq = 560;
    private const uint AirshipAddCabinTimeReq = 576;

    /// <summary>
    /// AirshipRpcClientCmd, the ids <c>OnClientCmdReceived</c> dispatches on. The reply id is always the
    /// request's own action, never an echo of the request's server-side number.
    /// </summary>
    private const uint AirshipSyncReply = 1;
    private const uint AirshipBuyReply = 3;
    private const uint AirshipSaleReply = 4;
    private const uint AirshipMoveToStorageReply = 5;
    private const uint AirshipMoveToShipReply = 6;
    private const uint AirshipUnlockReply = 7;
    private const uint AirshipUpgradeCabinReply = 18;
    private const uint AirshipUpgradeShipReply = 19;

    /// <summary>
    /// The first int of every reply is the client's own success flag: each handler tests
    /// <c>intargs[0] == 1</c> and only then reads the arguments behind it, so a refusal is this one zero
    /// and nothing else. The handlers that read past it unconditionally are answered by
    /// <see cref="Refuse"/> with the padding their own signature needs.
    /// </summary>
    private const uint AirshipOk = 1;
    private const uint AirshipFail = 0;

    /// <summary>Production randomness; a test can pin it without touching the wallet/clock seams.</summary>
    internal Random AirshipRng { get; set; } = Random.Shared;

    public IReadOnlyList<SyncChannels.Reply> HandleAirshipRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            EnsureInitialGates();
            var ints = rpc.UintArgs(1);
            var strings = rpc.JsonArgs(0);
            return rpc.Cmd(AirshipSyncReq) switch
            {
                AirshipSyncReq => SyncAirship(),
                AirshipMoveToStorageReq => MoveCabinToStorage(ints),
                AirshipMoveToShipReq => MoveCabinToShip(ints),
                AirshipBuyReq => BuyCabin(ints),
                AirshipSaleReq => SaleCabin(ints),
                AirshipUnlockReq => UnlockGate(ints),
                AirshipUpgradeCabinReq => UpgradeCabin(ints),
                AirshipUpgradeShipReq => UpgradeShip(),
                AirshipAddCrewReq => AddCrew(ints, strings),
                AirshipRemoveCrewReq => RemoveCrew(ints),
                AirshipAddMultipleCrewReq => AddMultipleCrew(ints, strings),
                AirshipUnlockTechReq => UnlockTech(ints),
                AirshipStartProduceReq => StartProduce(ints),
                AirshipHarvestProductReq => HarvestProduct(ints),
                AirshipSkipProductReq => SkipProduct(ints),
                AirshipCheckProduceReq => CheckProduce(ints),
                AirshipCancelProductReq => CancelProduct(ints),
                AirshipQuickProductReq => QuickProduct(ints),
                AirshipHarvestAllProduceReq => HarvestAllProducts(),
                AirshipAddCabinTimeReq => AddCabinTime(ints),
                // D-Craft backing has no live data in the CN 1.2.8 tables: only the eight type-5
                // test cabins carry an Exploration addition, and their value 60002 names no
                // cabin_recipe row (base or CNAN). Its waiting ops are refused so their masks clear.
                AirshipStartBackingReq => Refuse(AirshipStartBackingReply),
                AirshipCancelBackingReq => Refuse(AirshipCancelBackingReply),
                // CheckBacking (512) is the client's own countdown poll, sent without a waiting op;
                // its failure branch indexes CabinList at the slot the reply names, so it stays
                // silent.
                _ => [],
            };
        }
    }

    /// <summary>
    /// Sync(16) <c>[]</c>. The one frame login blocks on, so it is never refused. The rank is clamped to
    /// the ladder because the client dereferences it: a save from a build with a different ladder must
    /// still log in, and rank 0 is what an account that never climbed actually had.
    /// </summary>
    /// <summary>
    /// The test-only /debug/questsync path applies a mark while the client is online. A restore can
    /// clear the airship pair, so this hands the scene the same frame a relogin would.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> AirshipSyncForTool()
    {
        lock (_progress) return SyncAirship();
    }

    private IReadOnlyList<SyncChannels.Reply> SyncAirship()
    {
        EnsureInitialGates();
        var airship = _progress.Airship;
        var payload = JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["cabin_list"] = CabinMap(airship.ShipCabins),
            ["cabin_storage"] = CabinMap(airship.StorageCabins),
            ["unlock_list"] = airship.UnlockedGates
                .Order()
                .ToDictionary(slot => slot.ToString(CultureInfo.InvariantCulture), _ => true),
        });

        return
        [
            new(RpcChannels.S2C_PlayerAirship, AirshipSyncReply,
                IntArgs: [AirshipOk, (uint)CurrentShip.Rank], Json: [payload]),
            .. RoleBehaviorReplies(),
        ];
    }

    /// <summary>
    /// The two bays the tutorial shows green are the starter spaces; the rest are bought. The
    /// 9game cabin guide states the two-step flow directly: "首先要购买船舱空间，购买后就会显示
    /// ...绿色标示，代表可进行船舱设定，未购买前是粉红色。点选船舱进入后可选择要购买的船舱
    /// 种类." CN19's two green doors and its missing 2×2500 fee are the free starter pair. The
    /// scene prefab's <c>CabinCtrl._cabinGates</c> order groups 1–3 on the top row and 4–6 on the
    /// middle row; the filmed greens are the FIRST gate of each of those rows, slots 1 and 4.
    ///
    /// Keying this on the bridge rank left the client's scene cache empty: CN19 enters the airship
    /// interior at rank 0, upgrades the bridge there, and only then walks to the green doors. The
    /// scene copies <c>PlayerAirship.UnLockList</c> at creation, and a later sync replaces that
    /// dictionary without repainting the cached gates. The starter pair therefore has to exist as
    /// soon as quest 201 hands over the ship, before the scene is created.
    /// </summary>
    private static readonly int[] StarterGates = [1, 4];

    private void EnsureInitialGates()
    {
        if (CurrentShip.Rank < 1 && !IsQuestCompleted(201)) return;
        var gates = _progress.Airship.UnlockedGates;
        // The two earlier starter models used 1/2 and 2/6. Both are exactly two gates; rewrite
        // that pair to the filmed 1/4 and carry any cabin standing on 2/6 with it, so the save does
        // not end up with a red door that still has a cabin behind it.
        var legacyPair = gates.Count == 2 &&
            (gates.SetEquals([1, 2]) || gates.SetEquals([2, 6]));
        if (legacyPair)
        {
            var cabins = _progress.Airship.ShipCabins;
            var kept = new List<int>();
            foreach (var oldSlot in new[] { 2, 6 })
            {
                if (!cabins.Remove(oldSlot, out var cabin)) continue;
                var target = StarterGates.FirstOrDefault(slot =>
                    !gates.Contains(slot) && !cabins.ContainsKey(slot));
                if (target != 0) cabins[target] = cabin;
                else kept.Add(oldSlot);
            }
            gates.Clear();
            foreach (var slot in StarterGates) gates.Add(slot);
            gates.UnionWith(kept);
        }
        foreach (var slot in StarterGates)
            if (slot <= CurrentShip.Slots) gates.Add(slot);
    }

    /// <summary>
    /// BuyCabin(80) <c>[shipSlot, cabinId]</c>. The gate is the clicked gate, so it has to be open and
    /// empty; the row has to be one the shelf would draw (<c>UIPurchasePageContent.CheckFit</c>:
    /// level floor, rank floor, family count) and the wallet has to cover its price row.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> BuyCabin(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var cabinId = AirshipArg(ints, 1);
        var airship = _progress.Airship;
        var ship = CurrentShip;

        if (slot < 1 || slot > ship.Slots) return Refuse(AirshipBuyReply);
        if (!airship.UnlockedGates.Contains(slot)) return Refuse(AirshipBuyReply);
        if (airship.ShipCabins.ContainsKey(slot)) return Refuse(AirshipBuyReply);
        if (AirshipTables.CabinFor(cabinId) is not { IsBuyable: true } row) return Refuse(AirshipBuyReply);
        if (!AirshipTables.GateAccepts(slot, row.size)) return Refuse(AirshipBuyReply);
        if (row.buyLevelMin > _progress.PlayerLevel || row.buyShipRankMin > ship.Rank)
            return Refuse(AirshipBuyReply);
        if (airship.CopiesOfOrigin(row.OriginId) >= row.HaveLimit) return Refuse(AirshipBuyReply);
        if (AirshipTables.CostFor(row.BuyCostId) is not { } cost) return Refuse(AirshipBuyReply);
        if (!CanPayAirship(cost)) return Refuse(AirshipBuyReply);

        PayAirshipCost(cost);
        var cabin = new PlayerProgress.AirshipCabin(row.Id, row.rank, CabinExpiryFor(row));
        airship.ShipCabins[slot] = cabin;
        // 船舱设置 - I counts mounted cabins; the achievement poll only re-checks trigger rows
        // after a state change marks it dirty.
        MarkAchievementsDirty();

        return
        [
            // The crew picker opens straight after this frame; refresh the team flags before the
            // buy callback in case a level/equipment push replaced the role objects since login.
            .. RoleBehaviorReplies(),
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipBuyReply,
                IntArgs: [AirshipOk, (uint)slot], Json: [CabinJson(slot, cabin)]),
        ];
    }

    /// <summary>
    /// SaleCabin(96) <c>[storageSlot]</c>. The manage panel only ever sells out of the hold
    /// (PanelCabinManage.cs:296), and the price is the row's <c>salePrice</c> row -- a payout, not a
    /// charge, which is why it is granted instead of paid.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> SaleCabin(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.StorageCabins.TryGetValue(slot, out var cabin))
            return Refuse(AirshipSaleReply);
        if (AirshipTables.CabinFor(cabin.CabinId) is not { } row) return Refuse(AirshipSaleReply);
        if (AirshipTables.CostFor(row.SaleCostId) is not { } payout) return Refuse(AirshipSaleReply);

        GrantAirshipCost(payout);
        _progress.Airship.StorageCabins.Remove(slot);

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipSaleReply, IntArgs: [AirshipOk, (uint)slot]),
        ];
    }

    /// <summary>
    /// MoveCabinToSotrage(48) <c>[shipSlot]</c>. The request names no destination: the client keys its
    /// hold by whatever the reply's second int says (PlayerAirship.cs:756-764), and nothing in the design
    /// tables caps the hold, so the smallest free slot keeps the save compact.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> MoveCabinToStorage(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var moving) ||
            moving.Expedition is not null)
            return Refuse(AirshipMoveToStorageReply);
        _progress.Airship.ShipCabins.Remove(slot);
        var cabin = moving;
        // CabinDataInfo loses its crew and both running lines on the client's success branch
        // (PlayerAirship.cs:758-763), so the stored copy has to be the same shape.
        cabin.Crew.Clear();
        cabin.ProduceLines.Clear();

        var storageSlot = _progress.Airship.NextStorageSlot();
        _progress.Airship.StorageCabins[storageSlot] = cabin;

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipMoveToStorageReply,
                IntArgs: [AirshipOk, (uint)slot, (uint)storageSlot]),
        ];
    }

    /// <summary>
    /// MoveCabinToShip(64) <c>[storageSlot, shipSlot]</c> -- that order is the client's own: it pushes
    /// the hold slot first (PlayerAirship.cs:256-259) even though the method it is called from names the
    /// gate first. The destination has to be open and empty, because the client's success branch leaves
    /// an occupied slot alone and still removes the cabin from the hold (PlayerAirship.cs:791-801).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> MoveCabinToShip(IReadOnlyList<uint> ints)
    {
        var storageSlot = AirshipArg(ints, 0);
        var shipSlot = AirshipArg(ints, 1);
        var airship = _progress.Airship;

        if (!airship.StorageCabins.TryGetValue(storageSlot, out var cabin)) return Refuse(AirshipMoveToShipReply);
        if (shipSlot < 1 || shipSlot > CurrentShip.Slots) return Refuse(AirshipMoveToShipReply);
        if (!airship.UnlockedGates.Contains(shipSlot)) return Refuse(AirshipMoveToShipReply);
        if (airship.ShipCabins.ContainsKey(shipSlot)) return Refuse(AirshipMoveToShipReply);
        if (AirshipTables.CabinFor(cabin.CabinId) is not { } row ||
            !AirshipTables.GateAccepts(shipSlot, row.size))
            return Refuse(AirshipMoveToShipReply);

        airship.StorageCabins.Remove(storageSlot);
        airship.ShipCabins[shipSlot] = cabin;
        MarkAchievementsDirty();

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipMoveToShipReply,
                IntArgs: [AirshipOk, (uint)storageSlot, (uint)shipSlot]),
        ];
    }

    /// <summary>
    /// UnlockCabin(112) <c>[gateSlot]</c>. The free starter pair is already open; every later bay is
    /// the paid space purchase described by the cabin guide. The client prices the click from
    /// <c>CabinUnlockForm.GetRow(GetUnlookGabinGateCount() + 1)</c>, but it sends the gate the player
    /// actually tapped: the row is the unlock ORDER, not the gate slot, so any red gate can be the
    /// next bay. <c>GetEnableUnlockNum</c> caps how many bays the current level/rank may own. An
    /// already-open bay is an idempotent success, which repairs a scene that was loaded before the
    /// sync landed.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> UnlockGate(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var airship = _progress.Airship;
        var ship = CurrentShip;
        if (slot < 1 || slot > ship.Slots) return Refuse(AirshipUnlockReply);
        if (airship.UnlockedGates.Contains(slot))
            return [new(RpcChannels.S2C_PlayerAirship, AirshipUnlockReply,
                IntArgs: [AirshipOk, (uint)slot])];
        var order = airship.UnlockedGates.Count + 1;
        if (order > AirshipTables.EnabledGateCount(_progress.PlayerLevel, ship.Rank))
            return Refuse(AirshipUnlockReply);
        if (AirshipTables.GateFor(order) is not { } gate) return Refuse(AirshipUnlockReply);
        if (_progress.PlayerLevel < gate.PlayerLevelMin || ship.Rank < gate.ShipRankMin)
            return Refuse(AirshipUnlockReply);
        if (AirshipTables.CostFor(gate.CostId) is not { } cost) return Refuse(AirshipUnlockReply);
        if (!CanPayAirship(cost)) return Refuse(AirshipUnlockReply);

        PayAirshipCost(cost);
        airship.UnlockedGates.Add(slot);
        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipUnlockReply, IntArgs: [AirshipOk, (uint)slot]),
        ];
    }

    /// <summary>
    /// UpgradeCabin(272) <c>[shipSlot]</c>. Only a cabin on the ship upgrades (the manage panel reads
    /// its target off <c>_cabinList</c>), and the step is the current row's own <c>upgradeCabinId</c> and
    /// <c>upgradePrice</c> -- the same two numbers <c>UIEnhanceUpgrade</c> prints.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> UpgradeCabin(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin)) return Refuse(AirshipUpgradeCabinReply);
        if (AirshipTables.CabinFor(cabin.CabinId) is not { IsUpgradeable: true } row)
            return Refuse(AirshipUpgradeCabinReply);
        if (AirshipTables.CabinFor(row.NextCabinId) is not { } next)
            return Refuse(AirshipUpgradeCabinReply);
        if (AirshipTables.CostFor(row.UpgradeCostId) is not { } cost) return Refuse(AirshipUpgradeCabinReply);
        if (!CanPayAirship(cost)) return Refuse(AirshipUpgradeCabinReply);

        PayAirshipCost(cost);
        cabin.CabinId = next.Id;
        // The row's rank, not a counter: origin 10's eight story cabins all sit at rank 0, and the
        // reference server writes nxt["rank"] as well.
        cabin.Level = next.rank;
        // 船舱改装: the paid step that moves the cabin to the next row. Buying (80) and moving
        // (48/64) are different actions and do not count.
        CarnivalTables.Credit(_progress, CarnivalTables.Counter.CabinUpgrade);

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipUpgradeCabinReply,
                IntArgs: [AirshipOk, (uint)slot, (uint)cabin.CabinId, (uint)cabin.Level]),
        ];
    }

    /// <summary>
    /// UpgradeShip(288) <c>[]</c>. The price and both conditions come off the CURRENT rank's row, which
    /// is what <c>UIBridgeUpgradePrice</c> reads (PlayerAirship.cs / UIBridgeUpgradePrice.cs:104-122):
    /// <c>LookupUpgradeData[shipRank]</c>'s own cost row, its level floor and its quest. The reply's one
    /// int is the rank just reached, which the client assigns before it looks the row up.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> UpgradeShip()
    {
        var ship = CurrentShip;
        if (!ship.HasNext) return Refuse(AirshipUpgradeShipReply);
        if (ship.level > _progress.PlayerLevel) return Refuse(AirshipUpgradeShipReply);
        if (ship.quest != 0 && !IsQuestCompleted(ship.quest)) return Refuse(AirshipUpgradeShipReply);
        if (AirshipTables.CostFor(ship.CostId) is not { } cost) return Refuse(AirshipUpgradeShipReply);
        if (!CanPayAirship(cost)) return Refuse(AirshipUpgradeShipReply);

        PayAirshipCost(cost);
        _progress.Airship.ShipRank = ship.Rank + 1;
        MarkAchievementsDirty();

        var replies = new List<SyncChannels.Reply>(ResourceReplies())
        {
            new(RpcChannels.S2C_PlayerAirship, AirshipUpgradeShipReply,
                IntArgs: [AirshipOk, (uint)_progress.Airship.ShipRank]),
        };
        // The upgrade is what reaches ship rank 1 and makes gates 1/2 visible. Push the full frame
        // in the same batch so the client does not keep drawing the red doors until the next login.
        replies.AddRange(SyncAirship());
        // CN20 15:49: the first 改装 to rank 2 opens the 飞行船 - 改装 tutorial page. The page is a
        // type-2 row (no panel-name hook), so the server has to push it; the 9025 guide is the
        // state that says this upgrade is the guided one.
        if (_progress.Airship.ShipRank == 2 &&
            _progress.Quests.TryGetValue(9025, out var productionGuide) &&
            productionGuide.Status == QuestPending &&
            _progress.SeenTutorials.Add(46))
            replies.Add(new(RpcChannels.S2C_PlayerGeneral, TutorialUi, IntArgs: [46]));
        ArmAirshipRoomTutorials(replies);
        return replies;
    }

    /// <summary>The rung the ship is on, clamped to the ladder the client's own table can look up.</summary>
    private AirshipTables.ShipRankRow CurrentShip =>
        AirshipTables.ShipRankFor(_progress.Airship.ShipRank) ?? AirshipTables.FirstShipRank;

    /// <summary>
    /// One <c>CabinDataInfo</c>. All five maps are present because <c>SetNoti</c> walks
    /// <c>ProduceLine</c> without a null check, and <c>origin_id</c> is the family head so the client's
    /// <c>GetOriginIDRow().AddTimeMin</c> can still answer for an upgraded copy -- the rank-0 row is the
    /// only one that carries the family's life.
    /// </summary>
    private object CabinObject(int slot, PlayerProgress.AirshipCabin cabin)
    {
        var now = Now();
        return new
        {
            tech_list = cabin.Techs.OrderBy(id => id).ToDictionary(id => id, _ => true),
            crew_list = cabin.Crew.OrderBy(pid => pid).ToDictionary(
                pid => pid.ToString(CultureInfo.InvariantCulture), _ => true),
            produce_menu = new Dictionary<int, bool>(),
            produce_line = cabin.ProduceLines.OrderBy(pair => pair.Key).ToDictionary(
                pair => pair.Key,
                pair => new List<int>
                {
                    pair.Value.RecipeId,
                    pair.Value.TotalSeconds,
                    pair.Value.RemainingSeconds(now),
                    pair.Value.Count,
                }),
            backing_line = new Dictionary<int, List<int>>(),
            level = cabin.Level,
            produce_line_count = AirshipBonus.ProduceLines(_progress, cabin),
            remaining_time_sec = CabinRemainingSeconds(cabin),
            cabin_id = cabin.CabinId,
            slot_id = slot,
            origin_id = AirshipTables.CabinFor(cabin.CabinId)?.OriginId ?? cabin.CabinId,
        };
    }

    private string CabinJson(int slot, PlayerProgress.AirshipCabin cabin) =>
        JsonSerializer.Serialize(CabinObject(slot, cabin));

    private Dictionary<string, object> CabinMap(Dictionary<int, PlayerProgress.AirshipCabin> cabins) =>
        cabins.OrderBy(pair => pair.Key).ToDictionary(
            pair => pair.Key.ToString(CultureInfo.InvariantCulture),
            pair => CabinObject(pair.Key, pair.Value));

    /// <summary>
    /// A timed family counts down from the moment it was bought; an untimed one reports 0, which is what
    /// <c>SetCloseTiming</c> turns into "never closes". An expired cabin is not deleted -- the client
    /// draws the closed FX for it and <c>IsCabinLife</c> reports 0 -- so the row stays until it is sold.
    /// </summary>
    private static int CabinRemainingSeconds(PlayerProgress.AirshipCabin cabin) =>
        cabin.ExpireStamp == 0 ? 0 : Math.Max(0, cabin.ExpireStamp - Now());

    /// <summary>
    /// A timed cabin whose clock ran out is drawn locked and both the production and exploration
    /// toggles are greyed (<c>UICabinManage</c>'s life loop). An untimed family never has a clock.
    /// </summary>
    private static bool CabinAlive(PlayerProgress.AirshipCabin cabin)
    {
        var minutes = AirshipTables.CabinFor(
            AirshipTables.CabinFor(cabin.CabinId)?.OriginId ?? cabin.CabinId)?.addTimeMin ?? 0;
        return minutes == 0 || CabinRemainingSeconds(cabin) > 0;
    }

    /// <summary>
    /// The expiry a fresh copy of this family gets. The life is read off the family's rank-0 row because
    /// that is the row the client asks (<c>CabinDataInfo.GetOriginIDRow</c>), and the upgraded rows carry
    /// <c>addTimeMin = 0</c> -- a copy that read its own row would come back as never expiring.
    /// </summary>
    private static int CabinExpiryFor(AirshipTables.CabinRow row)
    {
        var minutes = AirshipTables.CabinFor(row.OriginId)?.addTimeMin ?? row.addTimeMin;
        return minutes > 0 ? Now() + minutes * 60 : 0;
    }

    private bool CanPayAirship(AirshipTables.CostRow cost, int scale = 1) =>
        cost.Currencies.All(pair => WalletBalance(pair[0]) >= Scaled(pair[1], scale)) &&
        cost.Items.All(pair => ItemCount(pair[0]) >= Scaled(pair[1], scale));

    private void PayAirshipCost(AirshipTables.CostRow cost, int scale = 1)
    {
        foreach (var pair in cost.Currencies) AddCurrency(pair[0], -Scaled(pair[1], scale));
        foreach (var pair in cost.Items) AddItem(pair[0], -Scaled(pair[1], scale));
    }

    private static int Scaled(int amount, int scale) =>
        (int)Math.Min(int.MaxValue, (long)amount * Math.Max(1, scale));

    /// <summary>A sale's <c>salePrice</c> row pays out, so its halves are added rather than taken.</summary>
    private void GrantAirshipCost(AirshipTables.CostRow cost)
    {
        foreach (var pair in cost.Currencies) AddCurrency(pair[0], pair[1]);
        foreach (var pair in cost.Items) AddItem(pair[0], pair[1]);
    }

    /// <summary>
    /// <c>RoleData.IsInTeam</c>: the client's cabin crew list excludes every role already in any
    /// saved team preset, including the support cards (<c>PlayerAirship.GetCrewList</c>), which is
    /// the same union <see cref="RoleBehaviors"/> reports.
    /// </summary>
    private bool InBattleTeam(int pid)
    {
        for (var team = 1; team <= StarterData.TeamBoards; team++)
            if (TeamOrderPids(team).Contains(pid) || _progress.SupportSlots(team).Contains(pid)) return true;
        return false;
    }

    /// <summary>
    /// AddCabinCrew(128) <c>[slot]</c>, strings <c>[newRole, oldRole]</c>. A role has one ship
    /// assignment: moving it here removes it from its previous cabin. <c>peopleLimit</c> is the
    /// client's own max; <c>oldRole</c> is the card the panel is replacing and is echoed so the
    /// client removes it from the target before adding the new key.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> AddCrew(
        IReadOnlyList<uint> ints, IReadOnlyList<string> strings)
    {
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            cabin.Expedition is not null ||
            AirshipTables.CabinFor(cabin.CabinId) is not { } row)
            return Refuse(AirshipAddCrewReply, ints: 4, strings: 2);
        if (!TryRolePid(strings.FirstOrDefault(), out var pid) || InBattleTeam(pid))
            return Refuse(AirshipAddCrewReply, ints: 4, strings: 2);

        var oldRole = strings.Skip(1).FirstOrDefault() ?? "";
        var oldPid = 0;
        var replacing = oldRole.Length > 0 && TryRolePid(oldRole, out oldPid) &&
            cabin.Crew.Contains(oldPid);
        var before = cabin.Crew.Count;
        // Replacing an existing card keeps the count unchanged; only a net addition needs a seat.
        if (!cabin.Crew.Contains(pid) && !replacing &&
            row.PeopleLimit <= cabin.Crew.Count)
            return Refuse(AirshipAddCrewReply, ints: 4, strings: 2);
        if (_progress.Airship.ShipCabins.Any(other =>
            other.Key != slot && other.Value.Expedition is not null &&
            other.Value.Crew.Contains(pid)))
            return Refuse(AirshipAddCrewReply, ints: 4, strings: 2);

        var oldSlot = 0;
        foreach (var (otherSlot, other) in _progress.Airship.ShipCabins)
            if (otherSlot != slot && other.Crew.Remove(pid))
            {
                other.ProduceLines.Clear();
                oldSlot = otherSlot;
            }
        if (replacing) cabin.Crew.Remove(oldPid);
        cabin.Crew.Add(pid);
        if (cabin.Crew.Count != before || oldSlot != 0) cabin.ProduceLines.Clear();

        return
        [
            new(RpcChannels.S2C_PlayerAirship, AirshipAddCrewReply,
                IntArgs: [AirshipOk, (uint)slot, (uint)oldSlot, 0],
                Json: [pid.ToString(CultureInfo.InvariantCulture), oldRole]),
        ];
    }

    private IReadOnlyList<SyncChannels.Reply> RemoveCrew(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            cabin.Expedition is not null)
            return Refuse(AirshipRemoveCrewReply, ints: 2);
        cabin.Crew.Clear();
        cabin.ProduceLines.Clear();
        return
        [
            new(RpcChannels.S2C_PlayerAirship, AirshipRemoveCrewReply,
                IntArgs: [AirshipOk, (uint)slot]),
        ];
    }

    /// <summary>
    /// AddMultipleCrew(544) <c>[slot]</c>, strings are the whole new crew. The client clears the
    /// target and every old slot named in the reply, so the reply carries the slots the roles came
    /// from; the server already removed them from those cabins.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> AddMultipleCrew(
        IReadOnlyList<uint> ints, IReadOnlyList<string> strings)
    {
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            cabin.Expedition is not null ||
            AirshipTables.CabinFor(cabin.CabinId) is not { } row)
            return Refuse(AirshipAddMultipleCrewReply);
        var pids = new List<int>();
        foreach (var text in strings)
        {
            if (!TryRolePid(text, out var pid)) continue;
            if (!pids.Contains(pid)) pids.Add(pid);
        }
        if (pids.Count > row.PeopleLimit || pids.Any(InBattleTeam))
            return Refuse(AirshipAddMultipleCrewReply);

        var oldSlots = new List<uint>();
        var wanted = pids.ToHashSet();
        foreach (var (otherSlot, other) in _progress.Airship.ShipCabins)
        {
            if (otherSlot == slot) continue;
            var removed = other.Crew.RemoveWhere(wanted.Contains);
            if (removed > 0)
            {
                other.ProduceLines.Clear();
                oldSlots.Add((uint)otherSlot);
            }
        }
        cabin.Crew.Clear();
        foreach (var pid in pids) cabin.Crew.Add(pid);
        cabin.ProduceLines.Clear();

        return
        [
            new(RpcChannels.S2C_PlayerAirship, AirshipAddMultipleCrewReply,
                IntArgs: [AirshipOk, (uint)slot, ..oldSlots.Order()],
                Json: [..pids.Select(pid => pid.ToString(CultureInfo.InvariantCulture))]),
        ];
    }

    /// <summary>
    /// UnlockCabinTech(256) <c>[slot, techId]</c>. The panel only offers a tech from the cabin's
    /// implement group and only a rank already reached by the cabin; the price is the tech's own
    /// cost row.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> UnlockTech(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var techId = AirshipArg(ints, 1);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            AirshipTables.CabinFor(cabin.CabinId) is not { } cabinRow ||
            AirshipTables.CabinTechFor(techId) is not { } tech ||
            AirshipTables.CabinTechGroupFor(cabinRow.ImplementGroup) is not { } group ||
            !group.TechIds.Contains(techId) ||
            tech.Rank > cabinRow.rank ||
            cabin.Techs.Contains(techId))
            return Refuse(AirshipUnlockTechReply, ints: 3);
        if (tech.PriceCostId != 0 &&
            (AirshipTables.CostFor(tech.PriceCostId) is not { } cost || !CanPayAirship(cost)))
            return Refuse(AirshipUnlockTechReply, ints: 3);
        if (tech.PriceCostId != 0) PayAirshipCost(AirshipTables.CostFor(tech.PriceCostId)!);
        cabin.Techs.Add(techId);
        // 活动成就 434 船舱内设备设置 (3331-3338) asks for N *kinds* (种) of device: the ledger keeps
        // the distinct cabin_technology ids ever installed, so a second install of the same row
        // never counts twice.
        var installed = _progress.DailyAchievements.AirshipTechsInstalled;
        if (!installed.Contains(techId)) installed.Add(techId);
        return
        [
            new(RpcChannels.S2C_PlayerAirship, AirshipUnlockTechReply,
                IntArgs: [AirshipOk, (uint)slot, (uint)techId]),
        ];
    }

    /// <summary>
    /// StartProduce(304) <c>[slot, line, recipeGroup, recipeId, count]</c>. The panel's recipe comes
    /// from <c>UICabinUtil.GetTotalRecipeOfCabin</c>: the family's own rows up to the current rank,
    /// the groups the unlocked techs name, and the investment group the cabin bonus opens. It also
    /// demands a crew, because <c>PanelProduction.CbOnCreateRecipe</c> refuses an empty cabin before
    /// it sends. The reply is <c>[1, slot, line, recipeId, remainingSeconds, count]</c>, the exact
    /// six ints <c>HandleStartProduce</c> turns into its four-entry line.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> StartProduce(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var line = AirshipArg(ints, 1);
        var group = AirshipArg(ints, 2);
        var recipeId = AirshipArg(ints, 3);
        var count = AirshipArg(ints, 4);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            cabin.Expedition is not null ||
            !CabinAlive(cabin) ||
            AirshipTables.CabinFor(cabin.CabinId) is not { } cabinRow ||
            AirshipTables.CabinRecipeFor(recipeId) is not { } recipe ||
            recipe.Group != group ||
            count < 1 || count > recipe.recipeStackMax ||
            line < 1 || line > AirshipBonus.ProduceLines(_progress, cabin) ||
            cabin.ProduceLines.ContainsKey(line) ||
            cabin.Crew.Count == 0 ||
            !RecipeUnlocked(cabin, cabinRow, recipe) ||
            AirshipTables.CostFor(recipe.PriceCostId) is not { } price ||
            !CanPayAirship(price, count))
            return Refuse(AirshipStartProduceReply, ints: 6);

        PayAirshipCost(price, count);
        var seconds = ProduceSeconds(recipe, count);
        cabin.ProduceLines[line] = new PlayerProgress.AirshipProduceLine(
            recipe.Id, seconds, Now() + seconds, count);
        _progress.DailyAchievements.ProductionCount++;

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipStartProduceReply,
                IntArgs: [AirshipOk, (uint)slot, (uint)line, (uint)recipe.Id,
                    (uint)seconds, (uint)count]),
        ];
    }

    /// <summary>
    /// HarvestProduct(320) <c>[slot, line]</c>. Only a finished batch can be taken. The client
    /// rebuilds every amount from the recipe row's own <c>Stack</c> and its <c>productIndex</c>, so
    /// the JSON carries one pair per batch: five common results are five copies of the same pair,
    /// not one pair with a count the client would ignore.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> HarvestProduct(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var line = AirshipArg(ints, 1);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            !cabin.ProduceLines.TryGetValue(line, out var batch) ||
            batch.RemainingSeconds(Now()) > 0 ||
            AirshipTables.CabinRecipeFor(batch.RecipeId) is not { } recipe)
            return Refuse(AirshipHarvestProductReply, ints: 3, strings: 1);

        var outputs = RollRecipe(recipe, batch.Count);
        GrantProduceOutputs(recipe, outputs);
        cabin.ProduceLines.Remove(line);

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipHarvestProductReply,
                IntArgs: [AirshipOk, (uint)slot, (uint)line],
                Json: [ProduceJson(outputs)]),
        ];
    }

    /// <summary>
    /// SkipProduct(336) <c>[slot, line]</c>. The panel calls this the haste button and its waiting
    /// op is 54/55, but its success callback still draws
    /// <c>curAirshipEventPara.ProductionList</c> -- which only the 21 reply fills. So the server
    /// charges the prorated AP/BC the button printed, rolls and pays the batch exactly like a
    /// harvest, and sends 21 before the 22 success: the line clears, the result list is real, and
    /// the waiting op completes on the reply it expects.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> SkipProduct(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var line = AirshipArg(ints, 1);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            !cabin.ProduceLines.TryGetValue(line, out var batch) ||
            AirshipTables.CabinRecipeFor(batch.RecipeId) is not { } recipe)
            return Refuse(AirshipSkipProductReply);

        var remaining = batch.RemainingSeconds(Now());
        var cost = HasteCost(recipe, batch.Count, remaining, batch.TotalSeconds);
        if (!CanPayHaste(recipe, cost))
            return Refuse(AirshipSkipProductReply);

        PayHaste(recipe, cost);
        var outputs = RollRecipe(recipe, batch.Count);
        GrantProduceOutputs(recipe, outputs);
        cabin.ProduceLines.Remove(line);

        var replies = new List<SyncChannels.Reply>(ResourceReplies());
        if (recipe.ApCost != 0) replies.Add(ActionEnergyUpdate());
        replies.Add(new(RpcChannels.S2C_PlayerAirship, AirshipHarvestProductReply,
            IntArgs: [AirshipOk, (uint)slot, (uint)line],
            Json: [ProduceJson(outputs)]));
        replies.Add(new(RpcChannels.S2C_PlayerAirship, AirshipSkipProductReply,
            IntArgs: [AirshipOk]));
        return replies;
    }

    /// <summary>
    /// CheckProductDone(352) <c>[slot, line]</c>, the client's own one-second poll. Its non-success
    /// branch is not a refusal: it patches <c>ProduceLine[line][2] = intargs[3]</c>, so a running
    /// batch answers <c>[0, slot, line, remaining]</c>. A finished one answers <c>[1]</c>, which
    /// raises event 57 and lets the panel turn the line into its collect button.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> CheckProduce(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var line = AirshipArg(ints, 1);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            !cabin.ProduceLines.TryGetValue(line, out var batch))
            return
            [
                new(RpcChannels.S2C_PlayerAirship, AirshipCheckProduceReply,
                    IntArgs: [AirshipFail, (uint)slot, (uint)line, 0]),
            ];

        var remaining = batch.RemainingSeconds(Now());
        return remaining == 0
            ? [new(RpcChannels.S2C_PlayerAirship, AirshipCheckProduceReply, IntArgs: [AirshipOk])]
            : [new(RpcChannels.S2C_PlayerAirship, AirshipCheckProduceReply,
                IntArgs: [AirshipFail, (uint)slot, (uint)line, (uint)remaining])];
    }

    private IReadOnlyList<SyncChannels.Reply> CancelProduct(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var line = AirshipArg(ints, 1);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            !cabin.ProduceLines.Remove(line))
            return Refuse(AirshipCancelProductReply);

        return
        [
            new(RpcChannels.S2C_PlayerAirship, AirshipCancelProductReply,
                IntArgs: [AirshipOk, (uint)slot, (uint)line]),
        ];
    }

    /// <summary>
    /// QuickProduct(400) <c>[slot, line, recipeId, count]</c>. The panel's "produce with haste"
    /// skips the queue entirely: it charges the same recipe price plus the full AP/BC the recipe
    /// row prints, then answers with event 68's result list. It touches no produce line, so the
    /// line index in the request is only the panel's own context.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> QuickProduct(IReadOnlyList<uint> ints)
    {
        var slot = AirshipArg(ints, 0);
        var line = AirshipArg(ints, 1);
        var recipeId = AirshipArg(ints, 2);
        var count = AirshipArg(ints, 3);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin) ||
            cabin.Expedition is not null ||
            !CabinAlive(cabin) ||
            AirshipTables.CabinFor(cabin.CabinId) is not { } cabinRow ||
            AirshipTables.CabinRecipeFor(recipeId) is not { } recipe ||
            line < 1 || line > AirshipBonus.ProduceLines(_progress, cabin) ||
            count < 1 || count > recipe.recipeStackMax ||
            cabin.Crew.Count == 0 ||
            !RecipeUnlocked(cabin, cabinRow, recipe) ||
            AirshipTables.CostFor(recipe.PriceCostId) is not { } price ||
            !CanPayAirship(price, count))
            return Refuse(AirshipQuickProductReply, ints: 2, strings: 1);

        var cost = HasteCost(recipe, count, recipe.TimeMinutes * 60, recipe.TimeMinutes * 60);
        if (!CanPayHaste(recipe, cost))
            return Refuse(AirshipQuickProductReply, ints: 2, strings: 1);

        PayAirshipCost(price, count);
        PayHaste(recipe, cost);
        var outputs = RollRecipe(recipe, count);
        GrantProduceOutputs(recipe, outputs);
        _progress.DailyAchievements.ProductionCount++;

        var replies = new List<SyncChannels.Reply>(ResourceReplies());
        if (recipe.ApCost != 0) replies.Add(ActionEnergyUpdate());
        replies.Add(new(RpcChannels.S2C_PlayerAirship, AirshipQuickProductReply,
            IntArgs: [AirshipOk, (uint)recipe.Id],
            Json: [ProduceJson(outputs)]));
        return replies;
    }

    /// <summary>
    /// HarvestAllProduct(560) <c>[]</c>. Every finished line on the ship, in slot/line order. The
    /// summary panel's <c>ProductionAllList</c> reads four ints per entry -- slot, line, reward id,
    /// recipe slot index -- and derives the amount from <c>Stack[index]</c> like the single harvest.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> HarvestAllProducts()
    {
        var now = Now();
        var rows = new List<List<int>>();
        foreach (var (slot, cabin) in _progress.Airship.ShipCabins.OrderBy(pair => pair.Key))
        foreach (var (line, batch) in cabin.ProduceLines.OrderBy(pair => pair.Key).ToList())
        {
            if (batch.RemainingSeconds(now) > 0 ||
                AirshipTables.CabinRecipeFor(batch.RecipeId) is not { } recipe)
                continue;
            var outputs = RollRecipe(recipe, batch.Count);
            GrantProduceOutputs(recipe, outputs);
            rows.AddRange(outputs.Select(output =>
                new List<int> { slot, line, output.Id, output.Index }));
            cabin.ProduceLines.Remove(line);
        }

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipHarvestAllProduceReply,
                IntArgs: [AirshipOk],
                Json: [JsonSerializer.Serialize(new { all_product = rows })]),
        ];
    }

    /// <summary>
    /// AddCabinTime(576) <c>[slot]</c>. The manage strip shows this only for a family with a life
    /// timer, prices it with the origin row's own <c>buyPrice</c>, and refuses above 3,240,000
    /// seconds (<c>UICabinManage.AddCabinTime</c>). The reply has no success flag in its handler:
    /// <c>intargs[1]</c> is the slot and <c>intargs[2]</c> the remaining seconds, so a refusal has to
    /// answer with the unchanged remainder rather than a zero.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> AddCabinTime(IReadOnlyList<uint> ints)
    {
        const int maxRemaining = 3_240_000;
        var slot = AirshipArg(ints, 0);
        if (!_progress.Airship.ShipCabins.TryGetValue(slot, out var cabin))
            return
            [
                new(RpcChannels.S2C_PlayerAirship, AirshipAddCabinTimeReply,
                    IntArgs: [AirshipFail, (uint)slot, 0]),
            ];

        var remaining = CabinRemainingSeconds(cabin);
        if (AirshipTables.CabinFor(cabin.CabinId) is not { } cabinRow ||
            AirshipTables.CabinFor(cabinRow.OriginId) is not { addTimeMin: > 0 } origin ||
            remaining >= maxRemaining ||
            AirshipTables.CostFor(origin.BuyCostId) is not { } price ||
            !CanPayAirship(price))
            return
            [
                new(RpcChannels.S2C_PlayerAirship, AirshipAddCabinTimeReply,
                    IntArgs: [AirshipFail, (uint)slot, (uint)remaining]),
            ];

        PayAirshipCost(price);
        var now = Now();
        var from = cabin.ExpireStamp > now ? cabin.ExpireStamp : now;
        cabin.ExpireStamp = Math.Min(now + maxRemaining, from + origin.addTimeMin * 60);
        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerAirship, AirshipAddCabinTimeReply,
                IntArgs: [AirshipOk, (uint)slot, (uint)CabinRemainingSeconds(cabin)]),
        ];
    }

    /// <summary>
    /// The client's <c>GetTotalRecipeOfCabin</c> as a gate. Nothing in the menu filters by recipe
    /// rank, so neither does the server: the family row's rank already selects the group.
    /// </summary>
    private bool RecipeUnlocked(
        PlayerProgress.AirshipCabin cabin, AirshipTables.CabinRow cabinRow,
        AirshipTables.CabinRecipeRow recipe)
    {
        foreach (var familyRow in AirshipTables.CabinFamily(cabinRow.OriginId))
            if (familyRow.rank <= cabinRow.rank && familyRow.ProduceRecipe != 0 &&
                AirshipTables.CabinRecipesForGroup(familyRow.ProduceRecipe)
                    .Any(row => row.Id == recipe.Id))
                return true;

        foreach (var techId in cabin.Techs)
            if (AirshipTables.CabinTechFor(techId) is { RecipeGroup: not 0 } tech &&
                AirshipTables.CabinRecipesForGroup(tech.RecipeGroup)
                    .Any(row => row.Id == recipe.Id))
                return true;

        var investment = AirshipBonus.RecipeGroup(_progress, cabin);
        return investment != 0 &&
            AirshipTables.CabinRecipesForGroup(investment).Any(row => row.Id == recipe.Id);
    }

    /// <summary>
    /// <c>CabinRecipeRow.TimeMinutes</c> per batch, shortened by the cabin's own
    /// <c>ProductionTimeDown</c> percentage. The tech text 802513 calls it 船内生产时间奖励, so the
    /// clamped value is read as a percentage off the duration rather than a separate stat.
    /// </summary>
    private int ProduceSeconds(AirshipTables.CabinRecipeRow recipe, int count)
    {
        // The time bonus is the ship's, not the cabin's (reference airship_prod.total_seconds).
        var seconds = (int)Math.Min(int.MaxValue, (long)count * recipe.TimeMinutes * 60);
        // The reference clamps the ship-wide percentage at 90, so production can never be free.
        var down = Math.Clamp(
            AirshipBonus.ShipTotal(_progress, AirshipBonus.ProductionTimeDown), 0, 90);
        return down == 0 ? seconds : Math.Max(1, seconds * (100 - down) / 100);
    }

    /// <summary>One weighted recipe slot per batch; the client derives each amount from Stack[index].</summary>
    private List<ProduceOutput> RollRecipe(AirshipTables.CabinRecipeRow recipe, int count)
    {
        var outputs = new List<ProduceOutput>(count);
        var eligible = Enumerable.Range(0, recipe.Rewards.Count)
            .Where(index => recipe.Rewards[index] != 0)
            .ToList();
        if (eligible.Count == 0) return outputs;

        var totalRate = eligible.Sum(index => At(recipe.Rates, index));
        for (var batch = 0; batch < count; batch++)
        {
            var index = eligible[0];
            if (totalRate > 0)
            {
                var roll = AirshipRng.Next(1, totalRate + 1);
                var walked = 0;
                foreach (var candidate in eligible)
                {
                    walked += At(recipe.Rates, candidate);
                    if (roll <= walked)
                    {
                        index = candidate;
                        break;
                    }
                }
            }
            outputs.Add(new ProduceOutput(recipe.Rewards[index], index));
        }
        return outputs;
    }

    private void GrantProduceOutputs(
        AirshipTables.CabinRecipeRow recipe, IReadOnlyList<ProduceOutput> outputs)
    {
        foreach (var output in outputs)
        {
            var amount = At(recipe.StackCounts, output.Index);
            if (amount <= 0) continue;
            if (recipe.Type is 12 or 14) AddCurrency(output.Id, amount);
            else AddItem(output.Id, amount);
        }
        // 每月成就 9321 「在飞行船的晶矿加工室获得任意四种属性强化石10次」: one count per
        // harvested/skipped/quick-crafted batch, which is when the stones are actually 获得.
        if (AirshipTables.CrystalStoneRecipes.Contains(recipe.Id)) CreditStoneProduction();
    }

    private static string ProduceJson(IReadOnlyList<ProduceOutput> outputs) =>
        JsonSerializer.Serialize(new
        {
            production_list = outputs.Select(output => output.Id).ToList(),
            indexs = outputs.Select(output => output.Index).ToList(),
        });

    private sealed record ProduceOutput(int Id, int Index);

    private static int At(IReadOnlyList<int>? values, int index) =>
        values is not null && index >= 0 && index < values.Count ? values[index] : 0;

    /// <summary>
    /// <c>UICabinUtil.GetRecipeItem</c> plus <c>GetNowTimeRequireNum</c>: the recipe's AP or BC
    /// (AP wins when both are set), scaled by the batch count and prorated over the time left. A
    /// still-running batch with a positive cost is never free, which is the panel's own floor.
    /// </summary>
    private static int HasteCost(
        AirshipTables.CabinRecipeRow recipe, int count, int remaining, int total)
    {
        var full = (long)count * (recipe.ApCost != 0 ? recipe.ApCost : recipe.BcCost);
        if (remaining <= 0) return 0;
        if (total <= 0) return (int)Math.Min(int.MaxValue, full);
        var cost = (long)Math.Round(full * remaining / (double)total, MidpointRounding.AwayFromZero);
        return (int)Math.Min(int.MaxValue, Math.Max(1, cost));
    }

    private bool CanPayHaste(AirshipTables.CabinRecipeRow recipe, int cost) =>
        cost <= 0 ||
        (recipe.ApCost != 0 ? ActionPool().Ap >= cost : WalletBalance(1) >= cost);

    private void PayHaste(AirshipTables.CabinRecipeRow recipe, int cost)
    {
        if (cost <= 0) return;
        if (recipe.ApCost != 0) PayActionAp(cost);
        else AddCurrency(1, -cost);
    }

    private bool TryRolePid(string? text, out int pid) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out pid) &&
        pid > 0 && _progress.OwnedRoles.Contains(pid);

    /// <summary>
    /// <c>[0]</c>, the only refusal every in-scope handler can read. The out-of-scope ones whose handlers
    /// index past the flag before testing it get their own zeros and empty strings, because a short list
    /// throws inside dispatch -- which loses the dialog as well as the action.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> Refuse(uint cmd, int ints = 1, int strings = 0) =>
    [
        new(RpcChannels.S2C_PlayerAirship, cmd,
            IntArgs: [.. Enumerable.Repeat(AirshipFail, ints)],
            Json: [.. Enumerable.Repeat(string.Empty, strings)]),
    ];

    private static int AirshipArg(IReadOnlyList<uint> ints, int index) =>
        index < ints.Count ? (int)ints[index] : 0;

    // ---- request and reply ids ----------------------------------------------------------------------
    //
    // Kept together so the switch above reads as a table rather than a set of magic numbers. The two
    // backing constants on the request side are the only ones still refused; everything else here is
    // handled above or is the client's silent countdown poll.

    private const uint AirshipAddCrewReq = 128;
    private const uint AirshipRemoveCrewReq = 144;
    private const uint AirshipUnlockTechReq = 256;
    private const uint AirshipStartBackingReq = 384;
    private const uint AirshipCancelBackingReq = 528;
    private const uint AirshipAddMultipleCrewReq = 544;

    private const uint AirshipAddCrewReply = 8;
    private const uint AirshipRemoveCrewReply = 9;
    private const uint AirshipUnlockTechReply = 16;
    private const uint AirshipStartProduceReply = 20;
    private const uint AirshipHarvestProductReply = 21;
    private const uint AirshipSkipProductReply = 22;
    private const uint AirshipCheckProduceReply = 23;
    private const uint AirshipCancelProductReply = 24;
    private const uint AirshipStartBackingReply = 25;
    private const uint AirshipQuickProductReply = 32;
    private const uint AirshipCancelBackingReply = 35;
    private const uint AirshipAddMultipleCrewReply = 36;
    private const uint AirshipHarvestAllProduceReply = 37;
    private const uint AirshipAddCabinTimeReply = 38;
}

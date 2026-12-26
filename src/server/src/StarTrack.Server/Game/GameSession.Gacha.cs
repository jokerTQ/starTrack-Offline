using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// Recruitment: the roll, and the frames that tell the panel what the roll has already done.
///
/// The shipped rows decide every number here, and the client recomputes the display from its own copy
/// of them, so what the server owes is permission, price, and what came out. Four read-only frames carry
/// the first two (the open box list at 5, the pity role a box promises at 7, the roll history at 3 and
/// the account's counters at 12); the roll itself is cmd 1 and answers cmd 2. Its request is always six
/// ints in bucket 1 -- box, method, count, special-ticket type, auto-buy, pre-gacha retry
/// (PlayerGacha.cs:906-943) -- and its reply is the errno, then one role id per pull, with the uid list
/// as the first of three strings (PlayerGacha.cs:1108-1167).
///
/// The grant has to be pushed before that reply. PanelGacha.GachaComplete walks the uid list through
/// PlayerRole.GetRole and dereferences what it returns (PanelGacha.cs:819-841), so a role the client has
/// never been shown would throw in the middle of the result animation. That ordering is also why a
/// refusal carries no strings at all: HandleGacha returns on a non-zero errno before it reads them.
///
/// The price row is the one the button would have read, not the one the request names, because the
/// request names nothing: UIGachaLotteryButton picks between gacha_method and gacha_method2 by what the
/// wallet holds (UIGachaLotteryButton.cs:124-149). The ladder above those two is read too: a progress
/// row prices one single from ProgressivePrice, and the daily row -- method 76 on the 27 special
/// banners -- halves the first single of the Beijing day. The server runs the same choice over the
/// same state, and a mismatch reads as a box 20067 charged in 游击士币 while the player held 额外招募券.
///
/// A pre-gacha box (10101-10105, mall_id 20102) never commits on the draw: cmd 1 returns a free
/// ten the client shows as dummy cards, and cmd 23 buys the last preview for the local perfect
/// price. The preview lives in the account save, so every page entry returns the same ten until
/// the player rerolls (request arg 5 retryPregacha) or pays it; only then is a new ten drawn.
/// A special-ticket draw is still refused as the wrong method: no shipped table or play record
/// says what a 介绍信 pull draws. The bonus payloads are real: slot 1 carries the official 3★ 任意人介绍信 (the price row's
/// limited_group_b), slot 2 the per-banner ten-pull gift from gacha-rules.json. An empty slot still
/// comes back as "", the shape HandleGacha accepts.
///
/// Every reply starts with the errno in int bucket 0, because OnClientCmdReceived returns without
/// completing the pending op unless it is zero (PlayerGacha.cs:1019-1030). The 3/12/25 replies set
/// element 1 to 1 as well: both JSON handlers append string bucket 0 to a fragment buffer and only
/// deserialize once that flag says this is the last piece (PlayerGacha.cs:1279-1297, 1487-1499).
/// </summary>
public sealed partial class GameSession
{
    /// <summary>GachaErrno, the vocabulary PlayerGacha branches its reply handlers on.</summary>
    private const int GachaNotInTime = 1;

    private const int GachaWrongMethod = 2;
    private const int GachaNotEnoughMoney = 3;
    private const int GachaRandomIdError = 4;
    private const int GachaNotGetAllRoles = 8;
    private const int GachaWithoutLastOne = 9;
    private const int GachaNumberError = 11;

    /// <summary>GachaErrno.RolesIsOverflow: the roster is past the 上限 the panels read MaxNumber for.</summary>
    private const int GachaRolesOverflow = 7;

    /// <summary>GachaDefine.TICKET_ITEM_ID: what a price_type of -2 spends, item 121 剧情支援券.</summary>
    private const int GachaTicketItemId = 121;

    /// <summary>「任意人的介绍信」: the 3★-letter the official ten-pull notices hand out.</summary>
    private const int AnybodyLetterItemId = 1000;

    private const uint RollReply = 2;
    private const uint HistoryReply = 4;
    private const uint LastOneReply = 8;
    private const uint DataReply = 13;
    private const uint DailyGachaReply = 15;
    private const uint ProgressGachaReply = 17;
    private const uint PayPregachaReply = 24;
    private const uint TimesRecordReply = 26;

    public IReadOnlyList<SyncChannels.Reply> HandleGachaRequest(RpcMessage rpc) =>
        HandleGachaRequest(rpc, DateTime.UtcNow);

    internal IReadOnlyList<SyncChannels.Reply> HandleGachaRequest(RpcMessage rpc, DateTime now) =>
        HandleGachaRequest(rpc, now, Random.Shared);

    internal IReadOnlyList<SyncChannels.Reply> HandleGachaRequest(RpcMessage rpc, DateTime now, Random rng)
    {
        lock (_progress)
        {
            var args = rpc.UintArgs(1);
            return rpc.Cmd() switch
            {
                1 => Roll(args, now, rng),
                3 => [GachaReply(HistoryReply, [0, 1], json: [GachaHistoryJson()])],
                5 => [GachaReply(6, [0, .. GachaTables.OpenBoxes(now, IsQuestCompleted)
                    .Where(id => !_progress.GachaPerfect.Contains(id))
                    .Select(id => (uint)id)])],
                7 => ClaimLastOne(ArgAt(args, 0), now),
                12 => [GachaReply(DataReply, [0, 1], json: [GachaDataJson(now)])],
                23 => PayPregacha(ArgAt(args, 0), now),
                25 => [GachaReply(TimesRecordReply, [0, 1], ["""{"times_record_list":{}}"""])],
                _ => [],
            };
        }
    }

    /// <summary>
    /// One roll: charge it, hand the roles over, then answer. The wallet is spent before the reply is
    /// built, but every gate that can refuse runs before the first mutation, so a refusal leaves the
    /// account exactly as it was.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> Roll(IReadOnlyList<uint> args, DateTime now, Random rng)
    {
        var boxId = ArgAt(args, 0);
        var methodType = (GachaTables.GachaMethodType)ArgAt(args, 1);
        var number = ArgAt(args, 2);
        var spTicket = ArgAt(args, 3);
        var retryPregacha = ArgAt(args, 5) != 0;

        // The button's own first gate, ahead of the box, the method and the price
        // (UIGachaLotteryButton.cs:638): once the roster is past its 上限 no character can land, so the
        // press turns into the expand confirm instead of a request. A sender that skipped that step gets
        // refused before anything is spent. 1.2.8 has no branch that reads errno 7, so it times the
        // pending op out rather than showing a message -- which is why the shipped client never sends it.
        if (_progress.IsRoleWarehouseOverflow)
            return [GachaRefuse(RollReply, GachaRolesOverflow)];

        // The panel closes itself on an expired list, but a tab opened before the window moved can still
        // send this. 1 is the errno the client answers with its 「已结束」 confirm and a button unlock.
        // The same answer covers a story-support box whose chapter is not complete: cmd 5 no longer
        // lists it, and a stale tab must not open it by id.
        if (GachaTables.BoxFor(boxId) is not { } box || !GachaTables.IsOpen(box, now) ||
            !GachaTables.IsUnlocked(box, IsQuestCompleted) ||
            _progress.GachaPerfect.Contains(boxId))
            return [GachaRefuse(RollReply, GachaNotInTime)];
        // Perfect recruitment never commits on the draw: the client shows a dummy ten, may reroll
        // it, and only cmd 23 buys it. Show the saved preview again on this page entry; draw a new
        // one only for the client's 重新招募 flag.
        if (box.pregacha_version != 0)
        {
            if (spTicket != 0) return [GachaRefuse(RollReply, GachaWrongMethod)];
            return RollPregacha(box, retryPregacha, rng);
        }
        if (spTicket != 0)
            return [GachaRefuse(RollReply, GachaWrongMethod)];
        if (GachaMethod(box, methodType, now) is not { } method)
            return [GachaRefuse(RollReply, GachaWrongMethod)];
        if (GachaPrice(box, method, methodType, number) is not (var price, var pulls))
            return [GachaRefuse(RollReply, GachaNumberError)];

        // A collect-them-all bag can only be asked for what it still holds. The button clamps a fast box
        // to that itself, so a request past box_limited - pulls is not the client's own arithmetic.
        var pullsTaken = _progress.GachaPulls.GetValueOrDefault(boxId);
        if (box.IsLimited && pullsTaken + pulls > box.box_limited)
            return [GachaRefuse(RollReply, GachaNumberError)];

        Dictionary<int, int> taken =
            _progress.GachaHistory.TryGetValue(boxId, out var ledger) ? ledger : [];
        if (GachaRoll.DrawPulls(box, pulls, taken, rng, IsQuestCompleted) is not { } drawn)
            return [GachaRefuse(RollReply, GachaRandomIdError)];
        if (GachaWallet(method.price_type) < price)
            return [GachaRefuse(RollReply, GachaNotEnoughMoney)];

        PayGacha(method.price_type, price);
        var replies = new List<SyncChannels.Reply>();
        var pids = new List<int>(drawn.Count);
        foreach (var pull in drawn)
        {
            // HandleGacha leaves a probability box out of AddHistory, so the ledger the 角色一览 page
            // turns into 残り N only ever holds bagged boxes.
            if (!box.IsProbability) RecordGachaRole(boxId, pull.RoleId);
            _progress.GachaEver.Add(pull.RoleId);
            // 每周成就 9220/9221/9222: each drawn role counts by rarity / as a 咪西.
            CreditGachaPull(pull.RoleId);
            // The result page resolves strargs[0] through PlayerRole.GetRole, which is keyed by
            // instance uid. With a design already in the bag AddRole hands out a synthetic pid, so
            // sending pull.RoleId here would make the page open the old high-rarity copy instead
            // (the six-star Lloyd report).
            var pid = GrantRole(pull.RoleId, 1, replies);
            pids.Add(pid == 0 ? pull.RoleId : pid);
        }
        if (box.IsLimited) _progress.GachaPulls[boxId] = pullsTaken + drawn.Count;

        // The daily half-price is a server decision (the request has no daily flag). Once it has
        // paid, cmd 15 tells the client's GachaData that this box's daily button is spent; the
        // next single falls through to the normal row.
        if (box.daily_gacha_method != 0 && method.id == box.daily_gacha_method)
        {
            _progress.GachaDaily[boxId] = BeijingDay(now);
            replies.Add(GachaReply(DailyGachaReply, [0, (uint)boxId]));
        }

        // The progress ladder's next number travels on cmd 17; without it the panel keeps printing
        // the first cell while the server has already moved to the second.
        if (box.progress_price != 0 && methodType == GachaTables.GachaMethodType.A && pulls == 1)
        {
            var times = _progress.GachaProgress.GetValueOrDefault(boxId, 1) + 1;
            _progress.GachaProgress[boxId] = times;
            replies.Add(GachaReply(ProgressGachaReply, [0, (uint)boxId, (uint)times]));
        }

        // The official ten-pull notices hand one 任意人介绍信 per 3★ drawn on the BC/券 tens; the
        // price row's limited_group_b is the flag the client never reads. The letter is granted as
        // an item and echoed in GachaGift slot 1, which is what PanelGacha's role-bonus log shows.
        var roleBonus = new GachaRules.Gift();
        if (GachaRules.ThreeStarLetterFor(box.id, method, pulls))
        {
            var letters = drawn.Count(pull => pull.Rarity == 3);
            if (letters > 0)
            {
                roleBonus.Item[AnybodyLetterItemId] = letters;
                AddItem(AnybodyLetterItemId, letters);
            }
        }

        // The per-banner ten-pull gift (「十连抽送…介绍信*20」, 纪念币*10, ...) has no row in the
        // shipped tables; gacha-rules.json carries the notices' data and slot 2 is its display.
        var batchBonus = pulls == 10 ? GachaRules.BatchBonusFor(box.id) : null;
        if (batchBonus is not null && !batchBonus.IsEmpty)
        {
            foreach (var (id, amount) in batchBonus.Item)
                if (amount > 0) AddItem(id, amount);
            foreach (var (id, amount) in batchBonus.Currency)
            {
                if (amount <= 0) continue;
                AddCurrency(id, amount);
                replies.Add(CurrencyReply(id));
            }
            foreach (var (id, amount) in batchBonus.Role)
                if (amount > 0) GrantRole(id, amount, replies);
        }

        // The draw is the goal of the 支援 hint, and the client never reports it back; settling it
        // here is what frees the result screen (see CompleteGachaTutorial). The formation guide is
        // left for the result screen's own close, the 编成 panel report or the next login: while
        // 9010 is pending its 90101 whitelist is the only entry in GlobalTutorialCtrl.Clickable, and
        // panel_charinfo -- the page the result screen opens for the new role -- carries no
        // TriggerTutorialCheck at all, so its 确认 would go unclickable and the player could not
        // leave that page.
        replies.AddRange(CompleteGachaTutorial());
        // The recruit result guide rides the same roll: 9005 pending lights the gacha 返回 hand
        // (90051) on the result page and again on the book page. It stays pending until the hall
        // closes, when StartGuideAfterGachaPanel ends it and opens the formation guide.
        replies.AddRange(StartRecruitGuide());

        // The spend has to reach the client whatever the roll granted: GrantRole pushes a backpack only
        // for a character it actually created, and a duplicate hands over nothing.
        replies.Add(BackpackReply());
        if (method.price_type == -1) replies.Add(CurrencyReply(1));
        replies.Add(GachaReply(RollReply, [0, 0, .. drawn.Select(pull => (uint)pull.RoleId)],
            json:
            [
                JsonSerializer.Serialize(pids.Select(pid => pid.ToString()).ToArray()),
                roleBonus.IsEmpty ? "" : JsonSerializer.Serialize(roleBonus),
                batchBonus is { IsEmpty: false } ? JsonSerializer.Serialize(batchBonus) : "",
            ]));
        return replies;
    }

    /// <summary>
    /// The free preview of a perfect recruitment: ten roles, no charge, no ledger, no 561. The
    /// client's UIRecruit page turns the ids into dummy cards and lets the player reroll; the last
    /// preview is what <see cref="PayPregacha"/> buys. Entering the page again (retryPregacha false)
    /// replays the saved ten, so the player can still pay it after a relogin or restart.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> RollPregacha(
        GachaTables.Box box, bool retryPregacha, Random rng)
    {
        if (!retryPregacha && _progress.GachaPreview.TryGetValue(box.id, out var saved) &&
            saved.Count > 0)
            return [PregachaReply(saved)];
        if (GachaRoll.DrawPulls(box, 10, new Dictionary<int, int>(), rng, IsQuestCompleted) is not { } drawn)
            return [GachaRefuse(RollReply, GachaRandomIdError)];
        var roles = drawn.Select(pull => pull.RoleId).ToList();
        _progress.GachaPreview[box.id] = roles;
        return [PregachaReply(roles)];
    }

    private static SyncChannels.Reply PregachaReply(IReadOnlyList<int> roles) =>
        GachaReply(RollReply, [0, 0, .. roles.Select(roleId => (uint)roleId)],
            json:
            [
                JsonSerializer.Serialize(roles.Select(roleId => roleId.ToString()).ToArray()),
                "",
                "",
            ]);

    /// <summary>
    /// cmd 23: buy the last perfect-ten preview. The official CN route spends a 完美招募十连券
    /// bought for 98 RMB; the local rule charges 1960 游击士币 instead (gacha-rules.json), then
    /// grants the stored ten and marks the box spent. The reply's first int is the errno and the
    /// second the mall id the client's UIRecruit page expects.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> PayPregacha(int boxId, DateTime now)
    {
        if (GachaTables.BoxFor(boxId) is not { } box || box.pregacha_version == 0 ||
            !GachaTables.IsOpen(box, now) || !GachaTables.IsUnlocked(box, IsQuestCompleted))
            return [PayPregachaRefuse(GachaNotInTime, boxId)];
        if (_progress.GachaPerfect.Contains(boxId))
            return [PayPregachaRefuse(GachaWrongMethod, boxId)];
        if (!_progress.GachaPreview.TryGetValue(boxId, out var roles) || roles.Count == 0)
            return [PayPregachaRefuse(GachaWrongMethod, boxId)];

        var price = GachaRules.PerfectPriceFor(boxId);
        var method = GachaTables.MethodFor(box.gacha_method);
        if (price is null && method is null)
            return [PayPregachaRefuse(GachaWrongMethod, boxId)];
        var currency = price?.Currency ?? method!.price_type;
        var amount = price?.Amount ?? method!.price_b;
        if (amount <= 0 || GachaWallet(currency) < amount)
            return [PayPregachaRefuse(GachaNotEnoughMoney, boxId)];

        PayGacha(currency, amount);
        var replies = new List<SyncChannels.Reply>();
        foreach (var roleId in roles)
        {
            _progress.GachaEver.Add(roleId);
            CreditGachaPull(roleId);
            GrantRole(roleId, 1, replies);
        }
        _progress.GachaPerfect.Add(boxId);
        _progress.GachaPreview.Remove(boxId);
        replies.Add(BackpackReply());
        if (currency == -1) replies.Add(CurrencyReply(1));
        replies.Add(GachaReply(PayPregachaReply, [0, (uint)box.mall_id]));
        return replies;
    }

    private SyncChannels.Reply PayPregachaRefuse(int errno, int boxId) =>
        GachaReply(PayPregachaReply, [(uint)errno, (uint)(GachaTables.BoxFor(boxId)?.mall_id ?? 0)]);

    /// <summary>
    /// The 「最后一抽奖励」 the 支援 book asks for once a bag is empty. cmd 7 is a claim, not a query:
    /// HandleLastOne adds the pull to the box's counter, so the server has to hand the role over and
    /// count it in the same breath, and refuse once there is nothing left to claim. The pity role is not
    /// in the box's pools, so it is not recorded in the bag's ledger either -- the client's AddHistory
    /// never sees this path.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ClaimLastOne(int boxId, DateTime now)
    {
        // Only a bagged box makes this a one-shot claim: the pull counter is what says it already
        // happened, and a probability box has no counter to grow.
        if (GachaTables.BoxFor(boxId) is not { } box || box.last_one == 0 || !box.IsLimited)
            return [GachaRefuse(LastOneReply, GachaWithoutLastOne)];
        // A replay phase that has ended must not leave a stale tab able to claim the pity role.
        if (!GachaTables.IsOpen(box, now) || !GachaTables.IsUnlocked(box, IsQuestCompleted))
            return [GachaRefuse(LastOneReply, GachaNotInTime)];

        var pulls = _progress.GachaPulls.GetValueOrDefault(boxId);
        if (pulls < box.box_limited) return [GachaRefuse(LastOneReply, GachaNotGetAllRoles)];
        if (pulls > box.box_limited) return [GachaRefuse(LastOneReply, GachaWithoutLastOne)];

        var replies = new List<SyncChannels.Reply>();
        _progress.GachaPulls[boxId] = pulls + 1;
        GrantRole(box.last_one, 1, replies);
        // The last-one claim opens the same result screen a roll does, so it settles the draw hint
        // the same way (see CompleteGachaTutorial); the formation guide waits for the result screen
        // to close.
        replies.AddRange(CompleteGachaTutorial());
        // The last-one claim opens the same result page, so the 9005 返回 hand rides it too.
        replies.AddRange(StartRecruitGuide());
        replies.Add(BackpackReply());
        replies.Add(GachaReply(LastOneReply, [0, 0, (uint)box.last_one]));
        return replies;
    }

    /// <summary>
    /// Which price row a press reads its cost from. The request carries the button's A/B, never the row,
    /// so this is the client's own ladder: gacha_method2 once the wallet can pay it, gacha_method
    /// otherwise (UIGachaLotteryButton.cs:124-149). Box 20067 is the only live box with both.
    /// </summary>
    private GachaTables.Method? GachaMethod(
        GachaTables.Box box, GachaTables.GachaMethodType type, DateTime now)
    {
        // UIGachaLotteryButton.UpdateLotteryButton's order: progress ladder first, then the daily
        // half-price row, then method2, then method1. The daily row is only usable while the
        // account has not taken it today and the wallet can pay its own price; otherwise the
        // button falls through to the same normal row.
        if (box.progress_price == 0 && box.daily_gacha_method != 0 &&
            !DailyUsed(box.id, now) &&
            GachaTables.MethodFor(box.daily_gacha_method) is { } daily &&
            (type == GachaTables.GachaMethodType.A ? daily.number_a : daily.number_b) > 0 &&
            GachaWallet(daily.price_type) >= daily.For(type).Price)
            return daily;
        if (GachaTables.MethodFor(box.gacha_method2) is { } second &&
            GachaWallet(second.price_type) >= GachaButtonPrice(box, second, type))
            return second;
        return GachaTables.MethodFor(box.gacha_method);
    }

    /// <summary>The client's daily reset is the local (Beijing) calendar day, not the UTC tick.</summary>
    private bool DailyUsed(int boxId, DateTime now) =>
        _progress.GachaDaily.TryGetValue(boxId, out var day) && day == BeijingDay(now);

    private static int BeijingDay(DateTime now) =>
        int.Parse(now.AddHours(8).ToString("yyyyMMdd"), CultureInfo.InvariantCulture);

    /// <summary>
    /// What the button thinks the press costs, which is what decides its row. A fast box's ten is
    /// priced as two singles there even though it sends number_b and pays price_b
    /// (UIGachaLotteryButton.cs:238-252).
    /// </summary>
    private static int GachaButtonPrice(
        GachaTables.Box box, GachaTables.Method method, GachaTables.GachaMethodType type) =>
        box.IsFast && type == GachaTables.GachaMethodType.B ? method.price_a * 2 : method.For(type).Price;

    /// <summary>
    /// The count a request may buy and what it costs, or null when the request is not a count that
    /// button can send. The request's count field belongs to the fast box's partial press only:
    /// SendGachaReq's `number` parameter defaults to 1 and every method-B call site omits it
    /// (UIGachaLotteryButton.cs:785/812/830/839), so a ten is the row's own number_b, not the int
    /// the request carries. Reading the field for B made every ten-pull answer GachaNumberError 11
    /// (the live 米拉招募券 report). Method A is the row's number_a, or on a fast box a multiple of
    /// price_a for the clamped count the button passes as `number` (UIGachaLotteryButton.cs:780-844).
    /// </summary>
    private (int Price, int Pulls)? GachaPrice(
        GachaTables.Box box, GachaTables.Method method, GachaTables.GachaMethodType type, int number)
    {
        // A progress ladder prices one single at a time. The client prints
        // ProgressivePrice[n][progress_price-1] for the account's current n, so the server must
        // charge the same cell before incrementing n; a zero cell keeps the row's flat price.
        if (box.progress_price != 0 && type == GachaTables.GachaMethodType.A && number == 1)
        {
            var times = _progress.GachaProgress.GetValueOrDefault(box.id, 1);
            var ladder = GachaTables.ProgressivePriceOf(box, times);
            if (ladder > 0) return (ladder, 1);
        }

        return type switch
        {
            GachaTables.GachaMethodType.A when number == method.number_a && method.number_a > 0
                => (method.price_a, number),
            GachaTables.GachaMethodType.A when box.IsFast && method.number_a > 0
                                               && number % method.number_a == 0
                => (method.price_a * (number / method.number_a), number),
            GachaTables.GachaMethodType.B when method.number_b > 0
                => (method.price_b, method.number_b),
            _ => null,
        };
    }

    /// <summary>
    /// The wallet a price_type reads. -1 is 游击士币 and every live box otherwise spends a ticket item
    /// from the backpack, which is what work/export_gacha.py asserts; -3..-6 appear on no live row.
    /// </summary>
    private int GachaWallet(int priceType) => priceType switch
    {
        -1 => _progress.Cash,
        -2 => _progress.Items.GetValueOrDefault(GachaTicketItemId),
        _ => _progress.Items.GetValueOrDefault(priceType),
    };

    private void PayGacha(int priceType, int price)
    {
        if (priceType == -1) AddCurrency(1, -price);
        else AddItem(priceType == -2 ? GachaTicketItemId : priceType, -price);
    }

    private void RecordGachaRole(int boxId, int roleId)
    {
        if (!_progress.GachaHistory.TryGetValue(boxId, out var ledger))
            _progress.GachaHistory[boxId] = ledger = [];
        ledger.TryGetValue(roleId, out var taken);
        ledger[roleId] = taken + 1;
    }

    /// <summary>
    /// The roll history in the client's own DTO: box_id to gacha_id to role_id, the pool row it names a
    /// role by and the amounts summed into _gachaRoleHistory. HandleGachaHistory rebuilds both that map
    /// and the per-rarity totals from it, so 残り N on the 角色一览 page is this payload's arithmetic.
    /// </summary>
    private string GachaHistoryJson()
    {
        var boxes = new Dictionary<int, object>();
        foreach (var (boxId, ledger) in _progress.GachaHistory.OrderBy(pair => pair.Key))
        {
            if (ledger.Count == 0 || GachaTables.BoxFor(boxId) is not { } box) continue;
            var pools = PoolIdsOf(box, IsQuestCompleted);
            boxes[boxId] = new
            {
                gacha_id = ledger
                    .GroupBy(role => pools.GetValueOrDefault(role.Key))
                    .OrderBy(group => group.Key)
                    .ToDictionary(
                        group => group.Key,
                        group => (object)new
                        {
                            total = group.Sum(role => role.Value),
                            role_id = group.OrderBy(role => role.Key).ToDictionary(
                                role => role.Key,
                                role => (object)new { role_id = role.Key, amount = role.Value }),
                        }),
            };
        }
        return JsonSerializer.Serialize(new { box_id = boxes });
    }

    /// <summary>
    /// The account's counters: the roles ever drawn, which is what drops the NEW badge, and the pulls
    /// per box. box_limited is the load-bearing one -- IsLimitedBoxFull reads it to grey a button out and
    /// PanelGacha.SetBookIntroData drops a finished box from the book with it (PlayerGacha.cs:717-732,
    /// PanelGacha.cs:347-356), so the pity claim only settles once this map counts that pull. The daily
    /// flags and the progress ladder are the two the server now moves: cmd 15 marks a box's half-price
    /// single spent for the Beijing day, and cmd 17 carries the next ladder number, so a relogin reads
    /// the same state instead of replaying the first price.
    /// </summary>
    private string GachaDataJson(DateTime now) => JsonSerializer.Serialize(new
    {
        unlock = Array.Empty<int>(),
        ever = _progress.GachaEver.Order().ToArray(),
        box_limited = _progress.GachaPulls,
        unlock_box = Array.Empty<int>(),
        daily_gacha = _progress.GachaDaily.Where(pair => pair.Value == BeijingDay(now))
            .OrderBy(pair => pair.Key).Select(pair => pair.Key).ToArray(),
        progress_times = _progress.GachaProgress,
    });

    /// <summary>The pool row each role of one box belongs to, the key the history DTO lists it under.</summary>
    private static Dictionary<int, int> PoolIdsOf(GachaTables.Box box, Func<int, bool> questCompleted)
    {
        var byRole = new Dictionary<int, int>();
        foreach (var rarity in GachaTables.RaritiesOf(box))
            foreach (var role in GachaTables.RolesOf(box, rarity, questCompleted))
                byRole[role.roleId] = role.gachaId;
        return byRole;
    }

    private static int ArgAt(IReadOnlyList<uint> args, int index) =>
        index < args.Count ? (int)args[index] : 0;

    /// <summary>
    /// Every gacha frame carries the request's id: the rpc layer resolves the pending op with it, and a
    /// reply without one leaves the panel waiting -- the same reason the backpack and 工房 replies echo.
    /// </summary>
    private static SyncChannels.Reply GachaReply(uint cmd, uint[] intArgs, string[]? json = null) => new(
        RpcChannels.S2C_PlayerGacha, cmd, intArgs, Json: json, EchoId: true);

    /// <summary>
    /// A refusal: the errno alone, no strings. The client logs it, shows its own confirm message for the
    /// roll, and unlocks the button -- and on the read frames it drops the payload without touching the
    /// state the panel already had.
    /// </summary>
    private static SyncChannels.Reply GachaRefuse(uint cmd, int errno) =>
        GachaReply(cmd, [0, (uint)errno], []);
}

using System.Globalization;
using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The recruitment boxes, their pools and their price rows, read out of work/export_gacha.py's export.
///
/// The panel renders the box art, the title, the odds and the prices from its own copy of the same
/// design table, so what the server owes is what the client cannot invent: which boxes are open right
/// now, which role each one guarantees, what a pull costs, and which roles a roll may hand out. Those
/// have to be derived from the rows rather than typed in: PanelGacha closes itself when the id list
/// comes back empty (PanelGacha.cs:989-993), UISupportBookIntro only asks for the pity role when the
/// row names a non-zero one (UISupportBookIntro.cs:681-687), and a roll that priced itself off a
/// hard-coded number would charge a currency the footage never showed.
///
/// The window is the client's own arithmetic, mirrored rather than reinvented:
/// R_DesignGachaBoxRow.ToUtcDate parses yyyyMMddHHmm and subtracts the row's date_tz hours
/// (R_DesignGachaBoxRow.cs:313-318), and PlayerGacha.IsInDuration then compares that against
/// DateTime.UtcNow with both ends inclusive (PlayerGacha.cs:231-247). Unlike the free-AP windows, this
/// one is *not* ServerClock's Beijing frame -- the client reads true UTC here.
///
/// A box whose group has no pool rows is not offered: the id would open a tab that can only draw an
/// empty gacha, which is what the expired 2019-2020 activity boxes are.
/// </summary>
public static class GachaTables
{
    public sealed class Box
    {
        public int id { get; init; }
        public int order { get; init; }
        public int gacha_type { get; init; }
        public int gacha_group_id { get; init; }
        public int gacha_method { get; init; }
        public int gacha_method2 { get; init; }
        public int daily_gacha_method { get; init; }
        public int progress_price { get; init; }
        public int mall_id { get; init; }
        public int fast_gacha { get; init; }
        public int pregacha_version { get; init; }
        public int box_type { get; init; }
        public int box_limited { get; init; }

        /// <summary>The role the box hands over once its limited counter fills up; 0 names none.</summary>
        public int last_one { get; init; }
        /// <summary>
        /// The chapter-final quest a story-support box waits for; 0 opens with the window alone.
        /// Derived from the box's unlock_notify trigger, which the panel never reads: the client
        /// draws every id cmd 5 returns, so the gate is the server's.
        /// </summary>
        public int unlock_quest { get; init; }
        public int date_tz { get; init; }
        public string start_time { get; init; } = "";
        public string end_time { get; init; } = "";

        /// <summary>The three 介绍信 items a special-ticket draw may be paid in, keyed 4★/5★/6★.</summary>
        public int[] sp_ticket { get; init; } = [];

        /// <summary>
        /// Odds per rarity: column r-1 is rarity r, the order R_DesignGachaBoxRow parses them in
        /// (_n_ratio, _hn_ratio, _r_ratio, _sr_ratio, _ssr_ratio, _ur_ratio, _le_ratio). The export
        /// asserts the non-zero columns are exactly the rarities the box's pools carry, so this vector
        /// is what the panel prints and what the roll has to honour.
        /// </summary>
        public int[] rarity_ratio { get; init; } = [];

        /// <summary>The role the box hands over once its limited counter fills up; 0 names none.</summary>
        public DateTime UtcStart => Shift(start_time, date_tz);
        public DateTime UtcEnd => Shift(end_time, date_tz);

        /// <summary>PlayerGacha.IsProbabilityBox: a repeatable box whose rolls leave no history.</summary>
        public bool IsProbability => box_type == 1;

        /// <summary>PlayerGacha.IsLimitedBox: a collect-them-all bag, capped per role and per pull.</summary>
        public bool IsLimited => box_limited > 0;

        public bool IsOpenAt(DateTime now) => now >= UtcStart && now <= UtcEnd;

        /// <summary>What UIGachaLotteryButton.Gacha() asks PlayerGacha.IsFastGacha before it sends a count.</summary>
        public bool IsFast => fast_gacha == 1;

        /// <summary>SetRarityRatio divides these seven columns by their own total, so the total is the denominator.</summary>
        public int RarityRatioTotal => rarity_ratio.Sum();

        public int RarityRatioOf(int rarity) =>
            rarity is >= 1 and <= 7 ? rarity_ratio[rarity - 1] : 0;

        private static DateTime Shift(string value, int tz) =>
            DateTime.ParseExact(value, "yyyyMMddHHmm", CultureInfo.InvariantCulture).AddHours(-tz);
    }

    /// <summary>
    /// One price row. <see cref="price_type"/> is the same switch the client's own wallet read uses:
    /// -1 游击士币, -2 the ticket item 121, any other value an item id in the backpack
    /// (PlayerGacha.cs:422-434). limited_group_a/b have no reader in the shipped client at all.
    /// </summary>
    public sealed class Method
    {
        public int id { get; init; }
        public int price_type { get; init; }
        public int price_a { get; init; }
        public int number_a { get; init; }
        public int price_b { get; init; }
        public int number_b { get; init; }

        /// <summary>
        /// R_DesignGachaMethodRow's limited-group pair. The client has no reader for either column;
        /// the official server reads them as the ten-pull bonus flag. Every BC/券 ten (methods 20,
        /// 186, 70BOX/90BOX) carries B=1, while the 签筒 (75), story (11), general (32) and
        /// 游击士招募券 (26) rows carry 0 -- the same split the official notices describe as
        /// 「获得3星角色时会给予任意人介绍信」.
        /// </summary>
        public int limited_group_a { get; init; }
        public int limited_group_b { get; init; }

        public (int Price, int Number) For(GachaMethodType type) => type switch
        {
            GachaMethodType.A => (price_a, number_a),
            GachaMethodType.B => (price_b, number_b),
            _ => (0, 0),
        };
    }

    public enum GachaMethodType
    {
        A = 1,
        B = 2,
    }

    /// <summary>
    /// One role a box may hand out, merged the way Game.Gacha.GachaData merges its pools.
    /// <paramref name="gachaId"/> is the pool row the client would name it by, which its roll-history
    /// DTO keys its lists with; a role in two pools of one group takes the lower row, the same answer
    /// PlayerGacha.GetGachaIdByRoleId gives.
    /// </summary>
    public sealed record Role(int roleId, int ratio, int copies, int gachaId, int Rarity);

    private sealed class Pool
    {
        public int id { get; init; }
        public int gacha_group_id { get; init; }
        public int gacha_rarity { get; init; }
        public int[] role { get; init; } = [];
        public int[] role_ratio { get; init; } = [];
        public int[] role_number { get; init; } = [];

        /// <summary>
        /// A pool row can wait for a chapter-final quest like a box: the permanent story-support
        /// box 20 carries two rows (2005/2006) with gacha_locked=1 and unlock_notify 910206/910307.
        /// The export turns that trigger into unlock_quest (0 for every other row).
        /// </summary>
        public int gacha_locked { get; init; }
        public int unlock_notify { get; init; }
        public int unlock_quest { get; init; }

        /// <summary>
        /// The ten-pull floor section. The client ignores both columns; the official server redraws
        /// the last pull from the rows marked here when the first nine carry no 4★. The export proves
        /// the pair is set only on 4★/5★ rows and only for probability boxes; the 70BOX/90BOX/签筒,
        /// story and general groups carry neither.
        /// </summary>
        public int limited_section_check { get; init; }
        public int limited_section_regacha { get; init; }
        public int jackpot_effect { get; init; }
    }

    /// <summary>
    /// One row of progressive_price: <c>gacha[slot-1]</c> is the price a single pull pays when the
    /// box's <c>progress_price</c> names that slot and the account is on this row's pull number.
    /// The client's R_DesignProgressivePriceForm reads exactly this pair and falls back through
    /// <c>lastGacha</c> when a cell is -1 or 0.
    /// </summary>
    public sealed class ProgressivePrice
    {
        public int id { get; init; }
        public int[] gacha { get; init; } = [];
    }

    private sealed class Document
    {
        public Dictionary<int, Box> boxes { get; init; } = [];
        public Dictionary<int, Pool> pools { get; init; } = [];
        public Dictionary<int, Method> methods { get; init; } = [];

        [System.Text.Json.Serialization.JsonPropertyName("progressive_prices")]
        public Dictionary<int, ProgressivePrice> progressive_prices { get; init; } = [];
    }

    private static readonly Document Files = Load();

    private static readonly HashSet<int> StaffedGroups =
        [.. Files.pools.Values.Select(pool => pool.gacha_group_id)];

    /// <summary>Pools keyed by the rarity column R_DesignGachaForm groups its rows under.</summary>
    private static readonly Dictionary<int, Dictionary<int, List<Pool>>> ByGroupRarity = GroupPools();

    /// <summary>
    /// The boxes to offer at this instant, ordered by (order, id) -- the same key the client sorts its
    /// tabs with (PlayerGacha.cs:1427-1439), so the reply arrives in the order the panel would rebuild.
    /// A story-support box also waits for its chapter's final quest; the client's own IsBoxLock only
    /// understands the unlockNotify == 1 flag, which none of the CN chapter rows set.
    /// </summary>
    public static IReadOnlyList<int> OpenBoxes(DateTime now, Func<int, bool> questCompleted) =>
        OpenBoxes(now, questCompleted, GachaSchedule.Current);

    /// <summary>
    /// The same live list, optionally against a schedule. A replay phase names the boxes that were
    /// open at that instant; each one still has to be staffed, unlocked and inside its own row
    /// window at the phase's virtual time, so a phase edge never stretches a banner past its end.
    /// </summary>
    public static IReadOnlyList<int> OpenBoxes(
        DateTime now, Func<int, bool> questCompleted, GachaSchedule schedule)
    {
        if (schedule.Enabled)
        {
            if (schedule.ActivePhase(now) is not { } phase) return [];
            var virtualNow = schedule.ScheduleNow(now);
            return phase.Boxes
                .Select(BoxFor)
                .Where(box => box is not null &&
                              (phase.Force || box.IsOpenAt(virtualNow)) &&
                              StaffedGroups.Contains(box.gacha_group_id) &&
                              IsUnlocked(box, questCompleted))
                .OrderBy(box => box!.order).ThenBy(box => box!.id)
                .Select(box => box!.id).ToArray();
        }

        return Files.boxes.Values
            .Where(box => box.IsOpenAt(now) && StaffedGroups.Contains(box.gacha_group_id) &&
                          IsUnlocked(box, questCompleted))
            .OrderBy(box => box.order).ThenBy(box => box.id)
            .Select(box => box.id).ToArray();
    }

    /// <summary>
    /// Whether a roll may open this box now: its own window in the real-time mode, or the active
    /// phase's virtual window in replay mode. Roll and the open list must answer this together, or
    /// a stale tab would still be refused while cmd 5 lists it.
    /// </summary>
    public static bool IsOpen(Box box, DateTime now) => IsOpen(box, now, GachaSchedule.Current);

    public static bool IsOpen(Box box, DateTime now, GachaSchedule schedule)
    {
        if (!schedule.Enabled) return box.IsOpenAt(now);
        if (schedule.ActivePhase(now) is not { } phase || !phase.Boxes.Contains(box.id)) return false;
        return phase.Force || box.IsOpenAt(schedule.ScheduleNow(now));
    }

    /// <summary>Whether a box's story gate is open; a box with no gate is open with its window.</summary>
    public static bool IsUnlocked(Box box, Func<int, bool> questCompleted) =>
        box.unlock_quest == 0 || questCompleted(box.unlock_quest);

    public static IReadOnlyList<Box> Boxes { get; } =
        Files.boxes.Values.OrderBy(box => box.id).ToArray();

    public static Box? BoxFor(int boxId) => Files.boxes.GetValueOrDefault(boxId);

    public static Method? MethodFor(int methodId) => Files.methods.GetValueOrDefault(methodId);

    /// <summary>
    /// The single-pull price a progress box pays on its <paramref name="times"/>-th pull. The rows
    /// are 1-based and the client walks down to the previous positive cell when the named row is
    /// -1/0 (R_DesignProgressivePriceForm.GetGachaPrice + SetGachaLast); no row means 0 and the
    /// caller keeps the flat method price.
    /// </summary>
    public static int ProgressivePriceOf(Box box, int times)
    {
        if (box.progress_price is < 1 or > 5) return 0;
        var slot = box.progress_price - 1;
        for (var row = Math.Max(1, times); row >= 1; row--)
        {
            if (!Files.progressive_prices.TryGetValue(row, out var price)) continue;
            if (slot < price.gacha.Length && price.gacha[slot] > 0) return price.gacha[slot];
        }
        return 0;
    }

    /// <summary>The pity role a box promises; 0 when the row names none.</summary>
    public static int LastOneOf(int boxId) => BoxFor(boxId)?.last_one ?? 0;

    /// <summary>
    /// A locked pool row returns only when the quest its trigger names is completed; a null
    /// predicate means no quest is completed (the fresh-account view), never "ignore the lock".
    /// </summary>
    private static bool PoolUnlocked(Pool pool, Func<int, bool>? questCompleted) =>
        pool.unlock_quest == 0 || (questCompleted?.Invoke(pool.unlock_quest) ?? false);

    /// <summary>
    /// The roles one rarity of one box can hand out, with their weights summed across the pools that
    /// share the rarity and their copy counts likewise -- GachaData.AddGachaRoles is what the client
    /// builds from the same rows to print its 角色一览 odds, and GetBoxRoleProbability divides a
    /// role's merged weight by the rarity's merged total (PlayerGacha.cs:765-780).
    /// </summary>
    public static IReadOnlyList<Role> RolesOf(Box box, int rarity, Func<int, bool>? questCompleted = null)
    {
        if (!ByGroupRarity.TryGetValue(box.gacha_group_id, out var byRarity) ||
            !byRarity.TryGetValue(rarity, out var pools))
            return [];

        var merged = new Dictionary<int, (int Ratio, int Copies, int GachaId)>();
        foreach (var pool in pools)
        {
            if (!PoolUnlocked(pool, questCompleted)) continue;
            for (var slot = 0; slot < pool.role.Length; slot++)
            {
                var roleId = pool.role[slot];
                var ratio = slot < pool.role_ratio.Length ? pool.role_ratio[slot] : 0;
                if (roleId == 0 || ratio == 0) continue;
                var copies = slot < pool.role_number.Length ? pool.role_number[slot] : 0;
                merged.TryGetValue(roleId, out var current);
                merged[roleId] = (
                    current.Ratio + ratio,
                    current.Copies + copies,
                    current.GachaId == 0 ? pool.id : Math.Min(current.GachaId, pool.id));
            }
        }
        return merged.OrderBy(pair => pair.Key)
            .Select(pair => new Role(pair.Key, pair.Value.Ratio, pair.Value.Copies, pair.Value.GachaId,
                rarity))
            .ToArray();
    }

    /// <summary>
    /// The roles a ten-pull may redraw from when its first nine carry no 4★. Only the pool rows whose
    /// <c>limited_section_regacha</c> is set take part; the export keeps the CNAN overlay's 4★ row for
    /// every weekly 特别招募 and the 4★/5★ rows of the fixed/perfect pools. An empty list means the
    /// box has no floor, which is the 70BOX/90BOX/签筒/story/general case.
    /// </summary>
    public static IReadOnlyList<Role> GuaranteeRolesOf(Box box, Func<int, bool>? questCompleted = null)
    {
        if (!ByGroupRarity.TryGetValue(box.gacha_group_id, out var byRarity)) return [];

        var merged = new Dictionary<(int RoleId, int Rarity), (int Ratio, int Copies, int GachaId)>();
        foreach (var (rarity, pools) in byRarity)
        {
            foreach (var pool in pools.Where(pool =>
                         pool.limited_section_regacha != 0 && PoolUnlocked(pool, questCompleted)))
            {
                for (var slot = 0; slot < pool.role.Length; slot++)
                {
                    var roleId = pool.role[slot];
                    var ratio = slot < pool.role_ratio.Length ? pool.role_ratio[slot] : 0;
                    if (roleId == 0 || ratio == 0) continue;
                    var copies = slot < pool.role_number.Length ? pool.role_number[slot] : 0;
                    var key = (roleId, rarity);
                    merged.TryGetValue(key, out var current);
                    merged[key] = (
                        current.Ratio + ratio,
                        current.Copies + copies,
                        current.GachaId == 0 ? pool.id : Math.Min(current.GachaId, pool.id));
                }
            }
        }
        return merged.OrderBy(pair => pair.Key.RoleId).ThenBy(pair => pair.Key.Rarity)
            .Select(pair => new Role(pair.Key.RoleId, pair.Value.Ratio, pair.Value.Copies,
                pair.Value.GachaId, pair.Key.Rarity))
            .ToArray();
    }

    /// <summary>Whether a ten on this box has the official 4★ floor; the section is the proof.</summary>
    public static bool HasFourStarFloor(Box box, Func<int, bool>? questCompleted = null) =>
        GuaranteeRolesOf(box, questCompleted).Count > 0;

    /// <summary>The rarities a box actually holds pools for, in ascending order.</summary>
    public static IReadOnlyList<int> RaritiesOf(Box box) =>
        ByGroupRarity.TryGetValue(box.gacha_group_id, out var byRarity)
            ? byRarity.Keys.OrderBy(rarity => rarity).ToArray()
            : [];

    private static Dictionary<int, Dictionary<int, List<Pool>>> GroupPools()
    {
        var grouped = new Dictionary<int, Dictionary<int, List<Pool>>>();
        foreach (var pool in Files.pools.Values)
        {
            if (!grouped.TryGetValue(pool.gacha_group_id, out var byRarity))
                grouped[pool.gacha_group_id] = byRarity = new Dictionary<int, List<Pool>>();
            if (!byRarity.TryGetValue(pool.gacha_rarity, out var pools))
                byRarity[pool.gacha_rarity] = pools = [];
            pools.Add(pool);
        }
        return grouped;
    }

    private static Document Load()
    {
        using var stream = typeof(GachaTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.gacha.json")
            ?? throw new InvalidOperationException("gacha.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("gacha.json is empty");
    }
}

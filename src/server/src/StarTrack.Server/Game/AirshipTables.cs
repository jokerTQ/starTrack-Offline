using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The 飞艇 ladder: which rank the ship may hold, which gate may open, which cabin may be bought,
/// upgraded or sold, and what each of those steps costs.
///
/// The airship is the one subsystem whose state the client does not own. Every <c>CabinDataInfo</c>
/// it draws -- level, cabin id, crew, produce lines -- arrives inside a server frame
/// (PlayerAirship.cs:670-693), and the client only patches that state from the reply of the action it
/// just asked for. So the frames this file feeds are not a status report but the only copy of the
/// truth, and the tables here are the rules the server has to enforce, because the player is clicking
/// a catalogue the client built from its own copy of the same rows.
///
/// Three shapes are worth the doc comments below, and all three are the client's, not a preference:
///
///   * the ship ladder is keyed by <c>ship_rank</c> and the sync hands that key straight into
///     <c>LookupUpgradeData[_shipRank]</c> (PlayerAirship.cs:683), so a rank this table does not have
///     is a KeyNotFound during login rather than a missing rung;
///   * a price is never a number but a row of the <c>cost</c> table, and <c>CostHandler</c> counts a
///     pair only when both the id and the amount are non-zero, which is what the export already folded
///     into <see cref="CostRow"/>;
///   * <c>buy_shiprank_cap</c> and <c>buy_level_cap</c> are floors (UIPurchasePageContent.cs:40 tests
///     <c>BuyLevelCap &lt;= Lv</c>), so the names here say what they mean rather than what the column
///     is called.
///
/// The cabin-to-gate size rule is in the prefab, not a design table. The shipped ship scenes
/// <c>scene_a01/a02/a03</c> mark exactly gate 11 as Medium (<c>CabinGate.cabinModleType</c>) in
/// models 2 and 3; model 1 has no Medium gate at all. <see cref="GateAccepts"/> is that fact.
/// </summary>
public static class AirshipTables
{
    /// <summary>The only <c>CabinGate.cabinModleType == Medium</c> slot in scene_a02/a03.</summary>
    public const int MediumGateSlot = 11;

    /// <summary>One rung of the ship ladder: the state a player is in, plus the price of the next rung.</summary>
    public sealed class ShipRankRow
    {
        public int rank { get; init; }

        /// <summary><c>ship_model</c>, which decides how many gates the ship has at all.</summary>
        public int model { get; init; }

        /// <summary>Gate slots this model exposes -- <c>AirshipDefine.SHIP_MODEL_*_CABIN_COUNT</c>.</summary>
        public int slots { get; init; }

        /// <summary>The <c>upgrade</c> row this rank points at; 0 on the top rung.</summary>
        public int upgradeRow { get; init; }

        /// <summary>Cost row of the step from here up. <c>AirshipUpgradePrice</c> draws this number.</summary>
        public int cost { get; init; }

        /// <summary>Player level the step asks for (<c>upgrade.condition1 == 3</c>).</summary>
        public int level { get; init; }

        /// <summary>Quest that must read Completed (<c>upgrade.condition2 == 2</c>), 0 when none.</summary>
        public int quest { get; init; }

        public int crew { get; init; }
        public int storage { get; init; }
        public int conserve { get; init; }
        public int backpack { get; init; }
        public int morale { get; init; }

        public int Rank => rank;
        public int Model => model;
        public int Slots => slots;
        public int CostId => cost;

        /// <summary>Crew and storage caps are the row's own numbers; the client adds its cabin bonuses.</summary>
        public int StorageSlots => storage;

        /// <summary>Whether anything is above this rung, which is all the top of the ladder means.</summary>
        public bool HasNext => cost != 0;
    }

    /// <summary>One <c>cabin_unlock</c> row, which is the gate slot itself: id == slot == ladder position.</summary>
    public sealed class GateRow
    {
        public int slot { get; init; }
        public int level { get; init; }
        public int shipRank { get; init; }
        public int cost { get; init; }

        public int Slot => slot;

        /// <summary>Both numbers the gate's own demand dialog prints and tests
        /// (<c>CabinGate.cs:355-364</c>: rank and level must each reach the row).</summary>
        public int PlayerLevelMin => level;

        public int ShipRankMin => shipRank;
        public int CostId => cost;
    }

    /// <summary>One <c>cabin</c> row -- a rung of a family ladder rather than a shelf entry.</summary>
    public sealed class CabinRow
    {
        public int id { get; init; }
        public int originId { get; init; }

        /// <summary>Position inside the family ladder.</summary>
        public int rank { get; init; }

        /// <summary>1 fills one gate; above 1 is what the Medium gate model asks for.</summary>
        public int size { get; init; }

        /// <summary><c>CabinType</c>; 1 and 8 are filtered off the shelf before any price is read.</summary>
        public int type { get; init; }

        /// <summary>Rows in this family, so the top of the ladder is knowable without walking it.</summary>
        public int family { get; init; }

        /// <summary>Copies the account may own of the whole family, counted over ship and storage.</summary>
        public int haveLimit { get; init; }

        /// <summary>Crew the cabin takes, which is <c>peopleLimit</c> seats against <c>crewCount</c> beds.</summary>
        public int peopleLimit { get; init; }

        /// <summary>Floor, not ceiling: the shelf row is greyed while the account is below it.</summary>
        public int buyLevelMin { get; init; }

        public int buyShipRankMin { get; init; }

        public int buyPrice { get; init; }

        /// <summary>The cost row a sale PAYS OUT, not spends -- 140 costs 2000 Mira and sells for 500.</summary>
        public int salePrice { get; init; }

        public int upgradePrice { get; init; }

        /// <summary>The next rung of the family, or 0 at the top. This is the only upgrade rule that
        /// holds for every family: the eight story cabins share rank 0 and order themselves purely
        /// through this pointer.</summary>
        public int upgradeCabinId { get; init; }

        public int implementGroup { get; init; }

        /// <summary>Life of the family in minutes, read off the rank-0 row because that is the row the
        /// client asks (<c>CabinDataInfo.cs:193</c>), so an upgraded copy of a timed cabin is still timed.</summary>
        public int addTimeMin { get; init; }

        public int produceRecipe { get; init; }

        // The five parallel addition slots from R_DesignCabinRow. The client walks them in
        // CabinFinalBonusCalculator; the crew slots are the entries whose AdditionCrewMod is not 0.
        public List<int> additionType { get; init; } = [];
        public List<int> additionCrewMod { get; init; } = [];
        public List<int> additionV1 { get; init; } = [];
        public List<int> additionV2 { get; init; } = [];
        public List<int> additionV3 { get; init; } = [];
        public List<int> additionLimit { get; init; } = [];
        public List<int> additionText { get; init; } = [];

        public List<string> blockedOn { get; init; } = [];

        public int Id => id;
        public int OriginId => originId;
        public int BuyCostId => buyPrice;
        public int SaleCostId => salePrice;
        public int UpgradeCostId => upgradePrice;
        public int NextCabinId => upgradeCabinId;
        public int PeopleLimit => peopleLimit;
        public int HaveLimit => haveLimit;
        public int ImplementGroup => implementGroup;
        public int ProduceRecipe => produceRecipe;

        /// <summary>Whether the purchase page can put this row on the shelf at all.</summary>
        public bool IsBuyable => blockedOn.Count == 0;

        /// <summary>Whether 272 has anywhere to go from here.</summary>
        public bool IsUpgradeable => upgradeCabinId != 0;
    }

    /// <summary>One <c>cost</c> row with the half-empty slots <c>CostHandler</c> would ignore already dropped.</summary>
    public sealed class CostRow
    {
        public List<int[]> currency { get; init; } = [];
        public List<int[]> items { get; init; } = [];

        /// <summary><c>[currency type, amount]</c> pairs; the types are the wallet's own numbering.</summary>
        public IReadOnlyList<int[]> Currencies => currency;

        /// <summary><c>[item id, amount]</c> pairs, spent from or paid into the backpack.</summary>
        public IReadOnlyList<int[]> Items => items;
    }

    /// <summary>One <c>crewmod</c> row: three independently enabled formulas over a role stat.</summary>
    public sealed class CrewModRow
    {
        public int id { get; init; }
        public List<bool> enableMod { get; init; } = [];
        public List<int> crewModifier { get; init; } = [];
        public List<int> para1 { get; init; } = [];
        public List<float> alt1 { get; init; } = [];
        public List<int> para2 { get; init; } = [];
        public List<float> alt2 { get; init; } = [];

        public int Id => id;
        public IReadOnlyList<bool> Enabled => enableMod;
        public IReadOnlyList<int> Modifiers => crewModifier;
        public IReadOnlyList<int> Para1 => para1;
        public IReadOnlyList<float> Alt1 => alt1;
        public IReadOnlyList<int> Para2 => para2;
        public IReadOnlyList<float> Alt2 => alt2;
    }

    /// <summary>One <c>cabin_technology</c> row, keyed by the <c>implement_group</c> menu.</summary>
    public sealed class CabinTechRow
    {
        public int id { get; init; }
        public int techName { get; init; }
        public int techRank { get; init; }
        public int techIcon { get; init; }
        public int techPrice { get; init; }
        public int techDescription { get; init; }
        public int additionType { get; init; }
        public List<int> techMeth { get; init; } = [];
        public List<int> techMod { get; init; } = [];
        public int techRecipe { get; init; }

        public int Id => id;
        public int Rank => techRank;
        public int PriceCostId => techPrice;
        public int AdditionType => additionType;
        public int RecipeGroup => techRecipe;
    }

    /// <summary>One 20-slot technology menu referenced by a cabin's <c>implement_group</c>.</summary>
    public sealed class CabinTechGroupRow
    {
        public int id { get; init; }
        public List<int> techIds { get; init; } = [];
        public int Id => id;
        public IReadOnlyList<int> TechIds => techIds;
    }

    /// <summary>One <c>cabin_recipe</c> row used by production and accounting/backing.</summary>
    public sealed class CabinRecipeRow
    {
        public int id { get; init; }
        public int recipeGroup { get; init; }
        public int recipeType { get; init; }
        public int recipeRank { get; init; }
        public List<int> recipeIds { get; init; } = [];
        public List<int> recipeRates { get; init; } = [];
        public List<int> stacks { get; init; } = [];
        public int recipeStack { get; init; }
        public int recipeStackMax { get; init; }
        public int recipePrice { get; init; }
        public int recipeTime { get; init; }
        public int recipeAp { get; init; }
        public int recipeBc { get; init; }
        public int title { get; init; }
        public int desc { get; init; }

        public int Id => id;
        public int Group => recipeGroup;
        public int Type => recipeType;
        public int Rank => recipeRank;
        public IReadOnlyList<int> Rewards => recipeIds;
        public IReadOnlyList<int> Rates => recipeRates;
        public IReadOnlyList<int> StackCounts => stacks;
        public int PriceCostId => recipePrice;
        public int TimeMinutes => recipeTime;
        public int ApCost => recipeAp;
        public int BcCost => recipeBc;
    }

    private sealed class Document
    {
        public List<ShipRankRow> shipRanks { get; init; } = [];
        public List<GateRow> gates { get; init; } = [];
        public List<CabinRow> cabins { get; init; } = [];
        public Dictionary<string, CostRow> costs { get; init; } = [];
        public List<CrewModRow> crewMods { get; init; } = [];
        public List<CabinTechRow> cabinTechs { get; init; } = [];
        public List<CabinTechGroupRow> cabinTechGroups { get; init; } = [];
        public List<CabinRecipeRow> cabinRecipes { get; init; } = [];
        public List<int> crystalStoneItems { get; init; } = [];
        public List<int> crystalStoneRecipes { get; init; } = [];
    }

    private static readonly Document Files = Load();

    private static readonly Dictionary<int, ShipRankRow> RanksByRank =
        Files.shipRanks.ToDictionary(row => row.Rank);

    private static readonly Dictionary<int, GateRow> GatesBySlot =
        Files.gates.ToDictionary(row => row.Slot);

    private static readonly Dictionary<int, CabinRow> CabinsById =
        Files.cabins.ToDictionary(row => row.Id);
    private static readonly Dictionary<int, List<CabinRow>> CabinsByOrigin =
        Files.cabins.GroupBy(row => row.OriginId)
            .ToDictionary(group => group.Key, group => group.OrderBy(row => row.rank).ToList());
    private static readonly Dictionary<int, CrewModRow> CrewModsById =
        Files.crewMods.ToDictionary(row => row.Id);
    private static readonly Dictionary<int, CabinTechRow> CabinTechsById =
        Files.cabinTechs.ToDictionary(row => row.Id);
    private static readonly Dictionary<int, CabinTechGroupRow> CabinTechGroupsById =
        Files.cabinTechGroups.ToDictionary(row => row.Id);
    private static readonly Dictionary<int, CabinRecipeRow> CabinRecipesById =
        Files.cabinRecipes.ToDictionary(row => row.Id);
    private static readonly Dictionary<int, List<CabinRecipeRow>> CabinRecipesByGroup =
        Files.cabinRecipes.GroupBy(row => row.Group)
            .ToDictionary(group => group.Key, group => group.OrderBy(row => row.Id).ToList());

    /// <summary>Every rank the sync may name in <c>intargs[1]</c> without throwing on the way in.</summary>
    public static IReadOnlyList<ShipRankRow> ShipRanks => Files.shipRanks;

    public static ShipRankRow? ShipRankFor(int rank) => RanksByRank.GetValueOrDefault(rank);

    /// <summary>The rank a brand-new account arrives at. The ladder starts at 0, so the ship is not
    /// merely permitted to be there -- a rank this table has never heard of is a login crash.</summary>
    public static ShipRankRow FirstShipRank => Files.shipRanks[0];

    /// <summary>Cabin-unlock row for one unlock ORDER, or null past the ladder. <c>CabinGate</c>
    /// asks for <c>GetRow(unlockedGateCount + 1)</c>; the row's `slot` is that order, not the 3D
    /// gate the player tapped, so a null here means every bay is already open.</summary>
    public static GateRow? GateFor(int order) => GatesBySlot.GetValueOrDefault(order);

    /// <summary>
    /// A size-1 cabin fills a Normal gate; a size-2 cabin fills only the Medium gate. The client
    /// filters the purchase/inventory pages by the same <c>cabinModleType</c> before it sends 80/64.
    /// </summary>
    public static bool GateAccepts(int slot, int cabinSize) =>
        (cabinSize > 1) == (slot == MediumGateSlot);

    /// <summary>
    /// <c>R_DesignCabinUnlockForm.GetEnableUnlockNum(playerLevel, shipRank)</c>: the last
    /// <c>cabin_unlock</c> row whose two floors are met, i.e. the number of cabins the bridge panel
    /// prints as the current allowance. The export asserts <c>unlock_count == row id == slot</c>.
    /// </summary>
    public static int EnabledGateCount(int playerLevel, int shipRank)
    {
        var count = 0;
        foreach (var gate in GatesBySlot.Values.OrderBy(row => row.Slot))
        {
            if (gate.PlayerLevelMin > playerLevel || gate.ShipRankMin > shipRank) break;
            count = gate.Slot;
        }
        return count;
    }

    public static int GateCount => Files.gates.Count;

    public static CabinRow? CabinFor(int id) => CabinsById.GetValueOrDefault(id);

    /// <summary>The whole ladder of one <c>origin_id</c>, including the origin row itself.</summary>
    public static IReadOnlyList<CabinRow> CabinFamily(int originId) =>
        CabinsByOrigin.GetValueOrDefault(originId) ?? [];

    public static CrewModRow? CrewModFor(int id) => CrewModsById.GetValueOrDefault(id);

    public static CabinTechRow? CabinTechFor(int id) => CabinTechsById.GetValueOrDefault(id);

    public static CabinTechGroupRow? CabinTechGroupFor(int id) =>
        CabinTechGroupsById.GetValueOrDefault(id);

    public static CabinRecipeRow? CabinRecipeFor(int id) => CabinRecipesById.GetValueOrDefault(id);

    /// <summary>
    /// 晶矿加工室's attribute-stone recipes (330001-330004), the ones behind the monthly
    /// 「获得任意四种属性强化石10次」 achievement. Derived by the export from the four
    /// 「○耀色强化石」 item names, so the server does not hard-code a renumbered recipe.
    /// </summary>
    public static IReadOnlySet<int> CrystalStoneRecipes { get; } =
        Files.crystalStoneRecipes.ToHashSet();

    public static IReadOnlyList<CabinRecipeRow> CabinRecipesForGroup(int groupId) =>
        CabinRecipesByGroup.GetValueOrDefault(groupId) ?? [];

    public static IEnumerable<CabinTechRow> CabinTechs => Files.cabinTechs;

    public static IEnumerable<CabinRecipeRow> CabinRecipes => Files.cabinRecipes;

    /// <summary>The rows the purchase page is able to show, in the order its own sort puts them.</summary>
    public static IReadOnlyList<CabinRow> BuyableCabins =>
        Files.cabins.Where(row => row.IsBuyable).OrderBy(row => row.Id).ToList();

    /// <summary>
    /// A cost row by id. The export resolved every id the ladder, the shelf and the gates name, so
    /// null here means a caller invented a number rather than that the data is thin -- which is why the
    /// session treats it as a refusal instead of a zero price.
    /// </summary>
    public static CostRow? CostFor(int id) =>
        id != 0 && Files.costs.TryGetValue(id.ToString(), out var row) ? row : null;

    private static Document Load()
    {
        using var stream = typeof(AirshipTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.airship.json")
            ?? throw new InvalidOperationException("airship.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("airship.json is empty");
    }
}

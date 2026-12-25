using System.Text.Json;
using System.Text.Json.Nodes;

namespace StarTrack.Server.Game;

/// <summary>
/// What a fresh account owns.
///
/// The prologue starts with role 202 -- 纳哈特·维斯 at rarity 2. The card the CN01 hub shows for him
/// carries two stars, and the star badge is the role row's rarity: this build renders role 201's card
/// with one star and 302's with two. The award row agrees with the convention -- row 1000101 of the
/// shared trigger table, quest 101's trigger_on_reward, carries a_role_enabled with a_role_id 302
/// rather than 301, so 克洛伊·巴尼特 joins at her rarity-2 row when the prologue is completed. The
/// frame settles it a second way: 202 composed at level 1 with its innate gear and layout 102's open
/// sockets scores 277 under RoleData.GetRoleScore, which is the 战力 that card prints, and the same
/// composition over 201 says 215 -- the number this build's one-star card reads.
/// The arrays mirror the lengths RoleData itself assumes (quartz_lv is declared int[7], and
/// RoleData.cs:1187 walks quartz and indexes quartz_lv by the same position, so the two must be the
/// same length).
/// </summary>
public static class StarterData
{
    public const int StarterRoleId = 202;
    public const int PrologueRoleId = 302;
    // These are the design-table IDs for the three guest roles in the CN01 opening battle.
    // They are supplied through BattleInput.team_roles and never enter the saved roster.
    public const int OpeningEstelleRoleId = 106011;
    public const int OpeningJoshuaRoleId = 106012;
    public const int OpeningRenRoleId = 106014;
    private const int TemplateRoleId = StarterRoleId;

    /// <summary>
    /// What the login sync hands <c>PlayerRole._maxNumber</c> for an account that has never expanded.
    /// It is below the client's 300 ceiling on purpose: PlayerRole.MaxCapacity is
    /// <c>_additionalNumber + 300</c>, so a base of 300 would leave 仓库扩容 nothing to buy.
    /// </summary>
    public const int RoleWarehouseNumber = 100;

    /// <summary>
    /// One team board's deployment row: four x,y pairs, the length EditDeployment.GetRoleDeploymentIndex
    /// reads without a length check (it indexes list[6] and list[7] for the fourth attacker). The
    /// numbers are the client's own default (Defines/PubConsts.cs:139, C_DEPLOYMENT_POSITION_WITH_Y),
    /// the row every battle layout falls back to. The login sync used to send an empty list, and
    /// PanelRoleFormation's OnEnable crashed on it: PlayerRole.GetDeployment(TeamSelect) threw
    /// ArgumentOutOfRangeException, EditDeployment.Reset never finished, and every later page switch
    /// NRE'd in CheckIsChanged -- which left the 9010 编成 guide uncompletable and 9072 unstarted.
    /// </summary>
    public static readonly int[] DefaultDeployment = [4, 0, 2, 0, 0, 0, 6, 0];

    /// <summary>
    /// The team boards the 编成 panel's dropdown can reach (PlayerRole.SelectTeam clamps 0..4 and
    /// sends 1..5). The role sync's `deployment` list is indexed by that 0-based board number, so
    /// every one of them has to be present in the payload.
    /// </summary>
    public const int TeamBoards = 5;

    /// <summary>RoleSyncData for the starter character, keyed by the same int as its uid.</summary>
    public static string RoleSync { get; } = $$"""
    {
      "roles_data": { "{{StarterRoleId}}": {
        "id": {{StarterRoleId}}, "uid": "{{StarterRoleId}}", "level": 1, "luck": 0,
        "locked": false, "role_type": 0, "behavior": {}, "default_scraft": 0, "time": 0,
        "equipment": [0, 0, 0, 0], "equipment_lv": [0, 0, 0, 0], "equipment_item": {},
        "orbment": [0, 0, 0, 0, 0, 0, 0], "quartz": [0, 0, 0, 0, 0, 0, 0],
        "quartz_lv": [0, 0, 0, 0, 0, 0, 0], "eskill": [], "is_supporter": false,
        "faction": 0, "appear": true, "resume": false, "spelling_info": {}, "retreat_rate": 0,
        "craft": {}, "star_plate": null, "crafts": [], "owner": "1", "status_flag": {},
        "skill_tarry_change": {}, "spelling_tarry_change": {}, "attribute": {},
        "kizuna_members": [], "kizuna_members_score": [], "kizuna_members_group_id": [],
        "kizuna_assist": "", "avatar": {}, "attr_bonus": {}, "item_range": 0,
        "sup_add_hp": 0, "sup_add_ep": 0, "sup_add_str": 0, "sup_add_def": 0,
        "sup_add_ats": 0, "sup_add_adf": 0
      } },
      "max_number": {{RoleWarehouseNumber}}, "additional_number": 0,
      "deployment": [[{{string.Join(",", DefaultDeployment)}}]], "craft_data": {},
      "team_select": 1
    }
    """;

    /// <summary>
    /// Team order as Team.SyncTeamOrder wants it: a list of teams, each two rows of uid strings
    /// (starters then substitutes). Short rows are fine -- the client null-pads the rest.
    /// </summary>
    public static readonly string TeamOrder =
        $$"""[[["{{StarterRoleId}}"],[]],[[],[]],[[],[]],[[],[]],[[],[]]]""";

    /// <summary>Builds the role payload for the roles currently owned by an account.</summary>
    /// <remarks>
    /// The real role table is much larger than the early vertical slice. A newly awarded role
    /// still needs the complete shape expected by RoleData, so the starter row is cloned and its
    /// identity is replaced until the corresponding design role row is wired in.
    ///
    /// <c>orbment</c> and <c>quartz</c> are not decoration: RoleData's deserialization callback runs
    /// SetRoleGrow and SetRoleFormula over them, which is where the client takes a socket's EP
    /// (GetSlotEp per rank) and each quartz's attributes. A role pushed with zeros reads as a
    /// character with no build, so every orbment change has to re-push the role.
    /// </remarks>
    public static string RoleSyncFor(
        IEnumerable<int> roleIds,
        IReadOnlyDictionary<int, int>? levels = null,
        IReadOnlyDictionary<int, int[]>? orbments = null,
        IReadOnlyDictionary<int, int[]>? quartzes = null,
        IReadOnlyDictionary<int, int[]>? equipment = null,
        IReadOnlyDictionary<int, int[]>? equipmentLevels = null,
        IReadOnlyDictionary<int, string>? equipmentItems = null,
        IReadOnlySet<int>? lockedRoles = null,
        int maxNumber = RoleWarehouseNumber, int additionalNumber = 0,
        Func<int, int>? designOf = null,
        IReadOnlyDictionary<int, int[]>? deployments = null,
        IReadOnlyDictionary<int, List<int>>? crafts = null,
        IReadOnlyDictionary<int, Dictionary<int, int>>? attrBonuses = null,
        IReadOnlyDictionary<int, int>? behaviors = null,
        IReadOnlyDictionary<int, Dictionary<int, int>>? avatars = null,
        bool preserveOrder = false,
        IReadOnlyDictionary<int, RoleStats.KizunaCard>? kizuna = null,
        int teamSelect = 1)
    {
        // Every key here is the instance pid (what the client pools by and what a uid spells); the
        // design row is only what the tables are read for. A pid the resolver does not know is its
        // own design row.
        var design = designOf ?? (pid => pid);
        var root = JsonNode.Parse(RoleSync)!.AsObject();
        var roles = root["roles_data"]!.AsObject();
        var template = roles[TemplateRoleId.ToString()]!.DeepClone();
        // PlayerRole.CheckAndSetCraft replaces a role's craft list from `craft_data`; a group it was
        // never synced is SetCraft(null), which wipes the list. The design role row names the group,
        // and Craft.GetCrafts rebuilds the tab from craft_learning -- so the payload only has to name
        // each group once. Leaving the template's `craft: {}` would instead name group 0 and hide
        // every 战技, including 纳哈特's 斧枪冲击 (#47).
        var craftData = new JsonObject();
        // Key order is the roster order: PlayerRole.RolePool is a Dictionary filled in payload order
        // and a panel that never sorts enumerates it straight into its card list, so the head of this
        // list is the card a guide hand lands on there. A 非正规 咪西 belongs at the tail. The 编成
        // crew list is not one of those panels -- it re-sorts with RoleSorting, by level descending,
        // so this ordering does not move the hand there (#85).
        var selected = preserveOrder
            ? roleIds.Distinct().ToArray()
            : roleIds.Distinct()
                .OrderBy(id => BattleTiming.NonRegular(design(id))).ThenBy(id => id).ToArray();
        roles.Clear();
        foreach (var pid in selected)
        {
            var roleId = design(pid);
            var role = template!.DeepClone()!.AsObject();
            role["id"] = roleId;
            role["uid"] = pid.ToString();
            // An empty object deserializes as a Craft with CraftGroup 0, which is not "no data".
            // Null makes RoleData.SetRoleGrow fall through to its design-group branch.
            role["craft"] = null;
            var craftGroup = BattleTiming.CraftGroupOf(roleId);
            if (craftGroup != 0)
            {
                // Only the skills above their first level ride here; Craft.GetCrafts fills the rest in
                // from craft_learning. A group with no ledger row still has to be *named*, or
                // CheckAndSetCraft calls SetCraft(null) and hides every 战技 on the character.
                var learned = crafts is not null && crafts.TryGetValue(craftGroup, out var ids)
                    ? ids
                    : [];
                craftData[craftGroup.ToString()] = new JsonObject
                {
                    ["craft_group"] = craftGroup,
                    ["crafts"] = new JsonArray([.. learned.Select(id => (JsonNode?)JsonValue.Create(id))]),
                };
            }
            if (attrBonuses is not null && attrBonuses.TryGetValue(pid, out var points) && points.Count > 0)
            {
                // RoleData.attr_bonus is the whole map: SetRoleFormula adds every point through
                // RoleAttributeBonusRuleForm.GetAttrs, so a partial map is a weaker character.
                var map = new JsonObject();
                foreach (var (attrId, point) in points) map[attrId.ToString()] = point;
                role["attr_bonus"] = map;
            }
            if (levels is not null && levels.TryGetValue(pid, out var level))
                role["level"] = level;
            // RoleData.InitAvatar gives every freshly built role its own look at level 0; a role that
            // came off this payload gets only what this object holds, so the default has to be named
            // here or UIAvatarMenu greys out even the character's current costume. `avatars` adds
            // the extra appearances a 换装觉醒 unlocked.
            var avatarMap = new JsonObject();
            var defaultAvatar = AdvanceTables.RoleOf(roleId)?.avatar_id ?? 0;
            if (defaultAvatar != 0) avatarMap[defaultAvatar.ToString()] = 0;
            if (avatars is not null && avatars.TryGetValue(pid, out var unlocked))
                foreach (var (avatarId, avatarLevel) in unlocked)
                    avatarMap[avatarId.ToString()] = avatarLevel;
            role["avatar"] = avatarMap;
            SetArray(role, "orbment", orbments, pid);
            SetArray(role, "quartz", quartzes, pid);
            SetArray(role, "equipment", equipment, pid);
            SetArray(role, "equipment_lv", equipmentLevels, pid);
            if (equipmentItems is not null && equipmentItems.TryGetValue(pid, out var items))
                role["equipment_item"] = JsonNode.Parse(items);
            // The template's false is what an unlocked character keeps; a locked one has to be synced with
            // the flag, because the panel's 一键解雇 filter and the 喂号 grey-out read it off RoleData.
            if (lockedRoles?.Contains(pid) == true) role["locked"] = true;
            // PlayerAirship.GetCrewList filters its picker with RoleData.IsInTeam, which reads this
            // field; an empty object would list every team member as available cabin crew.
            if (behaviors is not null && behaviors.TryGetValue(pid, out var behavior) && behavior != 0)
                role["behavior"] = new JsonObject { ["id"] = behavior, ["is_real"] = true };
            if (kizuna is not null && kizuna.TryGetValue(pid, out var kizunaCard))
            {
                role["kizuna_members"] = new JsonArray(
                    [.. kizunaCard.Members.Select(member => (JsonNode?)JsonValue.Create(member))]);
                role["kizuna_members_score"] = new JsonArray(
                    [.. kizunaCard.Scores.Select(score => (JsonNode?)JsonValue.Create(score))]);
                role["kizuna_members_group_id"] = new JsonArray(
                    [.. kizunaCard.GroupIds.Select(group => (JsonNode?)JsonValue.Create(group))]);
                role["kizuna_assist"] = kizunaCard.Assist;
            }
            roles[pid.ToString()] = role;
        }
        // RoleSyncData reads both halves, and the panel's 上限 is their sum, so an account that has
        // bought a rung has to be synced with it rather than back at the template's numbers.
        root["max_number"] = maxNumber;
        root["additional_number"] = additionalNumber;
        root["craft_data"] = craftData;
        // Only the account's own role sync carries the 阵形编成 state; a battle team payload keeps the
        // template's single row because nothing reads it there.
        if (deployments is not null) root["deployment"] = DeploymentBoards(deployments);
        root["team_select"] = teamSelect;
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
    }

    /// <summary>
    /// The role sync's `deployment` list: one eight-int row per team board, indexed by the client's
    /// 0-based <c>TeamSelect</c>. <c>PlayerRole.GetDeployment(teamIndex)</c> indexes this list without
    /// a length check and <c>PanelRoleFormation</c> threw on an empty one, so every board the
    /// dropdown can reach is present; a board that was never edited carries the client's own default.
    /// </summary>
    private static JsonArray DeploymentBoards(IReadOnlyDictionary<int, int[]>? deployments)
    {
        var boards = new JsonArray();
        for (var team = 1; team <= TeamBoards; team++)
        {
            var row = deployments is not null && deployments.TryGetValue(team, out var saved)
                ? saved
                : DefaultDeployment;
            var board = new JsonArray();
            foreach (var value in row) board.Add(JsonValue.Create(value));
            boards.Add(board);
        }
        return boards;
    }

    private static void SetArray(
        JsonObject role, string field, IReadOnlyDictionary<int, int[]>? sources, int roleId)
    {
        if (sources is null || !sources.TryGetValue(roleId, out var values)) return;
        role[field] = new JsonArray([.. values.Select(value => JsonValue.Create(value))]);
    }

    public static string TeamOrderFor(IEnumerable<int> roleIds, Func<int, int>? designOf = null,
        IEnumerable<int>? supportIds = null) =>
        JsonSerializer.Serialize(new[] { TeamRows(roleIds, designOf, supportIds) });

    /// <summary>
    /// One team's two uid rows, starters then substitutes. EditTeam 514 hands exactly this shape to
    /// Team.SyncTeamOrder for one team index, where the login sync wraps a list of them.
    ///
    /// A 非正规 row never enters one. EditTeamRule.GetAddToTeamStatus refuses it ahead of every other
    /// gate, so a team order naming a 咪西 is a state the client cannot represent: the card sits in a
    /// slot it can only answer 「此角色无法加入队伍」 about, and because the panel's 储存 compares the
    /// board against this row, the roster it is already holding leaves nothing changed to save.
    ///
    /// One uid per character family: EditTeamRule.HasSameGroupInTeam refuses a second card whose
    /// RoleGroup is already on the board, so two costumes or star rungs of one character are never
    /// both fielded. The first copy (the lowest pid) is the one a default team names.
    /// </summary>
    public static string[][] TeamRows(IEnumerable<int> roleIds, Func<int, int>? designOf = null,
        IEnumerable<int>? supportIds = null, bool preserveOrder = false)
    {
        var design = designOf ?? (pid => pid);
        var ids = roleIds.ToList();
        IEnumerable<IGrouping<int, int>> families = ids.Distinct()
            .Where(pid => !BattleTiming.NonRegular(design(pid)))
            .GroupBy(pid => AdvanceTables.FamilyOf(design(pid)));
        // Saved boards keep the slot order the player placed; the legacy roster-derived rows sort by
        // family so a fresh account's default team order is stable.
        if (!preserveOrder) families = families.OrderBy(group => group.Key);
        var starters = families
            .Select(group => group.Min())
            .Select(pid => pid.ToString())
            .ToArray();
        // The bottom row is one support per starter slot, in slot order. It never repeats a family
        // already in the starters (EditTeamRule.HasSameGroupInTeam applies to both rows).
        var starterFamilies = starters.Select(int.Parse)
            .Select(pid => AdvanceTables.FamilyOf(design(pid))).ToHashSet();
        var supports = (supportIds ?? [])
            .Where(pid => pid > 0 && BattleTiming.HasRole(design(pid)) &&
                          !BattleTiming.NonRegular(design(pid)))
            .Distinct()
            .GroupBy(pid => AdvanceTables.FamilyOf(design(pid)))
            .Select(group => group.Min())
            .Where(pid => !starterFamilies.Contains(AdvanceTables.FamilyOf(design(pid))))
            .Take(4)
            .Select(pid => pid.ToString())
            .ToArray();
        return [starters, supports];
    }

    /// <summary>
    /// The attributes RoleData does not derive for itself, sent so a temporary unit owns the same
    /// dictionary an owned one would.
    ///
    /// Deserializing a RoleData clears the field's ATTRIBUTE_DEFAULT copy before the payload fills
    /// it, and OnDeserializedMethod runs SetMobGrow afterwards and only re-applies what the payload
    /// supplied (RoleData.cs:899-928). SetMobGrow writes Hp/MaxHp/Ep/MaxEp/Str/Def/Ats/Adf/Spd/Mov/
    /// Dex/Agl/Rng and the seven element adds, so everything else is missing unless sent here --
    /// and AddAttribute returns early when a key is absent (RoleData.cs:967), which is how a pushed
    /// Hit or TotalDamageRate status silently fails to move a number. These are the defaults, with
    /// 24/41-48 at 100 and CpCostPoint at 0 exactly as RoleDefine declares them. Attribute 19
    /// (Critical) is absent from the client's own defaults, so it stays absent here.
    /// </summary>
    private const string MobAttributeDefaults =
        """{"5":0,"15":0,"16":0,"17":0,"18":0,"20":0,"21":0,"22":0,"23":0,"24":100,"25":0,"26":0,"27":0,"31":0,"32":0,"41":100,"42":100,"43":100,"44":100,"45":100,"46":100,"47":100,"48":100,"49":0}""";

    /// <summary>
    /// The attribute map a JSON-deserialized RoleData starts from, with a board's authored numbers laid
    /// over it. OnDeserializedMethod clears the client's ATTRIBUTE_DEFAULT copy before resume re-applies
    /// only what the payload named, and SetMobGrow rewrites just the stats it derives -- so an enemy
    /// sent through `enemy_roles` without this map throws KeyNotFoundException on
    /// RoleAttribute.EarthEpCostRate/CpCostRate/CpCostPoint as soon as BattleRoleProperty.Initialize
    /// walks its arts (the 60007 clown did exactly that and kept the prologue battle from loading).
    /// </summary>
    public static JsonArray MobAttributes(IReadOnlyDictionary<string, int> authored)
    {
        var values = new Dictionary<int, float>();
        var defaults = JsonNode.Parse(MobAttributeDefaults)!.AsObject();
        foreach (var (key, node) in defaults)
            values[int.Parse(key)] = node!.GetValue<int>();
        foreach (var (name, value) in authored)
            if (BattleTiming.RoleAttributeIds.TryGetValue(name, out var id))
                values[id] = value;
        return AttributeArray(values);
    }

    /// <summary>
    /// RoleData.attribute is Dictionary&lt;RoleAttribute,float&gt;. The client's LuaTableConverter
    /// reads an ARRAY as index+1 -> RoleAttribute numeric value; an object keyed by names or ids is
    /// not accepted and makes the whole BattleInput deserialize to null (then HandleServerStart
    /// null-refs on device). Null slots keep the client's own ATTRIBUTE_DEFAULT values.
    /// </summary>
    public static JsonArray AttributeArray(IReadOnlyDictionary<int, float> values)
    {
        var max = Math.Max(49, values.Keys.DefaultIfEmpty(0).Max());
        var array = new JsonArray();
        for (var id = 1; id <= max; id++)
            array.Add(values.TryGetValue(id, out var value) ? JsonValue.Create(value) : null);
        return array;
    }

    /// <summary>
    /// One enemy as a complete RoleData object: the login role-sync template (equipment/orbment/quartz
    /// arrays and every [JsonProperty] RoleData reads) with its identity swapped. Needed whenever the
    /// enemy's design row is faction 0 (a playable character), which is what the arena ladder fields:
    /// RoleData.OnDeserializedMethod routes faction=0 rows through OnConstructRole, and the minimal
    /// enemy object leaves orbment/quartz/equipment null so SetRoleFormula throws and the whole
    /// BattleInput deserializes to null (HandleServerStart then NREs; on device the arena 4v4 stuck
    /// on the VS splash, 2026-12-21; same family as the 2026-11-12 9002 story). The resume branch
    /// re-applies <paramref name="authoredStats"/> over OnConstructRole's output, pinning the same
    /// BaseGrowth numbers <see cref="ArenaTables.MobPower"/> scored.
    /// </summary>
    public static JsonObject BattleEnemyRole(
        int roleId, int level, string uid, IReadOnlyDictionary<string, int> authoredStats)
    {
        var root = JsonNode.Parse(RoleSyncFor([roleId], levels: new Dictionary<int, int> { [roleId] = level }))!.AsObject();
        var role = root["roles_data"]![roleId.ToString()]!.AsObject();
        role["uid"] = uid;
        role["faction"] = 1;
        role["appear"] = true;
        role["resume"] = true;
        role["locked"] = false;
        role["status_flag"] = new JsonObject();
        role["spelling_info"] = null;
        role["attribute"] = MobAttributes(authoredStats);
        // Detach from the throw-away roles_data root: a JsonNode still parented there cannot be
        // added to the BattleInput's enemy_roles array ("The node already has a parent").
        return role.DeepClone().AsObject();
    }

    /// <summary>Builds the temporary RoleData teams consumed by BattleInput.team_roles.</summary>
    /// <param name="scrafts">
    /// S BREAK slot per role. A guest has no orbment build, so PlayerRole can never reach
    /// SetCraft/SetDefaultScraft for it; the payload has to carry both the wheel entry and the slot
    /// the client gates S BREAK on (BattleRoleProperty.DefaultScraft, UIBattleRoleInfo.CanSBreak).
    /// </param>
    public static string BattleTeamFor(
        IEnumerable<int> roleIds,
        IReadOnlyDictionary<int, int>? levels = null,
        IReadOnlyDictionary<int, int[]>? crafts = null,
        IReadOnlyDictionary<int, int>? scrafts = null,
        bool useDesignMobGrowth = false,
        IReadOnlyDictionary<int, int[]>? orbments = null,
        IReadOnlyDictionary<int, int[]>? quartzes = null,
        IReadOnlyDictionary<int, int[]>? equipment = null,
        IReadOnlyDictionary<int, int[]>? equipmentLevels = null,
        IReadOnlyDictionary<int, string>? equipmentItems = null,
        IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>>? spellTarry = null,
        Func<int, int>? designOf = null,
        IReadOnlyDictionary<int, Dictionary<int, float>>? battleAttributes = null,
        IReadOnlyDictionary<int, RoleStats.KizunaCard>? kizuna = null)
    {
        // The starters array is the board order: SetBattleRole appends TeamRoles[0] in this order and
        // every 101/108/210 frame names a unit by that index. Sorting by pid here (while the board
        // is built by design id) put a pulled character at another unit's order, so an S BREAK
        // selected on 克洛伊 could perform the gacha card's S-craft. Preserve the caller's order.
        var selected = roleIds.Distinct().ToArray();
        var root = JsonNode.Parse(RoleSyncFor(selected, levels,
            orbments, quartzes, equipment, equipmentLevels, equipmentItems,
            designOf: designOf, preserveOrder: true, kizuna: kizuna))!.AsObject();
        var roles = root["roles_data"]!.AsObject();
        foreach (var (roleId, role) in roles.Select(pair => (int.Parse(pair.Key), pair.Value!.AsObject())))
        {
            // crafts is the payload's skill list, sorted client-side by SubType: an art lands in the
            // magic tab even though the field is named crafts.
            if (crafts is not null && crafts.TryGetValue(roleId, out var craftIds))
                role["crafts"] = new JsonArray([.. craftIds.Select(id => (JsonNode)JsonValue.Create(id))]);
            if (scrafts is not null && scrafts.TryGetValue(roleId, out var scraft))
                role["default_scraft"] = scraft;
            if (spellTarry is not null && spellTarry.TryGetValue(roleId, out var tarry))
                role["spelling_tarry_change"] = JsonSerializer.SerializeToNode(tarry);
            if (useDesignMobGrowth)
            {
                // The three CN01 guests have no saved orbment build. RoleData's deserialization
                // callback uses the design role's mob growth path when resume and faction are set,
                // avoiding OnConstructRole's requirement for a complete owned-role orbment setup.
                role["faction"] = 1;
                role["resume"] = true;
                role["attribute"] = MobAttributes(new Dictionary<string, int>());
            }
            if (battleAttributes is not null && battleAttributes.TryGetValue(roleId, out var attrs)
                && attrs.Count > 0)
            {
                // The M orbment is a battle-only override. RoleData's resume branch runs
                // OnConstructRole first (so crafts/arts still come from the build), then restores
                // every attribute named here; the account panel never sees these values.
                role["resume"] = true;
                role["attribute"] = AttributeArray(attrs);
            }
        }
        var starters = new JsonArray(selected.Select(id => roles[id.ToString()]!.DeepClone()).ToArray());
        return new JsonArray(starters, new JsonArray())
            .ToJsonString(new JsonSerializerOptions { WriteIndented = false });
    }

    /// <summary>
    /// A RoleSync push payload for one character. Command 561 replaces the client's RoleData whole,
    /// so the orbment arrays and the lock ride along with it rather than being patched in place.
    /// </summary>
    public static string RoleUpdateFor(
        int roleId,
        int[]? orbment = null,
        int[]? quartz = null,
        int[]? equipment = null,
        int[]? equipmentLevels = null,
        string? equipmentItems = null,
        int? level = null,
        bool locked = false,
        Func<int, int>? designOf = null,
        IReadOnlyDictionary<int, List<int>>? crafts = null,
        IReadOnlyDictionary<int, Dictionary<int, int>>? attrBonuses = null,
        int behavior = 0,
        IReadOnlyDictionary<int, Dictionary<int, int>>? avatars = null,
        RoleStats.KizunaCard? kizuna = null)
    {
        var roleSync = JsonNode.Parse(RoleSyncFor(
            [roleId],
            level is null ? null : new Dictionary<int, int> { [roleId] = level.Value },
            orbments: orbment is null ? null : new Dictionary<int, int[]> { [roleId] = orbment },
            quartzes: quartz is null ? null : new Dictionary<int, int[]> { [roleId] = quartz },
            equipment: equipment is null ? null : new Dictionary<int, int[]> { [roleId] = equipment },
            equipmentLevels: equipmentLevels is null ? null : new Dictionary<int, int[]> { [roleId] = equipmentLevels },
            equipmentItems: equipmentItems is null ? null : new Dictionary<int, string> { [roleId] = equipmentItems },
            lockedRoles: locked ? new HashSet<int> { roleId } : null,
            designOf: designOf, crafts: crafts, attrBonuses: attrBonuses,
            behaviors: behavior == 0 ? null : new Dictionary<int, int> { [roleId] = behavior },
            avatars: avatars,
            kizuna: kizuna is null
                ? null
                : new Dictionary<int, RoleStats.KizunaCard> { [roleId] = kizuna }))!.AsObject();
        // PlayerRole.HandleServerSyncRole deserializes this payload as RoleSyncData, whose
        // dictionary is explicitly named roles_data. Using "roles" makes it null and the
        // client throws when it enumerates the newly acquired character.
        return new JsonObject { ["roles_data"] = roleSync["roles_data"]!.DeepClone() }
            .ToJsonString(new JsonSerializerOptions { WriteIndented = false });
    }
}

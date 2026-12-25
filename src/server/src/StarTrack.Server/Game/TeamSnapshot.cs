using System.Text.Json;
using System.Text.Json.Nodes;

namespace StarTrack.Server.Game;

/// <summary>
/// The current battle party of an account, in the two-row shape every ranking and guild roster reads:
/// <c>[[starters…], [supports…]]</c> of full RoleData nodes. The selection mirrors the team board
/// <see cref="GameSession"/> stages for battle (saved preset first, story cast for an untouched team
/// 1, empty for untouched teams 2..5), and the RoleData payload mirrors <see cref="GameSession.RoleSyncData"/>
/// for just those eight cards so the client composes the same HP/EP/level/attr bonus a real member has.
/// </summary>
public static class TeamSnapshot
{
    public static int[] TeamOrderSlots(PlayerProgress progress, int team)
    {
        if (progress.Teams.TryGetValue(team, out var preset) && preset.Starters.Length >= PlayerProgress.TeamSlots)
            return preset.Starters;
        if (team != 1) return new int[PlayerProgress.TeamSlots];
        var slots = new int[PlayerProgress.TeamSlots];
        var defaults = DefaultTeamPids(progress);
        for (var i = 0; i < slots.Length && i < defaults.Count; i++) slots[i] = defaults[i];
        return slots;
    }

    public static List<int> DefaultTeamPids(PlayerProgress progress) =>
        progress.OwnedRoles
            .Where(pid => !progress.GachaEver.Contains(progress.DesignOf(pid)))
            .Where(pid => !BattleTiming.NonRegular(progress.DesignOf(pid)))
            .GroupBy(progress.RoleFamily)
            .OrderBy(group => group.Key)
            .Select(group => group.Min())
            .Take(PlayerProgress.TeamSlots)
            .ToList();

    public static IReadOnlyList<int> TeamOrderPids(PlayerProgress progress, int team) =>
        TeamOrderSlots(progress, team)
            .Where(pid => pid > 0 && progress.OwnedRoles.Contains(pid) &&
                          !BattleTiming.NonRegular(progress.DesignOf(pid)))
            .GroupBy(progress.RoleFamily)
            .Select(group => group.First())
            .Take(PlayerProgress.TeamSlots)
            .ToList();

    public static string[][] TeamRows(PlayerProgress progress, int team) =>
        StarterData.TeamRows(TeamOrderPids(progress, team), progress.DesignOf,
            progress.SupportSlots(team), preserveOrder: true);

    /// <summary>
    /// The two rows of RoleData nodes, with any empty row left as an empty array (the client's
    /// UITeamInfo reads row count and per-row count separately and greys the missing slots).
    /// </summary>
    public static JsonArray JsonRows(PlayerProgress progress, int team)
    {
        var rows = TeamRows(progress, team);
        var pids = rows.SelectMany(row => row)
            .Where(id => int.TryParse(id, out _))
            .Select(int.Parse)
            .Distinct()
            .ToList();

        JsonObject? roles = null;
        if (pids.Count > 0)
        {
            var levels = new Dictionary<int, int>();
            var orbments = new Dictionary<int, int[]>();
            var quartzes = new Dictionary<int, int[]>();
            var equipment = new Dictionary<int, int[]>();
            var equipmentLevels = new Dictionary<int, int[]>();
            var equipmentItems = new Dictionary<int, string>();
            foreach (var pid in pids)
            {
                var (orbment, quartz) = OrbmentState.CardArrays(progress, pid);
                var (innate, innateLevels) = EquipmentState.InnateArrays(progress, pid);
                levels[pid] = progress.RoleLevel(pid);
                orbments[pid] = orbment;
                quartzes[pid] = quartz;
                equipment[pid] = innate;
                equipmentLevels[pid] = innateLevels;
                equipmentItems[pid] = EquipmentState.WornItemsJson(progress, pid);
            }
            var json = StarterData.RoleSyncFor(
                pids, levels,
                orbments: orbments, quartzes: quartzes,
                equipment: equipment, equipmentLevels: equipmentLevels, equipmentItems: equipmentItems,
                maxNumber: progress.RoleMaxNumber, additionalNumber: progress.RoleAdditionalNumber,
                designOf: progress.DesignOf,
                crafts: progress.Crafts,
                attrBonuses: progress.AttrBonuses,
                avatars: progress.RoleAvatars,
                preserveOrder: true,
                kizuna: RoleStats.KizunaCardsOf(progress, pids),
                teamSelect: progress.TeamSelect);
            roles = JsonNode.Parse(json)?["roles_data"]?.AsObject();
        }

        var outer = new JsonArray();
        foreach (var row in rows)
        {
            var line = new JsonArray();
            foreach (var id in row)
            {
                if (int.TryParse(id, out var pid) && roles is not null &&
                    roles.TryGetPropertyValue(pid.ToString(), out var role) && role is not null)
                    line.Add(role.DeepClone());
                else
                    line.Add(null);
            }
            outer.Add(line);
        }
        return outer;
    }

    public static string Json(PlayerProgress progress, int team) =>
        JsonRows(progress, team).ToJsonString(new JsonSerializerOptions { WriteIndented = false });
}
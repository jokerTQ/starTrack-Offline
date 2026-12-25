namespace StarTrack.Server.Game;

/// <summary>
/// Repairs the visited city/map ledger written by the old marker-based migration. That migration
/// added every city that had any marker row for any completed quest, and the shared 103/156 markers
/// exist in every region, so a prologue save could carry Remiferia and four Liberl cities it never
/// visited. The world map draws every <c>city_list</c> entry, which is why the 201 map showed the
/// extra 公都亚丹特 icon.
///
/// New saves only get cities from the actual move paths (MoveCity/UpdateLocation/CityUnlock), so
/// this repair is a one-shot migration. The marker keeps later free travel from being pruned.
/// </summary>
public sealed partial class GameSession
{
    internal static void RepairVisitedLedger(PlayerProgress progress)
    {
        if (progress.DailyAchievements.VisitedLedgerRepairVersion >= 1) return;

        var cities = new HashSet<int> { 101, progress.CityId };
        var maps = new HashSet<int> { 101, progress.MapId };
        foreach (var entry in EarlyMainlineData.CityTransitionsAll
                     .Select(row => (row.Trigger, row.City, row.Map))
                     .Concat(EarlyMainlineData.CityUnlocksAll
                         .Select(row => (row.Trigger, row.City, row.Map))))
        {
            if (!TriggerHasRun(progress, entry.Trigger)) continue;
            cities.Add(entry.City);
            maps.Add(entry.Map);
            progress.VisitedCities.Add(entry.City);
            progress.VisitedMaps.Add(entry.Map);
        }

        progress.VisitedCities.RemoveWhere(city => !cities.Contains(city));
        progress.VisitedMaps.RemoveWhere(map => !maps.Contains(map));
        progress.VisitedCities.Add(progress.CityId);
        progress.VisitedMaps.Add(progress.MapId);
        progress.DailyAchievements.VisitedLedgerRepairVersion = 1;
    }

    /// <summary>
    /// A transition/unlock trigger counts as run when a save already recorded it, or when the
    /// quest step it advances has been reached. Trigger 120131 advances quest 201 to step 4, so a
    /// save on step 4 keeps Grancel in the list even though the old logger did not mark the row.
    /// </summary>
    private static bool TriggerHasRun(PlayerProgress progress, int triggerId)
    {
        if (progress.SettledTriggers.Contains(triggerId)) return true;
        if (!EarlyMainlineData.Triggers.TryGetValue(triggerId, out var row) ||
            !row.Flag("c_quest_enabled")) return false;
        if (!progress.Quests.TryGetValue(row.Number("c_quest_id"), out var quest)) return false;
        if (row.Number("c_quest_ctype") != 3) return quest.Status == 4;
        var step = row.Number("c_quest_step");
        return quest.Status == 4 ||
               quest.Status == 3 && (quest.PendingStep >= step || quest.CompletedStep >= step);
    }
}

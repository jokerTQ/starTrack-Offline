namespace StarTrack.Server.Game;

/// <summary>
/// The story graph the exported AVG scripts already carry, in the shape the Akatsuki offline server
/// calls <c>avg_graph</c>/<c>avg_tails</c>.
///
/// An AVG script names the trigger the client sends when playback ends, and an options script names
/// the AVG each branch enters. The trigger row behind a finish trigger may itself play another AVG,
/// which is the edge that lets a scene director answer "what plays after this beat" without a second
/// hand-written table. The export already walks those links (<c>work/export_early_mainline.py</c>);
/// this class only indexes the result so callers do not have to scan 241 rows or re-implement the
/// reverse lookup.
///
/// It is deliberately read-only. Wiring it into the trigger executor is a separate change: the
/// current <c>battle_aftermath</c> rows are a different link (a scripted battle cannot report an AVG
/// finish), and replacing them needs its own tests.
/// </summary>
internal static class AvgGraph
{
    /// <summary>One branch of an <c>EndingType.Options</c> script.</summary>
    public sealed record Option(string Text, int AvgId, int TriggerId);

    /// <summary>
    /// One exported AVG. <see cref="NextAvgId"/> is the script the finish trigger's own row plays, or
    /// zero when that trigger is a quest/battle row rather than another AVG.
    /// </summary>
    public sealed record Node(
        int Id, int Frames, string Ending, int FinishTrigger, IReadOnlyList<Option> Options,
        int NextAvgId)
    {
        public bool IsTerminal => FinishTrigger == 0 && Options.Count == 0;
    }

    private static readonly IReadOnlyDictionary<int, int> TriggerToAvg;
    private static readonly IReadOnlyDictionary<int, Node> Nodes;
    private static readonly IReadOnlyDictionary<int, int> Tails;
    private static readonly IReadOnlyDictionary<int, int> Incoming;
    private static readonly IReadOnlyList<int> DuplicateTailIds;

    static AvgGraph()
    {
        TriggerToAvg = BuildTriggerToAvg();
        Nodes = BuildNodes();
        (Tails, DuplicateTailIds) = BuildTails();
        Incoming = BuildIncoming();
    }

    /// <summary>Every exported script, in id order.</summary>
    public static IEnumerable<Node> All => Nodes.Values.OrderBy(node => node.Id);

    public static int Count => Nodes.Count;

    public static Node? NodeOf(int avgId) =>
        Nodes.TryGetValue(avgId, out var node) ? node : null;

    /// <summary>The AVG whose playback ends with <paramref name="triggerId"/>, or null.</summary>
    public static int? ScriptEndingWith(int triggerId) =>
        Tails.TryGetValue(triggerId, out var avgId) ? avgId : null;

    /// <summary>
    /// Scripts no finish edge and no option edge point at. A chapter's first beat is normally a root;
    /// a script reachable only from a trigger row the export did not walk is not.
    /// </summary>
    public static IEnumerable<int> Roots =>
        Nodes.Keys.Where(avgId => !Incoming.ContainsKey(avgId)).OrderBy(id => id);

    /// <summary>Finish triggers claimed by more than one script; the export currently has none.</summary>
    public static IReadOnlyList<int> DuplicateTails => DuplicateTailIds;

    /// <summary>
    /// Option targets the bounded export did not walk. A branch can name an AVG outside the selected
    /// story slice; the graph keeps the edge but cannot resolve it to a node.
    /// </summary>
    public static IEnumerable<int> UnresolvedOptionTargets =>
        Nodes.Values.SelectMany(node => node.Options)
            .Select(option => option.AvgId)
            .Where(avgId => avgId != 0 && !Nodes.ContainsKey(avgId))
            .Distinct()
            .OrderBy(avgId => avgId);

    /// <summary>Every AVG id the shipped chapter index names, in chapter/beat order.</summary>
    public static IEnumerable<int> ChapterBeats =>
        EarlyMainlineData.AvgChapters.Values
            .SelectMany(chapter => chapter.GetProperty("beats").EnumerateArray())
            .Select(beat => beat.Number("avg"));

    private static IReadOnlyDictionary<int, int> BuildTriggerToAvg()
    {
        var map = new Dictionary<int, int>();
        foreach (var (id, row) in EarlyMainlineData.Triggers)
        {
            if (!row.Flag("a_avg_enabled")) continue;
            var avgId = row.Number("a_avg_id");
            if (avgId != 0) map[id] = avgId;
        }
        return map;
    }

    private static IReadOnlyDictionary<int, Node> BuildNodes()
    {
        var nodes = new Dictionary<int, Node>();
        foreach (var (id, script) in EarlyMainlineData.AvgScripts)
        {
            var finish = script.Number("trigger_on_finish");
            var options = script.GetProperty("options").EnumerateArray()
                .Select(option => new Option(
                    option.Text("text"), option.Number("avg_id"), option.Number("trigger_id")))
                .ToArray();
            nodes[id] = new Node(
                id, script.Number("frames"), script.Text("ending"), finish, options,
                TriggerToAvg.GetValueOrDefault(finish));
        }
        return nodes;
    }

    private static (IReadOnlyDictionary<int, int> Tails, IReadOnlyList<int> Duplicates) BuildTails()
    {
        var tails = new Dictionary<int, int>();
        var duplicates = new List<int>();
        foreach (var node in Nodes.Values)
        {
            if (node.FinishTrigger == 0) continue;
            if (!tails.TryAdd(node.FinishTrigger, node.Id)) duplicates.Add(node.FinishTrigger);
        }
        return (tails, duplicates);
    }

    private static IReadOnlyDictionary<int, int> BuildIncoming()
    {
        var incoming = new Dictionary<int, int>();
        foreach (var node in Nodes.Values)
        {
            foreach (var option in node.Options)
                if (Nodes.ContainsKey(option.AvgId)) incoming[option.AvgId] = node.Id;
            if (node.NextAvgId != 0 && Nodes.ContainsKey(node.NextAvgId))
                incoming[node.NextAvgId] = node.Id;
        }
        return incoming;
    }
}

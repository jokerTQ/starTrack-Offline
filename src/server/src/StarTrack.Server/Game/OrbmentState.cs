namespace StarTrack.Server.Game;

/// <summary>
/// The runtime half of the 导力器: what a save carries and how a new character's build is raised.
///
/// The state is deliberately the client's own shape -- a layout id, one rank per socket and one bag
/// cell per filled socket -- because the client rebuilds its Orbment straight out of it
/// (Orbment.OnDeserialized inserts whatever the payload names, without re-running its own tests). Two
/// consequences the rest of this file is built around:
///
/// - A socket points at a *cell*, not at an item. The cell is the thing the client looks up in bag 8 by
///   sid, so a reference that outlives its cell reads as a null quartz and the socket editor
///   dereferences it. A loose cell therefore only ever leaves the bag by being sold: fill moves it into
///   bag 8, empty moves it back to bag 3, where both the storage panel and OrbmentUtil.GetQuartzsByType
///   can offer it again.
/// - The same state is rendered twice: OrbmentSyncData for the editor, and RoleData.orbment/quartz for
///   the read-only character card, which PanelCharInfo feeds to OrbmentUtil.CreateOrbment. That
///   overload raises each rank with a bare while loop, so orbment[0] -- the master, which has no rank
///   -- must stay 0 or the card never finishes opening.
/// </summary>
public static class OrbmentState
{
    /// <summary>Gives every owned character without a record the build its design row suggests.</summary>
    public static void EnsureOwned(PlayerProgress progress)
    {
        foreach (var pid in progress.OwnedRoles)
            if (!progress.Orbments.ContainsKey(pid)) Create(progress, pid);
    }

    /// <summary>
    /// OrbmentUtil.CreateOrbment for one character: each ring raises its sockets to the layout's
    /// default rank, then the layout's suggested quartz goes into the master and the sockets it names.
    /// Null when the role names no layout -- a character with no 导力器 has no record to sync.
    /// </summary>
    public static PlayerProgress.OrbmentProgress? Create(PlayerProgress progress, int pid)
    {
        var layoutId = OrbmentTables.OrbmentIdFor(progress.DesignOf(pid));
        var layout = OrbmentTables.LayoutFor(layoutId);
        if (layout is null) return null;

        var orbment = new PlayerProgress.OrbmentProgress(pid) { LayoutId = layoutId };
        progress.Orbments[pid] = orbment;

        foreach (var ring in layout.Rings)
            foreach (var slot in ring)
            {
                // Index 0 is the ring's master anchor, and the master socket has no rank of its own.
                if (slot == OrbmentTables.MasterSocket) continue;
                var rank = layout.SlotDefaultRank(slot);
                if (rank > 0) orbment.SlotRanks[slot] = rank;
            }

        if (layout.HasDefaultMasterQuartz)
            orbment.MasterQuartzSid = AddCell(progress, layout.default_master_quartz).Sid;
        for (var slot = 1; slot <= OrbmentTables.SlotCount; slot++)
            if (layout.HasSlotDefaultQuartz(slot))
                orbment.SlotQuartzSids[slot] = AddCell(progress, layout.SlotDefaultQuartz(slot)).Sid;

        return orbment;
    }

    /// <summary>
    /// A new cell in the bag the caller names: 8 for a layout's own quartz, 3 for one the player was
    /// granted or bought. Sid is the client's per-bag slot id, and it is the only handle an Orbment
    /// holds, so it is allocated once and then carried through every move and promotion.
    /// </summary>
    public static PlayerProgress.QuartzCell AddCell(
        PlayerProgress progress, int itemId, int bag = OrbmentTables.SocketedQuartzBag)
    {
        var sid = progress.QuartzCells.Count == 0
            ? 1
            : progress.QuartzCells.Keys.Max() + 1;
        var cell = new PlayerProgress.QuartzCell(sid, itemId, bag)
        {
            // Nothing has shown this cell to the client yet, and the payload builder uses PushedBag to
            // decide which bag has to be told the cell is gone.
            PushedBag = 0,
        };
        progress.QuartzCells[sid] = cell;
        return cell;
    }

    public static PlayerProgress.QuartzCell? Cell(PlayerProgress progress, int sid) =>
        sid != 0 && progress.QuartzCells.TryGetValue(sid, out var cell) ? cell : null;

    /// <summary>
    /// The quartz a cell holds, resolved item id -> R_DesignItemRow.param1 -> R_DesignQuartzRow. Null for
    /// a cell that names something the quartz table has no row for, which is what OrbmentUtil.IsQuartz
    /// would have refused at the door.
    /// </summary>
    public static OrbmentTables.Quartz? QuartzOf(PlayerProgress progress, int sid) =>
        Cell(progress, sid) is { } cell ? OrbmentTables.QuartzForItem(cell.ItemId) : null;

    /// <summary>The character that holds this cell, and the socket it sits in.</summary>
    public static (PlayerProgress.OrbmentProgress Orbment, int Socket)? HolderOf(
        PlayerProgress progress, int sid)
    {
        foreach (var orbment in progress.Orbments.Values)
        {
            var socket = orbment.SocketOf(sid);
            if (socket is not null) return (orbment, socket.Value);
        }
        return null;
    }

    /// <summary>
    /// The second rendering of the same state: the seven-cell arrays RoleData carries and PanelCharInfo
    /// hands to OrbmentUtil.CreateOrbment to draw a character card. Index 0 is the master, whose socket
    /// has no rank, so <c>orbment[0]</c> stays 0 -- that overload raises each rank in a bare while loop
    /// and a non-zero master rank never terminates.
    /// </summary>
    public static (int[] Orbment, int[] Quartz) CardArrays(PlayerProgress progress, int roleId)
    {
        var orbment = new int[OrbmentTables.SlotCount + 1];
        var quartz = new int[OrbmentTables.SlotCount + 1];
        if (!progress.Orbments.TryGetValue(roleId, out var record)) return (orbment, quartz);

        for (var socket = 1; socket <= OrbmentTables.SlotCount; socket++)
            orbment[socket] = record.SlotRank(socket);
        quartz[OrbmentTables.MasterSocket] = ItemOf(progress, record.MasterQuartzSid);
        for (var socket = 1; socket <= OrbmentTables.SlotCount; socket++)
            quartz[socket] = ItemOf(progress, record.SidOf(socket));
        return (orbment, quartz);
    }

    public static int ItemOf(PlayerProgress progress, int sid) => Cell(progress, sid)?.ItemId ?? 0;

    /// <summary>
    /// The uid RoleData hands the client for this character. PlayerOrbment keys its dictionary by it, so
    /// every orbment payload and the role payload have to spell the same string.
    /// </summary>
    public static string UidOf(int roleId) => roleId.ToString();
}

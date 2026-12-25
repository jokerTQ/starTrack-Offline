using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The notification queue behind PanelNotifier: a set of notification table ids, each with the time
/// it arrived and whether the player has seen it. The client owns rendering and its own unread dots;
/// every frame here only carries the ids and the flags.
///
/// Sync is answered once at login (SyncUtil.cs:146 waits on it), so the queue has to survive a
/// restart. Add/Remove/Read are the panel's three edits and all answer with the ordinary Update
/// frame -- the client applies its copy from that frame, not from its own request
/// (PlayerNotification.cs:86-118, :174-201), so an empty answer would leave the panel showing the
/// row the server already dropped.
///
/// The timestamp is only ever compared against another notification's (PanelNotifier.cs:411-432
/// sorts newest first), never against RealTime, so it stays true UTC like mail and login-bonus
/// times rather than moving onto ServerClock's local frame (issue #27).
/// </summary>
public sealed partial class GameSession
{
    private const uint NotificationSyncReq = 1;
    private const uint NotificationAddReq = 2;
    private const uint NotificationRemoveReq = 3;
    private const uint NotificationReadReq = 4;

    private const uint NotificationSyncReply = 17;
    private const uint NotificationUpdateReply = 18;

    private const int NotificationSuccess = 0;
    private const int NotificationAddError = 18;

    private const int NotificationAdd = 1;
    private const int NotificationRemove = 2;
    private const int NotificationRead = 3;

    /// <summary>
    /// Synthetic SettledTriggers key for "this quest's one-time notices were already seeded". The
    /// notices are removable by the player's ×, so <see cref="RestoreCompletedQuestNotifications"/>
    /// cannot use the queue itself to decide whether a completed quest still owes them; this marker
    /// survives a dismissal and stops the login repair from putting them back every session.
    /// </summary>
    private const int QuestNotificationMarkerBase = 2_100_000_000;
    private static int QuestNotificationMarker(int quest) => QuestNotificationMarkerBase + quest;

    public IReadOnlyList<SyncChannels.Reply> HandleNotificationRequest(RpcMessage rpc) =>
        HandleNotificationRequest(rpc, DateTimeOffset.UtcNow.ToUnixTimeSeconds());

    internal IReadOnlyList<SyncChannels.Reply> HandleNotificationRequest(RpcMessage rpc, long now)
    {
        lock (_progress)
        {
            return rpc.Cmd() switch
            {
                NotificationSyncReq => SyncNotifications(),
                NotificationAddReq => [AddNotification((int)rpc.Arg(1), now)],
                NotificationRemoveReq => [RemoveNotification((int)rpc.Arg(1))],
                NotificationReadReq => [AnswerNotification(ReadNotifications(rpc.JsonArgs(0).FirstOrDefault()))],
                _ => [],
            };
        }
    }

    /// <summary>
    /// The full queue, in row-id order so two syncs of one account are byte-identical. The client
    /// adds whatever arrives to its own table and treats read == 0 as unread
    /// (PlayerNotification.cs:150-168).
    ///
    /// A save that claimed a reward before the queue learned to drop its notice still carries the
    /// row; the sync is where that is cleaned up. The payload leaves the dropped ids out and a type-2
    /// update names them, so a client whose model already holds the row loses it too -- Sync only
    /// upserts and never clears what it is not told about (PlayerNotification.cs:150-168).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> SyncNotifications()
    {
        var removed = DropClaimedAchievementNotifications();
        List<SyncChannels.Reply> replies = [new(
            RpcChannels.S2C_PlayerNotification, NotificationSyncReply,
            IntArgs: [NotificationSuccess],
            Json: [JsonSerializer.Serialize(_progress.Notifications.Values
                .OrderBy(entry => entry.Id)
                .Select(entry => new { id = entry.Id, read = entry.Read ? 1 : 0, time = entry.Time }))],
            EchoId: true)];
        if (removed.Count > 0) replies.Add(PushNotification(removed));
        return replies;
    }

    private SyncChannels.Reply AddNotification(int id, long now)
    {
        // An id the client cannot draw is refused instead of queued: PanelNotifier logs and skips it,
        // so a typo would otherwise sit in the save forever and never show up.
        if (!NotificationTables.HasRow(id)) return RefuseNotificationAdd();
        // A second add of a row the player already has is a no-op, not an error: the trigger that
        // names it must stay re-runnable without duplicating the panel entry.
        if (_progress.Notifications.ContainsKey(id)) return AnswerNotification([]);
        _progress.Notifications[id] = new PlayerProgress.NotificationEntry(id, (int)now);
        return AnswerNotification([new NotificationEditRow(NotificationAdd, id, now)]);
    }

    /// <summary>
    /// A remove names the row the player just pressed × on; the update is what actually takes it off
    /// the panel, so it is only emitted when something was there. Unknown ids are a no-op rather than
    /// an error, because a stale panel can ask twice.
    /// </summary>
    private SyncChannels.Reply RemoveNotification(int id) =>
        _progress.Notifications.Remove(id)
            ? AnswerNotification([new NotificationEditRow(NotificationRemove, id, 0)])
            : AnswerNotification([]);

    /// <summary>
    /// Read carries one comma-joined string of ids (PlayerNotification.cs:106-118), not one request
    /// per row: opening the panel marks every row on the page, then sends the batch on close. Ids
    /// already read, or naming no queued row, contribute nothing.
    /// </summary>
    private IReadOnlyList<NotificationEditRow> ReadNotifications(string? ids)
    {
        var updates = new List<NotificationEditRow>();
        foreach (var text in (ids ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!int.TryParse(text, out var id) || !_progress.Notifications.TryGetValue(id, out var entry))
                continue;
            if (entry.Read) continue;
            entry.Read = true;
            updates.Add(new NotificationEditRow(NotificationRead, id, 0));
        }
        return updates;
    }

    private SyncChannels.Reply AnswerNotification(IReadOnlyList<NotificationEditRow> updates) => new(
        RpcChannels.S2C_PlayerNotification, NotificationUpdateReply,
        IntArgs: [NotificationSuccess], Json: [NotificationJson(updates)], EchoId: true);

    /// <summary>
    /// A frame the server pushes while answering some other channel (an achievement unlock, a trigger
    /// row's a_notification). It must not echo that request's id: the client pops the id in
    /// OnClientCmdReceived and, if the async-op pool still holds it (removal waits for the next poll
    /// tick, AsyncOpManager.Tick), looks it up as NotificationRpcReq -- a foreign op type casts to
    /// null (AsyncOpManager.cs:114) and the Done() on the next line throws, which aborts the whole
    /// poll and leaves the page's loading overlay up. Zero is the client's unmanaged id, so it never
    /// touches the pool.
    /// </summary>
    private SyncChannels.Reply PushNotification(IReadOnlyList<NotificationEditRow> updates) => new(
        RpcChannels.S2C_PlayerNotification, NotificationUpdateReply,
        IntArgs: [NotificationSuccess], Json: [NotificationJson(updates)], ZeroId: true);

    private static string NotificationJson(IReadOnlyList<NotificationEditRow> updates) =>
        JsonSerializer.Serialize(updates.Select(update => new
        {
            type = update.Type,
            id = update.Id,
            value = update.Value,
        }));

    private SyncChannels.Reply RefuseNotificationAdd() => new(
        RpcChannels.S2C_PlayerNotification, NotificationUpdateReply,
        IntArgs: [NotificationAddError], Json: ["[]"], EchoId: true);

    private readonly record struct NotificationEditRow(int Type, int Id, long Value);

    /// <summary>
    /// Pushes a batch add for the ids a trigger row names. The client's parser understands
    /// a_notification but has no executor for ModifyNotificationAction, so the queue is this
    /// server's to build.
    /// </summary>
    private void ApplyNotifications(JsonElement row, List<SyncChannels.Reply> replies)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var updates = new List<NotificationEditRow>();
        foreach (var id in NotificationIds(row))
        {
            // RowRefusals already vetted the ids; re-checking here keeps the executor honest when it
            // runs without that gate.
            if (!NotificationTables.HasRow(id) || _progress.Notifications.ContainsKey(id)) continue;
            _progress.Notifications[id] = new PlayerProgress.NotificationEntry(id, (int)now);
            updates.Add(new NotificationEditRow(NotificationAdd, id, now));
        }
        if (updates.Count > 0) replies.Add(PushNotification(updates));
    }

    /// <summary>
    /// Adds the function-unlock rows declared for a completed quest. The notification table owns
    /// their localized text and icon; this only records the ids and pushes the same update shape as
    /// a trigger row's a_notification action.
    /// </summary>
    private void QueueQuestNotifications(int quest, List<SyncChannels.Reply> replies)
    {
        var ids = EarlyMainlineData.NotificationsForQuest(quest);
        if (ids.Count == 0) return;
        // Seed once per quest. The player may delete a notice with ×; the marker is what keeps the
        // next login's repair from re-adding it.
        if (!_progress.SettledTriggers.Add(QuestNotificationMarker(quest))) return;

        var updates = new List<NotificationEditRow>();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        foreach (var id in ids)
        {
            if (!NotificationTables.HasRow(id) || _progress.Notifications.ContainsKey(id)) continue;
            _progress.Notifications[id] = new PlayerProgress.NotificationEntry(id, (int)now);
            updates.Add(new NotificationEditRow(NotificationAdd, id, now));
        }
        if (updates.Count > 0) replies.Add(PushNotification(updates));
    }

    private void RestoreCompletedQuestNotifications()
    {
        var replies = new List<SyncChannels.Reply>();
        foreach (var quest in _progress.Quests.Values.Where(quest => quest.Status == QuestCompleted))
            QueueQuestNotifications(quest.Id, replies);
    }

    /// <summary>
    /// A save that completed quest 107 before these rows were exported still owes the prologue's
    /// 剧情支援招募 banner and the 说明 page unlock. The tutorial page only needs the general sync
    /// (SeenTutorials feeds PlayerGeneral.Tutorial); the carousel is a client-owned row with no
    /// action, so it is queued for the next sync batch and marked settled exactly once.
    /// </summary>
    private void RestoreCompletedQuestUnlocks()
    {
        // A follow-up may start a guide, so the dictionary can grow while this loop runs.
        foreach (var quest in _progress.Quests.Values
                     .Where(quest => quest.Status == QuestCompleted).ToList())
        {
            foreach (var trigger in EarlyMainlineData.PushesForQuest(quest.Id))
                if (CanRunTrigger((uint)trigger) &&
                    _progress.SettledTriggers.Add(trigger))
                    _readyAfterPushes.Add(trigger);
            foreach (var page in EarlyMainlineData.TutorialUnlocksForQuest(quest.Id))
                _progress.SeenTutorials.Add(page);
            // A save past 203 from before the awakening follow-up still owes the two Mishy and the
            // panel_advancing hand. The box pays once (negated-id marker); the pages are marked
            // read instead of popped, and the guide starts with its arming step settled so the
            // client's trigger 90221 lights the overlays from the initial quest sync.
            ApplyQuestFollowUp(quest.Id, new List<SyncChannels.Reply>(), announce: false);
            // The 回想探索 sysmsg is a client-owned trigger; queue it for the next trigger batch
            // for a save that finished an area quest before this hook existed.
            if (IsAreaUnlockQuest(quest.Id) &&
                _progress.SettledTriggers.Add(AreaRecollectMarkerBase - quest.Id))
                _readyAfterPushes.Add((int)AreaRecollectSysMsg);
        }
    }

    /// <summary>The comma-joined id list of a_notification_id, exactly as the client parser splits it.</summary>
    internal static int[] NotificationIds(JsonElement row) =>
        row.Text("a_notification_id")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(text => int.TryParse(text, out var id) ? id : 0)
            .Where(id => id != 0)
            .ToArray();
}

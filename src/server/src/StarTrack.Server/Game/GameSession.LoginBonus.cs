using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The login bonus and the mailbox that pays it out.
///
/// The claim and the reward are two steps on the wire. <c>LoginBonusCheckedReq</c> only marks the
/// day claimed; <c>PlayerLoginBonus.HandleLoginBonusCheckedCmd</c> flips <c>Checked</c> and nothing
/// else. The design row for the day names a mail, and the mail's giftbox is what the mailbox's
/// receive path grants -- so a claim here advances the day and drops one mail, and only
/// <c>ReceiveReq</c> moves currency, items or a role.
///
/// Groups 2 and 8 are served: both are permanent, non-windowed signup groups. Group 2 is the
/// shipped 1120-day launch signup; group 8 is the custom 7-day launch signup that folds in the
/// login and first-recharge gifts for a server without top-up. See `work/export_login_bonus.py`.
/// </summary>
public sealed partial class GameSession
{
    private const uint LoginBonusSyncReply = 2;
    private const uint LoginBonusCheckedReply = 18;
    private const uint BeginnerBonusCheckedReply = 34;
    private const int LoginBonusCooldownNotOver = 255;

    private const uint MailListReply = 2;
    private const uint MailUnreadCountReply = 4;
    private const uint MailReceiveReply = 6;
    private const uint MailReceiveAllReply = 8;
    private const uint MailDeleteReply = 10;
    private const uint MailDeleteAllReply = 12;
    private const int MailDoesntExist = 19;

    /// <summary>
    /// PlayerLoginBonus.HandleSyncCmd: group_data entries carry the days already claimed, the day to
    /// claim next, and whether today's claim is done. The client schedules its next sync from
    /// <c>second</c>, so that has to be the real distance to local midnight.
    /// </summary>
    public string LoginBonusSyncData()
    {
        lock (_progress)
        {
            var groups = new List<Dictionary<string, object>>();
            foreach (var group in LoginBonusData.Groups)
            {
                var total = LoginBonusData.DayCount(group);
                var state = _progress.LoginBonuses.GetValueOrDefault(group);
                var claimed = Math.Min(state?.DaysClaimed ?? 0, total);
                var complete = claimed >= total;
                var checkedToday = complete || state?.LastClaimDate == LocalDate();
                groups.Add(new Dictionary<string, object>
                {
                    ["group"] = group,
                    ["day_count"] = claimed,
                    ["duration_s"] = 0,
                    ["duration_e"] = 0,
                    ["reward_day"] = complete ? total : claimed + 1,
                    ["checked"] = checkedToday ? 1 : 0,
                    ["count_per_page"] = LoginBonusData.CountPerPage(group),
                });
            }

            return JsonSerializer.Serialize(new
            {
                group_data = groups,
                l_checked = 0,
                // The beginner reward is a separate campaign this server does not serve. Sending 1
                // keeps PanelBulletin from opening a panel whose only request (33) would hang.
                beginner_checked = 1,
                // The window is a scene-change flush on the client (SubSceneDistrict.OnSceneSwitched ->
                // ShowPanelBulletin), so an account that is still inside the opening story has to be told
                // 0: leaving the tutorial battle switches the scene one frame before the post-battle AVG
                // is queued, and the sign-in would land on top of the story. CompleteQuest opens the door
                // with the same sync when 序章 closes.
                active = groups.Count > 0 && IsQuestCompleted(PrologueQuest) ? 1 : 0,
                second = SecondsToReset(),
                vip1 = 0,
                vip2 = 0,
                vip3 = 0,
            });
        }
    }

    /// <summary>
    /// The sync as the server hands it unasked. HandleSyncCmd re-reads <c>active</c> on every sync and
    /// dispatches ACTIVATED when it says 1, so this frame is also the moment the window may open.
    ///
    /// The echo bucket has to be here even though nothing asked: <c>PlayerLoginBonusClientCmdRT</c>
    /// pops <c>uint64[0]</c> unconditionally before the handler runs, so a push without it is dropped
    /// in dispatch with only a <c>poll: event execution error</c> in the client log. Nothing is pending
    /// on an unasked sync, so the bucket carries the client's unmanaged id 0 (<c>ZeroId</c>) rather
    /// than the id of the request this push happens to ride on.
    /// </summary>
    private SyncChannels.Reply LoginBonusSyncPush() =>
        new(RpcChannels.S2C_PlayerLoginBonus, LoginBonusSyncReply,
            IntArgs: [0], Json: [LoginBonusSyncData()], ZeroId: true);

    /// <summary>
    /// LoginBonusCheckedReq(17). One claim per local calendar day; the reward becomes a mail for the
    /// day just reached, and the mailbox is the only place it can be taken from.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> ClaimLoginBonus(int group)
    {
        lock (_progress)
        {
            if (!LoginBonusData.HasGroup(group)) return [LoginBonusRefused(group)];

            var state = State(group);
            var total = LoginBonusData.DayCount(group);
            if (state.DaysClaimed >= total || state.LastClaimDate == LocalDate())
                return [LoginBonusRefused(group)];

            var day = state.DaysClaimed + 1;
            var row = LoginBonusData.Day(group, day);
            var mailId = row.GetProperty("mail").GetInt32();
            var giftId = row.GetProperty("gift").GetInt32();
            AddMail(_progress, mailId, giftId);

            state.DaysClaimed = day;
            state.LastClaimDate = LocalDate();
            return
            [
                new(RpcChannels.S2C_PlayerLoginBonus, LoginBonusCheckedReply,
                    IntArgs: [0, (uint)group], EchoId: true),
                // The mail is unread the moment it lands, so the icon has to light now; the client
                // never learns about a mail it was not told about (its count only moves on the login
                // reply and the receive replies).
                MailUnreadCountPush(),
            ];
        }
    }

    public IReadOnlyList<SyncChannels.Reply> HandleLoginBonusRequest(RpcMessage rpc)
    {
        switch (rpc.Cmd())
        {
            case 1:
                // PanelGacha.OnPanelDisable sends this sync as the recruit result screen closes --
                // the first moment the 编成 guide may go live (see StartGuideAfterGachaPanel).
                return
                [
                    new(RpcChannels.S2C_PlayerLoginBonus, LoginBonusSyncReply,
                        IntArgs: [0], Json: [LoginBonusSyncData()], EchoId: true),
                    .. StartGuideAfterGachaPanel(),
                ];
            case 17:
                return ClaimLoginBonus((int)rpc.Arg(1));
            // BeginnerBonusCheckedReq. Answering keeps the AsyncOp from waiting forever; the panel
            // is never advertised because the sync above reports beginner_checked = 1.
            case 33:
                return
                [
                    new(RpcChannels.S2C_PlayerLoginBonus, BeginnerBonusCheckedReply,
                        IntArgs: [0], EchoId: true),
                ];
            default:
                return [];
        }
    }

    public IReadOnlyList<SyncChannels.Reply> HandleMailRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            var uid = rpc.JsonArgs(0).FirstOrDefault() ?? "";
            return rpc.Cmd() switch
            {
                // The list reply tells the client which mails exist, never how many are unread
                // (SetMailList leaves UnreadMailCount alone), so the count rides along on every open.
                1 => [new(RpcChannels.S2C_PlayerMail, MailListReply,
                    IntArgs: [0, 1], Json: [MailListJson()], EchoId: true),
                    MailUnreadCountPush()],
                3 => [new(RpcChannels.S2C_PlayerMail, MailUnreadCountReply,
                    IntArgs: [0, (uint)_progress.Mails.Count(mail => !mail.Read)], EchoId: true)],
                5 => ReceiveMail(uid),
                7 => ReceiveAllMails(),
                9 => DeleteMail(uid),
                11 => DeleteAllMails(),
                _ => [],
            };
        }
    }

    /// <summary>
    /// One mail in the shape PlayerMail.SetMailList reads. "1" is the design mail row, so the client
    /// resolves a type-1 sender and the subject/content text itself; "7" is the giftbox it renders as
    /// the attachment. Every sibling key has to exist: the parser dereferences "8", "9", "11" and
    /// "13" without a null check once the attachment object is present.
    /// </summary>
    private string MailListJson()
    {
        var list = new List<Dictionary<string, object>>();
        foreach (var mail in _progress.Mails)
        {
            list.Add(new Dictionary<string, object>
            {
                ["1"] = mail.MailId,
                ["2"] = mail.Uid,
                ["3"] = mail.Read,
                ["4"] = "[]",
                ["5"] = mail.Timestamp,
                ["6"] = JsonSerializer.Serialize(new Dictionary<string, object>
                {
                    ["7"] = mail.GiftBoxId,
                    ["8"] = new Dictionary<int, int>(),
                    ["9"] = new Dictionary<int, int>(),
                    ["11"] = 0,
                    ["13"] = new Dictionary<int, int>(),
                }),
                ["10"] = "",
                ["12"] = "",
            });
        }
        return JsonSerializer.Serialize(list);
    }

    private IReadOnlyList<SyncChannels.Reply> ReceiveMail(string uid)
    {
        if (FindMail(uid) is not { } mail)
            return MailRefused(MailReceiveReply, MailDoesntExist);

        var replies = new List<SyncChannels.Reply>();
        var wasUnread = !mail.Read;
        if (wasUnread)
        {
            mail.Read = true;
            ApplyLoginGift(mail.GiftBoxId, replies);
        }
        replies.Add(new(RpcChannels.S2C_PlayerMail, MailReceiveReply,
            IntArgs: [0], Json: [uid], EchoId: true));
        if (wasUnread) replies.Add(MailUnreadCountPush());
        return replies;
    }

    /// <summary>
    /// ReceiveAllReq. The client marks the uids in the reply's string as read, so the reply names
    /// exactly the mails this request paid; already-received ones stay untouched.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ReceiveAllMails()
    {
        var target = _progress.Mails.Where(mail => !mail.Read).ToList();
        var replies = new List<SyncChannels.Reply>();
        if (target.Count > 0)
        {
            ApplyGiftEntries(target.SelectMany(mail => GiftEntries(mail.GiftBoxId)), replies);
            foreach (var mail in target) mail.Read = true;
        }
        replies.Add(new(RpcChannels.S2C_PlayerMail, MailReceiveAllReply,
            IntArgs: [0], Json: [JsonSerializer.Serialize(target.Select(mail => mail.Uid))],
            EchoId: true));
        // Also pushed when the box had nothing unread: a client that still believes there is mail
        // left sends this request precisely to settle the number, and an empty uid list never
        // touches its copy (ReceiveAllAttachments only subtracts names it finds in the list).
        replies.Add(MailUnreadCountPush());
        return replies;
    }

    private IReadOnlyList<SyncChannels.Reply> DeleteMail(string uid)
    {
        if (FindMail(uid) is not { } mail)
            return MailRefused(MailDeleteReply, MailDoesntExist);
        _progress.Mails.Remove(mail);
        return
        [
            new(RpcChannels.S2C_PlayerMail, MailDeleteReply,
                IntArgs: [0], Json: [uid], EchoId: true),
            // Deleting is the one path whose local count never moves (PlayerMail.cs:312-353), so a
            // deleted unread mail would otherwise leave the icon lit until the next login.
            MailUnreadCountPush(),
        ];
    }

    /// <summary>
    /// DeleteAllReq. UIMailboxMailList sends it once the player confirms sysmsg 8510, with no uid
    /// list: the server decides which mails the reply removes (PlayerMail.DeleteAllMails deletes
    /// exactly the uids it names). Unread mail still holds an unclaimed attachment, so it stays;
    /// only read mail goes.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> DeleteAllMails()
    {
        var target = _progress.Mails.Where(mail => mail.Read).ToList();
        foreach (var mail in target) _progress.Mails.Remove(mail);
        return
        [
            new(RpcChannels.S2C_PlayerMail, MailDeleteAllReply,
                IntArgs: [0], Json: [JsonSerializer.Serialize(target.Select(mail => mail.Uid))],
                EchoId: true),
            MailUnreadCountPush(),
        ];
    }

    private PlayerProgress.MailEntry? FindMail(string uid) =>
        _progress.Mails.FirstOrDefault(mail => mail.Uid == uid);

    /// <summary>Files one unread mail into a progress aggregate; the mailbox uid is per account.</summary>
    private static PlayerProgress.MailEntry AddMail(PlayerProgress progress, int mailId, int giftBoxId)
    {
        var entry = new PlayerProgress.MailEntry(
            (progress.NextMailUid++).ToString(CultureInfo.InvariantCulture),
            mailId, giftBoxId, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        progress.Mails.Add(entry);
        return entry;
    }

    private void ApplyLoginGift(int giftId, List<SyncChannels.Reply> replies)
    {
        if (LoginBonusData.HasGift(giftId))
            ApplyGiftEntries(LoginBonusData.Gift(giftId).EnumerateArray(), replies);
        else if (TutorData.HasGift(giftId))
            ApplyGiftEntries(TutorData.Gift(giftId).EnumerateArray(), replies);
    }

    private static IEnumerable<JsonElement> GiftEntries(int giftId) =>
        LoginBonusData.HasGift(giftId) ? LoginBonusData.Gift(giftId).EnumerateArray()
        : TutorData.HasGift(giftId) ? TutorData.Gift(giftId).EnumerateArray()
        : [];

    private PlayerProgress.LoginBonusProgress State(int group)
    {
        if (!_progress.LoginBonuses.TryGetValue(group, out var state))
            _progress.LoginBonuses[group] = state = new PlayerProgress.LoginBonusProgress(group);
        return state;
    }

    private static string LocalDate() => DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static int SecondsToReset() =>
        Math.Max(0, (int)Math.Ceiling((DateTime.Today.AddDays(1) - DateTime.Now).TotalSeconds));

    /// <summary>
    /// The mail icon's red dot is UnreadMailCount and nothing else: PanelOption reads it whenever
    /// mail changes (PanelOption.cs:82-85) and the mailbox tab does the same (PanelMailbox.cs:161-175).
    /// The client sets that number once from the login count reply (SyncUtil.cs:142,
    /// PlayerMail.cs:484-486) and afterwards only subtracts what a receive reply names; its delete
    /// path never touches the value (PlayerMail.cs:312-353). Pushing the server's own count after
    /// every change is therefore what keeps the dot honest, and it also settles a client whose copy
    /// drifted before this rule existed.
    /// </summary>
    private SyncChannels.Reply MailUnreadCountPush() => new(
        RpcChannels.S2C_PlayerMail, MailUnreadCountReply,
        IntArgs: [0, (uint)_progress.Mails.Count(mail => !mail.Read)], ZeroId: true);

    private static SyncChannels.Reply LoginBonusRefused(int group) =>
        new(RpcChannels.S2C_PlayerLoginBonus, LoginBonusCheckedReply,
            IntArgs: [LoginBonusCooldownNotOver, (uint)group], EchoId: true);

    private static IReadOnlyList<SyncChannels.Reply> MailRefused(uint cmd, int errno) =>
        [new(RpcChannels.S2C_PlayerMail, cmd, IntArgs: [(uint)errno], EchoId: true)];
}

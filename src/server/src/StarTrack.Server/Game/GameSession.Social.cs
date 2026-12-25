using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Game;

/// <summary>
/// 好友 / 聊天室 / 排行榜 / 邀请与推荐: the four Player* channels that need other accounts.
///
/// This server used to answer them with empty frames because every account shared one identity
/// (<c>PlayerGeneral.Uid = "1"</c>) and there was nobody else to show. The shared world now lives
/// in <see cref="SocialStore"/>: every account gets its own stable uid (the same account-name hash
/// the guild key uses), its session publishes a <see cref="SocialProfile"/> row, and these handlers
/// translate the wire commands into store operations plus push frames for whichever accounts are
/// connected at the moment (a second client is never required: an account can be driven through
/// the <c>/debug/social</c> endpoint or an operator script).
///
/// Wire shapes mirror the generated readers in <c>Player{Friend,ChatRoom,Referee,Ranking}</c>:
/// <list type="bullet">
/// <item>Friend: uint32 cmd + two string buckets; 529 pairs each Friend JSON with a parallel
/// state string ("friend" | "apply" | "waiting") and dispatches the event SceneSync waits on.</item>
/// <item>ChatRoom: uint32 cmd + uint32 arg bucket + string bucket. Polling 339 also carries the
/// per-session room list (528) and any pending private messages (768) as pushes.</item>
/// <item>Referee: SINT32 cmd (CmdIsSint32) + sint32 arg bucket + string buckets. 272 answers
/// 784 (the TutorSync key), then the referee list (786) and the referral card (785).</item>
/// <item>Ranking: uint32 cmd, the board id sits in the sint32 bucket (bucket 0 -- the request
/// pushes no sint32 scalar), and 528 pairs rank/score ints with RankingSyncData JSON. Entry 0 is
/// the top-score row the client reads but never lists; the requester's own row echoes uid "1"
/// because the client looks itself up against PlayerGeneral.Uid.</item>
/// </list>
/// </summary>
public sealed partial class GameSession
{
    // FriendRpcServerCmd / FriendRpcClientCmd
    private const uint FriendHelpersReq = 272;
    private const uint FriendListReq = 273;
    private const uint FriendBlocksReq = 274;
    private const uint FriendApplyReq = 338;
    private const uint FriendAcceptReq = 339;
    private const uint FriendRejectReq = 340;
    private const uint FriendRemoveReq = 341;
    private const uint FriendQueryByNameReq = 342;
    private const uint FriendRemoveAllReq = 343;
    private const uint FriendBlockReq = 353;
    private const uint FriendUnblockReq = 354;
    private const uint FriendCancelReq = 355;
    private const uint FriendQueryPlayerReq = 356;

    private const uint FriendHelpersReply = 528;
    private const uint FriendListReply = 529;
    private const uint FriendBlocksReply = 530;
    private const uint FriendRemoveReply = 544;
    private const uint FriendInvitePush = 546;
    private const uint FriendAcceptReply = 547;
    private const uint FriendRejectReply = 548;
    private const uint FriendQueryByNameReply = 593;
    private const uint FriendQueryPlayerReply = 594;

    // ChatRoomRpcServerCmd / ChatRoomRpcClientCmd
    private const uint ChatCreateReq = 273;
    private const uint ChatApplyPrivateReq = 274;
    private const uint ChatJoinPublicReq = 275;
    private const uint ChatCheckReq = 276;
    private const uint ChatKickReq = 277;
    private const uint ChatQuitReq = 278;
    private const uint ChatDisbandReq = 279;
    private const uint ChatSearchReq = 304;
    private const uint ChatTagSearchReq = 305;
    private const uint ChatMembersReq = 306;
    private const uint ChatApplysReq = 307;
    private const uint ChatEditReq = 308;
    private const uint ChatRoomMsgReq = 324;
    private const uint ChatGuildMsgReq = 325;
    private const uint ChatRaidMsgReq = 326;
    private const uint ChatPrivateByNameReq = 336;
    private const uint ChatPrivateByUidReq = 337;
    private const uint ChatPublicMsgReq = 338;
    private const uint ChatPublicPollReq = 339;

    private const uint ChatSyncPush = 528;
    private const uint ChatCreateReply = 529;
    private const uint ChatApplyReply = 530;
    private const uint ChatJoinReply = 531;
    private const uint ChatQuitReply = 534;
    private const uint ChatKickTargetPush = 537;
    private const uint ChatDisbandTargetPush = 544;
    private const uint ChatSearchReply = 560;
    private const uint ChatTagSearchReply = 561;
    private const uint ChatMembersReply = 562;
    private const uint ChatEditReply = 563;
    private const uint ChatApplyNoticePush = 576;
    private const uint ChatJoinNoticePush = 577;
    private const uint ChatKickNoticePush = 578;
    private const uint ChatRefuseNoticePush = 579;
    private const uint ChatTargetReply = 580;
    private const uint ChatPrivateMsgPush = 768;
    private const uint ChatPublicListReply = 769;
    private const uint ChatGuildMsgReply = 770;
    private const uint ChatRaidMsgReply = 771;

    // RefereeRpcServerCmd / RefereeRpcClientCmd
    private const uint RefereeSyncReq = 272;
    private const uint RefereeApplyReq = 337;
    private const uint RefereeAcceptReq = 339;
    private const uint RefereeRejectReq = 340;
    private const uint RefereeRemoveReq = 341;
    private const uint RefereeCancelReq = 342;
    private const uint RefereeRewardReq = 343;
    private const uint RefereeRemoveReferralReq = 344;

    private const uint RefereeSyncDoneReply = 784;
    private const uint RefereeReferralReply = 785;
    private const uint RefereeListReply = 786;
    private const uint RefereeRewardReply = 1296;
    private const uint RefereeErrorReply = 65535;

    // RankingRpcRequestCmd / RankingRpcReplyCmd
    private const uint RankingBoardReq = 272;
    private const uint RankingBoardReply = 528;
    private const uint RankingErrorReply = 65535;

    private const int RefereeCooldownSeconds = 300;
    // Notification-table row 7：聊天室成员审核 / 好友申请审核（快捷方式 Chat → panel_telegram）。
    private const int ChatReviewNotificationId = 7;
    private const int RefereeRewardText = 2001401;
    // A stale or repeated 343: the client disables its button exactly while state is level, so
    // this only answers a claim the ladder has nothing left for.
    private const int RefereeRewardRefusedText = 2001405;

    private PlayerProgressStore? _progressStore;
    private bool _ownProfilePublished;
    private bool _directoryEnsured;
    private bool _chatRoomsPushed;

    private static long SocialNow() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>Dispatches the four social channels; the gate calls this for their channel indices.</summary>
    internal async Task<IReadOnlyList<SyncChannels.Reply>> HandleSocialRequestAsync(RpcMessage rpc, CancellationToken ct)
    {
        // The friend / tutor / chat channels look players up by uid or 行动代号, so pull the saved
        // accounts into the directory before the first such request of a session (the ranking
        // channel does its own refresh on every call).
        if (rpc.Index is RpcChannels.C2S_PlayerFriend or RpcChannels.C2S_PlayerChatRoom or RpcChannels.C2S_PlayerReferee
            && !_directoryEnsured)
        {
            _directoryEnsured = true;
            await EnsureSocialDirectoryAsync(ct).ConfigureAwait(false);
        }
        if (rpc.Index == RpcChannels.C2S_PlayerFriend) return await HandleFriendRequestAsync(rpc, ct).ConfigureAwait(false);
        if (rpc.Index == RpcChannels.C2S_PlayerChatRoom) return await HandleChatRoomRequestAsync(rpc, ct).ConfigureAwait(false);
        if (rpc.Index == RpcChannels.C2S_PlayerReferee) return await HandleRefereeRequestAsync(rpc, ct).ConfigureAwait(false);
        if (rpc.Index == RpcChannels.C2S_PlayerRanking) return await HandleRankingRequestAsync(rpc, ct).ConfigureAwait(false);
        return [];
    }

    internal async Task<IReadOnlyList<SyncChannels.Reply>> HandleSocialRequestAsync(RpcMessage rpc)
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        return await HandleSocialRequestAsync(rpc, cts.Token).ConfigureAwait(false);
    }

    // ------------------------------------------------------------------ directory

    private string SocialUid() => SocialStore.UidOf(Account);

    /// <summary>Refreshes this account's directory row from the live aggregate (name, level, numbers).</summary>
    private void PublishOwnProfile()
    {
        if (Account.Length == 0) return;
        SocialStore.Publish(SocialProfile.From(_progress, Account));
        _ownProfilePublished = true;
    }

    /// <summary>
    /// Adds every saved account the store has not seen yet so a fresh server still ranks and
    /// searches accounts cloned before a restart. Existing rows are kept (a live session's publish
    /// is fresher than the save on disk).
    /// </summary>
    private async Task EnsureSocialDirectoryAsync(CancellationToken ct)
    {
        if (_progressStore is null) return;
        try
        {
            var profiles = await _progressStore.ListSocialProfilesAsync(ct).ConfigureAwait(false);
            SocialStore.PublishMissing(profiles);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // A directory refresh is best-effort: the boards still draw every profile already known.
        }
    }

    private static void PushToAccount(string account, SyncChannels.Reply reply)
    {
        if (account.Length == 0) return;
        var conn = GateService.Find(account);
        if (conn is null) return;
        var frame = SyncChannels.Build(reply, id: 0);
        _ = SendPushFrameAsync(conn, frame);
    }

    private static void PushToUid(string uid, SyncChannels.Reply reply)
    {
        var profile = SocialStore.Profile(uid);
        if (profile is not null) PushToAccount(profile.Account, reply);
    }

    /// <summary>
    /// Notification-table row 7 「聊天室成员审核 / 好友申请审核」: icon ui_icon_airship_telegram,
    /// shortcut "6,0" = <c>NotifierShortcutType.Chat</c>. CN 1.2.8 removed the bridge panel's
    /// 电报 button (the PanelBridge prefab leaves BtnTelegram empty and OnPanelStart registers no
    /// click), so this notice's shortcut in PanelNotifier is the only client UI that reaches
    /// <c>panel_telegram</c>: the shortcut switches to the airship scene and opens the room panel
    /// (SceneExploration.ShowPanelInExploration -> IsPanelInAirship). A pending room application
    /// (to the owner) or friend application (to the target) raises it; the row is one-shot per
    /// account until the player removes it with ×, like any other notice.
    /// </summary>
    private async Task PushReviewNotificationAsync(string targetUid, long now, CancellationToken ct)
    {
        if (SocialStore.Profile(targetUid) is not { } profile || profile.Account.Length == 0) return;
        if (string.Equals(profile.Account, Account, StringComparison.OrdinalIgnoreCase)) return;
        var entry = new PlayerProgress.NotificationEntry(ChatReviewNotificationId, (int)now);
        if (_progressStore is not null)
        {
            var progress = _progressStore.GetOrCreate(profile.Account);
            var gate = _progressStore.GateFor(profile.Account);
            await gate.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                lock (progress)
                {
                    if (progress.Notifications.ContainsKey(ChatReviewNotificationId)) return;
                    progress.Notifications[ChatReviewNotificationId] = entry;
                }
                await _progressStore.FlushAsync(profile.Account, progress, ct).ConfigureAwait(false);
            }
            finally
            {
                gate.Release();
            }
        }
        PushToAccount(profile.Account, PushNotification(
            [new NotificationEditRow(NotificationAdd, ChatReviewNotificationId, now)]));
    }

    private static async Task SendPushFrameAsync(ClientConnection conn, RpcMessage frame)
    {
        try
        {
            await conn.Send(MessageType.Rpc, new ClientMessage { RpcPack = { frame } }, CancellationToken.None)
                .ConfigureAwait(false);
        }
        catch
        {
            // The connection is going away; the account's next sync reads the same state back.
        }
    }

    // ------------------------------------------------------------------ shared wire builders

    /// <summary>
    /// Ceiling for one social array bucket. <see cref="RpcUtil.ArrayElmMax"/> (32) is the protocol
    /// limit; <c>SyncChannels.Build</c> throws past it and the gate drops the whole connection.
    /// Lists a player can grow without bound (friends, blocks, members, public chat) are trimmed to
    /// this length instead.
    /// </summary>
    private const int SocialBucketMax = (int)RpcUtil.ArrayElmMax;

    private static Dictionary<string, object?> FriendWire(SocialProfile profile) => new()
    {
        ["uid"] = profile.Uid,
        ["ptype"] = 0,
        ["pid"] = "",
        ["alv"] = profile.Level,
        ["blv"] = profile.BracerLv,
        ["friendnum"] = SocialStore.FriendLists(profile.Uid).Friends.Count,
        ["rid"] = profile.RoleId,
        ["rlv"] = profile.RoleLv,
        ["rbp"] = profile.Power,
        ["updatetime"] = profile.UpdatedAt,
        ["playername"] = profile.Name,
        ["teamname"] = "",
        ["context"] = "",
        ["attrbonus"] = 0,
        ["gname"] = "",
        ["age"] = 0,
        ["area"] = 0,
        ["sex"] = 0,
        ["icon"] = 0,
    };

    private static string FriendJson(SocialProfile profile) => JsonSerializer.Serialize(FriendWire(profile));

    // ------------------------------------------------------------------ friends

    private async Task<IReadOnlyList<SyncChannels.Reply>> HandleFriendRequestAsync(RpcMessage rpc, CancellationToken ct)
    {
        PublishOwnProfile();
        var cmd = rpc.Cmd();
        var args = rpc.JsonArgs(0);
        var uid = SocialUid();
        switch (cmd)
        {
            case FriendHelpersReq:
            {
                var (friends, _, _) = SocialStore.FriendLists(uid);
                var helpers = new List<string>();
                foreach (var friendUid in friends.Take(SocialBucketMax))
                    if (SocialStore.Profile(friendUid) is { } profile) helpers.Add(FriendJson(profile));
                return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendHelpersReply,
                    Json: helpers.Take(SocialBucketMax).ToArray(), Json2: ["{}"])];
            }
            case FriendListReq:
            {
                var (friends, applys, waitings) = SocialStore.FriendLists(uid);
                var json = new List<string>();
                var states = new List<string>();
                void Add(IEnumerable<string> uids, string state)
                {
                    foreach (var other in uids)
                    {
                        // Both buckets move in pairs; stop at the bucket limit so Json and Json2
                        // stay aligned (the client indexes them together).
                        if (json.Count >= SocialBucketMax) return;
                        if (SocialStore.Profile(other) is { } profile)
                        {
                            json.Add(FriendJson(profile));
                            states.Add(state);
                        }
                    }
                }
                Add(friends, "friend");
                Add(applys, "apply");
                Add(waitings, "waiting");
                return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendListReply,
                    Json: json.ToArray(), Json2: states.ToArray())];
            }
            case FriendBlocksReq:
                return [BlockListReply(uid)];
            case FriendApplyReq:
            {
                var target = Arg(args, 0);
                var targetProfile = SocialStore.Profile(target) ?? SocialStore.FindByName(target);
                if (SocialStore.ApplyFriend(uid, target) && targetProfile is not null)
                {
                    PushToAccount(targetProfile.Account, new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendInvitePush,
                        Json: [], Json2: []));
                    await PushReviewNotificationAsync(targetProfile.Uid, SocialNow(), ct).ConfigureAwait(false);
                }
                return [];
            }
            case FriendAcceptReq:
            {
                var applicant = Arg(args, 0);
                var ok = SocialStore.AcceptFriend(uid, applicant);
                if (ok && SocialStore.Profile(applicant) is { } profile)
                    PushToAccount(profile.Account, new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendInvitePush,
                        Json: [], Json2: []));
                return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendAcceptReply,
                    Json: [ok ? "1" : "0"], Json2: [])];
            }
            case FriendRejectReq:
                SocialStore.RejectFriend(uid, Arg(args, 0));
                return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendRejectReply, Json: [], Json2: [])];
            case FriendCancelReq:
                SocialStore.CancelFriend(uid, Arg(args, 0));
                return [];
            case FriendRemoveReq:
                SocialStore.RemoveFriend(uid, Arg(args, 0));
                return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendRemoveReply, Json: [], Json2: [])];
            case FriendRemoveAllReq:
                SocialStore.RemoveAllFriends(uid);
                return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendRemoveReply, Json: [], Json2: [])];
            case FriendQueryByNameReq:
            {
                var found = SocialStore.FindByName(Arg(args, 0));
                var json = found is null || found.Uid == uid ? "NIL" : FriendJson(found);
                return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendQueryByNameReply,
                    Json: [json], Json2: [])];
            }
            case FriendBlockReq:
            {
                var found = SocialStore.FindByName(Arg(args, 0));
                if (found is not null && found.Uid != uid) SocialStore.BlockUser(uid, found.Uid);
                return [BlockListReply(uid)];
            }
            case FriendUnblockReq:
                SocialStore.UnblockUser(uid, Arg(args, 0));
                return [BlockListReply(uid)];
            case FriendQueryPlayerReq:
            {
                var profile = SocialStore.Profile(Arg(args, 0));
                if (profile is null)
                    return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendQueryPlayerReply,
                        Json: ["NIL"], Json2: ["NIL"])];
                var wire = ArenaPlayerWire(profile.Uid, profile.Name, profile.Power, profile.Level, []);
                return [new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendQueryPlayerReply,
                    Json: [FriendJson(profile)], Json2: [JsonSerializer.Serialize(wire)])];
            }
            default:
                return [];
        }
    }

    private static SyncChannels.Reply BlockListReply(string uid)
    {
        var json = new List<string>();
        foreach (var blocked in SocialStore.BlockList(uid).Take(SocialBucketMax))
            if (SocialStore.Profile(blocked) is { } profile) json.Add(FriendJson(profile));
        return new SyncChannels.Reply(RpcChannels.S2C_PlayerFriend, FriendBlocksReply,
            Json: json.ToArray(), Json2: []);
    }

    // ------------------------------------------------------------------ chat room

    private Dictionary<string, object?> RoomWire(SocialRoom room) => new()
    {
        ["rid"] = room.Rid,
        ["uid"] = room.OwnerUid,
        ["name"] = room.Name,
        ["owner_name"] = room.OwnerName,
        ["type"] = room.Type,
        ["tag"] = room.Tag,
        ["ad_text"] = room.AdText,
        ["comment"] = room.Comment,
        ["member_count"] = room.Members.Count,
        ["updatetime"] = room.UpdatedAt,
        ["ptype"] = 0,
        ["pid"] = "",
    };

    private string RoomJson(SocialRoom room) => JsonSerializer.Serialize(RoomWire(room));

    private static string MemberJson(string uid)
    {
        var profile = SocialStore.Profile(uid);
        var wire = new Dictionary<string, object?>
        {
            ["uid"] = uid,
            ["playername"] = profile?.Name ?? uid,
            ["teamname"] = "",
            ["alv"] = profile?.Level ?? 1,
            ["context"] = "",
            ["updatetime"] = profile?.UpdatedAt ?? 0,
            ["rid"] = profile?.RoleId ?? 0,
            ["rlv"] = profile?.RoleLv ?? 1,
            ["ptype"] = 0,
            ["pid"] = "",
        };
        return JsonSerializer.Serialize(wire);
    }

    private static string PublicMsgJson(SocialChatMessage message) => JsonSerializer.Serialize(new Dictionary<string, object?>
    {
        ["uid"] = message.Uid,
        ["ptype"] = message.Ptype,
        ["pid"] = message.Pid,
        ["msg"] = message.Msg,
        ["name"] = message.Name,
        ["time"] = message.Time,
        ["bbcode"] = 0,
        ["pname"] = message.Pname,
        ["area"] = message.Area,
    });

    private async Task<IReadOnlyList<SyncChannels.Reply>> HandleChatRoomRequestAsync(RpcMessage rpc, CancellationToken ct)
    {
        if (!_ownProfilePublished) PublishOwnProfile();
        var cmd = rpc.Cmd();
        var ints = rpc.UintArgs(1);
        var args = rpc.JsonArgs(0);
        var uid = SocialUid();
        var name = PlayerDisplayName;
        var now = SocialNow();
        var replies = new List<SyncChannels.Reply>();
        const int S2C = RpcChannels.S2C_PlayerChatRoom;

        switch (cmd)
        {
            case ChatPublicPollReq:
            {
                var since = ints.Count > 0 ? (long)ints[0] : 0L;
                var messages = SocialStore.PublicSince(since);
                // Polling is incremental (the client keeps what earlier polls returned), so trim
                // the oldest when a burst exceeds one bucket and keep the newest messages.
                replies.Add(new SyncChannels.Reply(S2C, ChatPublicListReply,
                    IntArgs: [],
                    Json: messages.Skip(Math.Max(0, messages.Count - SocialBucketMax)).Select(PublicMsgJson).ToArray()));
                if (!_chatRoomsPushed)
                {
                    _chatRoomsPushed = true;
                    foreach (var room in SocialStore.RoomsOfMember(uid))
                        replies.Add(new SyncChannels.Reply(S2C, ChatSyncPush,
                            IntArgs: [(uint)room.Type, 1u, 0u], Json: ["", "", RoomJson(room)]));
                }
                foreach (var privateMsg in SocialStore.TakeInbox(uid))
                    replies.Add(new SyncChannels.Reply(S2C, ChatPrivateMsgPush,
                        IntArgs: [0u, 0u], Json: [privateMsg.Name, privateMsg.Uid, privateMsg.Msg, ""]));
                return replies;
            }
            case ChatPublicMsgReq:
            {
                var text = Arg(args, 0);
                if (text.Length > 0)
                    SocialStore.AddPublicChat(new SocialChatMessage
                    {
                        Uid = uid, Name = name, Msg = text, Pname = "", Ptype = 0, Pid = "", Area = 0, Time = now,
                    });
                return [];
            }
            case ChatPrivateByNameReq:
            case ChatPrivateByUidReq:
            {
                var text = cmd == ChatPrivateByNameReq ? Arg(args, 0) : Arg(args, 1);
                var target = cmd == ChatPrivateByNameReq
                    ? SocialStore.FindByName(Arg(args, 1))
                    : SocialStore.Profile(Arg(args, 0));
                if (target is null || text.Length == 0) return [];
                var message = new SocialChatMessage
                {
                    Uid = uid, Name = name, Msg = text, Pname = "", Ptype = 0, Pid = "", Area = 0, Time = now,
                };
                SocialStore.AddPrivateMessage(target.Uid, message);
                if (target.Uid != uid)
                    PushToAccount(target.Account, new SyncChannels.Reply(S2C, ChatPrivateMsgPush,
                        IntArgs: [0u, 0u], Json: [name, uid, text, ""]));
                return [];
            }
            case ChatGuildMsgReq:
            {
                var text = Arg(args, 0);
                if (text.Length == 0) return [];
                var guild = SocialStore.GuildByMember(uid);
                if (guild is null) return [];
                if (text.Length > 200) text = text[..200];
                var message = new SocialGuildChat { Uid = uid, Name = name, Msg = text, Time = now };
                if (!SocialStore.AppendGuildChat(guild.Uid, message)) return [];
                var frame = GuildChatFrame(message);
                foreach (var memberUid in guild.Members.Keys.ToList())
                    if (memberUid != uid) PushToUid(memberUid, frame);
                return [frame];
            }
            case ChatRaidMsgReq:
            {
                var text = Arg(args, 0);
                if (text.Length == 0) return [];
                return [new SyncChannels.Reply(S2C, ChatRaidMsgReply,
                    IntArgs: [0u], Json: [name, uid, text, "", ""])];
            }
            case ChatRoomMsgReq:
            {
                var rid = Arg(args, 0);
                var text = Arg(args, 1);
                var room = SocialStore.Room(rid);
                if (room is null || text.Length == 0 || !room.Members.Contains(uid)) return [];
                SocialStore.AppendRoomChat(rid, new SocialChatMessage
                {
                    Uid = uid, Name = name, Msg = text, Pname = "", Ptype = 0, Pid = "", Area = 0, Time = now,
                });
                var frame = new SyncChannels.Reply(S2C, ChatTargetReply,
                    IntArgs: [0u], Json: [rid, uid, name, text, ""]);
                foreach (var memberUid in room.Members.ToList())
                    if (memberUid != uid) PushToUid(memberUid, frame);
                return [frame];
            }
            case ChatCreateReq:
            {
                var type = ints.Count > 0 ? (int)ints[0] : 3;
                var tag = ints.Count > 1 ? (int)ints[1] : 0;
                var roomName = Arg(args, 0).Trim();
                if (roomName.Length == 0) return [];
                var room = SocialStore.CreateRoom(uid, name, type, tag, roomName,
                    Arg(args, 1), Arg(args, 2), Arg(args, 3), now);
                if (room is null) return [];
                return [new SyncChannels.Reply(S2C, ChatCreateReply, IntArgs: [], Json: [RoomJson(room)])];
            }
            case ChatApplyPrivateReq:
            {
                var apply = ints.Count > 0 ? ints[0] : 0u;
                var rid = Arg(args, 0);
                if (apply == 1u)
                {
                    if (SocialStore.ApplyRoom(rid, uid, now) && SocialStore.Room(rid) is { } room)
                    {
                        PushToUid(room.OwnerUid, new SyncChannels.Reply(S2C, ChatApplyNoticePush,
                            IntArgs: [1u], Json: [rid, MemberJson(uid)]));
                        replies.Add(new SyncChannels.Reply(S2C, ChatApplyReply,
                            IntArgs: [1u, 0u], Json: [rid, RoomJson(room)]));
                        await PushReviewNotificationAsync(room.OwnerUid, now, ct).ConfigureAwait(false);
                    }
                    return replies;
                }
                if (SocialStore.CancelRoomApply(rid, uid))
                    replies.Add(new SyncChannels.Reply(S2C, ChatApplyReply,
                        IntArgs: [0u], Json: [rid, ""]));
                return replies;
            }
            case ChatJoinPublicReq:
            {
                var rid = Arg(args, 0);
                var password = Arg(args, 2);
                var result = SocialStore.JoinRoom(rid, uid, password, now);
                if (result != RoomJoinResult.Ok || SocialStore.Room(rid) is not { } room) return [];
                var notice = new SyncChannels.Reply(S2C, ChatJoinNoticePush,
                    IntArgs: [1u], Json: [rid, MemberJson(uid)]);
                foreach (var memberUid in room.Members.ToList())
                    if (memberUid != uid) PushToUid(memberUid, notice);
                return [new SyncChannels.Reply(S2C, ChatJoinReply, IntArgs: [], Json: [RoomJson(room)])];
            }
            case ChatCheckReq:
            {
                var accept = ints.Count > 0 && ints[0] == 1u;
                var rid = Arg(args, 0);
                var applicantUid = Arg(args, 1);
                var room = SocialStore.Room(rid);
                if (room is null || room.OwnerUid != uid) return [];
                if (!SocialStore.ResolveRoomApply(rid, applicantUid, accept, now)) return [];
                if (accept)
                {
                    var notice = new SyncChannels.Reply(S2C, ChatJoinNoticePush,
                        IntArgs: [1u], Json: [rid, MemberJson(applicantUid)]);
                    foreach (var memberUid in room.Members.ToList())
                        if (memberUid != uid && memberUid != applicantUid) PushToUid(memberUid, notice);
                    PushToUid(applicantUid, new SyncChannels.Reply(S2C, ChatSyncPush,
                        IntArgs: [(uint)room.Type, 1u, 0u], Json: ["", "", RoomJson(room)]));
                    PushToUid(applicantUid, new SyncChannels.Reply(S2C, ChatJoinReply,
                        IntArgs: [], Json: [RoomJson(room)]));
                    return [notice];
                }
                var refused = new SyncChannels.Reply(S2C, ChatRefuseNoticePush,
                    IntArgs: [], Json: [rid, applicantUid]);
                PushToUid(applicantUid, refused);
                return [refused];
            }
            case ChatKickReq:
            {
                var rid = Arg(args, 0);
                var targetUid = Arg(args, 1);
                var room = SocialStore.Room(rid);
                if (room is null || room.OwnerUid != uid || !SocialStore.KickMember(rid, targetUid)) return [];
                PushToUid(targetUid, new SyncChannels.Reply(S2C, ChatKickTargetPush, IntArgs: [], Json: [rid, ""]));
                return [new SyncChannels.Reply(S2C, ChatKickNoticePush, IntArgs: [], Json: [rid, targetUid])];
            }
            case ChatQuitReq:
            {
                var rid = Arg(args, 0);
                var room = SocialStore.Room(rid);
                if (room is null) return [];
                var members = room.Members.ToList();
                var ownerUid = room.OwnerUid;
                var (changed, disbanded) = SocialStore.LeaveRoom(rid, uid, now);
                if (!changed) return [];
                if (disbanded)
                {
                    var gone = new SyncChannels.Reply(S2C, ChatDisbandTargetPush, IntArgs: [], Json: [rid, ""]);
                    foreach (var memberUid in members)
                        if (memberUid != uid) PushToUid(memberUid, gone);
                    return [gone];
                }
                var leaveNotice = new SyncChannels.Reply(S2C, ChatJoinNoticePush,
                    IntArgs: [0u], Json: [rid, MemberJson(uid)]);
                foreach (var memberUid in members)
                    if (memberUid != uid && memberUid == ownerUid) PushToUid(memberUid, leaveNotice);
                return [new SyncChannels.Reply(S2C, ChatQuitReply, IntArgs: [], Json: [rid, ""])];
            }
            case ChatDisbandReq:
            {
                var rid = Arg(args, 0);
                var room = SocialStore.Room(rid);
                if (room is null || room.OwnerUid != uid) return [];
                var members = room.Members.ToList();
                if (!SocialStore.DisbandRoom(rid, uid)) return [];
                var gone = new SyncChannels.Reply(S2C, ChatDisbandTargetPush, IntArgs: [], Json: [rid, ""]);
                foreach (var memberUid in members)
                    if (memberUid != uid) PushToUid(memberUid, gone);
                return [gone];
            }
            case ChatSearchReq:
            {
                var room = SocialStore.Room(Arg(args, 0));
                return [new SyncChannels.Reply(S2C, ChatSearchReply,
                    IntArgs: [], Json: [room is null ? "NIL" : RoomJson(room)])];
            }
            case ChatTagSearchReq:
            {
                var tag = ints.Count > 0 ? (int)ints[0] : 0;
                var baseIdx = ints.Count > 1 ? (int)ints[1] : 0;
                var (total, page) = SocialStore.SearchRooms(tag, baseIdx);
                return [new SyncChannels.Reply(S2C, ChatTagSearchReply,
                    IntArgs: [(uint)total], Json: page.Take(SocialBucketMax).Select(RoomJson).ToArray())];
            }
            case ChatMembersReq:
            case ChatApplysReq:
            {
                var rid = Arg(args, 0);
                var room = SocialStore.Room(rid);
                if (room is null) return [];
                var memberList = cmd == ChatMembersReq ? room.Members : room.Applys;
                var json = new List<string> { rid };
                // Bucket 0 opens with the room id, so one slot is spent before the first member.
                json.AddRange(memberList.Take(SocialBucketMax - 1).Select(MemberJson));
                return [new SyncChannels.Reply(S2C, ChatMembersReply,
                    IntArgs: [cmd == ChatMembersReq ? 1u : 0u], Json: json.ToArray())];
            }
            case ChatEditReq:
            {
                var type = ints.Count > 0 ? (int)ints[0] : 0;
                var rid = Arg(args, 0);
                var text = Arg(args, 1);
                var room = SocialStore.Room(rid);
                if (room is null || room.OwnerUid != uid || !SocialStore.EditRoom(rid, type, text)) return [];
                return [new SyncChannels.Reply(S2C, ChatEditReply, IntArgs: [(uint)type], Json: [rid, text])];
            }
            default:
                return [];
        }
    }

    // ------------------------------------------------------------------ referee / tutor

    private static SyncChannels.Reply RefereeSyncDone() =>
        new(RpcChannels.S2C_PlayerReferee, RefereeSyncDoneReply,
            SintArgs: [], Json: [], Json2: [], CmdIsSint32: true);

    private static SyncChannels.Reply RefereeError(int textId, params int[] extra) =>
        new(RpcChannels.S2C_PlayerReferee, RefereeErrorReply,
            SintArgs: [textId, .. extra], Json: [], Json2: [], CmdIsSint32: true);

    /// <summary>786: my students (numeric state) plus incoming applications ("apply"), parallel arrays.</summary>
    private static SyncChannels.Reply RefereeListReplyFor(string uid)
    {
        var state = SocialStore.RefereeState(uid);
        var json = new List<string>();
        var states = new List<string>();
        if (state is not null)
        {
            foreach (var studentUid in state.Students)
                if (SocialStore.Profile(studentUid) is { } profile && json.Count < SocialBucketMax)
                {
                    json.Add(FriendJson(profile));
                    states.Add(Math.Max(1, state.StudentLevels.GetValueOrDefault(studentUid, 1))
                        .ToString(CultureInfo.InvariantCulture));
                }
            foreach (var applicantUid in state.Applys)
                if (SocialStore.Profile(applicantUid) is { } profile && json.Count < SocialBucketMax)
                {
                    json.Add(FriendJson(profile));
                    states.Add("apply");
                }
        }
        return new SyncChannels.Reply(RpcChannels.S2C_PlayerReferee, RefereeListReply,
            SintArgs: [0], Json: json.ToArray(), Json2: states.ToArray(), CmdIsSint32: true);
    }

    /// <summary>785: my tutor card; empty string buckets clear the card on the client.</summary>
    private static SyncChannels.Reply RefereeReferralReplyFor(string uid)
    {
        var state = SocialStore.RefereeState(uid);
        var json = new List<string>();
        var extra = new List<string>();
        if (state is not null && state.Referral.Length > 0 && SocialStore.Profile(state.Referral) is { } tutor)
        {
            json.Add(FriendJson(tutor));
            extra.Add(state.ReferralPending ? "apply" : state.ReferralLevel.ToString(CultureInfo.InvariantCulture));
            extra.Add("1");
        }
        var cooldown = state is null
            ? 0
            : (int)Math.Max(0, RefereeCooldownSeconds - (SocialNow() - state.ReferralRemovedAt));
        return new SyncChannels.Reply(RpcChannels.S2C_PlayerReferee, RefereeReferralReply,
            SintArgs: [cooldown], Json: json.ToArray(), Json2: extra.ToArray(), CmdIsSint32: true);
    }

    private async Task<IReadOnlyList<SyncChannels.Reply>> HandleRefereeRequestAsync(RpcMessage rpc, CancellationToken ct)
    {
        PublishOwnProfile();
        var cmd = rpc.Cmd();
        var args = rpc.JsonArgs(0);
        var uid = SocialUid();
        switch (cmd)
        {
            case RefereeSyncReq:
                return
                [
                    RefereeSyncDone(),
                    RefereeListReplyFor(uid),
                    RefereeReferralReplyFor(uid),
                    .. CompleteJournalTutorial(),
                ];
            case RefereeApplyReq:
            {
                var name = Arg(args, 0);
                var tutor = SocialStore.FindByName(name);
                if (tutor is null || tutor.Uid == uid) return [RefereeReferralReplyFor(uid)];
                if (!SocialStore.RefereeApply(uid, tutor.Uid)) return [RefereeReferralReplyFor(uid)];
                PushToUid(tutor.Uid, RefereeListReplyFor(tutor.Uid));
                return [RefereeReferralReplyFor(uid)];
            }
            case RefereeAcceptReq:
            {
                var applicantUid = Arg(args, 0);
                if (SocialStore.RefereeAccept(uid, applicantUid))
                {
                    PushToUid(applicantUid, RefereeReferralReplyFor(applicantUid));
                    PushToUid(applicantUid, RefereeListReplyFor(applicantUid));
                }
                return [RefereeListReplyFor(uid)];
            }
            case RefereeRejectReq:
            {
                var applicantUid = Arg(args, 0);
                if (SocialStore.RefereeReject(uid, applicantUid))
                    PushToUid(applicantUid, RefereeReferralReplyFor(applicantUid));
                return [RefereeListReplyFor(uid)];
            }
            case RefereeRemoveReq:
            {
                var targetUid = Arg(args, 0);
                // Whether the target was my student or my tutor, their own side of the relation moved
                // too, so both of their cards are re-pushed when they are online.
                var before = SocialStore.RefereeState(uid);
                var tutorUid = before?.Referral ?? "";
                if (SocialStore.RefereeRemove(uid, targetUid))
                {
                    PushToUid(targetUid, RefereeReferralReplyFor(targetUid));
                    PushToUid(targetUid, RefereeListReplyFor(targetUid));
                    if (tutorUid.Length > 0 && tutorUid != targetUid)
                        PushToUid(tutorUid, RefereeListReplyFor(tutorUid));
                }
                return [RefereeListReplyFor(uid), RefereeReferralReplyFor(uid)];
            }
            case RefereeCancelReq:
                SocialStore.ReferralCancel(uid);
                return [RefereeReferralReplyFor(uid)];
            case RefereeRewardReq:
            {
                // The claim pays both sides of the ladder: the student's mail goes into this live
                // progress (the mailbox's own receive path then pays the giftbox), the tutor's mail
                // is filed into the tutor's saved progress, which is almost always offline.
                var claim = SocialStore.ReferralClaim(uid, _progress.PlayerLevel);
                if (claim is not { } paid) return [RefereeError(RefereeRewardRefusedText)];
                var (tutorUid, rungs) = paid;
                var replies = new List<SyncChannels.Reply> { RefereeReferralReplyFor(uid) };
                lock (_progress)
                {
                    foreach (var rung in rungs) AddMail(_progress, rung.RecruitMail, rung.RecruitGift);
                    replies.Add(MailUnreadCountPush());
                }
                replies.Add(new(RpcChannels.S2C_PlayerReferee, RefereeRewardReply,
                    SintArgs: [], Json: [], Json2: [], CmdIsSint32: true));
                await DeliverTutorRewardsAsync(tutorUid, rungs, ct).ConfigureAwait(false);
                if (tutorUid.Length > 0) PushToUid(tutorUid, RefereeListReplyFor(tutorUid));
                return replies;
            }
            case RefereeRemoveReferralReq:
            {
                var tutorUid = SocialStore.RefereeState(uid)?.Referral ?? "";
                if (SocialStore.ReferralRemove(uid, SocialNow()) && tutorUid.Length > 0)
                    PushToUid(tutorUid, RefereeListReplyFor(tutorUid));
                return [RefereeReferralReplyFor(uid)];
            }
            default:
                return [];
        }
    }

    /// <summary>
    /// Files the tutor's side of a 343 claim into the tutor's saved progress. The tutor is almost
    /// always offline, so the mails go through the same live account table a login uses and are
    /// flushed at once; a connected tutor also gets the unread-count push so the mail icon lights.
    /// </summary>
    private async Task DeliverTutorRewardsAsync(
        string tutorUid, IReadOnlyList<TutorData.Rung> rungs, CancellationToken ct)
    {
        if (_progressStore is null || SocialStore.Profile(tutorUid) is not { } tutor || tutor.Account.Length == 0)
            return;
        var progress = _progressStore.GetOrCreate(tutor.Account);
        var gate = _progressStore.GateFor(tutor.Account);
        await gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            lock (progress)
            {
                foreach (var rung in rungs) AddMail(progress, rung.TutorMail, rung.TutorGift);
            }
            await _progressStore.FlushAsync(tutor.Account, progress, ct).ConfigureAwait(false);
        }
        finally
        {
            gate.Release();
        }
        PushToAccount(tutor.Account, new SyncChannels.Reply(
            RpcChannels.S2C_PlayerMail, MailUnreadCountReply,
            IntArgs: [0, (uint)progress.Mails.Count(mail => !mail.Read)], ZeroId: true));
    }

    // ------------------------------------------------------------------ ranking

    /// <summary>
    /// Each board's number, out of what the directory row already carries. The prefab's tab order is
    /// 战力 / 游击士等级 / 米拉 / 角色总星数 / 角色总等级, but the buttons wire up as: Toggle_RoleLv
    /// (角色总等级) → RankingRequest(3) → board 4 (3+1), Toggle_RoleStar (角色总星数) →
    /// RankingRequest(4) → board 5 (4+1).
    /// </summary>
    private static int RankingScore(SocialProfile profile, int board) => board switch
    {
        1 => profile.Power,       // 战力
        2 => profile.BracerLv,    // 游击士等级
        3 => profile.Mira,        // 米拉
        4 => profile.RoleLevel,   // 角色总等级
        5 => profile.RoleStars,   // 角色总星数
        _ => profile.Power,
    };

    private async Task<IReadOnlyList<SyncChannels.Reply>> HandleRankingRequestAsync(RpcMessage rpc, CancellationToken ct)
    {
        PublishOwnProfile();
        await EnsureSocialDirectoryAsync(ct).ConfigureAwait(false);
        var board = rpc.SintArgs(0).Count > 0 ? rpc.SintArgs(0)[0] : 1;
        var profiles = SocialStore.AllProfiles()
            .Where(profile => profile.Name.Length > 0)
            .ToList();
        var ranked = profiles
            .Select(profile => (Profile: profile, Score: RankingScore(profile, board)))
            .OrderByDescending(item => item.Score)
            .ThenBy(item => item.Profile.UpdatedAt)
            .ThenBy(item => item.Profile.Uid, StringComparer.Ordinal)
            .ToList();

        // One 528 frame spends two ints and one JSON string per row, plus one header row; an RPC array
        // bucket holds at most RpcUtil.ArrayElmMax (32) elements, so at most 15 listed rows fit. A
        // full board overflowed the bucket when the frame was built, threw out of the gate and the
        // connection dropped with the panel stuck on Loading. Keep the top 15; when the requester is
        // further down, show the top 14 and the requester's own row at its real rank instead, since
        // the panel finds itself by uid "1" to highlight its rank and score.
        const int maxRows = (int)RpcUtil.ArrayElmMax / 2 - 1;
        var ownUid = SocialUid();
        var ownIndex = ranked.FindIndex(item => item.Profile.Uid == ownUid);
        var shown = ranked.Take(maxRows).Select((item, index) => (Rank: index + 1, item.Profile, item.Score)).ToList();
        if (ownIndex >= maxRows)
            shown[^1] = (ownIndex + 1, ranked[ownIndex].Profile, ranked[ownIndex].Score);

        var ints = new List<int>();
        var json = new List<string>();
        if (ranked.Count > 0)
        {
            // Entry 0 is the header the client reads as the top score and never lists (UIRanking
            // RefreshSyncData starts at i = 1), so it repeats the leader's score without a name.
            ints.Add(0);
            ints.Add(ranked[0].Score);
            json.Add(JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["uid"] = "top",
                ["ptype"] = 0,
                ["pid"] = "",
                ["tbp"] = ranked[0].Profile.Power,
                ["updatetime"] = ranked[0].Profile.UpdatedAt,
                ["playername"] = "",
                ["alv"] = 0,
            }));
        }
        foreach (var (rank, profile, score) in shown)
        {
            // The client finds itself by comparing uid with PlayerGeneral.Uid, which is the same
            // constant "1" on every account -- the requester's own row answers with that uid.
            var uid = profile.Uid == ownUid ? SyncChannels.GeneralUid : profile.Uid;
            ints.Add(rank);
            ints.Add(score);
            json.Add(JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["uid"] = uid,
                ["ptype"] = 0,
                ["pid"] = "",
                ["tbp"] = profile.Power,
                ["updatetime"] = profile.UpdatedAt,
                ["playername"] = profile.Name,
                ["alv"] = profile.Level,
            }));
        }
        return
        [
            new SyncChannels.Reply(RpcChannels.S2C_PlayerRanking, RankingBoardReply,
                SintArgs: ints.ToArray(), Json: json.ToArray()),
        ];
    }
}
using Microsoft.Extensions.Options;
using StarTrack.Proto;
using StarTrack.Server;
using StarTrack.Server.Game;
using StarTrack.Server.Pandora;
using StarTrack.Server.Patch;
using StarTrack.Server.Tool;

// The status matrix asks the running code what it supports instead of trusting a hand-kept list, so
// this answers before any host, port or log line exists.
if (args.Contains("--capabilities"))
{
    Console.Out.Write(GameSession.CapabilitiesJson());
    return;
}

// One-off archive move: reads a SQLite save database and writes the same accounts, credentials
// and marks into PostgreSQL. Runs without starting the hosts so it is safe while the app is down.
if (args.Length >= 3 && args[0] == "--migrate-saves")
{
    await StarTrack.Server.Persistence.SaveMigration.RunAsync(args[1], args[2]);
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls(builder.Configuration["WebApi:Url"] ?? "http://127.0.0.1:9401");

// Same relative-to-content-root convention as Patch:Root below, resolved up front so the gate's
// services only ever see an absolute path and a test host needs nothing but configuration.
var savesProvider = builder.Configuration["Saves:Provider"]?.Trim().ToLowerInvariant();
var postgresSaves = savesProvider is "postgres" or "postgresql" or "npgsql";
var configuredSaves = builder.Configuration["Saves:Database"];
if (!postgresSaves && !string.IsNullOrWhiteSpace(configuredSaves))
{
    builder.Configuration["Saves:Database"] =
        Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, configuredSaves));
}

builder.Services.AddStarTrackGate(builder.Configuration);
builder.Services.AddStarTrackWebApi(builder.Configuration.GetSection("WebApi"));
builder.Services.AddStarTrackPatches(builder.Configuration.GetSection("Patch"));

var app = builder.Build();

var serverMode = ServerModes.Resolve(app.Configuration, app.Environment.EnvironmentName);
var httpOrchestrationEnabled = serverMode.AllowsHttpOrchestration();
app.Logger.LogInformation(
    "server mode {Mode}: HTTP orchestration/tool endpoints {HttpEndpoints}, client GM channel {ClientGm}",
    serverMode,
    httpOrchestrationEnabled ? "enabled" : "disabled",
    serverMode.AllowsClientGmChannel() ? "enabled" : "disabled");
if (!httpOrchestrationEnabled)
{
    // Map-free the URLs before any fallback route can swallow them: outside development the
    // whole /debug and /tool trees answer 404 even when a Debug:* flag is still left true.
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments("/tool") ||
            context.Request.Path.StartsWithSegments("/debug"))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }
        await next();
    });
}

// Operator-authored battle rosters live outside the assembly and are re-read by file timestamp,
// so /tool/battle can save a board while the server owns the running gate.
var configuredRosters = builder.Configuration["Battle:Rosters"];
BattleRosters.Configure(
    string.IsNullOrWhiteSpace(configuredRosters)
        ? null
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, configuredRosters)),
    app.Logger);

// Drop chances are the same shape: an embedded default table plus one editable overlay that the
// running server re-reads by timestamp, so /tool/drops saves land without a rebuild.
var configuredDropRates = builder.Configuration["Drops:Rates"];
DropRates.Configure(
    string.IsNullOrWhiteSpace(configuredDropRates)
        ? null
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, configuredDropRates)),
    app.Logger);

// 无限之塔's floor list is a data decision, not a build one: the embedded export carries the first
// N floors and this overlay widens it while the server runs, so "open 120 floors" is a re-export and
// a save, never a redeploy.
var configuredTower = builder.Configuration["Tower:Data"];
EndlessTowerTables.Configure(
    string.IsNullOrWhiteSpace(configuredTower)
        ? null
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, configuredTower)),
    app.Logger);

// 地城探索's operator overlay: floor lists, mob nodes, rosters, per-floor levels and break-box
// pools are data, re-read by timestamp, so /tool/dungeon saves land without a rebuild.
var configuredDungeon = builder.Configuration["Dungeon:Config"];
DungeonConfig.Configure(
    string.IsNullOrWhiteSpace(configuredDungeon)
        ? null
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, configuredDungeon)),
    app.Logger);

var configuredSocial = builder.Configuration["Social:Store"];
SocialStore.Configure(
    string.IsNullOrWhiteSpace(configuredSocial)
        ? null
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, configuredSocial)),
    app.Logger);

// 联战 (共斗): the stage table is data (embedded export + editable overlay) and each account's saved
// 2-character team lives in its own small store, so operators can retune levels/rosters/rewards
// without a rebuild.
var configuredRaid = builder.Configuration["Raid:Config"];
RaidTables.Configure(
    string.IsNullOrWhiteSpace(configuredRaid)
        ? null
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, configuredRaid)),
    app.Logger);
var configuredRaidStore = builder.Configuration["Raid:Store"];
RaidStore.Configure(
    string.IsNullOrWhiteSpace(configuredRaidStore)
        ? null
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, configuredRaidStore)));

var configuredRoot = app.Services.GetRequiredService<IOptions<PatchOptions>>().Value.Root;
var patchRoot = string.IsNullOrWhiteSpace(configuredRoot)
    ? ""
    : Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, configuredRoot));

if (app.MapStarTrackPatches(patchRoot, app.Logger))
{
    app.Logger.LogInformation("patch tree served from {Root}", patchRoot);
}
else
{
    app.Logger.LogWarning(
        "patch root {Root} is missing; the client will still be sent to the dead CDN baked into ConfigPatch",
        patchRoot);
}

// Operator-facing account lookup. The login form has no signup screen, so every name typed into
// it becomes an account and the client never shows that list again. A tool, not part of the game
// protocol: Debug:EnableAccountTool removes it, and the gate and channels never read it.
if (httpOrchestrationEnabled && app.Configuration.GetValue("Debug:EnableAccountTool", true))
{
    app.MapStarTrackAccountTool();
    app.Logger.LogInformation("account tool at /tool/accounts");
}

if (httpOrchestrationEnabled && app.Configuration.GetValue("Debug:EnableBattleTool", true))
{
    app.MapStarTrackBattleTool(app.Configuration, app.Environment.ContentRootPath, app.Logger,
        app.Services.GetRequiredService<StarTrack.Server.Persistence.ProgressRepository>(),
        app.Services.GetRequiredService<StarTrack.Server.Game.PlayerProgressStore>());
    app.Logger.LogInformation("battle tool at /tool/battle");
}

if (httpOrchestrationEnabled && app.Configuration.GetValue("Debug:EnableGachaTool", true))
{
    app.MapStarTrackGachaTool();
    app.Logger.LogInformation("gacha tool at /tool/gacha");
}

if (httpOrchestrationEnabled && app.Configuration.GetValue("Debug:EnableDropTool", true))
{
    app.MapStarTrackDropTool(app.Configuration, app.Environment.ContentRootPath, app.Logger);
}

if (httpOrchestrationEnabled && app.Configuration.GetValue("Debug:EnableDungeonTool", true))
{
    app.MapStarTrackDungeonTool(app.Configuration, app.Environment.ContentRootPath, app.Logger);
}

app.MapStarTrackWebApi();
app.MapStarTrackPandora(app.Logger);
app.MapGet("/__health", () => Results.Text("startrack server\n", "text/plain"));

// Test-only entry for the GM console: feeds a command into the same GmChannel bridge a console
// `/cmd args...` uses, under the account gate and followed by a flush. Server-side commands
// (`item add`, `currency`, `role create`, `level`, `battle ...`) therefore really run and push
// their state frames before the S2C_PlayerGm answer; `dgn enter/list/next/interact` is answered
// with the same S2C_PlayerGm the console gets, and the client's DungeonGlobalComponent runs the
// EnterGame locally. (The old version only injected a fabricated ret=1 S2C frame, so the client
// printed COMMAND SUCCESS for `item add` while the server never changed anything.)
// Gated by Debug:EnableGm; it is not part of the game protocol.
if (httpOrchestrationEnabled && app.Configuration.GetValue<bool>("Debug:EnableGm"))
{
    app.Logger.LogInformation("debug gm endpoint enabled at /debug/gm");
    app.MapPost("/debug/gm", async (HttpContext context) =>
    {
        var query = context.Request.Query;
        var account = query["account"].ToString();
        var cmd = query["cmd"].ToString();
        var args = query["args"].Select(value => value ?? "").ToArray();
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var rpc = new StarTrack.Proto.RpcMessage { Index = StarTrack.Server.RpcChannels.C2S_PlayerGm };
        rpc.PushJsonArray([cmd]);
        rpc.PushJsonArray(args);
        var store = context.RequestServices
            .GetRequiredService<StarTrack.Server.Game.PlayerProgressStore>();
        var gate = store.GateFor(conn.Session.Account);
        await gate.WaitAsync(context.RequestAborted);
        try
        {
            await StarTrack.Server.Channels.GmChannel.Handle(
                conn, app.Logger, rpc, context.RequestAborted);
            await store.FlushAsync(conn.Session.Account, conn.Session.Progress,
                context.RequestAborted);
        }
        finally
        {
            gate.Release();
        }
        return Results.Ok();
    });

    // Operator-side simulator for the four social channels (好友 / 聊天室 / 排行榜 / 邀请与推荐):
    // feeds one request into a throwaway session for `account` -- online or not -- and returns the
    // reply frames as JSON, so a script can play a second player while only one client runs. The
    // buckets mirror the real wire layout: friend/chat are [uint32 cmd][uint32 args][string args],
    // referee is [sint32 cmd][sint32 args][string args], ranking is [uint32 272][sint32 board] (pass
    // the board as `cmd`, 1 战力 / 2 游击士等级 / 3 米拉 / 4 角色总等级 / 5 角色总星数).
    // Gated by Debug:EnableGm; it is not part of the game protocol.
    app.Logger.LogInformation("debug social endpoint enabled at /debug/social");
    app.MapPost("/debug/social", async (HttpContext context) =>
    {
        var query = context.Request.Query;
        var account = query["account"].ToString();
        var channel = query["channel"].ToString().ToLowerInvariant();
        if (account.Length == 0) return Results.BadRequest("account is required");
        if (!uint.TryParse(query["cmd"], out var cmd)) return Results.BadRequest("cmd is required");
        var ints = new List<uint>();
        foreach (var raw in query["arg"])
            if (uint.TryParse(raw, out var value)) ints.Add(value);
        var strs = query["str"].Select(value => value ?? "").ToList();

        var rpc = new RpcMessage();
        switch (channel)
        {
            case "friend":
                rpc.Index = RpcChannels.C2S_PlayerFriend;
                rpc.PushUint32(cmd);
                rpc.PushUint32Array(ints);
                rpc.PushJsonArray(strs);
                break;
            case "chat":
                rpc.Index = RpcChannels.C2S_PlayerChatRoom;
                rpc.PushUint32(cmd);
                rpc.PushUint32Array(ints);
                rpc.PushJsonArray(strs);
                break;
            case "referee":
                rpc.Index = RpcChannels.C2S_PlayerReferee;
                rpc.PushSint32((int)cmd);
                rpc.PushSint32Array(ints.Select(value => (int)value).ToList());
                rpc.PushJsonArray(strs);
                break;
            case "ranking":
                rpc.Index = RpcChannels.C2S_PlayerRanking;
                rpc.PushUint32(272);
                rpc.PushUint32Array([]);
                rpc.PushSint32Array(cmd == 0 ? ints.Select(value => (int)value).ToList() : [(int)cmd]);
                rpc.PushJsonArray([]);
                break;
            case "guild":
                rpc.Index = RpcChannels.C2S_PlayerGuild;
                rpc.PushUint32(cmd);
                rpc.PushUint32Array(ints);
                rpc.PushJsonArray(strs);
                break;
            default:
                return Results.BadRequest("channel must be friend|chat|referee|ranking|guild");
        }

        var progressStore = context.RequestServices.GetRequiredService<PlayerProgressStore>();
        var progress = progressStore.GetOrCreate(account);
        var gate = progressStore.GateFor(account);
        await gate.WaitAsync(context.RequestAborted);
        IReadOnlyList<StarTrack.Server.Channels.SyncChannels.Reply> replies;
        try
        {
            var session = new GameSession { Account = PlayerProgressStore.NormalizeAccount(account) };
            session.AttachProgress(progress, progressStore);
            replies = channel == "guild"
                ? await session.HandleGuildRequestAsync(rpc, context.RequestAborted)
                : await session.HandleSocialRequestAsync(rpc, context.RequestAborted);
        }
        finally
        {
            gate.Release();
        }
        return Results.Json(replies.Select(reply => new
        {
            channel = reply.Channel,
            cmd = reply.Cmd,
            intArgs = reply.IntArgs ?? [],
            sintArgs = reply.SintArgs ?? [],
            json = reply.Json ?? [],
            json2 = reply.Json2 ?? [],
            cmdIsSint32 = reply.CmdIsSint32,
        }));
    });

    // Test-only world-raiders ledger seed. Sets one account's 世界讨伐 score/total/guild total for
    // the current 06:00 day and, when that account has a live socket, pushes a fresh 784/787/788/789
    // group so the panel and the three boards show the seeded row immediately. Gated by
    // Debug:EnableGm; it is not part of the game protocol.
    app.Logger.LogInformation("debug challenge endpoint enabled at /debug/challenge");
    app.MapPost("/debug/challenge", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        if (account.Length == 0) return Results.BadRequest("account is required");
        if (!int.TryParse(context.Request.Query["score"], out var score) || score < 0)
            return Results.BadRequest("score is required");
        var total = int.TryParse(context.Request.Query["total"], out var totalValue) && totalValue >= 0
            ? totalValue : score;
        var store = context.RequestServices.GetRequiredService<StarTrack.Server.Game.PlayerProgressStore>();
        var progress = store.GetOrCreate(account);
        var gate = store.GateFor(account);
        await gate.WaitAsync(context.RequestAborted);
        try
        {
            var day = StarTrack.Server.Game.EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
            progress.Challenge.EnsureDay(day);
            progress.Challenge.HighScore = score;
            progress.Challenge.TotalDamage = total;
            if (progress.Guild.HasGuild) progress.Challenge.GuildTotal = total;
            await store.FlushAsync(account, progress, context.RequestAborted);
        }
        finally
        {
            gate.Release();
        }
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is not null)
        {
            var rpc = new RpcMessage { Index = StarTrack.Server.RpcChannels.C2S_PlayerChallenge };
            rpc.PushUint32(272);
            rpc.PushUint32Array([]);
            rpc.PushSint32Array([]);
            rpc.PushJsonArray([]);
            var replies = await conn.Session.HandleChallengeRequestAsync(rpc, context.RequestAborted);
            foreach (var reply in replies)
            {
                var frame = StarTrack.Server.Channels.SyncChannels.Build(reply, id: 0);
                await conn.Send(StarTrack.Proto.MessageType.Rpc,
                    new StarTrack.Proto.ClientMessage { RpcPack = { frame } }, context.RequestAborted);
            }
            return Results.Ok(new { score, total, frames = replies.Count });
        }
        return Results.Ok(new { score, total, frames = 0 });
    });

    // Test-only panel entry for a save whose city menu is still locked by the prologue AVG. The
    // frame is the client's ordinary trigger reply: PlayerTrigger dispatches "trigger fired" and the
    // exploration scene reads the design row's ShowPanel action. Trigger 100000021's only action is
    // ShowPanel(panel_challenge), so this opens the panel through the game's own launcher rather than
    // reaching into it. Gated by Debug:EnableGm; it is not part of the game protocol.
    app.Logger.LogInformation("debug trigger endpoint enabled at /debug/trigger");
    app.MapPost("/debug/trigger", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        if (!int.TryParse(context.Request.Query["id"], out var triggerId))
            return Results.BadRequest("id is required");
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var frame = StarTrack.Server.Channels.SyncChannels.Build(
            new StarTrack.Server.Channels.SyncChannels.Reply(
                StarTrack.Server.RpcChannels.S2C_PlayerTrigger,
                StarTrack.Server.Channels.TriggerChannel.ReplyTrigger,
                IntArgs: [1u, (uint)triggerId]),
            id: 0);
        await conn.Send(StarTrack.Proto.MessageType.Rpc,
            new StarTrack.Proto.ClientMessage { RpcPack = { frame } }, CancellationToken.None);
        return Results.Ok();
    });

    // Test-only battle loader. The client's prologue can finish quest 101 without sending 60007,
    // so this pushes the same ShowLoading (229) ApplyBattle pushes; the client then sends 117 and
    // StartBattle's PendingBattleHandoff fallback pairs the one pending battle row. Gated by
    // Debug:EnableGm; it starts nothing on its own and is not part of the game protocol.
    app.Logger.LogInformation("debug battle endpoint enabled at /debug/battle");
    app.MapPost("/debug/battle", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var handoff = conn.Session.PendingBattleHandoff();
        if (handoff is null) return Results.Conflict("no pending battle hand-off");
        var frame = StarTrack.Server.Channels.SyncChannels.Build(
            new StarTrack.Server.Channels.SyncChannels.Reply(
                StarTrack.Server.RpcChannels.S2C_PlayerBattle,
                StarTrack.Server.Game.GameSession.BattleShowLoading,
                SintArgs: [1]),
            id: 0);
        await conn.Send(StarTrack.Proto.MessageType.Rpc,
            new StarTrack.Proto.ClientMessage { RpcPack = { frame } }, CancellationToken.None);
        return Results.Ok(handoff);
    });

    // Test-only result-panel entry. ForceEnd pays the victory hook and emits the 202 the result
    // screen draws; capturing that frame is what the Finished-phase resume replays. Gated by
    // Debug:EnableGm; the normal 107 settlement still runs when the player closes the panel.
    app.Logger.LogInformation("debug finish-battle endpoint enabled at /debug/finish-battle");
    app.MapPost("/debug/finish-battle", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var store = context.RequestServices.GetRequiredService<StarTrack.Server.Game.PlayerProgressStore>();
        var gate = store.GateFor(conn.Session.Account);
        await gate.WaitAsync();
        try
        {
            var session = conn.Session;
            var battle = session.HasGmBattle
                ? session.GmBattle
                : session.CurrentTrainingId != 0
                    ? session.TrainingBattle
                    : session.CurrentChallengeWeekday != 0
                        ? session.ChallengeBattle
                        : session.OpeningBattle;
            var replies = battle.ForceEnd();
            var end = replies.FirstOrDefault(reply =>
                reply.Channel == StarTrack.Server.RpcChannels.S2C_PlayerBattle &&
                reply.Cmd == StarTrack.Server.Channels.BattleChannel.S2CEndBattle)?.Json;
            if (battle is StarTrack.Server.Game.OpeningBattleScript opening && end is not null)
                session.CaptureBattleResume(opening, StarTrack.Server.Game.BattlePhase.Finished,
                    endBattleJson: end);
            foreach (var reply in replies)
            {
                var frame = StarTrack.Server.Channels.SyncChannels.Build(reply, id: 0);
                await conn.Send(StarTrack.Proto.MessageType.Rpc,
                    new StarTrack.Proto.ClientMessage { RpcPack = { frame } }, CancellationToken.None);
            }
            await store.FlushAsync(account, session.Progress, CancellationToken.None);
            return Results.Ok(replies.Count);
        }
        finally
        {
            gate.Release();
        }
    });

    // Test-only training entry. The training panel is the only sender of ExecuteTraining, so this
    // posts the same frames to the live connection for a resume regression. Gated by Debug:EnableGm;
    // the normal AP/owner gates inside ExecuteTraining still apply.
    app.Logger.LogInformation("debug training endpoint enabled at /debug/training");
    app.MapPost("/debug/training", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        if (!int.TryParse(context.Request.Query["id"], out var trainingId))
            return Results.BadRequest("id is required");
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var store = context.RequestServices.GetRequiredService<StarTrack.Server.Game.PlayerProgressStore>();
        var gate = store.GateFor(conn.Session.Account);
        await gate.WaitAsync();
        try
        {
            var replies = conn.Session.ExecuteTraining(trainingId);
            foreach (var reply in replies)
            {
                var frame = StarTrack.Server.Channels.SyncChannels.Build(reply, id: 0);
                await conn.Send(StarTrack.Proto.MessageType.Rpc,
                    new StarTrack.Proto.ClientMessage { RpcPack = { frame } }, CancellationToken.None);
            }
            return Results.Ok(replies.Count);
        }
        finally
        {
            gate.Release();
        }
    });

    // Test-only re-sync after /tool/accounts/restore: a rollback rewrites the live aggregate but the
    // client only reads quests on its own sync request, so a save restored while online otherwise
    // needs a relogin. This pushes the two frames the client already holds a quest for -- the story
    // step the restore moved 201 to, and the 9015 guide's Start + CompleteStep -- instead of a full
    // segmented sync, which needs the client's DataSegment header/data pair to be in step. Gated by
    // Debug:EnableGm.
    app.Logger.LogInformation("debug quest sync endpoint enabled at /debug/questsync");
    app.MapPost("/debug/questsync", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var session = conn.Session;
        var replies = new List<StarTrack.Server.Channels.SyncChannels.Reply>();
        session.AppendLiveStepPushes(replies);
        replies.AddRange(session.LivGuideRefresh(force: true));
        replies.AddRange(session.AirshipSyncForTool());
        // One frame per message: the client's frame decoder is built around the normal one-reply-per-
        // ClientMessage shape, and a packed batch desyncs the buckets of the later frames.
        foreach (var reply in replies)
            await conn.Send(StarTrack.Proto.MessageType.Rpc,
                new StarTrack.Proto.ClientMessage
                {
                    RpcPack = { StarTrack.Server.Channels.SyncChannels.Build(reply, id: 0) },
                }, CancellationToken.None);
        return Results.Ok(new { account, frames = replies.Count });
    });

    // Test-only arena probe: while 主线 106 is unfinished the city menu hides 武斗大会 itself (a
    // prefab trigger), so the client never sends an arena command in that state and the locked
    // refusal could not otherwise be seen on device. This feeds a real C2S_PlayerArena frame
    // (cmd / mode query, empty arrays) through the session's own handler and sends its replies,
    // which is how 65535 + text 4124 reaches the real client's ShowConfirmMsg. Gated by
    // Debug:EnableGm; it is not part of the game protocol.
    app.Logger.LogInformation("debug arena endpoint enabled at /debug/arena");
    app.MapPost("/debug/arena", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        if (!uint.TryParse(context.Request.Query["cmd"], out var cmd))
            return Results.BadRequest("cmd is required");
        var mode = uint.TryParse(context.Request.Query["mode"], out var parsedMode) ? parsedMode : 0u;
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var rpc = new RpcMessage { Index = RpcChannels.C2S_PlayerArena };
        rpc.PushUint32(cmd);
        rpc.PushUint32(mode);
        rpc.PushSint32Array([]);
        rpc.PushJsonArray([]);
        var replies = conn.Session.HandleArenaRequest(rpc);
        foreach (var reply in replies)
        {
            var frame = StarTrack.Server.Channels.SyncChannels.Build(reply, id: 0);
            await conn.Send(MessageType.Rpc,
                new ClientMessage { RpcPack = { frame } }, CancellationToken.None);
        }
        return Results.Ok(replies.Count);
    });

    // Test-only dungeon probe: a floor's nodes sit on the client's own tile map and walking to the
    // far entrance takes dozens of taps, so this feeds a real C2S_PlayerDungeon frame (cmd and
    // repeated arg query keys, encoded like the client's own SendRpcRequest) through the session's
    // handler and pushes its replies over the live connection -- the same frames a click would
    // produce, so the real client plays the entrance/stair animation, the 257 next-floor rebuild,
    // the 259 reward panel and the 260 section update. Gated by Debug:EnableGm; it is not part of
    // the game protocol.
    app.Logger.LogInformation("debug dungeon endpoint enabled at /debug/dungeon");
    app.MapPost("/debug/dungeon", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        if (!int.TryParse(context.Request.Query["cmd"], out var cmd))
            return Results.BadRequest("cmd is required");
        var args = context.Request.Query["arg"]
            .Select(value => int.TryParse(value, out var parsed) ? parsed : 0).ToArray();
        // String args ride the same bucket the client's SendRpcRequest puts them in (str[0] is the
        // target uid on USE_ITEM, the caster/castee JSON on USE_SKILL, the changed order on 23...).
        var strs = context.Request.Query["str"].Select(value => value ?? "").ToArray();
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var rpc = new RpcMessage { Index = RpcChannels.C2S_PlayerDungeon };
        rpc.PushSint32(cmd);
        rpc.PushSint32Array(args);
        rpc.PushJsonArray(strs);
        var store = context.RequestServices
            .GetRequiredService<StarTrack.Server.Game.PlayerProgressStore>();
        var gate = store.GateFor(conn.Session.Account);
        await gate.WaitAsync(context.RequestAborted);
        try
        {
            var replies = conn.Session.HandleDungeonRequest(rpc);
            foreach (var reply in replies)
            {
                var frame = StarTrack.Server.Channels.SyncChannels.Build(reply, id: 0);
                await conn.Send(MessageType.Rpc,
                    new ClientMessage { RpcPack = { frame } }, CancellationToken.None);
            }
            await store.FlushAsync(conn.Session.Account, conn.Session.Progress, context.RequestAborted);
            return Results.Ok(replies.Count);
        }
        finally
        {
            gate.Release();
        }
    });

    // Test-only expedition probe: the 探索舱 (the only screen that sends 278) is a type-6 airship
    // cabin the test account does not own, so the permit list could not otherwise be pulled on
    // device. This feeds a real C2S_PlayerExpedition frame (cmd query, empty args) through the
    // session's own handler and pushes the reply over the live connection, which is how the 534
    // world->section list reaches the real client's PermitList. Gated by Debug:EnableGm; it is
    // not part of the game protocol.
    app.Logger.LogInformation("debug expedition endpoint enabled at /debug/expedition");
    app.MapPost("/debug/expedition", async (HttpContext context) =>
    {
        var account = context.Request.Query["account"].ToString();
        if (!uint.TryParse(context.Request.Query["cmd"], out var cmd))
            return Results.BadRequest("cmd is required");
        var conn = StarTrack.Server.Gate.GateService.Find(account);
        if (conn is null) return Results.NotFound($"account {account} is not online");
        var rpc = new RpcMessage { Index = RpcChannels.C2S_PlayerExpedition };
        rpc.PushUint32(cmd);
        rpc.PushUint32Array([]);
        rpc.PushJsonArray([]);
        var replies = conn.Session.HandleExpeditionRequest(rpc);
        foreach (var reply in replies)
        {
            var frame = StarTrack.Server.Channels.SyncChannels.Build(reply, id: 0);
            await conn.Send(MessageType.Rpc,
                new ClientMessage { RpcPack = { frame } }, CancellationToken.None);
        }
        return Results.Ok(replies.Count);
    });
}

app.Run();

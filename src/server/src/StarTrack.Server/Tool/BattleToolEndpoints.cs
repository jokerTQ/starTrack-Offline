using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using StarTrack.Server.Game;
using StarTrack.Server.Gate;
using StarTrack.Server.Persistence;

namespace StarTrack.Server.Tool;

/// <summary>
/// <c>/tool/battle</c>: the operator's enemy-formation page.
///
/// The client tables name every stage, its group, scene and reward, but never the members standing
/// on it. This page lists every mode the server can currently reach and lets a person author the
/// missing half -- role, level, tile, direction and kit -- into the <see cref="BattleRosters"/>
/// overlay. It is a tool, not part of the game protocol: the client never calls it, and
/// <c>Debug:EnableBattleTool</c> removes it.
/// </summary>
public static class BattleToolEndpoints
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };

    public sealed class SaveRequest
    {
        public string Key { get; set; } = "";
        public int MobGroup { get; set; }
        public int Scene { get; set; }
        public int Level { get; set; }
        public List<BattleRosters.EnemyEntry> Enemies { get; set; } = [];
        public List<BattleRosters.PartyEntry> Party { get; set; } = [];
        // Optional: the at_bonus rows this board's turn strip may show (empty = server default).
        public List<int> AtBonusPool { get; set; } = [];
        public StageRules? Rules { get; set; }
        public string Source { get; set; } = "";
    }

    /// <summary>
    /// One rehearsal request: the stage identity (which production builder to reach), the account
    /// and optional mark whose save is read, the page's current board, and the player beats already
    /// chosen. An empty step list with <c>auto</c> false just advances the enemy side until the first
    /// player beat; <c>auto</c> true plays the rest with the engine's own picker.
    /// </summary>
    public sealed class PreviewRequest
    {
        public string Mode { get; set; } = "";
        public int Id { get; set; }
        public string Account { get; set; } = "";
        public long Mark { get; set; }
        public int MobGroup { get; set; }
        public int Scene { get; set; }
        public int Level { get; set; }
        public List<BattleRosters.EnemyEntry> Enemies { get; set; } = [];
        public List<BattleRosters.PartyEntry> Party { get; set; } = [];
        public StageRules? Rules { get; set; }
        public bool Auto { get; set; }
        public List<BattlePreview.Step> Steps { get; set; } = [];
        public int TurnBudget { get; set; }
    }

    public sealed record EnemyView(
        int Role, int Level, int X, int Y, int Direction, int[] Kit, int[] Beats, int Wave);

    public sealed record StageView(
        string Mode, string Key, int Id, string Name, string Detail, string Status,
        int MobGroup, int Scene, int Level, IReadOnlyList<EnemyView> DefaultEnemies,
        int Difficulty = 0, string DifficultyName = "");

    public sealed record ModeView(string Id, string Name, IReadOnlyList<StageView> Stages);

    public sealed record LayoutView(
        int Width, int Height,
        IReadOnlyList<(int X, int Y)> EnemyCells,
        IReadOnlyList<(int X, int Y)> PartyCells);

    /// <summary>
    /// The level-scaled numbers the hover card and the catalogue's inline detail show. It is the
    /// same <see cref="BattleTiming.MobGrowth"/> block the role editor and the battle derive;
    /// <see cref="BattleTiming.Growth.Arts"/> is left out because the catalogue already carries the
    /// role's skill list and the page does not need it twice per row.
    /// </summary>
    public sealed record CatalogStats(
        int MaxHp, int MaxEp, int Str, int Def, int Ats, int Adf, int Spd, int Dex, int Agl,
        int Mov, int Rng, int ProvideExp);

    public sealed record CatalogRole(
        int Id, string Name, string Fam, string Tier, string? Icon, string? Bust, int Element,
        int Size, CatalogStats Stats, IReadOnlyList<int> Skills);

    private sealed class CatalogModel
    {
        public string name { get; set; } = "";
        public string fam { get; set; } = "";
        public string tier { get; set; } = "";
        public string? icon { get; set; }
        public string? bust { get; set; }
        public List<CatalogRoleModel> roles { get; set; } = [];
    }

    private sealed class CatalogRoleModel
    {
        public int id { get; set; }
        public int el { get; set; }
        public int hp { get; set; }
        /// <summary>
        /// The role's own role_model_info name. The card is folded by portrait and named after its
        /// first model row, so this is what tells 游击士 (枪) and (棍) apart from (剑).
        /// </summary>
        public string? n { get; set; }
    }

    private sealed class CatalogFile
    {
        public List<CatalogModel> models { get; set; } = [];
    }

    private sealed class MeleeStage
    {
        public int id { get; set; }
        public int book { get; set; }
        public int chapter { get; set; }
        public string chapter_name { get; set; } = "";
        public int section { get; set; }
        public string section_name { get; set; } = "";
        public int order { get; set; }
        public string name { get; set; } = "";
        public string detail { get; set; } = "";
        public int icon { get; set; }
        public int attribute { get; set; }
        public int battle_score { get; set; }
        public int ap { get; set; }
        public int grade { get; set; }
        public int reward_exp { get; set; }
        public string date_start { get; set; } = "";
        public string date_end { get; set; } = "";
    }

    private sealed class MeleeFile
    {
        public List<MeleeStage> stages { get; set; } = [];
    }

    private static string _catalogPath = "";
    private static long _catalogStamp = -1;
    private static int _catalogLevel = -1;
    private static string _catalogJson = "[]";
    private static string? _skillsJson;

    public static IEndpointRouteBuilder MapStarTrackBattleTool(
        this IEndpointRouteBuilder endpoints, IConfiguration configuration, string contentRoot,
        ILogger logger, ProgressRepository repository, PlayerProgressStore progressStore)
    {
        var toolRoot = Resolve(configuration["Battle:ToolRoot"], contentRoot);
        var imageRoot = Resolve(configuration["Battle:Images"], contentRoot);
        _catalogPath = Resolve(configuration["Battle:Catalog"], contentRoot);

        endpoints.MapGet("/tool/battle", (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return ServeFile(toolRoot, "index.html");
        });

        endpoints.MapGet("/tool/battle/static/{**path}", (string? path) =>
            ServeFile(toolRoot, path ?? "index.html"));

        endpoints.MapGet("/tool/battle/img/{**path}", (string? path) =>
            ServeFile(imageRoot, path ?? ""));

        endpoints.MapGet("/tool/battle/api/state", () =>
        {
            var modes = BuildModes();
            return Results.Json(new
            {
                layout = new
                {
                    width = BattleBoards.Width,
                    height = BattleBoards.Height,
                    enemy_cells = TrainingBattleCast.EnemyCells.Select(cell => new
                    {
                        x = cell.X,
                        y = cell.Y,
                        three = cell.Three,
                    }),
                    party_cells = TrainingBattleCast.PartyCells.Select(cell => new { x = cell.X, y = cell.Y }),
                },
                modes,
                rosters = BattleRosters.All.ToDictionary(
                    roster => roster.Key,
                    roster => new
                    {
                        mob_group = roster.MobGroup,
                        scene = roster.Scene,
                        level = roster.Level,
                        source = roster.Source,
                        updated_at = roster.UpdatedAt,
                        enemies = roster.Enemies.Select(enemy => new
                        {
                            role = enemy.Role,
                            level = enemy.Level,
                            x = enemy.X,
                            y = enemy.Y,
                            direction = enemy.Direction,
                            kit = enemy.Kit,
                            beats = enemy.Beats,
                            wave = enemy.Wave,
                            start_delay = enemy.StartDelay,
                            stats = enemy.Stats,
                            opening_status = enemy.OpeningStatus,
                            spell_tarry = enemy.SpellTarry,
                            seat = enemy.Seat,
                        }),
                        party = roster.Party?.Select(member => new
                        {
                            order = member.Order,
                            x = member.X,
                            y = member.Y,
                            direction = member.Direction,
                        }),
                        at_bonus = roster.AtBonus,
                        at_bonus_pool = roster.AtBonusPool,
                        rules = roster.Rules,
                    }),
                last_error = BattleRosters.LastError,
                roster_path = BattleRosters.Path,
            }, Json);
        });

        endpoints.MapGet("/tool/battle/api/catalog", (int? level) =>
            Results.Text(CatalogJson(level is > 0 ? level.Value : 1), "application/json"));

        endpoints.MapGet("/tool/battle/api/skills", () => Results.Text(SkillsJson(), "application/json"));

        // The editor's stat block: the same SetMobGrow derivation the battle runs on, so a role whose
        // catalogue row has no flat HP still reads its real level-scaled numbers here.
        endpoints.MapGet("/tool/battle/api/role/{id:int}", (int id, int? level) =>
        {
            var lv = level is > 0 ? level.Value : 1;
            var facts = BattleTiming.FactsOf(id);
            if (facts is null)
                return Results.NotFound(new { error = $"role {id} is not in the exported battle tables" });
            return Results.Json(new
            {
                id,
                level = lv,
                stats = BattleTiming.MobGrowth(id, lv),
                Base = facts,
            }, Json);
        });

        // ---- rehearsal: read one saved account, field the page's board, run the real engine ----

        endpoints.MapGet("/tool/battle/api/accounts", async (CancellationToken ct) =>
        {
            if (!repository.IsEnabled)
                return Results.Json(new { database_enabled = false, accounts = Array.Empty<object>() });
            var online = new HashSet<string>(GateService.OnlineAccounts(), StringComparer.Ordinal);
            var rows = (await repository.ListAccountsAsync(ct))
                .OrderByDescending(row => row.UpdatedAt)
                .Select(row => new
                {
                    account = row.Account,
                    online = online.Contains(row.Account),
                    has_save = row.HasSave,
                    player_level = row.PlayerLevel,
                    updated_at = row.UpdatedAt,
                    role_count = row.RoleCount,
                })
                .ToList();
            return Results.Json(new { database_enabled = true, accounts = rows });
        });

        endpoints.MapGet("/tool/battle/api/marks", async (string? account, CancellationToken ct) =>
        {
            if (!repository.IsEnabled)
                return Results.Json(new { account = "", marks = Array.Empty<object>() });
            var key = PlayerProgressStore.NormalizeAccount(account ?? "");
            if (string.IsNullOrWhiteSpace(account))
                return Results.BadRequest(new { error = "account is required" });
            var marks = await repository.ListSnapshotsAsync(key, ct);
            return Results.Json(new { account = key, marks });
        });

        endpoints.MapPost("/tool/battle/api/preview", async (
            HttpContext context, CancellationToken ct) =>
        {
            PreviewRequest? request;
            try
            {
                request = await JsonSerializer.DeserializeAsync<PreviewRequest>(
                    context.Request.Body, Json, ct);
            }
            catch (JsonException error)
            {
                return Results.BadRequest(new { ok = false, error = error.Message });
            }
            if (request is null) return Results.BadRequest(new { ok = false, error = "empty body" });
            if (string.IsNullOrWhiteSpace(request.Account))
                return Results.BadRequest(new { ok = false, error = "先选择一个账号" });
            if (!repository.IsEnabled)
                return Results.BadRequest(new
                {
                    ok = false,
                    error = "存档数据库未启用（Saves:Database 为空），预演没有账号可读",
                });

            var account = PlayerProgressStore.NormalizeAccount(request.Account);
            PlayerProgress? progress;
            if (request.Mark > 0)
            {
                var detail = await repository.LoadSnapshotAsync(request.Mark, account, ct);
                if (!detail.Found)
                    return Results.NotFound(new { ok = false, error = "没有这个存档标记" });
                if (!detail.Readable || detail.Snapshot is null)
                    return Results.Conflict(new
                    {
                        ok = false,
                        error = "这个标记的快照格式当前服务端读不了，换一个标记或用最新存档",
                    });
                progress = progressStore.PreviewProgress(detail.Snapshot);
            }
            else
            {
                var saved = repository.Load(account);
                if (saved is null)
                    return Results.NotFound(new { ok = false, error = $"账号 {account} 没有存档" });
                progress = progressStore.PreviewProgress(saved);
            }

            BattleRosters.Roster? roster = null;
            if (request.Enemies.Count > 0)
            {
                try
                {
                    roster = BattleRosters.Validate($"preview:{request.Mode}:{request.Id}",
                        new BattleRosters.Entry
                        {
                            MobGroup = request.MobGroup,
                            Scene = request.Scene,
                            Level = Math.Max(1, request.Level),
                            Enemies = request.Enemies,
                            Party = request.Party,
                            Rules = request.Rules,
                        });
                }
                catch (InvalidOperationException error)
                {
                    return Results.BadRequest(new { ok = false, error = error.Message });
                }
            }

            var session = new GameSession { Account = account };
            session.AttachProgress(progress);
            GameSession.Rehearsal? rehearsal;
            try
            {
                rehearsal = session.RehearsalCast(request.Mode, request.Id, roster);
            }
            catch (InvalidOperationException error)
            {
                return Results.BadRequest(new { ok = false, error = error.Message });
            }
            if (rehearsal is null)
                return Results.BadRequest(new
                {
                    ok = false,
                    error = "这个关卡没有可预演的编成（账号没有可出战角色，或该模式尚未接入战斗）",
                });

            var budget = request.TurnBudget is >= 20 and <= 500
                ? request.TurnBudget
                : BattlePreview.DefaultTurnBudget;
            BattlePreview.Outcome outcome;
            try
            {
                outcome = BattlePreview.Run(rehearsal.Cast, rehearsal.Stats,
                    request.Steps, request.Auto, budget);
            }
            catch (InvalidOperationException error)
            {
                return Results.BadRequest(new { ok = false, error = error.Message });
            }
            return Results.Json(new
            {
                ok = outcome.Ok,
                error = outcome.Error,
                failed_step = outcome.FailedStep,
                account,
                mark = request.Mark,
                mode = request.Mode,
                id = request.Id,
                training = rehearsal.Training,
                victory = outcome.Victory,
                defeat = outcome.Defeat,
                finished = outcome.Finished,
                turns = outcome.Turns,
                stuck = outcome.Stuck,
                units = outcome.Units,
                front = outcome.Front,
                front_must_auto = outcome.FrontMustAuto,
                actions = outcome.Actions,
                log = outcome.Log,
            }, Json);
        });

        endpoints.MapPost("/tool/battle/api/roster", async (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            SaveRequest? request;
            try
            {
                request = await JsonSerializer.DeserializeAsync<SaveRequest>(
                    context.Request.Body, Json, context.RequestAborted);
            }
            catch (JsonException error)
            {
                return Results.BadRequest(new { error = error.Message });
            }
            if (request is null) return Results.BadRequest(new { error = "empty body" });

            try
            {
                var roster = BattleRosters.Save(request.Key, EntryFrom(request));
                logger.LogInformation("battle roster saved: {Key} {Count} enemy/enemies via {Path} ({Source})",
                    roster.Key, roster.Enemies.Length, BattleRosters.Path, roster.Source);
                return Results.Json(new { ok = true, key = roster.Key,
                    source = roster.Source, updated_at = roster.UpdatedAt });
            }
            catch (InvalidOperationException error)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapDelete("/tool/battle/api/roster", (string key) =>
        {
            var removed = BattleRosters.Remove(key);
            return Results.Json(new { ok = true, removed });
        });

        return endpoints;
    }

    internal static IReadOnlyList<ModeView> BuildModes()
    {
        var modes = new List<ModeView>
        {
            new("training", "战斗训练", BuildTraining()),
            new("story", "剧情战斗", BuildStory()),
            new("tower", "无限塔", BuildTower()),
            new("melee", "大乱斗", BuildMelee()),
            new("dungeon", "副本/探索", BuildDungeon()),
            new("conquering", "征服", BuildConquering()),
            new("challenge", "挑战", BuildChallenge()),
        };
        return modes;
    }

    private static IReadOnlyList<StageView> BuildTraining()
    {
        var stages = new List<StageView>();
        foreach (var (stageId, row) in EarlyMainlineData.Training.OrderBy(pair => pair.Key))
        {
            if (row.Number("type") != 1) continue;
            var triggerId = row.Number("trigger");
            var mobGroup = 0;
            var scene = 0;
            if (EarlyMainlineData.Triggers.TryGetValue(triggerId, out var trigger))
            {
                mobGroup = trigger.Number("a_battle_mob_group");
                scene = trigger.Number("a_battle_scene");
            }
            var key = $"training:{stageId}";
            var overlay = BattleRosters.For(key);
            // The page lists the same board the fight fields: the operator overlay, else the embedded
            // library default (the filmed 1002-1006 boards and the exported seeds are one source now).
            // A stage neither layer staffs is still listed -- with the species its own row's icon
            // names as the anchor -- so it can be authored; dropping it here is what used to hide
            // every chapter-1 stage whose board lives in the overlay.
            var roster = BoardLibrary.Resolve(key);
            var anchor = EarlyMainlineData.TrainingBoardOf(stageId);
            var level = roster?.Level ?? anchor?.Level ?? 1;
            var enemies = roster is { Enemies.Length: > 0 } authored
                ? ToViews(authored.Enemies, authored.Level)
                : anchor is { } board ? DefaultTraining(board, level) : [];
            var quest = row.Number("quest");
            var difficulty = row.Number("difficulty");
            var difficultyName = DifficultyName(difficulty);
            var questName = row.OptionalText("name");
            var chapterName = row.OptionalText("chapter_name");
            var detail = $"{(chapterName.Length > 0 ? chapterName + " / " : "")}难度 {difficultyName}" +
                         $" / 任务 {quest} / AP {row.Number("ap")} / 推荐战力 {row.Number("battle_score")}";
            stages.Add(new StageView("training", key, stageId,
                questName.Length > 0 ? questName : $"训练 {stageId}（{difficultyName}）",
                detail,
                overlay is not null ? "overlay" : roster is not null ? "library" : "missing",
                mobGroup, scene,
                level, enemies, difficulty, difficultyName));
        }
        return stages;
    }

    private static IReadOnlyList<StageView> BuildStory()
    {
        // A training stage names its board through its own trigger column; those rows enable
        // a_battle_enable too, but they belong to the 战斗训练 tab, not to this one. Without this
        // filter the newly exported 困难/梦魇 triggers would look like twenty new story battles.
        var trainingTriggers = EarlyMainlineData.Training.Values
            .Select(stage => stage.Number("trigger")).ToHashSet();
        var stages = new List<StageView>();
        foreach (var trigger in EarlyMainlineData.Triggers.Values
                     .Where(row => row.Flag("a_battle_enable") && !trainingTriggers.Contains(row.Number("id")))
                     .OrderBy(row => row.Number("id")))
        {
            var id = trigger.Number("id");
            var group = trigger.Number("a_battle_mob_group");
            var scene = trigger.Number("a_battle_scene");
            // A story battle row carries no quest column: the beat that hands the client this board
            // is the AVG whose finish trigger it is. Naming that AVG (and the marker that plays it)
            // is what tells a missing board apart from a battle that is simply not wired yet.
            var chain = StoryChainOf(id);
            var detail = $"{(chain is null ? "" : chain + " / ")}mob_group {group} / scene {scene}";
            var staticBoard = OpeningBattleCast.For(group, scene);
            var roster = BattleRosters.For($"story:{id}");
            string status;
            IReadOnlyList<EnemyView> enemies;
            int level;
            if (staticBoard is not null)
            {
                status = "authored";
                enemies = staticBoard.Enemies.Select(member => new EnemyView(
                    member.RoleId, member.Level, member.X, member.Y, member.Direction,
                    member.Kit ?? [], member.Beats ?? [], 1)).ToList();
                level = enemies.Count > 0 ? enemies[0].Level : 1;
            }
            else if (roster is { Enemies.Length: > 0 })
            {
                status = "overlay";
                enemies = ToViews(roster.Enemies, roster.Level);
                level = roster.Level;
            }
            else
            {
                status = "missing";
                level = 1;
                enemies = [];
            }
            stages.Add(new StageView("story", $"story:{id}", id,
                $"剧情战 {id}", detail,
                status, group, scene, level, enemies));
        }
        return stages;
    }

    /// <summary>
    /// The client-side chain that reaches a story battle: the AVG whose finish trigger is the battle
    /// row, the row that plays that AVG, and the marker/quest step that row belongs to. No design
    /// column states it, and the battle row itself has a_quest_id 0 -- this is the join that tells
    /// an operator which quest step a missing board is holding up.
    /// </summary>
    private static string? StoryChainOf(int battleTriggerId)
    {
        var avg = EarlyMainlineData.AvgScripts.Values
            .FirstOrDefault(script => script.Number("trigger_on_finish") == battleTriggerId);
        if (avg.ValueKind == JsonValueKind.Undefined) return null;
        var avgId = avg.Number("id");
        var players = EarlyMainlineData.Triggers.Values
            .Where(row => row.Flag("a_avg_enabled") && row.Number("a_avg_id") == avgId)
            .ToList();
        // The same AVG can be reached from a generic entry row and from the marker that stands at
        // the quest step. The marker is the one whose position the operator can act on.
        var marker = EarlyMainlineData.DistrictStories
            .FirstOrDefault(pair => players.Any(row => row.Number("id") == pair.Value.Trigger));
        JsonElement player = default;
        if (marker.Value is not null)
            player = players.First(row => row.Number("id") == marker.Value.Trigger);
        else
        {
            player = players.FirstOrDefault(row =>
                row.Number("c_quest_id") != 0 || row.Number("a_quest_id") != 0);
            if (player.ValueKind == JsonValueKind.Undefined) player = players.FirstOrDefault();
        }
        if (player.ValueKind == JsonValueKind.Undefined) return $"AVG {avgId} 结束";
        var quest = player.Number("c_quest_id") != 0
            ? player.Number("c_quest_id") : player.Number("a_quest_id");
        var step = player.Number("c_quest_step") != 0
            ? player.Number("c_quest_step") : player.Number("a_quest_step");
        var where = marker.Value is null ? $"触发 {player.Number("id")}" : $"剧情点 {marker.Key}";
        var questText = quest == 0 ? "无任务列" : $"任务 {quest}" + (step == 0 ? "" : $" 第 {step} 步");
        return $"{questText} / AVG {avgId} 结束 / {where}";
    }

    private static IReadOnlyList<StageView> BuildTower()
    {
        var stages = new List<StageView>();
        foreach (var floor in EndlessTowerTables.Floors.OrderBy(floor => floor.Group).ThenBy(floor => floor.Sort))
        {
            var roster = BattleRosters.For($"tower:{floor.Id}");
            var enemies = roster is { Enemies.Length: > 0 } ? ToViews(roster.Enemies, roster.Level) : [];
            stages.Add(new StageView("tower", $"tower:{floor.Id}", floor.Id,
                $"第 {floor.Sort} 层",
                $"trigger {floor.Trigger} / mob_group {floor.MobGroup} / scene {floor.Scene} / cost {floor.CostKey} key",
                roster is null ? "missing" : "overlay", floor.MobGroup, floor.Scene,
                roster?.Level ?? 1, enemies));
        }
        return stages;
    }

    private static IReadOnlyList<StageView> BuildMelee()
    {
        var stages = new List<StageView>();
        // `order` restarts at 1 in every section, so the section leads the order within a chapter.
        foreach (var stage in LoadMelee().OrderBy(stage => stage.book)
                     .ThenBy(stage => stage.chapter).ThenBy(stage => stage.section)
                     .ThenBy(stage => stage.order))
        {
            var key = $"{ActivityTables.KeyPrefix(stage.book)}:{stage.id}";
            var roster = BattleRosters.For(key);
            var enemies = roster is { Enemies.Length: > 0 } ? ToViews(roster.Enemies, roster.Level) : [];
            var fallback = stage.book == 19004 ? "连续接战" : "大乱斗";
            var where = stage.section_name.Length > 0
                ? $"{stage.chapter_name} · {stage.section_name}"
                : stage.chapter_name;
            stages.Add(new StageView("melee", key, stage.id,
                stage.name.Length > 0 ? stage.name : $"{fallback} {stage.id}",
                $"{where} / {stage.detail} / 推荐战力 {stage.battle_score} / {stage.date_start}-{stage.date_end}",
                roster is null ? "generated" : "overlay", 0, 0,
                roster?.Level ?? 1, enemies));
        }
        return stages;
    }

    private static IReadOnlyList<StageView> BuildDungeon()
    {
        var stages = new List<StageView>();
        foreach (var section in DungeonTables.Sections)
        {
            var roster = BattleRosters.For($"dungeon:{section.id}");
            var enemies = roster is { Enemies.Length: > 0 } ? ToViews(roster.Enemies, roster.Level) : [];
            stages.Add(new StageView("dungeon", $"dungeon:{section.id}", section.id, section.name,
                $"{section.desc} / type {section.type} / dgn_type {section.dgn_type} / 建议战力 {section.suggest_power}",
                roster is null ? "metadata" : "overlay", 0, 0, roster?.Level ?? 1, enemies));
        }
        return stages;
    }

    private static IReadOnlyList<StageView> BuildConquering()
    {
        var stages = new List<StageView>();
        foreach (var wave in ConqueringTables.Waves)
            foreach (var stage in ConqueringTables.StagesOf(wave))
            {
                var key = $"conquering:{wave}:{stage.stage}";
                var roster = BattleRosters.For(key);
                var enemies = roster is { Enemies.Length: > 0 } ? ToViews(roster.Enemies, roster.Level) : [];
                stages.Add(new StageView("conquering", key, stage.stage,
                    $"第 {wave} 波 第 {stage.stage} 关",
                    $"icon {stage.icon} / mob_type {stage.mob_type}",
                    roster is null ? "missing" : "overlay", 0, 0, roster?.Level ?? 1, enemies));
            }
        return stages;
    }

    private static IReadOnlyList<StageView> BuildChallenge()
    {
        var roster = BattleRosters.For("challenge:528");
        return
        [
            new StageView("challenge", "challenge:528", 528, "挑战战斗",
                "客户端只有 challenge_reward 一行奖励块，没有 boss/mob_group",
                roster is null ? "missing" : "overlay", 0, 0, roster?.Level ?? 1,
                roster is { Enemies.Length: > 0 } ? ToViews(roster.Enemies, roster.Level) : []),
        ];
    }

    private static IReadOnlyList<EnemyView> DefaultTraining(EarlyMainlineData.TrainingBoard board, int level)
    {
        // No overlay and no library board reached this call, so the stage shows its own single icon-named
        // anchor. CellsFor keeps the preview on the tile the fight's anchor fallback would field.
        var cell = TrainingBattleCast.CellsFor([board.RoleId])[0];
        return [new EnemyView(board.RoleId, level, cell.X, cell.Y, 1, [], [], 1)];
    }

    /// <summary>
    /// UIQuickBattleInfo.GetDifficultyName's own labels: text 2802/2803/2804 = 一般/困难/梦魇.
    /// R_DesignTrainingEventRow.difficultyStr uses a second set (19051+ = 普通/困难/恶梦), but the
    /// quick-battle panel a training stage opens is the one the player sees, so the tool matches it.
    /// </summary>
    private static string DifficultyName(int difficulty) => difficulty switch
    {
        0 => "一般",
        1 => "困难",
        2 => "梦魇",
        _ => $"难度 {difficulty}",
    };

    /// <summary>
    /// The single editing surface's provenance stamp: every save through the tool carries a source
    /// label (default "tool"; an agent calling the same endpoint labels itself) and the UTC time it
    /// was written. The stored record is otherwise identical no matter who wrote it, so a battle never
    /// carries two configurations -- only this label tells edits apart.
    /// </summary>
    internal static BattleRosters.Entry EntryFrom(SaveRequest request) => new()
    {
        MobGroup = request.MobGroup,
        Scene = request.Scene,
        Level = request.Level,
        Enemies = request.Enemies,
        Party = request.Party,
        AtBonusPool = request.AtBonusPool,
        Rules = request.Rules,
        Source = string.IsNullOrWhiteSpace(request.Source) ? "tool" : request.Source.Trim(),
        UpdatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
    };

    private static IReadOnlyList<EnemyView> ToViews(IReadOnlyList<BattleRosters.Enemy> enemies, int level) =>
        enemies.Select(enemy => new EnemyView(enemy.Role, enemy.Level > 0 ? enemy.Level : level,
            enemy.X, enemy.Y, enemy.Direction, enemy.Kit, enemy.Beats, enemy.Wave)).ToList();

    private static IReadOnlyList<MeleeStage> LoadMelee()
    {
        // The 活动 tab carries two books: 大乱斗 (melee) and 连续接战 (continuous). Both are listed here
        // so the operator can author either; the book picks the overlay key prefix.
        var stages = new List<MeleeStage>();
        foreach (var resource in new[]
                 {
                     "StarTrack.Server.Game.Data.melee-stages.json",
                     "StarTrack.Server.Game.Data.continuous-stages.json",
                 })
        {
            using var stream = typeof(BattleToolEndpoints).Assembly.GetManifestResourceStream(resource);
            if (stream is null) continue;
            using var reader = new StreamReader(stream);
            stages.AddRange(JsonSerializer.Deserialize<MeleeFile>(reader.ReadToEnd())?.stages ?? []);
        }
        return stages;
    }

    private static string CatalogJson(int level)
    {
        if (string.IsNullOrWhiteSpace(_catalogPath)) return "[]";
        var info = new FileInfo(_catalogPath);
        var stamp = info.Exists ? info.LastWriteTimeUtc.Ticks ^ info.Length : 0;
        if (stamp == _catalogStamp && level == _catalogLevel) return _catalogJson;
        _catalogStamp = stamp;
        _catalogLevel = level;
        if (!info.Exists) return _catalogJson = "[]";

        try
        {
            var text = File.ReadAllText(_catalogPath);
            var start = text.IndexOf('=');
            if (start < 0) throw new InvalidOperationException("catalog.js has no assignment");
            var body = text[(start + 1)..].Trim().TrimEnd(';');
            var catalog = JsonSerializer.Deserialize<CatalogFile>(body) ?? new CatalogFile();
            var roles = new Dictionary<int, CatalogRole>();
            foreach (var model in catalog.models)
            {
                var icon = TrimImage(model.icon);
                var bust = TrimImage(model.bust);
                foreach (var role in model.roles)
                {
                    // The catalogue may carry rows this build's battle export cannot grow (a hot
                    // update can add models before battle-timing is regenerated). Those are not
                    // selectable, or saving a board could produce a fight that throws at start.
                    if (!BattleTiming.HasRole(role.id)) continue;
                    if (roles.ContainsKey(role.id)) continue;
                    var name = string.IsNullOrWhiteSpace(role.n) ? model.name : role.n;
                    roles[role.id] = new CatalogRole(role.id, name, model.fam, model.tier,
                        icon, bust, role.el, BattleTiming.BodySize(role.id),
                        CatalogStatsOf(role.id, role.hp, level),
                        BattleTiming.SkillsOfRole(role.id));
                }
            }
            // Every battle role the server can name should be selectable, even the handful the
            // atlas never drew; the page shows their id instead of a portrait.
            foreach (var roleId in BattleTiming.RoleIds)
                roles.TryAdd(roleId, new CatalogRole(roleId, $"role {roleId}", "", "", null, null,
                    0, BattleTiming.BodySize(roleId), CatalogStatsOf(roleId, 0, level),
                    BattleTiming.SkillsOfRole(roleId)));

            // Named rows first: the atlas covers most enemies and every playable character, and a
            // page whose first eighty rows are all "role 10101" is not a catalogue.
            _catalogJson = JsonSerializer.Serialize(
                roles.Values
                    .OrderBy(role => role.Fam.Length == 0 ? 1 : 0)
                    .ThenBy(role => role.Fam)
                    .ThenBy(role => role.Name)
                    .ThenBy(role => role.Id),
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower });
            return _catalogJson;
        }
        catch (Exception)
        {
            return _catalogJson;
        }
    }

    /// <summary>
    /// The numbers this role actually fights with at <paramref name="level"/>. The catalogue's own
    /// `hp` column is the flat base some rows leave at 0 and grow entirely through hpr, so showing it
    /// raw made those entries look like they had no health. A role the battle tables do not export
    /// keeps the catalogue HP and zeroes the rest: it cannot be fielded anyway.
    /// </summary>
    private static CatalogStats CatalogStatsOf(int roleId, int fallbackHp, int level)
    {
        if (!BattleTiming.HasRole(roleId))
            return new CatalogStats(fallbackHp, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        var growth = BattleTiming.MobGrowth(roleId, level);
        return new CatalogStats(growth.MaxHp, growth.MaxEp, growth.Str, growth.Def,
            growth.Ats, growth.Adf, growth.Spd, growth.Dex, growth.Agl, growth.Mov, growth.Rng,
            growth.ProvideExp);
    }

    private static string SkillsJson()
    {
        if (_skillsJson is not null) return _skillsJson;
        using var stream = typeof(BattleToolEndpoints).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.battle-skills.json");
        if (stream is null) return _skillsJson = """{"skills":[]}""";
        using var reader = new StreamReader(stream);
        return _skillsJson = reader.ReadToEnd();
    }

    private static string? TrimImage(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        return path.StartsWith("img/", StringComparison.Ordinal) ? path[4..] : path;
    }

    private static IResult ServeFile(string root, string relative)
    {
        var prefix = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;
        var path = Path.GetFullPath(Path.Combine(prefix, relative.Replace('/', Path.DirectorySeparatorChar)));
        if (!path.StartsWith(prefix, StringComparison.Ordinal) || !File.Exists(path))
            return Results.NotFound();
        return Results.File(path, ContentType(path));
    }

    private static string ContentType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".html" => "text/html; charset=utf-8",
        ".css" => "text/css; charset=utf-8",
        ".js" => "application/javascript; charset=utf-8",
        ".json" => "application/json; charset=utf-8",
        ".png" => "image/png",
        ".webp" => "image/webp",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".svg" => "image/svg+xml",
        _ => "application/octet-stream",
    };

    private static string Resolve(string? configured, string contentRoot) =>
        string.IsNullOrWhiteSpace(configured)
            ? ""
            : Path.GetFullPath(Path.Combine(contentRoot, configured));
}

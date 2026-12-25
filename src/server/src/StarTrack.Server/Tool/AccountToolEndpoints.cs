using StarTrack.Server.Game;
using StarTrack.Server.Gate;
using StarTrack.Server.Persistence;

namespace StarTrack.Server.Tool;

/// <summary>
/// One row of <c>/tool/accounts.json</c>. The flags are kept separate rather than collapsed into a
/// status string so the page can filter on them without knowing the server's wording.
/// </summary>
public sealed record AccountToolRow(
    string Account,
    bool Online,
    bool HasCredential,
    bool HasSave,
    long CredentialSetAt,
    long UpdatedAt,
    int PlayerLevel,
    int Mira,
    int Cash,
    int CombatTimes,
    int CombatVictories,
    int RoleCount);

public sealed record AccountToolReport(
    bool DatabaseEnabled,
    string? DatabasePath,
    long Now,
    IReadOnlyList<AccountToolRow> Accounts);

/// <summary>
/// The operator's account lookup, mounted next to the game routes so the names typed into the
/// client's login form can be found again without replaying the boot sequence.
/// </summary>
/// <remarks>
/// This is a tool, not part of the game protocol: the client never calls it, nothing in the gate
/// or the channels reads it, and switching <c>Debug:EnableAccountTool</c> off removes it. The page
/// only ever reads the save database, except for the explicit password reset, because the stored
/// credential is a PBKDF2 digest and no endpoint can hand the original password back.
/// </remarks>
public static class AccountToolEndpoints
{
    public static IEndpointRouteBuilder MapStarTrackAccountTool(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/tool", () => Results.Redirect("/tool/accounts"));

        endpoints.MapGet("/tool/accounts", (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return Results.Text(AccountToolPage.Html, "text/html; charset=utf-8");
        });

        endpoints.MapGet("/tool/accounts.json", async (
            HttpContext context, ProgressRepository repository, CancellationToken ct) =>
        {
            context.Response.Headers.CacheControl = "no-store";

            var online = new HashSet<string>(GateService.OnlineAccounts(), StringComparer.Ordinal);
            var rows = new List<AccountToolRow>();
            var listed = new HashSet<string>(StringComparer.Ordinal);

            foreach (var row in await repository.ListAccountsAsync(ct))
            {
                listed.Add(row.Account);
                rows.Add(new AccountToolRow(
                    row.Account,
                    online.Contains(row.Account),
                    row.HasCredential,
                    row.HasSave,
                    row.CredentialSetAt,
                    row.UpdatedAt,
                    row.PlayerLevel,
                    row.Mira,
                    row.Cash,
                    row.CombatTimes,
                    row.CombatVictories,
                    row.RoleCount));
            }

            // With persistence off there is no table to read, but a socket is still an account the
            // operator can see. Claiming a password is what every sign-in does, so it is true here.
            foreach (var account in online.Where(account => !listed.Contains(account)))
            {
                rows.Add(new AccountToolRow(account, true, true, false, 0, 0, 0, 0, 0, 0, 0, 0));
            }

            rows = rows
                .OrderByDescending(row => row.Online)
                .ThenByDescending(row => row.UpdatedAt)
                .ThenByDescending(row => row.CredentialSetAt)
                .ThenBy(row => row.Account, StringComparer.Ordinal)
                .ToList();

            return Results.Json(new AccountToolReport(
                repository.IsEnabled,
                repository.DatabasePath,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                rows));
        });

        // The one write this page performs. Only an account that already exists may be reset, so a
        // typo cannot quietly create a second name that then refuses the intended one.
        endpoints.MapPost("/tool/accounts/reset", async (
            HttpContext context, ProgressRepository repository, ILoggerFactory loggers,
            CancellationToken ct) =>
        {
            if (!repository.IsEnabled)
            {
                return Results.BadRequest(new
                {
                    error = "存档数据库未启用（Saves:Database 为空），密码无处保存",
                });
            }

            var form = await context.Request.ReadFormAsync(ct);
            var raw = form["account"].ToString();
            var password = form["password"].ToString();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Results.BadRequest(new { error = "账号不能为空" });
            }

            if (password.Length is 0 or > 128)
            {
                return Results.BadRequest(new { error = "新密码长度需在 1 到 128 之间" });
            }

            var account = PlayerProgressStore.NormalizeAccount(raw);
            var existing = await repository.ListAccountsAsync(ct);
            if (!existing.Any(row => string.Equals(row.Account, account, StringComparison.Ordinal)))
            {
                return Results.NotFound(new { error = $"账号 {account} 不存在" });
            }

            var credential = AccountCredentials.Create(password);
            await repository.ResetCredentialAsync(account, credential.Salt, credential.Hash, ct);
            loggers.CreateLogger(typeof(AccountToolEndpoints))
                .LogInformation("account tool reset the password of {Account}", account);
            return Results.Ok(new { account });
        });

        // ---- marks: a whole aggregate saved for replaying a test step ----------------------------

        endpoints.MapGet("/tool/accounts/marks", async (
            HttpContext context, ProgressRepository repository, CancellationToken ct) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            var account = PlayerProgressStore.NormalizeAccount(context.Request.Query["account"].ToString());
            if (account.Length == 0)
            {
                return Results.BadRequest(new { error = "账号不能为空" });
            }

            var marks = await repository.ListSnapshotsAsync(account, ct);
            return Results.Json(new { account, marks });
        });

        endpoints.MapPost("/tool/accounts/mark", async (
            HttpContext context, ProgressRepository repository, PlayerProgressStore store,
            ILoggerFactory loggers, CancellationToken ct) =>
        {
            if (!repository.IsEnabled)
            {
                return Results.BadRequest(new
                {
                    error = "存档数据库未启用（Saves:Database 为空），标记无处保存",
                });
            }

            var form = await context.Request.ReadFormAsync(ct);
            var raw = form["account"].ToString();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Results.BadRequest(new { error = "账号不能为空" });
            }

            var label = form["label"].ToString().Trim();
            if (label.Length > 64)
            {
                return Results.BadRequest(new { error = "标签最长 64 个字符" });
            }

            if (label.Length == 0)
            {
                label = DateTimeOffset.Now.ToString("MM-dd HH:mm:ss");
            }

            var account = PlayerProgressStore.NormalizeAccount(raw);
            var existing = await repository.ListAccountsAsync(ct);
            if (!existing.Any(row => string.Equals(row.Account, account, StringComparison.Ordinal)))
            {
                return Results.NotFound(new { error = $"账号 {account} 不存在" });
            }

            var snapshot = await store.CaptureSnapshotAsync(account, ct);
            var mark = await repository.CreateSnapshotAsync(account, label, snapshot, ct);
            loggers.CreateLogger(typeof(AccountToolEndpoints))
                .LogInformation("account tool marked {Account} as {Label}", account, mark.Label);
            return Results.Json(new { account, mark });
        });

        endpoints.MapPost("/tool/accounts/restore", async (
            HttpContext context, ProgressRepository repository, PlayerProgressStore store,
            ILoggerFactory loggers, CancellationToken ct) =>
        {
            if (!repository.IsEnabled)
            {
                return Results.BadRequest(new
                {
                    error = "存档数据库未启用（Saves:Database 为空），没有标记可回滚",
                });
            }

            var form = await context.Request.ReadFormAsync(ct);
            var raw = form["account"].ToString();
            if (string.IsNullOrWhiteSpace(raw) || !long.TryParse(form["mark"], out var markId) || markId <= 0)
            {
                return Results.BadRequest(new { error = "账号或标记不合法" });
            }

            var account = PlayerProgressStore.NormalizeAccount(raw);
            var detail = await repository.LoadSnapshotAsync(markId, account, ct);
            if (!detail.Found)
            {
                return Results.NotFound(new { error = "没有这个标记" });
            }

            if (!detail.Readable || detail.Snapshot is null)
            {
                return Results.Conflict(new
                {
                    error = "这个标记的快照格式这个服务端读不了，无法回滚；重新标记一次再试",
                });
            }

            await store.RestoreSnapshotAsync(account, detail.Snapshot, ct);
            var online = GateService.Find(account) is not null;
            loggers.CreateLogger(typeof(AccountToolEndpoints))
                .LogInformation("account tool rolled {Account} back to mark {Mark}", account, markId);
            return Results.Json(new { account, mark = markId, online, needsRelogin = online });
        });

        endpoints.MapPost("/tool/accounts/mark-delete", async (
            HttpContext context, ProgressRepository repository, CancellationToken ct) =>
        {
            var form = await context.Request.ReadFormAsync(ct);
            var raw = form["account"].ToString();
            if (string.IsNullOrWhiteSpace(raw) || !long.TryParse(form["mark"], out var markId) || markId <= 0)
            {
                return Results.BadRequest(new { error = "账号或标记不合法" });
            }

            var account = PlayerProgressStore.NormalizeAccount(raw);
            return await repository.DeleteSnapshotAsync(markId, account, ct)
                ? Results.Ok(new { account, mark = markId })
                : Results.NotFound(new { error = "没有这个标记" });
        });

        // ---- clone: derive another account from an existing save ---------------------------------
        // The social channels need other players; this builds them out of one real save (same
        // progress, a new login, a new unique 行动代号, optional 米拉 override so the ranking boards
        // have something to sort). The clone can sign in with the given password (default titan).
        endpoints.MapPost("/tool/accounts/clone", async (
            HttpContext context, ProgressRepository repository, PlayerProgressStore store,
            ILoggerFactory loggers, CancellationToken ct) =>
        {
            if (!repository.IsEnabled)
            {
                return Results.BadRequest(new { error = "存档数据库未启用（Saves:Database 为空），无法复制存档" });
            }

            var form = await context.Request.ReadFormAsync(ct);
            var rawFrom = form["from"].ToString();
            var rawTarget = form["account"].ToString();
            if (string.IsNullOrWhiteSpace(rawFrom) || string.IsNullOrWhiteSpace(rawTarget))
            {
                return Results.BadRequest(new { error = "来源账号与目标账号都要填" });
            }

            var from = PlayerProgressStore.NormalizeAccount(rawFrom);
            var target = PlayerProgressStore.NormalizeAccount(rawTarget);
            var name = form["name"].ToString().Trim();
            if (name.Length is 0 or > 32)
            {
                return Results.BadRequest(new { error = "行动代号需在 1 到 32 个字符之间" });
            }

            var password = form["password"].ToString();
            if (password.Length > 128) return Results.BadRequest(new { error = "密码最长 128 个字符" });
            if (password.Length == 0) password = "titan";

            int? mira = null;
            if (int.TryParse(form["mira"], out var miraValue) && miraValue >= 0) mira = miraValue;

            var accounts = await repository.ListAccountsAsync(ct);
            if (!accounts.Any(row => string.Equals(row.Account, from, StringComparison.Ordinal)))
            {
                return Results.NotFound(new { error = $"来源账号 {from} 不存在" });
            }

            var (ok, error) = await store.CloneAccountAsync(from, target, name, password, mira, ct);
            if (!ok) return Results.Conflict(new { error });
            loggers.CreateLogger(typeof(AccountToolEndpoints))
                .LogInformation("account tool cloned {Source} into {Target} as {Name}", from, target, name);
            return Results.Json(new { account = target, from, name });
        });

        return endpoints;
    }
}

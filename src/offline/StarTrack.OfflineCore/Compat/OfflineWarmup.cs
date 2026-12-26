using System.Diagnostics;
using System.Runtime.CompilerServices;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Game;

/// <summary>
/// Loads the design tables a cold first login reads, on a background thread right after the offline
/// host opens its listeners, so the player's tap on 登入 does not pay for them.
///
/// The desktop server is a long-lived process on the x64 runtime: the tables load once (about 3 s on
/// a cold start) and every later login is milliseconds. The phone app spawns a fresh :offline
/// process on each cold start and runs the same code on Mono's 32-bit ARM JIT, where that load takes
/// tens of seconds -- and the player sits in front of every bit of it after tapping 登入. This runs
/// the login path against a throwaway in-memory account (GetOrCreate only: no credential is written
/// and nothing is saved) and then forces the remaining Game static tables the initial sync reads.
/// </summary>
public static class OfflineWarmup
{
    public const string Account = "__offline_warmup__";

    /// <summary>Tables no login or initial sync reads; loading them early would only hold memory.</summary>
    private static readonly HashSet<string> Skipped = new(StringComparer.Ordinal)
    {
        "AvgGraph",      // AVG playback graph, read when a story scene plays
        "BattleTiming",  // 12 MB battle timing table, read when a battle starts
    };

    private static Task _running = Task.CompletedTask;

    /// <summary>Starts the warm-up and installs the hook that makes an early login join it.</summary>
    public static void Start(PlayerProgressStore store, ILogger logger)
    {
        ClientConnection.LoginPrewarm = WaitAsync;
        _running = Task.Run(() => Run(store, logger));
    }

    private static void Run(PlayerProgressStore store, ILogger logger)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            // The same steps ClientConnection.HandleLogin runs, on an account that exists only in
            // the store's live dictionary: GetOrCreate seeds and fingerprints it without a write.
            var progress = store.GetOrCreate(Account);
            var session = new GameSession { Account = Account };
            session.AttachProgress(progress, store);
            session.SettleExpiredBattleOnLogin();
            session.EnsureDailyQuestsOnLogin();
            session.OpenStoryFrontier();
            logger.LogInformation("warmup: login path loaded in {Elapsed:F1}s", watch.Elapsed.TotalSeconds);

            WarmStaticTables(logger);
            logger.LogInformation("warmup: done in {Elapsed:F1}s", watch.Elapsed.TotalSeconds);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "warmup stopped after {Elapsed:F1}s; login will load on demand",
                watch.Elapsed.TotalSeconds);
        }
    }

    // The sync channels read their own tables (AirshipTables, ArenaTables, GachaTables, ...) through
    // static initializers that a fresh process has not run yet. Forcing each Game static class's
    // initializer loads them now instead of one by one between the initial sync's requests.
    private static void WarmStaticTables(ILogger logger)
    {
        foreach (var type in typeof(GameSession).Assembly.GetTypes())
        {
            if (type.Namespace != "StarTrack.Server.Game" || !type.IsClass || !type.IsAbstract || !type.IsSealed
                || type.IsGenericType || Skipped.Contains(type.Name) || type.Name.StartsWith('<'))
                continue;
            try { RuntimeHelpers.RunClassConstructor(type.TypeHandle); }
            catch (Exception ex) { logger.LogDebug(ex, "warmup: {Type} initializer failed", type.Name); }
        }
    }

    // HandleLogin awaits this: a tap that lands while the warm-up is still running joins it instead
    // of starting a second copy of the same table loads. Never throws -- warm-up is best effort.
    private static async Task WaitAsync(CancellationToken ct)
    {
        var running = _running;
        if (running.IsCompleted) return;
        try { await running.WaitAsync(ct).ConfigureAwait(false); }
        catch { /* a failed or cancelled warm-up must not block the login */ }
    }
}
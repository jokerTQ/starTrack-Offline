using System.Collections.Concurrent;
using System.Text.Json;
using System.Data.Common;
using System.Text.Json.Nodes;
using Microsoft.Data.Sqlite;
using Npgsql;
using Microsoft.Extensions.Options;
using StarTrack.Server.Game;

namespace StarTrack.Server.Persistence;

/// <summary>
/// Whole player aggregates, one row per fact, in SQLite (the default local file) or PostgreSQL
/// (selected by <c>Saves:Provider</c> for a deployed server).
/// </summary>
/// <remarks>
/// A save is always replaced as one unit rather than row by row. Tracking which of the fifteen
/// places that touch <see cref="PlayerProgress"/> dirtied which row would mean threading a change
/// set through all of them, and a few dozen rows make the difference invisible.
///
/// Everything here runs off the connection's dispatch loop on a pool thread, from a snapshot that
/// is already detached from the live model -- that is what lets persistence skip taking part in
/// the locking that <see cref="PlayerProgress"/> itself does not do yet.
/// </remarks>
public sealed class ProgressRepository
{
    // Version 7 added the shop sold counts: one row per limited product. Version 6 added the login
    // bonus and mailbox: one row per group claimed and one per mail, plus the mailbox uid counter.
    // Version 5 added the 工房 level/experience: xp on worn items and save_item_enhancement for bag
    // identities. Version 4 added the 装备 tables: innate gear, worn items and bag wear counts.
    // Version 8 adds the free-AP claim timestamps; version 9 adds achievement unlock and claim
    // timestamps; version 10 adds the kill ledger of a pending step; version 11 gives save_role its
    // level and xp, the 喂号 result of a training feed; version 12 adds the recruitment ledger -- the
    // pulls a box has taken, the copies it has handed out, and the roles ever drawn; version 13 gives
    // save_player the warehouse's two numbers, so a bought rung outlives the run that bought it;
    // version 14 adds the 图鉴 -- the mobs met, and the two battle counters the journal prints;
    // version 15 gives save_role its lock, the one 灰置 the server can answer for itself;
    // version 16 adds the notifier queue, so a notification pushed before a restart still has its
    // unread dot afterwards; version 17 adds the guild -- its header, the level and xp of every
    // facility, and the six custom rank titles -- because a 车间 that leveled is the one thing in
    // this subsystem the player can actually spend on; version 18 adds the 无限之塔 board, its keys and
    // the one purchase ladder the tower spends, because the sync that names the group is the only thing
    // that makes the tower appear at all and an unasked-for pool of keys would be a number the client
    // reads as empty; version 19 adds the 商城 purchase counts, because the sync frame is the only
    // thing that says what is for sale and a stock the server forgets is a stock it sells twice;
    // version 20 adds the 飞艇: the ship rank, the open gates and every cabin with its slot, family
    // rung and remaining life -- the client owns none of it, so the save is the only copy;
    // version 21 adds the 新人嘉年华 clock, its claimed row ids and the action counters its 84
    // achievements read -- the clock and the claims are account state, and a counter that reset
    // would pay the same goal twice. Version 23 adds the action-point accrual stamp: the pool refills
    // one point per energy row interval while the player is away, so the reading has to survive a
    // restart or every reconnect would restart the countdown. Version 24 adds the operator's save
    // snapshots -- a whole aggregate serialized as JSON, so a test step can be replayed from the
    // same state without touching the live save tables. Version 25 adds the 行动代号 chosen in the
    // naming beat and how many times it has been changed: the profile locks the name field once the
    // count is not 0, and the general sync is the only place the client reads either back from.
    // Version 26 adds the linked trigger rows whose effects already landed: a linked row has no
    // quest action to tell a replay from a first run, so the giftbox it carries is one-shot only when
    // the account remembers it ran. Version 27 gives save_role its design id: a duplicate character
    // is its own instance whose id is not the role row, and the level/orbment/equipment tables are
    // keyed by that instance. Version 28 adds save_tutorial: the 说明书 pages already shown, which
    // the client keeps only in memory from the general sync and cannot report back, so the save is
    // the only copy that survives a relogin. Version 29 adds the 阵形编成 rows: the 布阵 page's
    // eight ints per team board (save_deployment). They are the player's own edits, so nothing can
    // rebuild them. Version 31 adds the city/map pair: the story's SwitchCity rows are the only
    // statement of where the player stands, so a relogin has to answer the exploration sync from
    // the same pair instead of resetting to Crossbell. Version 34 adds the 特售商店 shelf: the
    // client has no market table, so the stock and its refresh budget only exist in this save.
    // Version 35 adds the 每日成就 window: the 06:00 cycle key and the lifetime baselines its three
    // daily counters are measured against, stored as one JSON cell beside the other player state.
    // Version 36 adds the cabin crew/tech sets behind save_airship_cabin; version 37 adds each
    // cabin's live produce lines, whose finish stamps are the only copy of the countdown; version 38
    // adds the expedition a cabin's crew is out on; version 39 adds save_battle, the action-level
    // record of the fight a socket left, written in the same transaction as the rest of the save;
    // version 40 adds save_storage_item, the ordinary stacks parked in the warehouse so the
    // backpack↔storage exchange survives a restart; version 41 adds save_gacha_progress (the
    // progress-price ladder counter) and save_gacha_daily (the Beijing day of the last half-price
    // single), both of which the gacha panel mirrors from GachaData; version 42 adds save_player's
    // paid backpack/warehouse expansion counts, the ladder the Item tab's + button walks;
    // version 43 adds save_role.avatar_json, the extra appearances 换装觉醒 unlocked for an instance;
    // version 44 adds the challenge daily ledger: paid attempts, guild damage and the two claimed tiers;
    // version 45 adds save_gacha_perfect, the perfect-recruitment boxes whose ten has been bought;
    // version 46 adds save_kizuna, the 辅佐编成 leader -> ordered member pids; version 47 adds save_team,
// the five 编成 team boards' starter/support rows, and save_player.team_select, the board 263 selected;
    // version 48 adds save_player.arena, the 武斗大会 ledger; version 49 adds save_player.ap_buy, the
    // 行动力购买 daily ledger (the cycle key and how many 游击士币 purchases it charged); version 50
    // adds save_player.dungeon, the 地城探索 ledger (per-section clear flag, best rank and score).
    // version 51 adds save_gacha_preview, the unbought perfect-recruitment ten the client shows
    // again on every page entry until the player rerolls or pays.
    private const int SchemaVersion = 51;

    private string SnapshotIdColumn => _postgres
        ? "BIGINT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY"
        : "INTEGER PRIMARY KEY AUTOINCREMENT";

    /// <summary>
    /// The JSON shape of <c>save_snapshot.payload</c>. Bump it whenever
    /// <see cref="PlayerProgressSnapshot"/> gains or loses a column, and give the marks the previous
    /// shape wrote an arm in <see cref="UpgradePayload"/>: an added column has an honest default and
    /// those marks stay restorable, a renamed or removed one does not and they read as unreadable
    /// rather than silently restoring a half-parsed aggregate.
    /// </summary>
    private const int SnapshotFormat = 31;

    /// <summary>The JSON shape of <c>save_battle.payload</c>; bumped with BattleResumeState.</summary>
    private const int BattleSaveFormat = 1;

    private static readonly string[] ChildTables =
    [
        "save_quest", "save_quest_kill", "save_role", "save_item", "save_storage_item", "save_currency",
        "save_training_entrance", "save_training_day_entrance", "save_training_reward",
        "save_login_bonus", "save_mail",
        "save_orbment", "save_orbment_socket", "save_quartz",
        "save_innate_equipment", "save_worn_equipment", "save_item_wear", "save_item_enhancement",
        "save_shop_sold",
        "save_mall_bought",
        "save_free_ap",
        "save_achievement",
        "save_achievement_claim",
        "save_notification",
        "save_gacha_pull",
        "save_gacha_role",
        "save_gacha_ever",
        "save_gacha_progress",
        "save_gacha_daily",
        "save_gacha_perfect",
        "save_gacha_preview",
        "save_monster_book",
        "save_guild", "save_guild_build", "save_guild_rank",
        "save_tower_team", "save_tower_deploy", "save_progressive",
        "save_airship_gate", "save_airship_cabin",
        "save_carnival_received", "save_carnival_counter",
        "save_settled_trigger",
        "save_tutorial",
        "save_deployment", "save_team", "save_kizuna",
        "save_craft", "save_attr_bonus",
        "save_star_stone", "save_star_plate", "save_star_plate_socket", "save_star_plate_slot",
    ];

    private readonly string? _path;
    private readonly bool _postgres;
    private readonly string _label = "";
    private readonly string _transferDir = "";
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly ConcurrentDictionary<string, Dictionary<string, string>> _tableSignatures =
        new(StringComparer.Ordinal);

    public ProgressRepository(IOptions<SavesOptions> options, ILogger<ProgressRepository> logger)
    {
        _transferDir = (options.Value.TransferDir ?? "").Trim();
        var provider = (options.Value.Provider ?? "sqlite").Trim().ToLowerInvariant();
        var postgres = provider is "postgres" or "postgresql" or "npgsql";
        var configured = postgres ? options.Value.ConnectionString : options.Value.Database;
        if (string.IsNullOrWhiteSpace(configured))
        {
            logger.LogWarning("Saves database is empty; player progress will not survive a restart");
            return;
        }

        // Program.cs has already turned the SQLite value into an absolute path, so a test host
        // needs nothing beyond the configuration itself to point saves at a temp directory.
        try
        {
            if (postgres)
            {
                using var connection = new NpgsqlConnection(configured);
                connection.Open();
                _postgres = true;
                EnsureSchema(connection);
                _path = configured;
                _label = DescribePostgres(configured);
                logger.LogInformation("saves database at {Path}", _label);
            }
            else
            {
                var path = configured;
                SQLitePCL.Batteries_V2.Init();
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using var connection = Open(path);
                EnsureSchema(connection);
                _path = path;
                _label = path;
                logger.LogInformation("saves database at {Path}", path);
            }
        }
        catch (Exception ex)
        {
            // An unreadable archive must not cost the operator the whole session: with _path left
            // null the server keeps running exactly the way it did before persistence existed.
            _postgres = false;
            logger.LogError(ex, "saves database {Path} is unusable; progress stays in memory only", configured);
        }
    }

    private static string DescribePostgres(string connectionString)
    {
        try
        {
            var builder = new NpgsqlConnectionStringBuilder(connectionString);
            return $"postgresql://{builder.Host}:{builder.Port}/{builder.Database}";
        }
        catch (Exception)
        {
            return "postgresql";
        }
    }

    /// <summary>False when persistence is switched off or the database turned out to be unusable.</summary>
    public bool IsEnabled => _path is not null;

    /// <summary>The file the saves live in, or null when persistence is off. For the tool page only.</summary>
    public string? DatabasePath => _path is null ? null : _label;

    /// <summary>Where GM console save export/import files live; empty when not configured.</summary>
    public string TransferDirectory => _transferDir;

    /// <summary>The snapshot payload shape <see cref="CreateSnapshotAsync"/> and the exporter write.</summary>
    public static int SnapshotPayloadFormat => SnapshotFormat;

    public static string SerializeSnapshotPayload(PlayerProgressSnapshot snapshot) =>
        JsonSerializer.Serialize(snapshot);

    /// <summary>
    /// Reads an exported snapshot payload, upgrading older formats through the same paths as a
    /// save_snapshot mark; null when the format is unknown or the JSON is malformed.
    /// </summary>
    public static PlayerProgressSnapshot? ParseSnapshotPayload(string payload, int format) =>
        ReadSnapshot(payload, format);

    public PlayerProgressSnapshot? Load(string account)
    {
        if (_path is null) return null;
        _gate.Wait();
        try
        {
            using var connection = Open(_path);
            using var transaction = connection.BeginTransaction();
            using var find = Command(connection, transaction, """
                SELECT action_ap, cash, mira, player_level, player_xp, next_mail_uid,
                       role_max_number, role_additional_number, combat_times, combat_victories,
                       tower_keys, tower_key_stamp, airship_rank, carnival_start_time,
                       challenge_high_score, challenge_total_damage, challenge_rewards_got,
                       challenge_battles_left, challenge_day, action_ap_stamp,
                       player_name, name_change_count, combat_common, combat_sbreaks,
                       city_id, map_id, daily_quest_cycle, visited_cities, visited_maps, market,
                       daily_achievement, backpack_buys, storage_buys,
                       challenge_paid_count, challenge_guild_total,
                       challenge_claimed_world_lower, challenge_claimed_guild_lower,
                       training_entrance_cycle, team_select, arena, ap_buy, dungeon
                FROM save_player WHERE account = @account
                """);
            AddWithValue(find, "@account", account);
            object?[] values = new object?[42];
            using (var reader = find.ExecuteReader())
            {
                if (!reader.Read()) return null;
                for (var i = 0; i < values.Length; i++) values[i] = reader.GetValue(i);
            }

            var roles = ReadRoles(connection, transaction, account);
            var snapshot = new PlayerProgressSnapshot(
                Convert.ToInt32(values[0]), Convert.ToInt32(values[1]), Convert.ToInt32(values[2]), Convert.ToInt32(values[3]), Convert.ToInt32(values[4]),
                Convert.ToInt32(values[6]), Convert.ToInt32(values[7]),
                ReadQuests(connection, transaction, account),
                roles.Select(row => row.RoleId).ToList(),
                roles.Where(row => row.Design != row.RoleId)
                    .Select(row => new PlayerProgressSnapshot.RoleDesignRow(row.RoleId, row.Design))
                    .ToList(),
                ReadCounts(connection, transaction, "save_item", account),
                ReadCounts(connection, transaction, "save_currency", account),
                ReadCounts(connection, transaction, "save_training_entrance", account),
                ReadCounts(connection, transaction, "save_training_reward", account),
                ReadLoginBonuses(connection, transaction, account),
                ReadMails(connection, transaction, account),
                Convert.ToInt64(values[5]),
                ReadOrbments(connection, transaction, account),
                ReadInnateEquipment(connection, transaction, account),
                ReadWornEquipment(connection, transaction, account),
                ReadItemWear(connection, transaction, account),
                ReadItemEnhancements(connection, transaction, account),
                ReadQuartzCells(connection, transaction, account),
                ReadCounts(connection, transaction, "save_shop_sold", account),
                ReadCounts(connection, transaction, "save_free_ap", account),
                ReadCounts(connection, transaction, "save_achievement", account),
                ReadCounts(connection, transaction, "save_achievement_claim", account),
                ReadNotifications(connection, transaction, account),
                ReadQuestKills(connection, transaction, account),
                // Level 0 is the copy the character arrived as, so it is not a row of its own.
                roles.Where(row => row.Level != 0)
                    .Select(row => new PlayerProgressSnapshot.RoleGrowthRow(row.RoleId, row.Level, row.Xp))
                    .ToList(),
                roles.Where(row => row.Locked).Select(row => row.RoleId).ToList(),
                ReadCounts(connection, transaction, "save_gacha_pull", account),
                ReadGachaRoles(connection, transaction, account),
                ReadGachaEver(connection, transaction, account),
                ReadMonsterBook(connection, transaction, account),
                Convert.ToInt32(values[8]), Convert.ToInt32(values[9]),
                ReadGuild(connection, transaction, account),
                ReadGuildBuilds(connection, transaction, account),
                ReadGuildRanks(connection, transaction, account),
                ReadTowerSlots(connection, transaction, account),
                ReadTowerCoords(connection, transaction, account),
                Convert.ToInt32(values[10]), Convert.ToInt32(values[11]),
                ReadProgressives(connection, transaction, account),
                ReadCounts(connection, transaction, "save_mall_bought", account),
                Convert.ToInt32(values[12]),
                ReadAirshipGates(connection, transaction, account),
                ReadAirshipCabins(connection, transaction, account),
                Convert.ToInt32(values[13]),
                ReadCounts(connection, transaction, "save_carnival_received", account),
                ReadCounts(connection, transaction, "save_carnival_counter", account),
                Convert.ToInt32(values[14]), Convert.ToInt32(values[15]), Convert.ToInt32(values[16]), Convert.ToInt32(values[17]),
                (string)values[18]!, Convert.ToInt32(values[19]),
                (string)values[20]!, Convert.ToInt32(values[21]),
                ReadSettledTriggers(connection, transaction, account),
                ReadSeenTutorials(connection, transaction, account),
                ReadDeployments(connection, transaction, account),
                ReadCrafts(connection, transaction, account),
                ReadAttrBonuses(connection, transaction, account),
                ReadStarPlates(connection, transaction, account),
                ReadStarStones(connection, transaction, account),
                Convert.ToInt32(values[22]), Convert.ToInt32(values[23]),
                Convert.ToInt32(values[24]), Convert.ToInt32(values[25]),
                (string)values[26]!,
                ReadVisited((string)values[27]!),
                ReadVisited((string)values[28]!),
                (string)values[29]!,
                (string)values[30]!,
                ReadBattle(connection, transaction, account),
                ReadCounts(connection, transaction, "save_storage_item", account),
                ReadCounts(connection, transaction, "save_gacha_progress", account),
                ReadCounts(connection, transaction, "save_gacha_daily", account),
                Convert.ToInt32(values[31]), Convert.ToInt32(values[32]),
                roles.OrderBy(row => row.RoleId)
                    .SelectMany(row => row.Avatars.OrderBy(avatar => avatar.Key)
                        .Select(avatar => new PlayerProgressSnapshot.RoleAvatarRow(
                            row.RoleId, avatar.Key, avatar.Value))).ToList(),
                Convert.ToInt32(values[33]), Convert.ToInt32(values[34]), Convert.ToInt32(values[35]), Convert.ToInt32(values[36]),
                ReadGachaPerfect(connection, transaction, account),
                ReadCounts(connection, transaction, "save_training_day_entrance", account),
                (string)values[37]!,
                ReadKizuna(connection, transaction, account),
                ReadTeams(connection, transaction, account),
                Convert.ToInt32(values[38]),
                (string)values[39]!,
                (string)values[40]!,
                (string)values[41]!,
                ReadGachaPreview(connection, transaction, account));
            transaction.Commit();
            _tableSignatures[account] = BuildTableSignatures(snapshot);
            return snapshot;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// True when another account already holds this 行动代号 in the save database. Live accounts
    /// that have not flushed yet are checked by <see cref="Game.PlayerProgressStore"/> alongside
    /// this query, because a name is visible on the wire before the batch's write lands.
    /// </summary>
    public bool PlayerNameExists(string name, string exceptAccount)
    {
        if (_path is null) return false;
        _gate.Wait();
        try
        {
            using var connection = Open(_path);
            using var find = Command(connection, null, """
                SELECT 1 FROM save_player
                WHERE player_name = @name AND account <> @account
                LIMIT 1
                """);
            AddWithValue(find, "@name", name);
            AddWithValue(find, "@account", exceptAccount);
            return find.ExecuteScalar() is not null;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>The visited city/map ledger stored as a JSON int array; a malformed cell falls back
    /// to the prologue pair rather than failing the login.</summary>
    private static List<int> ReadVisited(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<int>>(json) ?? [101];
        }
        catch (JsonException)
        {
            return [101];
        }
    }

    /// <summary>
    /// The credential stored for an account, or null when the name has never signed in. Kept out of
    /// save_player because a login happens long before that row does -- progress is
    /// only written once something in it actually changes.
    /// </summary>
    public async Task<(string Salt, string Hash)?> FindCredentialAsync(string account, CancellationToken ct)
    {
        if (_path is null) return null;
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var find = Command(connection, null, "SELECT salt, hash FROM save_credential WHERE account = @account");
            AddWithValue(find, "@account", account);
            using var reader = await find.ExecuteReaderAsync(ct).ConfigureAwait(false);
            return await reader.ReadAsync(ct).ConfigureAwait(false)
                ? (reader.GetString(0), reader.GetString(1))
                : null;
        }
        finally
        {
            _gate.Release();
        }
    }

    public Task SaveCredentialAsync(string account, string salt, string hash, CancellationToken ct) =>
        SaveCredentialAsync(account, salt, hash, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), ct);

    /// <summary>Credential upsert with an explicit claim timestamp, for archive migration.</summary>
    public async Task SaveCredentialAsync(
        string account, string salt, string hash, long setAt, CancellationToken ct)
    {
        if (_path is null) return;
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var upsert = Command(connection, null, """
                INSERT INTO save_credential (account, salt, hash, set_at)
                VALUES (@account, @salt, @hash, @setAt)
                ON CONFLICT(account) DO UPDATE SET
                    salt = excluded.salt, hash = excluded.hash, set_at = excluded.set_at
                """);
            AddWithValue(upsert, "@account", account);
            AddWithValue(upsert, "@salt", salt);
            AddWithValue(upsert, "@hash", hash);
            AddWithValue(upsert, "@setAt", setAt);
            await upsert.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Replaces the digest of an existing account without touching <c>set_at</c>. That column is when
    /// the name was claimed, and the lookup page shows it as 首次登录 -- a password reset must not
    /// rewrite the one timestamp that says which of the operator's throwaway names is the old one.
    /// </summary>
    public async Task ResetCredentialAsync(string account, string salt, string hash, CancellationToken ct)
    {
        if (_path is null) return;
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var update = Command(connection, null, """
                UPDATE save_credential SET salt = @salt, hash = @hash WHERE account = @account
                """);
            AddWithValue(update, "@account", account);
            AddWithValue(update, "@salt", salt);
            AddWithValue(update, "@hash", hash);
            await update.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Every account the database knows about, busiest first. This is the union of
    /// <c>save_credential</c> and <c>save_player</c> rather than a join: signing in claims the name
    /// before any progress exists, and an archive written before credentials did may hold a save
    /// with no credential -- both halves are accounts somebody can sign in as.
    /// </summary>
    public async Task<IReadOnlyList<AccountSummary>> ListAccountsAsync(CancellationToken ct)
    {
        if (_path is null) return [];

        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);

            var credentials = new Dictionary<string, long>(StringComparer.Ordinal);
            using (var select = Command(connection, null, "SELECT account, set_at FROM save_credential"))
            using (var reader = select.ExecuteReader())
            {
                while (reader.Read()) credentials[reader.GetString(0)] = reader.GetInt64(1);
            }

            var accounts = new Dictionary<string, AccountSummary>(StringComparer.Ordinal);
            using (var select = Command(connection, null, """
                       SELECT p.account, p.player_level, p.mira, p.cash, p.combat_times,
                              p.combat_victories, p.updated_at,
                              (SELECT COUNT(*) FROM save_role r WHERE r.account = p.account)
                       FROM save_player p
                       """))
            using (var reader = select.ExecuteReader())
            {
                while (reader.Read())
                {
                    var account = reader.GetString(0);
                    accounts[account] = new AccountSummary(
                        account,
                        credentials.TryGetValue(account, out var claimedAt),
                        HasSave: true,
                        claimedAt,
                        UpdatedAt: reader.GetInt64(6),
                        PlayerLevel: reader.GetInt32(1),
                        Mira: reader.GetInt32(2),
                        Cash: reader.GetInt32(3),
                        CombatTimes: reader.GetInt32(4),
                        CombatVictories: reader.GetInt32(5),
                        RoleCount: (int)reader.GetInt64(7));
                }
            }

            foreach (var (account, claimedAt) in credentials)
            {
                accounts.TryAdd(account, new AccountSummary(
                    account, HasCredential: true, HasSave: false, claimedAt, 0, 0, 0, 0, 0, 0, 0));
            }

            return accounts.Values
                .OrderByDescending(row => row.UpdatedAt)
                .ThenByDescending(row => row.CredentialSetAt)
                .ThenBy(row => row.Account, StringComparer.Ordinal)
                .ToList();
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Captures one account as a mark. The payload is the same snapshot the save path already
    /// serializes for its change fingerprint, so a mark cannot drift from what a write would store.
    /// Every mark is kept until it is deleted by hand.
    /// </summary>
    public async Task<SaveSnapshotRow> CreateSnapshotAsync(
        string account, string label, PlayerProgressSnapshot snapshot, CancellationToken ct)
    {
        if (_path is null) throw new InvalidOperationException("saves are disabled");

        var payload = JsonSerializer.Serialize(snapshot);
        var createdAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var transaction = connection.BeginTransaction();
            long id;
            using (var insert = Command(connection, transaction, """
                       INSERT INTO save_snapshot (account, label, created_at, format, payload)
                       VALUES (@account, @label, @createdAt, @format, @payload)
                       RETURNING id
                       """))
            {
                AddWithValue(insert, "@account", account);
                AddWithValue(insert, "@label", label);
                AddWithValue(insert, "@createdAt", createdAt);
                AddWithValue(insert, "@format", SnapshotFormat);
                AddWithValue(insert, "@payload", payload);
                id = Convert.ToInt64(insert.ExecuteScalar());
            }

            transaction.Commit();
            return new SaveSnapshotRow(
                id, label, createdAt, snapshot.PlayerLevel,
                snapshot.Quests.Count, snapshot.OwnedRoles.Count, Readable: true);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Newest mark first. An unreadable payload is still listed, but with empty stats.</summary>
    public async Task<IReadOnlyList<SaveSnapshotRow>> ListSnapshotsAsync(string account, CancellationToken ct)
    {
        if (_path is null) return [];

        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var select = Command(connection, null, """
                SELECT id, label, created_at, format, payload FROM save_snapshot
                WHERE account = @account ORDER BY id DESC
                """);
            AddWithValue(select, "@account", account);
            using var reader = select.ExecuteReader();

            var rows = new List<SaveSnapshotRow>();
            while (reader.Read())
            {
                var id = reader.GetInt64(0);
                var label = reader.GetString(1);
                var createdAt = reader.GetInt64(2);
                var format = reader.GetInt32(3);
                var payload = reader.GetString(4);
                if (ReadSnapshot(payload, format) is { } snapshot)
                {
                    rows.Add(new SaveSnapshotRow(
                        id, label, createdAt, snapshot.PlayerLevel,
                        snapshot.Quests.Count, snapshot.OwnedRoles.Count, Readable: true));
                }
                else
                {
                    rows.Add(new SaveSnapshotRow(id, label, createdAt, 0, 0, 0, Readable: false));
                }
            }

            return rows;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>One mark of one account. A mark belonging to another account reads as not found.</summary>
    public async Task<SaveSnapshotDetail> LoadSnapshotAsync(long id, string account, CancellationToken ct)
    {
        if (_path is null) return new SaveSnapshotDetail(false, false, null);

        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var select = Command(connection, null, """
                SELECT format, payload FROM save_snapshot WHERE id = @id AND account = @account
                """);
            AddWithValue(select, "@id", id);
            AddWithValue(select, "@account", account);
            using var reader = select.ExecuteReader();
            if (!reader.Read()) return new SaveSnapshotDetail(false, false, null);

            var format = reader.GetInt32(0);
            var snapshot = ReadSnapshot(reader.GetString(1), format);
            return new SaveSnapshotDetail(true, snapshot is not null, snapshot);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>True when a row was removed; false means the id was not this account's.</summary>
    public async Task<bool> DeleteSnapshotAsync(long id, string account, CancellationToken ct)
    {
        if (_path is null) return false;

        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var delete = Command(connection, null,
                "DELETE FROM save_snapshot WHERE id = @id AND account = @account");
            AddWithValue(delete, "@id", id);
            AddWithValue(delete, "@account", account);
            return await delete.ExecuteNonQueryAsync(ct).ConfigureAwait(false) > 0;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>The account's in-progress fight, or null when none is stored or the row is unreadable.</summary>
    private static BattleResumeState? ReadBattle(
        DbConnection connection, DbTransaction transaction, string account)
    {
        using var select = Command(connection, transaction,
            "SELECT format, payload FROM save_battle WHERE account = @account");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        if (!reader.Read() || reader.GetInt32(0) != BattleSaveFormat) return null;
        try
        {
            return JsonSerializer.Deserialize<BattleResumeState>(reader.GetString(1));
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Replaces (or clears) the account's battle row. Lives inside SaveAsync's transaction; the
    /// caller has already upserted save_player, so the foreign key is satisfied.
    /// </summary>
    private static void WriteBattle(DbConnection connection, DbTransaction transaction,
        string account, BattleResumeState? battle)
    {
        Execute(connection, transaction, "DELETE FROM save_battle WHERE account = @account", account);
        if (battle is null) return;
        using var insert = Command(connection, transaction, """
            INSERT INTO save_battle (account, format, payload, updated_at)
            VALUES (@account, @format, @payload, @updatedAt)
            """);
        AddWithValue(insert, "@account", account);
        AddWithValue(insert, "@format", BattleSaveFormat);
        AddWithValue(insert, "@payload", JsonSerializer.Serialize(battle));
        AddWithValue(insert, "@updatedAt", DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        insert.ExecuteNonQuery();
    }

    private static PlayerProgressSnapshot? ReadSnapshot(string payload, int format)
    {
        try
        {
            var upgraded = UpgradePayload(format, payload);
            return upgraded is null ? null : JsonSerializer.Deserialize<PlayerProgressSnapshot>(upgraded);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Rewrites a mark that an older <see cref="SnapshotFormat"/> wrote into the shape the current
    /// reader expects, or returns null when no arm here recognizes that format. An additive change
    /// gets an arm: the keys the older server could not have written take the same defaults the
    /// <c>ALTER TABLE</c> migration gives a save written before the column existed, which is what the
    /// account actually had at the time. A rename or a removal has no such reading, so it must leave
    /// the arm out and every mark of that shape stays unrestorable.
    /// </summary>
    private static string? UpgradePayload(int format, string payload)
    {
        if (format == SnapshotFormat) return payload;
        if (format is < 1 or > SnapshotFormat) return null;

        if (JsonNode.Parse(payload) is not JsonObject node) return null;

        if (format < 2)
        {
            // Version 25 gave the snapshot its 行动代号 and the change counter. A mark from before it
            // was never asked to name the account, so '' with 0 changes is the honest reading: the
            // same pair an older archive's save_player row gains on the way up, and the same state a
            // fresh account is synced with before the naming beat is answered.
            node["PlayerName"] = "";
            node["NameChangeCount"] = 0;
        }

        if (format < 3)
        {
            // Version 26 gave the snapshot its settled-link set. A mark from before it never ran the
            // guild-report link, so no row was settled and an empty list is the honest reading.
            node["SettledTriggers"] = new JsonArray();
        }

        if (format < 4)
        {
            // Version 27 gave the snapshot its duplicate-role map. A mark from before it held one
            // copy per design row, so every pid it names is that row's own id and the map is empty.
            node["RoleDesigns"] = new JsonArray();
        }

        if (format < 5)
        {
            // Version 28 gave the snapshot the pages of the 说明书 the account has been shown. A mark
            // from before it never recorded one, so the next 编成 visit replays the book once.
            node["SeenTutorials"] = new JsonArray();
        }

        if (format < 6)
        {
            // Version 29 gave the snapshot the 阵形编成 rows and the team board the panel stood on.
            // A mark from before it saved neither: no row reads as the client's default formation,
            // and board 1 is what every earlier sync handed the panel.
            node["Deployments"] = new JsonArray();
        }

        if (format < 7)
        {
            // Version 30 gave the snapshot the two ledgers 训练 writes. A mark from before it had no
            // 战技 above its first level and no 潜力 point, which is exactly the empty pair.
            node["Crafts"] = new JsonArray();
            node["AttrBonuses"] = new JsonArray();
        }

        if (format < 8)
        {
            // Version 31 gave the snapshot 星盘. A mark from before it had no plate, which reads back
            // as the panel's own default: no LINE chosen and none open.
            node["StarPlates"] = new JsonArray();
        }

        if (format < 9)
        {
            // Version 32 gave the snapshot 星石. A mark from before it had no stone instances; the
            // stacks those accounts may still hold in `Items` are not converted -- no shipped path
            // granted one before this, so there is nothing to convert.
            node["StarStones"] = new JsonArray();
        }

        if (format < 10)
        {
            // Version 33 gave stones their rolled stats and their socket, and the plate its socket map.
            // A mark from before it has stones with no stats and no plate with a stone in it.
            if (JsonNode.Parse(node.ToJsonString()) is JsonObject snapshot)
            {
                if (snapshot["StarStones"] is JsonArray stones)
                    foreach (var stone in stones.OfType<JsonObject>())
                    {
                        stone["InsertedRole"] = 0;
                        stone["Attrs"] = "{}";
                    }
                if (snapshot["StarPlates"] is JsonArray plates)
                    foreach (var plate in plates.OfType<JsonObject>()) plate["Sockets"] = new JsonArray();
                return snapshot.ToJsonString();
            }
        }

        if (format < 11)
        {
            // Version 34 gave the snapshot the 一般戦闘/S-Break counters and the 図鑑 watch flag. A
            // mark from before it only counted settled battles and victories, and no analyze had ever
            // been recorded, so zero and false are the honest readings.
            node["CombatCommon"] = 0;
            node["CombatSBreaks"] = 0;
            if (node["MonsterBook"] is JsonArray monsters)
                foreach (var monster in monsters.OfType<JsonObject>()) monster["Watched"] = false;
        }

        if (format < 12)
        {
            // Version 35 gave the snapshot the city/map pair. A mark from before it was taken while
            // the server always reported the prologue's Crossbell pair, so that is what it restores.
            node["CityId"] = 101;
            node["MapId"] = 101;
        }

        if (format < 13)
        {
            // Version 36 gave the snapshot the daily-cycle key. A mark from before daily quests
            // existed never carried one; empty makes the next login seed it instead of retiring a
            // ledger the account never had.
            node["DailyQuestCycle"] = "";
        }

        if (format < 14)
        {
            // Version 37 gave the snapshot the 特售商店 shelf. A mark from before the market existed
            // never had one; empty makes the first sync seed the CN13 roll instead of restoring a
            // shelf that account never saw.
            node["Market"] = "";
        }

        if (format < 15)
        {
            // Version 35 gave the snapshot the 每日成就 window. A mark from before it never carried
            // one; empty makes the next login seed today's baselines from the account's own state.
            node["DailyAchievement"] = "";
        }

        if (format < 16)
        {
            // Version 37 gave each cabin its produce lines. A mark from before production existed
            // had nothing running, which is the empty payload the client renders as idle lines.
            if (node["AirshipCabins"] is JsonArray cabins)
                foreach (var cabin in cabins.OfType<JsonObject>()) cabin["ProduceJson"] = "";
        }

        if (format < 17)
        {
            // Version 38 gave each cabin its expedition dispatch. An older mark had no crew out.
            if (node["AirshipCabins"] is JsonArray cabins)
                foreach (var cabin in cabins.OfType<JsonObject>()) cabin["ExpeditionJson"] = "";
        }

        if (format < 18)
        {
            // Version 39 gave the snapshot the in-progress battle. A mark from before the resume
            // feature was taken while no fight could be persisted, so null is the honest reading.
            node["BattleResume"] = null;
        }

        if (format < 19)
        {
            // Version 40 gave the snapshot the warehouse's ordinary stacks. A mark from before the
            // transfer panel answered had nothing in storage, which is the empty map it renders.
            node["StorageItems"] = new JsonArray();
        }

        if (format < 20)
        {
            // Version 41 gave the snapshot the gacha progress/daily counters. A mark from before
            // them never charged a ladder or a half-price single, so both maps are empty.
            node["GachaProgress"] = new JsonArray();
            node["GachaDaily"] = new JsonArray();
        }

        if (format < 21)
        {
            // Version 42 gave the snapshot the paid capacity ladders. A mark from before the Item
            // tab's + button answered had bought neither, which is the zero pair.
            node["BackpackBuys"] = 0;
            node["StorageBuys"] = 0;
        }

        if (format < 22)
        {
            // Version 43 gave the snapshot the appearances 换装觉醒 unlocked. A mark from before
            // the avatar ledger existed had only each character's current look, which is the
            // default RoleData.InitAvatar supplies; no extra rows are the honest reading.
            node["RoleAvatars"] = new JsonArray();
        }

        if (format < 23)
        {
            // Version 44 gave the snapshot the challenge daily ledger. A mark from before it never
            // bought a paid attempt, had no guild damage and had claimed no reward tier today, so
            // the zero quartet is the honest reading.
            node["ChallengePaidCount"] = 0;
            node["ChallengeGuildTotal"] = 0;
            node["ChallengeClaimedWorldLower"] = 0;
            node["ChallengeClaimedGuildLower"] = 0;
        }

        if (format < 24)
        {
            // Version 45 gave the snapshot the bought perfect-recruitment boxes. A mark from before
            // the perfect flow answered had bought none.
            node["GachaPerfect"] = new JsonArray();
        }

        if (format < 25)
        {
            // Version 46 split the training entrance counter into a per-day ledger. An older mark
            // only kept the lifetime count (which stays), so today's ledger starts empty and the
            // next entry opens the cycle instead of inheriting yesterday's runs.
            node["TrainingEntranceDay"] = new JsonArray();
            node["TrainingEntranceCycle"] = "";
        }

        if (format < 26)
        {
            // Version 46 gave the snapshot the 辅佐编成 pairs. A mark from before kizuna existed had
            // no assigned 辅佐官, so the empty list is the honest reading.
            node["Kizuna"] = new JsonArray();
        }

        if (format < 27)
        {
            // Version 47 moved the two 编成 rows out of the deployment map's 0/6 keys into five
            // team presets and recorded the board 263 last selected. A mark from before it had only
            // one team: its 0/6 deployment rows are read back as team 1's preset by the snapshot
            // reader, and board 1 is what earlier syncs handed the client.
            node["Teams"] = new JsonArray();
            node["TeamSelect"] = 1;
        }

        if (format < 28)
        {
            // Version 48 gave the snapshot the 武斗大会 ledger. A mark from before the mode existed
            // has never entered a season, so the empty string is the honest reading.
            node["Arena"] = "";
        }

        if (format < 29)
        {
            // Version 49 gave the snapshot the 行动力购买 ledger. A mark from before the mode existed
            // has never bought AP with 游击士币, so the empty string is the honest reading.
            node["ApBuy"] = "";
        }

        if (format < 30)
        {
            // Version 50 gave the snapshot the 地城探索 ledger. A mark from before the dungeon's
            // inner floors existed has never cleared a section, so the empty string is the honest
            // reading.
            node["Dungeon"] = "";
        }

        if (format < 31)
        {
            // Version 51 gave the snapshot the unbought perfect-recruitment preview. A mark from
            // before the preview was persisted has no pending ten for any box.
            node["GachaPreview"] = new JsonArray();
        }

        return node.ToJsonString();
    }

    public async Task SaveAsync(string account, PlayerProgressSnapshot snapshot, CancellationToken ct)
    {
        if (_path is null) return;
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var transaction = connection.BeginTransaction();

            using (var upsert = Command(connection, transaction, """
                   INSERT INTO save_player (account, action_ap, cash, mira, player_level, player_xp,
                       next_mail_uid, role_max_number, role_additional_number,
                       combat_times, combat_common, combat_victories, combat_sbreaks,
                       tower_keys, tower_key_stamp, airship_rank,
                       carnival_start_time, challenge_high_score, challenge_total_damage,
                       challenge_rewards_got, challenge_battles_left, challenge_day,
                       action_ap_stamp, player_name, name_change_count, updated_at,
                       city_id, map_id, daily_quest_cycle, visited_cities, visited_maps, market,
                       daily_achievement, backpack_buys, storage_buys,
                       challenge_paid_count, challenge_guild_total,
                       challenge_claimed_world_lower, challenge_claimed_guild_lower,
                       training_entrance_cycle, team_select, arena, ap_buy, dungeon)
                   VALUES (@account, @actionAp, @cash, @mira, @level, @xp, @nextMailUid,
                       @warehouseNumber, @warehouseAdditional,
                       @combatTimes, @combatCommon, @combatVictories, @combatSBreaks,
                       @towerKeys, @towerKeyStamp, @airshipRank,
                       @carnivalStartTime, @challengeHighScore, @challengeTotalDamage,
                       @challengeRewardsGot, @challengeBattlesLeft, @challengeDay,
                       @actionApStamp, @playerName, @nameChangeCount, @updatedAt,
                       @cityId, @mapId, @dailyQuestCycle, @visitedCities, @visitedMaps, @market,
                       @dailyAchievement, @backpackBuys, @storageBuys,
                       @challengePaidCount, @challengeGuildTotal,
                       @challengeClaimedWorldLower, @challengeClaimedGuildLower,
                       @trainingEntranceCycle, @teamSelect, @arena, @apBuy, @dungeon)
                   ON CONFLICT(account) DO UPDATE SET
                       action_ap = excluded.action_ap, cash = excluded.cash, mira = excluded.mira,
                       player_level = excluded.player_level, player_xp = excluded.player_xp,
                       next_mail_uid = excluded.next_mail_uid,
                       role_max_number = excluded.role_max_number,
                       role_additional_number = excluded.role_additional_number,
                       combat_times = excluded.combat_times,
                       combat_common = excluded.combat_common,
                       combat_victories = excluded.combat_victories,
                       combat_sbreaks = excluded.combat_sbreaks,
                       tower_keys = excluded.tower_keys,
                       tower_key_stamp = excluded.tower_key_stamp,
                       airship_rank = excluded.airship_rank,
                       carnival_start_time = excluded.carnival_start_time,
                       challenge_high_score = excluded.challenge_high_score,
                       challenge_total_damage = excluded.challenge_total_damage,
                       challenge_rewards_got = excluded.challenge_rewards_got,
                       challenge_battles_left = excluded.challenge_battles_left,
                       challenge_day = excluded.challenge_day,
                       action_ap_stamp = excluded.action_ap_stamp,
                       player_name = excluded.player_name,
                       name_change_count = excluded.name_change_count,
                       city_id = excluded.city_id,
                       map_id = excluded.map_id,
                       daily_quest_cycle = excluded.daily_quest_cycle,
                       visited_cities = excluded.visited_cities,
                       visited_maps = excluded.visited_maps,
                       market = excluded.market,
                       daily_achievement = excluded.daily_achievement,
                       backpack_buys = excluded.backpack_buys,
                       storage_buys = excluded.storage_buys,
                       challenge_paid_count = excluded.challenge_paid_count,
                       challenge_guild_total = excluded.challenge_guild_total,
                       challenge_claimed_world_lower = excluded.challenge_claimed_world_lower,
                       challenge_claimed_guild_lower = excluded.challenge_claimed_guild_lower,
                       training_entrance_cycle = excluded.training_entrance_cycle,
                       team_select = excluded.team_select,
                       arena = excluded.arena,
                       ap_buy = excluded.ap_buy,
                       dungeon = excluded.dungeon,
                       updated_at = excluded.updated_at
                   """))
            {
                AddWithValue(upsert, "@account", account);
                AddWithValue(upsert, "@actionAp", snapshot.ActionAp);
                AddWithValue(upsert, "@cash", snapshot.Cash);
                AddWithValue(upsert, "@mira", snapshot.Mira);
                AddWithValue(upsert, "@level", snapshot.PlayerLevel);
                AddWithValue(upsert, "@xp", snapshot.PlayerXp);
                AddWithValue(upsert, "@nextMailUid", snapshot.NextMailUid);
                AddWithValue(upsert, "@warehouseNumber", snapshot.RoleMaxNumber);
                AddWithValue(upsert, "@warehouseAdditional", snapshot.RoleAdditionalNumber);
                AddWithValue(upsert, "@combatTimes", snapshot.CombatTimes);
                AddWithValue(upsert, "@combatCommon", snapshot.CombatCommon);
                AddWithValue(upsert, "@combatVictories", snapshot.CombatVictories);
                AddWithValue(upsert, "@combatSBreaks", snapshot.CombatSBreaks);
                AddWithValue(upsert, "@towerKeys", snapshot.TowerKeys);
                AddWithValue(upsert, "@towerKeyStamp", snapshot.TowerKeyStamp);
                AddWithValue(upsert, "@airshipRank", snapshot.AirshipRank);
                AddWithValue(upsert, "@carnivalStartTime", snapshot.CarnivalStartTime);
                AddWithValue(upsert, "@challengeHighScore", snapshot.ChallengeHighScore);
                AddWithValue(upsert, "@challengeTotalDamage", snapshot.ChallengeTotalDamage);
                AddWithValue(upsert, "@challengeRewardsGot", snapshot.ChallengeRewardsGot);
                AddWithValue(upsert, "@challengeBattlesLeft", snapshot.ChallengeBattlesLeft);
                AddWithValue(upsert, "@challengeDay", snapshot.ChallengeDay);
                AddWithValue(upsert, "@actionApStamp", snapshot.ActionApStamp);
                AddWithValue(upsert, "@playerName", snapshot.PlayerName);
                AddWithValue(upsert, "@nameChangeCount", snapshot.NameChangeCount);
                AddWithValue(upsert, "@cityId", snapshot.CityId);
                AddWithValue(upsert, "@mapId", snapshot.MapId);
                AddWithValue(upsert, "@dailyQuestCycle", snapshot.DailyQuestCycle);
                AddWithValue(upsert, "@visitedCities",
                    JsonSerializer.Serialize(snapshot.VisitedCities ?? [101]));
                AddWithValue(upsert, "@visitedMaps",
                    JsonSerializer.Serialize(snapshot.VisitedMaps ?? [101]));
                AddWithValue(upsert, "@market", snapshot.Market);
                AddWithValue(upsert, "@dailyAchievement", snapshot.DailyAchievement);
                AddWithValue(upsert, "@backpackBuys", snapshot.BackpackBuys);
                AddWithValue(upsert, "@storageBuys", snapshot.StorageBuys);
                AddWithValue(upsert, "@challengePaidCount", snapshot.ChallengePaidCount);
                AddWithValue(upsert, "@challengeGuildTotal", snapshot.ChallengeGuildTotal);
                AddWithValue(upsert, "@challengeClaimedWorldLower", snapshot.ChallengeClaimedWorldLower);
                AddWithValue(upsert, "@challengeClaimedGuildLower", snapshot.ChallengeClaimedGuildLower);
                AddWithValue(upsert, "@trainingEntranceCycle", snapshot.TrainingEntranceCycle);
                AddWithValue(upsert, "@teamSelect", snapshot.TeamSelect);
                AddWithValue(upsert, "@arena", snapshot.Arena);
                AddWithValue(upsert, "@apBuy", snapshot.ApBuy);
                AddWithValue(upsert, "@dungeon", snapshot.Dungeon);
                AddWithValue(upsert, "@updatedAt", DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                upsert.ExecuteNonQuery();
            }

            var currentSigs = BuildTableSignatures(snapshot);
            var previousSigs = _tableSignatures.TryGetValue(account, out var known) ? known : null;
            bool Changed(string key) =>
                previousSigs is null || !previousSigs.TryGetValue(key, out var old) || old != currentSigs[key];
            void DeleteTable(string table) =>
                Execute(connection, transaction, $"DELETE FROM {table} WHERE account = @account", account);
            void CountsIf(string key, string table, IReadOnlyList<PlayerProgressSnapshot.CountRow> rows)
            {
                if (!Changed(key)) return;
                DeleteTable(table);
                WriteCounts(connection, transaction, table, account, rows);
            }

            if (Changed("save_quest"))
            {
                DeleteTable("save_quest");
                foreach (var quest in snapshot.Quests)
                {
                    using var insert = Command(connection, transaction, """
                        INSERT INTO save_quest (account, id, status, completed_step, pending_step)
                        VALUES (@account, @id, @status, @completedStep, @pendingStep)
                        """);
                    AddWithValue(insert, "@account", account);
                    AddWithValue(insert, "@id", quest.Id);
                    AddWithValue(insert, "@status", quest.Status);
                    AddWithValue(insert, "@completedStep", quest.CompletedStep);
                    AddWithValue(insert, "@pendingStep", quest.PendingStep);
                    insert.ExecuteNonQuery();
                }
            }
            if (Changed("save_role"))
            {
                DeleteTable("save_role");
                WriteRoles(connection, transaction, account, snapshot);
            }
            if (Changed("save_craft"))
            {
                DeleteTable("save_craft");
                WriteCrafts(connection, transaction, account, snapshot.Crafts);
            }
            if (Changed("save_attr_bonus"))
            {
                DeleteTable("save_attr_bonus");
                WriteAttrBonuses(connection, transaction, account, snapshot.AttrBonuses);
            }
            if (Changed("save_star_plate"))
            {
                DeleteTable("save_star_plate");
                DeleteTable("save_star_plate_slot");
                DeleteTable("save_star_plate_socket");
                WriteStarPlates(connection, transaction, account, snapshot.StarPlates);
            }
            if (Changed("save_star_stone"))
            {
                DeleteTable("save_star_stone");
                WriteStarStones(connection, transaction, account, snapshot.StarStones);
            }
            if (Changed("save_quest_kill"))
            {
                DeleteTable("save_quest_kill");
                foreach (var kill in snapshot.QuestKills)
                {
                    using var insert = Command(connection, transaction, """
                        INSERT INTO save_quest_kill (account, quest_id, mob_id, count)
                        VALUES (@account, @questId, @mobId, @count)
                        """);
                    AddWithValue(insert, "@account", account);
                    AddWithValue(insert, "@questId", kill.QuestId);
                    AddWithValue(insert, "@mobId", kill.MobId);
                    AddWithValue(insert, "@count", kill.Count);
                    insert.ExecuteNonQuery();
                }
            }
            CountsIf("save_item", "save_item", snapshot.Items);
            CountsIf("save_storage_item", "save_storage_item", snapshot.StorageItems ?? []);
            CountsIf("save_currency", "save_currency", snapshot.ExtraCurrencies);
            CountsIf("save_training_entrance", "save_training_entrance", snapshot.TrainingEntrance);
            CountsIf("save_training_day_entrance", "save_training_day_entrance", snapshot.TrainingEntranceDay ?? []);
            CountsIf("save_training_reward", "save_training_reward", snapshot.TrainingReward);
            if (Changed("save_login_bonus"))
            {
                DeleteTable("save_login_bonus");
                WriteLoginBonuses(connection, transaction, account, snapshot.LoginBonuses);
            }
            if (Changed("save_mail"))
            {
                DeleteTable("save_mail");
                WriteMails(connection, transaction, account, snapshot.Mails);
            }
            if (Changed("save_orbment"))
            {
                DeleteTable("save_orbment");
                DeleteTable("save_orbment_socket");
                WriteOrbments(connection, transaction, account, snapshot.Orbments);
            }
            if (Changed("save_innate_equipment"))
            {
                DeleteTable("save_innate_equipment");
                WriteInnateEquipment(connection, transaction, account, snapshot.InnateEquipment);
            }
            if (Changed("save_worn_equipment"))
            {
                DeleteTable("save_worn_equipment");
                WriteWornEquipment(connection, transaction, account, snapshot.WornEquipment);
            }
            if (Changed("save_item_wear"))
            {
                DeleteTable("save_item_wear");
                WriteItemWear(connection, transaction, account, snapshot.ItemWearCounts);
            }
            if (Changed("save_item_enhancement"))
            {
                DeleteTable("save_item_enhancement");
                WriteItemEnhancements(connection, transaction, account, snapshot.ItemEnhancements);
            }
            if (Changed("save_quartz"))
            {
                DeleteTable("save_quartz");
                WriteQuartzCells(connection, transaction, account, snapshot.QuartzCells);
            }
            CountsIf("save_shop_sold", "save_shop_sold", snapshot.ShopSold);
            CountsIf("save_free_ap", "save_free_ap", snapshot.FreeApReceived);
            CountsIf("save_achievement", "save_achievement", snapshot.Achievements);
            CountsIf("save_achievement_claim", "save_achievement_claim", snapshot.AchievementClaims);
            if (Changed("save_notification"))
            {
                DeleteTable("save_notification");
                WriteNotifications(connection, transaction, account, snapshot.Notifications);
            }
            CountsIf("save_gacha_pull", "save_gacha_pull", snapshot.GachaPulls);
            if (Changed("save_gacha_role"))
            {
                DeleteTable("save_gacha_role");
                WriteGachaRoles(connection, transaction, account, snapshot.GachaHistory);
            }
            if (Changed("save_gacha_ever"))
            {
                DeleteTable("save_gacha_ever");
                WriteGachaEver(connection, transaction, account, snapshot.GachaEver);
            }
            CountsIf("save_gacha_progress", "save_gacha_progress", snapshot.GachaProgress ?? []);
            CountsIf("save_gacha_daily", "save_gacha_daily", snapshot.GachaDaily ?? []);
            if (Changed("save_gacha_perfect"))
            {
                DeleteTable("save_gacha_perfect");
                WriteGachaPerfect(connection, transaction, account, snapshot.GachaPerfect ?? []);
            }
            if (Changed("save_gacha_preview"))
            {
                DeleteTable("save_gacha_preview");
                WriteGachaPreview(connection, transaction, account, snapshot.GachaPreview ?? []);
            }
            if (Changed("save_monster_book"))
            {
                DeleteTable("save_monster_book");
                WriteMonsterBook(connection, transaction, account, snapshot.MonsterBook);
            }
            if (Changed("save_guild"))
            {
                DeleteTable("save_guild");
                WriteGuild(connection, transaction, account, snapshot.Guild);
            }
            if (Changed("save_guild_build"))
            {
                DeleteTable("save_guild_build");
                WriteGuildBuilds(connection, transaction, account, snapshot.GuildBuilds);
            }
            if (Changed("save_guild_rank"))
            {
                DeleteTable("save_guild_rank");
                WriteGuildRanks(connection, transaction, account, snapshot.GuildRanks);
            }
            if (Changed("save_tower_team"))
            {
                DeleteTable("save_tower_team");
                WriteTowerRoles(connection, transaction, account, snapshot.TowerRoles);
            }
            if (Changed("save_tower_deploy"))
            {
                DeleteTable("save_tower_deploy");
                WriteTowerCoords(connection, transaction, account, snapshot.TowerCoords);
            }
            if (Changed("save_progressive"))
            {
                DeleteTable("save_progressive");
                WriteProgressives(connection, transaction, account, snapshot.Progressives);
            }
            CountsIf("save_mall_bought", "save_mall_bought", snapshot.MallBought);
            if (Changed("save_airship_gate"))
            {
                DeleteTable("save_airship_gate");
                WriteAirshipGates(connection, transaction, account, snapshot.AirshipGates);
            }
            if (Changed("save_airship_cabin"))
            {
                DeleteTable("save_airship_cabin");
                WriteAirshipCabins(connection, transaction, account, snapshot.AirshipCabins);
            }
            CountsIf("save_carnival_received", "save_carnival_received", snapshot.CarnivalReceived);
            CountsIf("save_carnival_counter", "save_carnival_counter", snapshot.CarnivalCounters);
            if (Changed("save_settled_trigger"))
            {
                DeleteTable("save_settled_trigger");
                WriteSettledTriggers(connection, transaction, account, snapshot.SettledTriggers);
            }
            if (Changed("save_tutorial"))
            {
                DeleteTable("save_tutorial");
                WriteSeenTutorials(connection, transaction, account, snapshot.SeenTutorials);
            }
            if (Changed("save_deployment"))
            {
                DeleteTable("save_deployment");
                WriteDeployments(connection, transaction, account, snapshot.Deployments);
            }
            if (Changed("save_team"))
            {
                DeleteTable("save_team");
                WriteTeams(connection, transaction, account, snapshot.Teams ?? []);
            }
            if (Changed("save_kizuna"))
            {
                DeleteTable("save_kizuna");
                WriteKizuna(connection, transaction, account, snapshot.Kizuna ?? []);
            }
            if (Changed("save_battle"))
                WriteBattle(connection, transaction, account, snapshot.BattleResume);

            transaction.Commit();
            _tableSignatures[account] = currentSigs;
        }
        finally
        {
            _gate.Release();
        }
    }

    private static Dictionary<string, string> BuildTableSignatures(PlayerProgressSnapshot snapshot)
    {
        static string Sig(object? value) => JsonSerializer.Serialize(value);
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["save_quest"] = Sig(snapshot.Quests),
            ["save_role"] = Sig(new object?[] { snapshot.OwnedRoles, snapshot.RoleDesigns, snapshot.RoleGrowth, snapshot.LockedRoles }),
            ["save_craft"] = Sig(snapshot.Crafts),
            ["save_attr_bonus"] = Sig(snapshot.AttrBonuses),
            ["save_star_plate"] = Sig(snapshot.StarPlates),
            ["save_star_stone"] = Sig(snapshot.StarStones),
            ["save_quest_kill"] = Sig(snapshot.QuestKills),
            ["save_item"] = Sig(snapshot.Items),
            ["save_storage_item"] = Sig(snapshot.StorageItems ?? []),
            ["save_currency"] = Sig(snapshot.ExtraCurrencies),
            ["save_training_entrance"] = Sig(snapshot.TrainingEntrance),
            ["save_training_day_entrance"] = Sig(snapshot.TrainingEntranceDay ?? []),
            ["save_training_reward"] = Sig(snapshot.TrainingReward),
            ["save_login_bonus"] = Sig(snapshot.LoginBonuses),
            ["save_mail"] = Sig(snapshot.Mails),
            ["save_orbment"] = Sig(snapshot.Orbments),
            ["save_innate_equipment"] = Sig(snapshot.InnateEquipment),
            ["save_worn_equipment"] = Sig(snapshot.WornEquipment),
            ["save_item_wear"] = Sig(snapshot.ItemWearCounts),
            ["save_item_enhancement"] = Sig(snapshot.ItemEnhancements),
            ["save_quartz"] = Sig(snapshot.QuartzCells),
            ["save_shop_sold"] = Sig(snapshot.ShopSold),
            ["save_free_ap"] = Sig(snapshot.FreeApReceived),
            ["save_achievement"] = Sig(snapshot.Achievements),
            ["save_achievement_claim"] = Sig(snapshot.AchievementClaims),
            ["save_notification"] = Sig(snapshot.Notifications),
            ["save_gacha_pull"] = Sig(snapshot.GachaPulls),
            ["save_gacha_role"] = Sig(snapshot.GachaHistory),
            ["save_gacha_ever"] = Sig(snapshot.GachaEver),
            ["save_gacha_progress"] = Sig(snapshot.GachaProgress ?? []),
            ["save_gacha_daily"] = Sig(snapshot.GachaDaily ?? []),
            ["save_gacha_perfect"] = Sig(snapshot.GachaPerfect ?? []),
            ["save_gacha_preview"] = Sig(snapshot.GachaPreview ?? []),
            ["save_monster_book"] = Sig(snapshot.MonsterBook),
            ["save_guild"] = Sig(snapshot.Guild),
            ["save_guild_build"] = Sig(snapshot.GuildBuilds),
            ["save_guild_rank"] = Sig(snapshot.GuildRanks),
            ["save_tower_team"] = Sig(snapshot.TowerRoles),
            ["save_tower_deploy"] = Sig(snapshot.TowerCoords),
            ["save_progressive"] = Sig(snapshot.Progressives),
            ["save_mall_bought"] = Sig(snapshot.MallBought),
            ["save_airship_gate"] = Sig(snapshot.AirshipGates),
            ["save_airship_cabin"] = Sig(snapshot.AirshipCabins),
            ["save_carnival_received"] = Sig(snapshot.CarnivalReceived),
            ["save_carnival_counter"] = Sig(snapshot.CarnivalCounters),
            ["save_settled_trigger"] = Sig(snapshot.SettledTriggers),
            ["save_tutorial"] = Sig(snapshot.SeenTutorials),
            ["save_deployment"] = Sig(snapshot.Deployments),
            ["save_team"] = Sig(snapshot.Teams ?? []),
            ["save_kizuna"] = Sig(snapshot.Kizuna ?? []),
            ["save_battle"] = Sig(snapshot.BattleResume),
        };
    }

    /// <summary>
    /// Battle-turn persistence: only the action-level resume row moves between turns, so write
    /// save_battle alone instead of rewriting the account's 40 tables. Returns false when the
    /// account has no save_player row yet (caller falls back to a full save).
    /// </summary>
    public async Task<bool> SaveBattleAsync(string account, BattleResumeState? battle, CancellationToken ct)
    {
        if (_path is null) return true;
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            using var connection = Open(_path);
            using var transaction = connection.BeginTransaction();
            using (var check = Command(connection, transaction, "SELECT 1 FROM save_player WHERE account = @account"))
            {
                AddWithValue(check, "@account", account);
                if (check.ExecuteScalar() is null) return false;
            }
            WriteBattle(connection, transaction, account, battle);
            transaction.Commit();
            var sigs = _tableSignatures.GetOrAdd(account, _ => new Dictionary<string, string>(StringComparer.Ordinal));
            lock (sigs) sigs["save_battle"] = JsonSerializer.Serialize(battle);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    private DbConnection Open(string target)
    {
        if (_postgres)
        {
            var pg = new NpgsqlConnection(target);
            pg.Open();
            return pg;
        }

        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = target,
            Mode = SqliteOpenMode.ReadWriteCreate,
        }.ToString());
        connection.Open();
        // Foreign keys are per-connection in SQLite, and busy_timeout is what keeps a second server
        // process pointed at the same file from failing outright.
        Execute(connection, null, "PRAGMA foreign_keys = ON; PRAGMA journal_mode = WAL; PRAGMA busy_timeout = 5000;");
        return connection;
    }

    private void EnsureSchema(DbConnection connection)
    {
        Execute(connection, null, $"""
            CREATE TABLE IF NOT EXISTS save_player (
                account TEXT PRIMARY KEY,
                action_ap INTEGER NOT NULL,
                cash INTEGER NOT NULL,
                mira INTEGER NOT NULL,
                player_level INTEGER NOT NULL,
                player_xp INTEGER NOT NULL,
                next_mail_uid BIGINT NOT NULL DEFAULT 1,
                role_max_number INTEGER NOT NULL DEFAULT {StarterData.RoleWarehouseNumber},
                role_additional_number INTEGER NOT NULL DEFAULT 0,
                combat_times INTEGER NOT NULL DEFAULT 0,
                combat_common INTEGER NOT NULL DEFAULT 0,
                combat_victories INTEGER NOT NULL DEFAULT 0,
                combat_sbreaks INTEGER NOT NULL DEFAULT 0,
                tower_keys INTEGER NOT NULL DEFAULT 0,
                tower_key_stamp INTEGER NOT NULL DEFAULT 0,
                airship_rank INTEGER NOT NULL DEFAULT 0,
                carnival_start_time INTEGER NOT NULL DEFAULT 0,
                challenge_high_score INTEGER NOT NULL DEFAULT 0,
                challenge_total_damage INTEGER NOT NULL DEFAULT 0,
                challenge_rewards_got INTEGER NOT NULL DEFAULT 0,
                challenge_battles_left INTEGER NOT NULL DEFAULT 0,
                challenge_day TEXT NOT NULL DEFAULT '',
                challenge_paid_count INTEGER NOT NULL DEFAULT 0,
                challenge_guild_total INTEGER NOT NULL DEFAULT 0,
                challenge_claimed_world_lower INTEGER NOT NULL DEFAULT 0,
                challenge_claimed_guild_lower INTEGER NOT NULL DEFAULT 0,
                action_ap_stamp INTEGER NOT NULL DEFAULT 0,
                player_name TEXT NOT NULL DEFAULT '',
                name_change_count INTEGER NOT NULL DEFAULT 0,
                city_id INTEGER NOT NULL DEFAULT 101,
                map_id INTEGER NOT NULL DEFAULT 101,
                daily_quest_cycle TEXT NOT NULL DEFAULT '',
                training_entrance_cycle TEXT NOT NULL DEFAULT '',
                visited_cities TEXT NOT NULL DEFAULT '[101]',
                visited_maps TEXT NOT NULL DEFAULT '[101]',
                market TEXT NOT NULL DEFAULT '',
                daily_achievement TEXT NOT NULL DEFAULT '',
                backpack_buys INTEGER NOT NULL DEFAULT 0,
                storage_buys INTEGER NOT NULL DEFAULT 0,
                team_select INTEGER NOT NULL DEFAULT 1,
                arena TEXT NOT NULL DEFAULT '',
                ap_buy TEXT NOT NULL DEFAULT '',
                dungeon TEXT NOT NULL DEFAULT '',
                updated_at BIGINT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS save_quest (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                status INTEGER NOT NULL,
                completed_step INTEGER NOT NULL,
                pending_step INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            CREATE TABLE IF NOT EXISTS save_quest_kill (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                quest_id INTEGER NOT NULL,
                mob_id INTEGER NOT NULL,
                count INTEGER NOT NULL,
                PRIMARY KEY (account, quest_id, mob_id)
            );
            CREATE TABLE IF NOT EXISTS save_role (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                design_id INTEGER NOT NULL DEFAULT 0,
                level INTEGER NOT NULL DEFAULT 0,
                xp INTEGER NOT NULL DEFAULT 0,
                locked INTEGER NOT NULL DEFAULT 0,
                avatar_json TEXT NOT NULL DEFAULT '',
                PRIMARY KEY (account, id)
            );
            CREATE TABLE IF NOT EXISTS save_star_stone (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                sid INTEGER NOT NULL,
                item_id INTEGER NOT NULL,
                design_id INTEGER NOT NULL,
                bag INTEGER NOT NULL,
                level INTEGER NOT NULL DEFAULT 1,
                xp INTEGER NOT NULL DEFAULT 0,
                inserted_role INTEGER NOT NULL DEFAULT 0,
                attrs TEXT NOT NULL DEFAULT '',
                PRIMARY KEY (account, sid)
            );
            CREATE TABLE IF NOT EXISTS save_star_plate (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                role_group INTEGER NOT NULL,
                choose_slot INTEGER NOT NULL DEFAULT 0,
                PRIMARY KEY (account, role_id)
            );
            CREATE TABLE IF NOT EXISTS save_star_plate_socket (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                socket INTEGER NOT NULL,
                stone_sid INTEGER NOT NULL,
                PRIMARY KEY (account, role_id, socket)
            );
            CREATE TABLE IF NOT EXISTS save_star_plate_slot (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                slot_group INTEGER NOT NULL,
                PRIMARY KEY (account, role_id, slot_group)
            );
            CREATE TABLE IF NOT EXISTS save_craft (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                craft_group INTEGER NOT NULL,
                skill_id INTEGER NOT NULL,
                PRIMARY KEY (account, craft_group, skill_id)
            );
            CREATE TABLE IF NOT EXISTS save_attr_bonus (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                attr_id INTEGER NOT NULL,
                point INTEGER NOT NULL DEFAULT 0,
                PRIMARY KEY (account, role_id, attr_id)
            );
            CREATE TABLE IF NOT EXISTS save_item (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            CREATE TABLE IF NOT EXISTS save_storage_item (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            CREATE TABLE IF NOT EXISTS save_currency (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            CREATE TABLE IF NOT EXISTS save_training_entrance (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            CREATE TABLE IF NOT EXISTS save_training_reward (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- Today's entries per stage; save_training_entrance above stays the lifetime ledger.
            CREATE TABLE IF NOT EXISTS save_training_day_entrance (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            CREATE TABLE IF NOT EXISTS save_login_bonus (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                group_id INTEGER NOT NULL,
                days_claimed INTEGER NOT NULL,
                last_claim_date TEXT,
                PRIMARY KEY (account, group_id)
            );
            -- GiftBoxId is what the receive path pays; Read means the attachment was taken, not opened.
            CREATE TABLE IF NOT EXISTS save_mail (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                uid TEXT NOT NULL,
                mail_id INTEGER NOT NULL,
                gift_box_id INTEGER NOT NULL,
                timestamp BIGINT NOT NULL,
                is_read INTEGER NOT NULL,
                PRIMARY KEY (account, uid)
            );
            CREATE TABLE IF NOT EXISTS save_orbment (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                layout_id INTEGER NOT NULL,
                master_sid INTEGER NOT NULL,
                PRIMARY KEY (account, role_id)
            );
            -- Keyed by account rather than by save_orbment so that the whole-aggregate replace can
            -- delete its child tables in any order.
            CREATE TABLE IF NOT EXISTS save_orbment_socket (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                socket INTEGER NOT NULL,
                slot_rank INTEGER NOT NULL,
                sid INTEGER NOT NULL,
                PRIMARY KEY (account, role_id, socket)
            );
            CREATE TABLE IF NOT EXISTS save_quartz (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                sid INTEGER NOT NULL,
                item_id INTEGER NOT NULL,
                bag INTEGER NOT NULL,
                PRIMARY KEY (account, sid)
            );
            -- The innate weapon/armor pair: EquipmentType 0 and 1 with their +N levels.
            CREATE TABLE IF NOT EXISTS save_innate_equipment (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                type INTEGER NOT NULL,
                equipment_id INTEGER NOT NULL,
                level INTEGER NOT NULL,
                PRIMARY KEY (account, role_id, type)
            );
            -- The four worn slots. The wear count and 工房 xp belong to the worn instance.
            CREATE TABLE IF NOT EXISTS save_worn_equipment (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                slot INTEGER NOT NULL,
                item_id INTEGER NOT NULL,
                uid TEXT NOT NULL,
                level INTEGER NOT NULL,
                xp INTEGER NOT NULL DEFAULT 0,
                equipped_times INTEGER NOT NULL,
                PRIMARY KEY (account, role_id, slot)
            );
            -- Remaining free wears of an enhanced item sitting in the bag, keyed by item id.
            CREATE TABLE IF NOT EXISTS save_item_wear (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                item_id INTEGER NOT NULL,
                equipped_times INTEGER NOT NULL,
                PRIMARY KEY (account, item_id)
            );
            -- The 工房 level/experience a bag identity hands to its next wear, keyed by item id.
            CREATE TABLE IF NOT EXISTS save_item_enhancement (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                item_id INTEGER NOT NULL,
                level INTEGER NOT NULL,
                xp INTEGER NOT NULL,
                PRIMARY KEY (account, item_id)
            );
            -- Sold quantity of limited shop products, keyed by the design product row id.
            CREATE TABLE IF NOT EXISTS save_shop_sold (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- Purchases of each 商城 goods row, keyed by the design mall row id. The count is what the
            -- sync frame states back as buy_times, so a row with no row here has been bought zero times.
            CREATE TABLE IF NOT EXISTS save_mall_bought (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- Last free-AP claim per limited_reward row, as epoch seconds.
            CREATE TABLE IF NOT EXISTS save_free_ap (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- Achievement unlock and reward-claim times, both as epoch seconds.
            CREATE TABLE IF NOT EXISTS save_achievement (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            CREATE TABLE IF NOT EXISTS save_achievement_claim (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- The notifier queue. time is the wire's sort key; is_read drops the unread dot.
            CREATE TABLE IF NOT EXISTS save_notification (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                time INTEGER NOT NULL,
                is_read INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- The recruitment ledger. box_limited is how many pulls a bagged box still owes before
            -- its pity claim opens, so it has to survive a restart or a second bag empties.
            CREATE TABLE IF NOT EXISTS save_gacha_pull (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- Copies of one role one box has handed out: the no-replacement limit of a bagged pool.
            CREATE TABLE IF NOT EXISTS save_gacha_role (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                box_id INTEGER NOT NULL,
                role_id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, box_id, role_id)
            );
            -- Every role id ever drawn, which is what the 图鉴 reads for its recruitment count.
            CREATE TABLE IF NOT EXISTS save_gacha_ever (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- The next single-pull number of a progress-price ladder (box id -> times). It is the
            -- server's charge counter and the number cmd 17 prints; a restart must not reset it.
            CREATE TABLE IF NOT EXISTS save_gacha_progress (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- The Beijing day (yyyyMMdd) of the last daily half-price pull per box. A different day
            -- is the reset, exactly as the client's own clock does it.
            CREATE TABLE IF NOT EXISTS save_gacha_daily (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- Perfect-recruitment boxes whose ten-pull has been bought. One row means the box is
            -- spent and must not be offered again, including after a relogin.
            CREATE TABLE IF NOT EXISTS save_gacha_perfect (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- The last unbought perfect-recruitment preview per box: ten ordered role ids the
            -- client shows again on every page entry until reroll or purchase.
            CREATE TABLE IF NOT EXISTS save_gacha_preview (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                box_id INTEGER NOT NULL,
                pos INTEGER NOT NULL,
                role_id INTEGER NOT NULL,
                PRIMARY KEY (account, box_id, pos)
            );
            -- The 图鉴's 已遇表: one row per mob role id the account has stood across. Keyed by the id the
            -- board's mob_ids used, because that is the id the journal resolves a page with.
            CREATE TABLE IF NOT EXISTS save_monster_book (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                mob_id INTEGER NOT NULL,
                meet INTEGER NOT NULL,
                watched INTEGER NOT NULL DEFAULT 0,
                PRIMARY KEY (account, mob_id)
            );
            -- The account's own guild, or no row at all. donation_date is the local day the quota below
            -- is measured against, the same way the sign-in stores its last claim date.
            CREATE TABLE IF NOT EXISTS save_guild (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                uid TEXT NOT NULL,
                name TEXT NOT NULL,
                ad_text TEXT NOT NULL,
                qq TEXT NOT NULL,
                comment TEXT NOT NULL,
                area INTEGER NOT NULL,
                edit_time INTEGER NOT NULL,
                update_time INTEGER NOT NULL,
                donation_date TEXT NOT NULL,
                donations_used INTEGER NOT NULL,
                PRIMARY KEY (account)
            );
            -- One row per facility, both ladders in one table: type is the client's BuildType, 0 for the
            -- 车间 and 1..3 for the three 装备 tabs, so a reload knows which GuildInfo dictionary to
            -- refill. is_active is only ever set on a 车间 row.
            CREATE TABLE IF NOT EXISTS save_guild_build (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                group_id INTEGER NOT NULL,
                type INTEGER NOT NULL,
                level INTEGER NOT NULL,
                xp INTEGER NOT NULL,
                is_active INTEGER NOT NULL,
                PRIMARY KEY (account, group_id)
            );
            -- The six custom rank titles. These are strings rather than text ids because the wire
            -- carries them: the client indexes rank_label directly for every member row.
            CREATE TABLE IF NOT EXISTS save_guild_rank (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                rank_id INTEGER NOT NULL,
                label TEXT NOT NULL,
                PRIMARY KEY (account, rank_id)
            );
            -- One filled slot of the tower's board. Slot is the index in the uid list the client pops
            -- whole -- the front four fight and the rest is their reserve -- so an empty slot is the
            -- absence of a row rather than a row holding nothing.
            CREATE TABLE IF NOT EXISTS save_tower_team (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                group_id INTEGER NOT NULL,
                slot INTEGER NOT NULL,
                uid TEXT NOT NULL,
                PRIMARY KEY (account, group_id, slot)
            );
            -- The deployment row, one number per entry: four interleaved x,y pairs. It is its own table
            -- because the board has eight uid slots against four of these positions, so the two lists
            -- cannot share one index.
            CREATE TABLE IF NOT EXISTS save_tower_deploy (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                group_id INTEGER NOT NULL,
                pos INTEGER NOT NULL,
                value INTEGER NOT NULL,
                PRIMARY KEY (account, group_id, pos)
            );
            -- The purchase ladder the tower prices its keys against: how far along it is, and when the
            -- last step was taken, which is the second number the wire carries.
            CREATE TABLE IF NOT EXISTS save_progressive (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                count INTEGER NOT NULL,
                last_update INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- The 飞艇 gates the account has bought open. A prefix of the ladder is the only shape the
            -- client's GetUnlookGabinGateCount+1 request can produce, so a row is the whole fact.
            CREATE TABLE IF NOT EXISTS save_airship_gate (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                slot INTEGER NOT NULL,
                PRIMARY KEY (account, slot)
            );
            -- One owned cabin, wherever it sits. stored is which of the client's two maps the slot is
            -- keyed in: 0 the ship's gate slot, 1 the hold. expire_stamp is epoch seconds, 0 untimed.
            CREATE TABLE IF NOT EXISTS save_airship_cabin (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                slot INTEGER NOT NULL,
                stored INTEGER NOT NULL,
                cabin_id INTEGER NOT NULL,
                level INTEGER NOT NULL,
                expire_stamp INTEGER NOT NULL,
                crew_json TEXT NOT NULL DEFAULT '',
                tech_json TEXT NOT NULL DEFAULT '',
                produce_json TEXT NOT NULL DEFAULT '',
                expedition_json TEXT NOT NULL DEFAULT '',
                PRIMARY KEY (account, stored, slot)
            );
            -- The 嘉年华 rows already claimed, request ids and day ids in one table; the client only
            -- asks whether a key exists, so the value is always 1.
            CREATE TABLE IF NOT EXISTS save_carnival_received (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- Cumulative carnival action counts, keyed by CarnivalTables.Counter.
            CREATE TABLE IF NOT EXISTS save_carnival_counter (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                amount INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- Linked trigger rows whose effects landed. A link is server-fired and carries no quest
            -- action, so without this row a re-request would pay its giftbox again.
            CREATE TABLE IF NOT EXISTS save_settled_trigger (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- 说明书 pages already shown, keyed the way the client keys its own dictionary. The client
            -- keeps that dictionary only in memory (the general sync is the only writer), and the 272
            -- it sends on a panel open does not record anything on its side, so a page the server
            -- does not remember is a page every visit replays.
            CREATE TABLE IF NOT EXISTS save_tutorial (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                id INTEGER NOT NULL,
                PRIMARY KEY (account, id)
            );
            -- The 阵形编成 rows: one number per slot of one team board's eight-int 布阵 row (four
            -- interleaved x,y pairs), the same shape the tower's board keeps. A (team, pos) that was
            -- never saved is absent and reads as the client's default row.
            CREATE TABLE IF NOT EXISTS save_deployment (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                team INTEGER NOT NULL,
                pos INTEGER NOT NULL,
                value INTEGER NOT NULL,
                PRIMARY KEY (account, team, pos)
            );
            -- The five 编成 team boards: one slot of one board's starter (row 0) or 辅佐 support
            -- (row 1) row, pid 0 for an empty slot. Teams absent from this table have never been
            -- saved (team 1 reads as the story cast, teams 2..5 as empty boards).
            CREATE TABLE IF NOT EXISTS save_team (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                team INTEGER NOT NULL,
                row INTEGER NOT NULL,
                pos INTEGER NOT NULL,
                pid INTEGER NOT NULL,
                PRIMARY KEY (account, team, row, pos)
            );
            -- 辅佐编成: one 辅佐官 slot of one leader. Pos preserves the client's member order so
            -- the score and group-id lists line up across a restart.
            CREATE TABLE IF NOT EXISTS save_kizuna (
                account TEXT NOT NULL REFERENCES save_player(account) ON DELETE CASCADE,
                role_id INTEGER NOT NULL,
                pos INTEGER NOT NULL,
                member_id INTEGER NOT NULL,
                PRIMARY KEY (account, role_id, pos)
            );
            -- Deliberately no foreign key: a credential is stored at login, while save_player only
            -- appears once the account has actually changed something.
            CREATE TABLE IF NOT EXISTS save_credential (
                account TEXT PRIMARY KEY,
                salt TEXT NOT NULL,
                hash TEXT NOT NULL,
                set_at BIGINT NOT NULL
            );
            -- One in-progress fight per account. The payload is the BattleResumeState JSON (base
            -- payloads plus the BattleSnapshot); it is written in the same transaction as the bags
            -- and quests, so an action's item use and the state it moved can never disagree.
            CREATE TABLE IF NOT EXISTS save_battle (
                account TEXT PRIMARY KEY REFERENCES save_player(account) ON DELETE CASCADE,
                format INTEGER NOT NULL,
                payload TEXT NOT NULL,
                updated_at BIGINT NOT NULL
            );
            -- No foreign key to save_player either: a mark must outlive the save it captured, or a
            -- rollback could never recreate a row that was deleted after marking. payload is the
            -- whole PlayerProgressSnapshot as JSON; format gates shape changes.
            CREATE TABLE IF NOT EXISTS save_snapshot (
                id {SnapshotIdColumn},
                account TEXT NOT NULL,
                label TEXT NOT NULL,
                created_at BIGINT NOT NULL,
                format INTEGER NOT NULL,
                payload TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS save_snapshot_account ON save_snapshot(account, id DESC);
            """);
        // CREATE TABLE IF NOT EXISTS cannot widen an archive written by an older server, so the
        // version-4 worn table gains its xp column here. Defaults to 0, the pre-workshop value.
        if (!HasColumn(connection, "save_worn_equipment", "xp"))
            Execute(connection, null,
                "ALTER TABLE save_worn_equipment ADD COLUMN xp INTEGER NOT NULL DEFAULT 0;");
        // The version-6 mailbox counter. An older archive starts from 1, which no saved uid uses.
        if (!HasColumn(connection, "save_player", "next_mail_uid"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN next_mail_uid INTEGER NOT NULL DEFAULT 1;");
        // The version-11 level book. An older archive's rows gain 0/0, which reads as the copy each
        // character arrived as -- exactly what those accounts had, because nothing could train them.
        if (!HasColumn(connection, "save_role", "level"))
            Execute(connection, null,
                "ALTER TABLE save_role ADD COLUMN level INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_role", "xp"))
            Execute(connection, null,
                "ALTER TABLE save_role ADD COLUMN xp INTEGER NOT NULL DEFAULT 0;");
        // The version-15 lock. An older archive has never been asked to hold one -- every 561 it was
        // synced with said locked false -- so 0 is what those accounts actually had.
        if (!HasColumn(connection, "save_role", "locked"))
            Execute(connection, null,
                "ALTER TABLE save_role ADD COLUMN locked INTEGER NOT NULL DEFAULT 0;");
        // The version-27 design id. An older archive held one copy per design row, so the pid it
        // stored *is* the row; 0 means "same as id" and is read that way.
        if (!HasColumn(connection, "save_role", "design_id"))
            Execute(connection, null,
                "ALTER TABLE save_role ADD COLUMN design_id INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_role", "avatar_json"))
            Execute(connection, null,
                "ALTER TABLE save_role ADD COLUMN avatar_json TEXT NOT NULL DEFAULT '';");
        // The version-13 warehouse. An older archive never could buy a rung, so it comes back at the
        // number every fresh account is still synced with and no grant at all.
        if (!HasColumn(connection, "save_player", "role_max_number"))
            Execute(connection, null,
                $"ALTER TABLE save_player ADD COLUMN role_max_number INTEGER NOT NULL DEFAULT {StarterData.RoleWarehouseNumber};");
        if (!HasColumn(connection, "save_player", "role_additional_number"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN role_additional_number INTEGER NOT NULL DEFAULT 0;");
        // The version-14 battle counters. An older archive fought battles too, but nothing recorded how
        // many, and 0 is the honest reading of that: the count starts where the server has evidence.
        if (!HasColumn(connection, "save_player", "combat_times"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN combat_times INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "combat_victories"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN combat_victories INTEGER NOT NULL DEFAULT 0;");
        // The version-18 key pool. Zero is not what those accounts had -- it is the reading the server
        // arrives at the same way, because a stamp of 0 tells the loader to seed the pool from the
        // energy row's own default rather than trusting a number an older server never stored.
        if (!HasColumn(connection, "save_player", "tower_keys"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN tower_keys INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "tower_key_stamp"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN tower_key_stamp INTEGER NOT NULL DEFAULT 0;");
        // The version-20 ship rank. An older archive could never climb the ladder, so 0 is what those
        // accounts actually had -- the same rung a fresh account is synced with.
        if (!HasColumn(connection, "save_player", "airship_rank"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN airship_rank INTEGER NOT NULL DEFAULT 0;");
        // The version-21 carnival clock. An older archive never opened the panel, so 0 ("not started")
        // is the honest reading; the first Start after the upgrade stamps it.
        if (!HasColumn(connection, "save_player", "carnival_start_time"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN carnival_start_time INTEGER NOT NULL DEFAULT 0;");
        // The version-22 challenge ledger. An older archive never opened the panel, so it had no
        // damage and no attempt record; the empty day makes the first sync seed today's allowance.
        if (!HasColumn(connection, "save_player", "challenge_high_score"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_high_score INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "challenge_total_damage"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_total_damage INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "challenge_rewards_got"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_rewards_got INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "challenge_battles_left"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_battles_left INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "challenge_day"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_day TEXT NOT NULL DEFAULT '';");
        // The version-44 challenge daily ledger. An older archive never bought a paid attempt, had
        // no guild damage and had claimed no reward tier today, so the zero quartet is honest.
        if (!HasColumn(connection, "save_player", "challenge_paid_count"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_paid_count INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "challenge_guild_total"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_guild_total INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "challenge_claimed_world_lower"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_claimed_world_lower INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "challenge_claimed_guild_lower"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN challenge_claimed_guild_lower INTEGER NOT NULL DEFAULT 0;");
        // The version-23 accrual stamp. Zero is the honest reading of an older archive: the pool
        // starts its countdown at the first load instead of claiming time nobody measured.
        if (!HasColumn(connection, "save_player", "action_ap_stamp"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN action_ap_stamp INTEGER NOT NULL DEFAULT 0;");
        // The version-25 name. An older archive never had the naming beat answered, so the empty
        // name and a zero change count are what those accounts actually held: the profile still
        // offers the one rename.
        if (!HasColumn(connection, "save_player", "player_name"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN player_name TEXT NOT NULL DEFAULT '';");
        if (!HasColumn(connection, "save_player", "name_change_count"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN name_change_count INTEGER NOT NULL DEFAULT 0;");
        // The version-30 戦闘手帳 counters. An older archive's battles were never split into
        // 累積/一般/S-Break by this code, so zero is the honest reading there.
        if (!HasColumn(connection, "save_player", "combat_common"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN combat_common INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "combat_sbreaks"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN combat_sbreaks INTEGER NOT NULL DEFAULT 0;");
        // The version-31 city/map pair. An older archive never persisted where the story left the
        // player, so the prologue's Crossbell pair is the honest default; the next SwitchCity writes
        // the real one.
        if (!HasColumn(connection, "save_player", "city_id"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN city_id INTEGER NOT NULL DEFAULT 101;");
        if (!HasColumn(connection, "save_player", "map_id"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN map_id INTEGER NOT NULL DEFAULT 101;");
        // The version-32 daily cycle. An older archive never had daily records, and an empty key
        // makes the first login seed it rather than reset a ledger it never kept.
        if (!HasColumn(connection, "save_player", "daily_quest_cycle"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN daily_quest_cycle TEXT NOT NULL DEFAULT '';");
        // The 每日次数 boundary: an archive written before the day ledger existed has no key, so the
        // first login opens today's cycle instead of clearing a ledger it never kept.
        if (!HasColumn(connection, "save_player", "training_entrance_cycle"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN training_entrance_cycle TEXT NOT NULL DEFAULT '';");
        // The version-33 location ledger. An older archive never persisted the cities/maps the
        // account had unlocked, so the prologue pair is the honest default; the next SwitchCity
        // adds the current one, and from then on the ledger survives restarts (bug: daily quests
        // in 柏斯/格兰赛尔 vanished after a restart because city_list fell back to {101}).
        if (!HasColumn(connection, "save_player", "visited_cities"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN visited_cities TEXT NOT NULL DEFAULT '[101]';");
        if (!HasColumn(connection, "save_player", "visited_maps"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN visited_maps TEXT NOT NULL DEFAULT '[101]';");
        // The version-34 特售商店 shelf. An older archive never opened the market; empty makes the
        // first sync seed the CN13 roll instead of restoring a stock that account never saw.
        if (!HasColumn(connection, "save_player", "market"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN market TEXT NOT NULL DEFAULT '';");
        // The version-42 paid capacity ladders. An older archive bought neither expansion, which is
        // the zero pair the client's buyCapacityLimit/buyCapacity slots read.
        if (!HasColumn(connection, "save_player", "backpack_buys"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN backpack_buys INTEGER NOT NULL DEFAULT 0;");
        if (!HasColumn(connection, "save_player", "storage_buys"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN storage_buys INTEGER NOT NULL DEFAULT 0;");
        // The version-35 每日成就 window. An older archive never carried the 06:00 baselines; empty
        // makes the next login seed today's window from the state the account actually had.
        if (!HasColumn(connection, "save_player", "daily_achievement"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN daily_achievement TEXT NOT NULL DEFAULT '';");
        // The version-36 cabin crew/tech sets. Older cabins have neither, which is exactly the
        // empty map the client already rendered for them.
        if (!HasColumn(connection, "save_airship_cabin", "crew_json"))
            Execute(connection, null,
                "ALTER TABLE save_airship_cabin ADD COLUMN crew_json TEXT NOT NULL DEFAULT '';");
        if (!HasColumn(connection, "save_airship_cabin", "tech_json"))
            Execute(connection, null,
                "ALTER TABLE save_airship_cabin ADD COLUMN tech_json TEXT NOT NULL DEFAULT '';");
        // The version-37 produce lines. An older cabin had no batch running, which is the empty list.
        if (!HasColumn(connection, "save_airship_cabin", "produce_json"))
            Execute(connection, null,
                "ALTER TABLE save_airship_cabin ADD COLUMN produce_json TEXT NOT NULL DEFAULT '';");
        // The version-38 expedition dispatch. An older cabin's crew was not out on one.
        if (!HasColumn(connection, "save_airship_cabin", "expedition_json"))
            Execute(connection, null,
                "ALTER TABLE save_airship_cabin ADD COLUMN expedition_json TEXT NOT NULL DEFAULT '';");
        // The version-30 観察 flag: the analyze skill writes it, and the battle watch panel gates its
        // 属性/状態変化/ドロップ cards on it.
        if (!HasColumn(connection, "save_monster_book", "watched"))
            Execute(connection, null,
                "ALTER TABLE save_monster_book ADD COLUMN watched INTEGER NOT NULL DEFAULT 0;");
        // The version-47 active team board. An older archive never had team 2..5, so board 1 is
        // what every earlier sync handed the client's PlayerRole.TeamSelect.
        if (!HasColumn(connection, "save_player", "team_select"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN team_select INTEGER NOT NULL DEFAULT 1;");
        // The version-48 武斗大会 ledger. An older archive never entered a season.
        if (!HasColumn(connection, "save_player", "arena"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN arena TEXT NOT NULL DEFAULT '';");
        // The version-49 行动力购买 ledger. An older archive never bought AP with 游击士币.
        if (!HasColumn(connection, "save_player", "ap_buy"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN ap_buy TEXT NOT NULL DEFAULT '';");
        // The version-50 地城探索 ledger. An older archive never entered a dungeon section.
        if (!HasColumn(connection, "save_player", "dungeon"))
            Execute(connection, null,
                "ALTER TABLE save_player ADD COLUMN dungeon TEXT NOT NULL DEFAULT '';");
        if (_postgres)
        {
            Execute(connection, null, """
                CREATE TABLE IF NOT EXISTS save_schema_version (
                    id INTEGER PRIMARY KEY,
                    version INTEGER NOT NULL
                );
                """);
            Execute(connection, null,
                $"INSERT INTO save_schema_version (id, version) VALUES (1, {SchemaVersion}) " +
                "ON CONFLICT(id) DO UPDATE SET version = excluded.version;");
        }
        else
        {
            Execute(connection, null, $"PRAGMA user_version = {SchemaVersion};");
        }
    }

    private bool HasColumn(DbConnection connection, string table, string column)
    {
        if (_postgres)
        {
            using var command = Command(connection, null, """
                SELECT 1 FROM information_schema.columns
                WHERE table_schema = current_schema() AND table_name = @table AND column_name = @column
                """);
            AddWithValue(command, "@table", table);
            AddWithValue(command, "@column", column);
            return command.ExecuteScalar() != null;
        }

        using var sqlite = Command(connection, null, $"PRAGMA table_info({table})");
        using var reader = sqlite.ExecuteReader();
        while (reader.Read())
            if (reader.GetString(1) == column) return true;
        return false;
    }

    private static List<PlayerProgressSnapshot.QuestRow> ReadQuests(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.QuestRow>();
        using var select = Command(connection, transaction,
            "SELECT id, status, completed_step, pending_step FROM save_quest WHERE account = @account ORDER BY id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.QuestRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3)));
        return rows;
    }

    /// <summary>The kill ledger of each quest's live pending step.</summary>
    private static List<PlayerProgressSnapshot.QuestKillRow> ReadQuestKills(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.QuestKillRow>();
        using var select = Command(connection, transaction, """
            SELECT quest_id, mob_id, count FROM save_quest_kill
            WHERE account = @account ORDER BY quest_id, mob_id
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.QuestKillRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    /// <summary>
    /// The roster with how far each character has been trained and whether the player locked it. One row
    /// per owned character, so the account's roster, its level book and its locks can never disagree
    /// about who is owned.
    /// </summary>
    private static List<RoleRow> ReadRoles(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<RoleRow>();
        using var select = Command(connection, transaction,
            "SELECT id, design_id, level, xp, locked, avatar_json FROM save_role WHERE account = @account ORDER BY id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var roleId = reader.GetInt32(0);
            // 0 is the pre-version-27 row, when a pid was always its own design id.
            var design = reader.GetInt32(1);
            rows.Add(new RoleRow(
                roleId, design == 0 ? roleId : design,
                reader.GetInt32(2), reader.GetInt32(3), reader.GetInt32(4) != 0,
                ReadAvatarMap(reader.GetString(5))));
        }
        return rows;
    }

    /// <summary>A malformed avatar cell reads as no extra appearances, never as a failed login.</summary>
    private static Dictionary<int, int> ReadAvatarMap(string json)
    {
        if (string.IsNullOrEmpty(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>One save_role row, read before it is split into the level book and the lock set.</summary>
    private sealed record RoleRow(
        int RoleId, int Design, int Level, int Xp, bool Locked, Dictionary<int, int> Avatars);

    private static List<PlayerProgressSnapshot.CountRow> ReadCounts(
        DbConnection connection, DbTransaction transaction, string table, string account)
    {
        var rows = new List<PlayerProgressSnapshot.CountRow>();
        using var select = Command(connection, transaction,
            $"SELECT id, amount FROM {table} WHERE account = @account ORDER BY id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read()) rows.Add(new PlayerProgressSnapshot.CountRow(reader.GetInt32(0), reader.GetInt32(1)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.OrbmentRow> ReadOrbments(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var byRole = new Dictionary<int, PlayerProgressSnapshot.OrbmentRow>();
        var order = new List<int>();
        using (var select = Command(connection, transaction,
                   "SELECT role_id, layout_id, master_sid FROM save_orbment WHERE account = @account ORDER BY role_id"))
        {
            AddWithValue(select, "@account", account);
            using var reader = select.ExecuteReader();
            while (reader.Read())
            {
                var roleId = reader.GetInt32(0);
                byRole[roleId] = new PlayerProgressSnapshot.OrbmentRow(
                    roleId, reader.GetInt32(1), reader.GetInt32(2), []);
                order.Add(roleId);
            }
        }

        var sockets = new Dictionary<int, List<PlayerProgressSnapshot.SocketRow>>();
        using (var select = Command(connection, transaction, """
               SELECT role_id, socket, slot_rank, sid FROM save_orbment_socket
               WHERE account = @account ORDER BY role_id, socket
               """))
        {
            AddWithValue(select, "@account", account);
            using var reader = select.ExecuteReader();
            while (reader.Read())
            {
                var roleId = reader.GetInt32(0);
                if (!sockets.TryGetValue(roleId, out var rows))
                    sockets[roleId] = rows = [];
                rows.Add(new PlayerProgressSnapshot.SocketRow(
                    reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3)));
            }
        }

        return order.Select(roleId => byRole[roleId] with { Sockets = sockets.GetValueOrDefault(roleId, []) })
            .ToList();
    }

    private static List<PlayerProgressSnapshot.QuartzRow> ReadQuartzCells(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.QuartzRow>();
        using var select = Command(connection, transaction,
            "SELECT sid, item_id, bag FROM save_quartz WHERE account = @account ORDER BY sid");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.QuartzRow(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.InnateEquipmentRow> ReadInnateEquipment(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.InnateEquipmentRow>();
        using var select = Command(connection, transaction,
            "SELECT role_id, type, equipment_id, level FROM save_innate_equipment WHERE account = @account ORDER BY role_id, type");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.InnateEquipmentRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.WornEquipmentRow> ReadWornEquipment(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.WornEquipmentRow>();
        using var select = Command(connection, transaction, """
            SELECT role_id, slot, item_id, uid, level, xp, equipped_times FROM save_worn_equipment
            WHERE account = @account ORDER BY role_id, slot
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.WornEquipmentRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2),
                reader.GetString(3), reader.GetInt32(4), reader.GetInt32(5), reader.GetInt32(6)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.ItemEnhancementRow> ReadItemEnhancements(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.ItemEnhancementRow>();
        using var select = Command(connection, transaction,
            "SELECT item_id, level, xp FROM save_item_enhancement WHERE account = @account ORDER BY item_id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.ItemEnhancementRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.ItemWearRow> ReadItemWear(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.ItemWearRow>();
        using var select = Command(connection, transaction,
            "SELECT item_id, equipped_times FROM save_item_wear WHERE account = @account ORDER BY item_id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.ItemWearRow(reader.GetInt32(0), reader.GetInt32(1)));
        return rows;
    }

    /// <summary>
    /// The copies each box handed out, ordered so the fingerprint of a reloaded account matches the
    /// one that was saved.
    /// </summary>
    private static List<PlayerProgressSnapshot.GachaRoleRow> ReadGachaRoles(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.GachaRoleRow>();
        using var select = Command(connection, transaction, """
            SELECT box_id, role_id, amount FROM save_gacha_role
            WHERE account = @account ORDER BY box_id, role_id
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.GachaRoleRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static List<int> ReadGachaEver(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var ids = new List<int>();
        using var select = Command(connection, transaction,
            "SELECT id FROM save_gacha_ever WHERE account = @account ORDER BY id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read()) ids.Add(reader.GetInt32(0));
        return ids;
    }

    private static List<int> ReadGachaPerfect(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var ids = new List<int>();
        using var select = Command(connection, transaction,
            "SELECT id FROM save_gacha_perfect WHERE account = @account ORDER BY id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read()) ids.Add(reader.GetInt32(0));
        return ids;
    }

    private static List<PlayerProgressSnapshot.GachaPreviewRow> ReadGachaPreview(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.GachaPreviewRow>();
        using var select = Command(connection, transaction,
            "SELECT box_id, pos, role_id FROM save_gacha_preview WHERE account = @account ORDER BY box_id, pos");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.GachaPreviewRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static List<int> ReadSettledTriggers(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var ids = new List<int>();
        using var select = Command(connection, transaction,
            "SELECT id FROM save_settled_trigger WHERE account = @account ORDER BY id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read()) ids.Add(reader.GetInt32(0));
        return ids;
    }

    private static List<int> ReadSeenTutorials(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var ids = new List<int>();
        using var select = Command(connection, transaction,
            "SELECT id FROM save_tutorial WHERE account = @account ORDER BY id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read()) ids.Add(reader.GetInt32(0));
        return ids;
    }

    private static List<PlayerProgressSnapshot.DeploymentRow> ReadDeployments(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.DeploymentRow>();
        using var select = Command(connection, transaction,
            "SELECT team, pos, value FROM save_deployment WHERE account = @account ORDER BY team, pos");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.TeamSlotRow> ReadTeams(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.TeamSlotRow>();
        using var select = Command(connection, transaction,
            "SELECT team, row, pos, pid FROM save_team WHERE account = @account ORDER BY team, row, pos");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.KizunaRow> ReadKizuna(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.KizunaRow>();
        using var select = Command(connection, transaction,
            "SELECT role_id, pos, member_id FROM save_kizuna WHERE account = @account ORDER BY role_id, pos");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.NotificationRow> ReadNotifications(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.NotificationRow>();
        using var select = Command(connection, transaction,
            "SELECT id, time, is_read FROM save_notification WHERE account = @account ORDER BY id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.NotificationRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2) != 0));
        return rows;
    }

    /// <summary>The 图鉴's 已遇表, one row per mob role id the account has stood across.</summary>
    private static List<PlayerProgressSnapshot.MonsterRow> ReadMonsterBook(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.MonsterRow>();
        using var select = Command(connection, transaction, """
            SELECT mob_id, meet, watched FROM save_monster_book
            WHERE account = @account ORDER BY mob_id
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.MonsterRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2) != 0));
        return rows;
    }

    /// <summary>The account's guild header, or null when the row is missing -- which means no guild.</summary>
    private static PlayerProgressSnapshot.GuildRow? ReadGuild(
        DbConnection connection, DbTransaction transaction, string account)
    {
        using var select = Command(connection, transaction, """
            SELECT uid, name, ad_text, qq, comment, area, edit_time, update_time,
                   donation_date, donations_used
            FROM save_guild WHERE account = @account
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        return reader.Read()
            ? new PlayerProgressSnapshot.GuildRow(
                reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                reader.GetString(4), reader.GetInt32(5), reader.GetInt32(6), reader.GetInt32(7),
                reader.GetString(8), reader.GetInt32(9))
            : null;
    }

    private static List<PlayerProgressSnapshot.GuildBuildRow> ReadGuildBuilds(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.GuildBuildRow>();
        using var select = Command(connection, transaction, """
            SELECT group_id, type, level, xp, is_active FROM save_guild_build
            WHERE account = @account ORDER BY type, group_id
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.GuildBuildRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3),
                reader.GetInt32(4) != 0));
        return rows;
    }

    private static List<PlayerProgressSnapshot.GuildRankRow> ReadGuildRanks(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.GuildRankRow>();
        using var select = Command(connection, transaction,
            "SELECT rank_id, label FROM save_guild_rank WHERE account = @account ORDER BY rank_id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.GuildRankRow(reader.GetInt32(0), reader.GetString(1)));
        return rows;
    }

    /// <summary>
    /// Every filled tower slot, ordered so a reload rebuilds the uid list the way the client sent it:
    /// the front four are the fighting row and the rest is the reserve behind them.
    /// </summary>
    private static List<PlayerProgressSnapshot.TowerSlotRow> ReadTowerSlots(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.TowerSlotRow>();
        using var select = Command(connection, transaction, """
            SELECT group_id, slot, uid FROM save_tower_team WHERE account = @account
            ORDER BY group_id, slot
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.TowerSlotRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.TowerCoordRow> ReadTowerCoords(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.TowerCoordRow>();
        using var select = Command(connection, transaction, """
            SELECT group_id, pos, value FROM save_tower_deploy WHERE account = @account
            ORDER BY group_id, pos
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.TowerCoordRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.ProgressiveRow> ReadProgressives(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.ProgressiveRow>();
        using var select = Command(connection, transaction, """
            SELECT id, count, last_update FROM save_progressive WHERE account = @account ORDER BY id
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.ProgressiveRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static List<int> ReadAirshipGates(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var slots = new List<int>();
        using var select = Command(connection, transaction,
            "SELECT slot FROM save_airship_gate WHERE account = @account ORDER BY slot");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read()) slots.Add(reader.GetInt32(0));
        return slots;
    }

    private static List<PlayerProgressSnapshot.AirshipCabinRow> ReadAirshipCabins(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.AirshipCabinRow>();
        using var select = Command(connection, transaction, """
            SELECT slot, stored, cabin_id, level, expire_stamp, crew_json, tech_json, produce_json,
                   expedition_json
            FROM save_airship_cabin
            WHERE account = @account ORDER BY stored, slot
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.AirshipCabinRow(
                reader.GetInt32(0), reader.GetInt32(1) != 0, reader.GetInt32(2),
                reader.GetInt32(3), reader.GetInt32(4),
                reader.GetString(5), reader.GetString(6), reader.GetString(7),
                reader.GetString(8)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.LoginBonusRow> ReadLoginBonuses(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.LoginBonusRow>();
        using var select = Command(connection, transaction, """
            SELECT group_id, days_claimed, last_claim_date FROM save_login_bonus
            WHERE account = @account ORDER BY group_id
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.LoginBonusRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.IsDBNull(2) ? null : reader.GetString(2)));
        return rows;
    }

    private static List<PlayerProgressSnapshot.MailRow> ReadMails(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.MailRow>();
        // The uid is the mailbox counter that issued the mail, so numeric order is arrival order.
        // Sorting in memory keeps the non-numeric fallback identical on SQLite and PostgreSQL.
        using var select = Command(connection, transaction, """
            SELECT uid, mail_id, gift_box_id, timestamp, is_read FROM save_mail
            WHERE account = @account
            """);
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.MailRow(
                reader.GetString(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt64(3),
                reader.GetInt32(4) != 0));
        return rows
            .OrderBy(row => long.TryParse(row.Uid, out var number) ? number : 0)
            .ThenBy(row => row.Uid, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>One row per live stone. A spent stone keeps its sid in memory but writes no row.</summary>
    private static void WriteStarStones(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.StarStoneRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_star_stone (account, sid, item_id, design_id, bag, level, xp, inserted_role, attrs) " +
                "VALUES (@account, @sid, @item, @design, @bag, @level, @xp, @inserted, @attrs)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@sid", row.Sid);
            AddWithValue(insert, "@item", row.ItemId);
            AddWithValue(insert, "@design", row.DesignId);
            AddWithValue(insert, "@bag", row.Bag);
            AddWithValue(insert, "@level", row.Level);
            AddWithValue(insert, "@xp", row.Xp);
            AddWithValue(insert, "@inserted", row.InsertedRole);
            AddWithValue(insert, "@attrs", row.Attrs);
            insert.ExecuteNonQuery();
        }
    }

    private static List<PlayerProgressSnapshot.StarStoneRow> ReadStarStones(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.StarStoneRow>();
        using var select = Command(connection, transaction,
            "SELECT sid, item_id, design_id, bag, level, xp, inserted_role, attrs FROM save_star_stone " +
            "WHERE account = @account ORDER BY sid");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.StarStoneRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2),
                reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5),
                reader.GetInt32(6), reader.GetString(7)));
        return rows;
    }

    /// <summary>One row per plate, plus one row per LINE it has paid to open.</summary>
    private static void WriteStarPlates(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.StarPlateRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_star_plate (account, role_id, role_group, choose_slot) " +
                "VALUES (@account, @roleId, @roleGroup, @choose)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@roleId", row.RoleId);
            AddWithValue(insert, "@roleGroup", row.RoleGroup);
            AddWithValue(insert, "@choose", row.ChooseSlot);
            insert.ExecuteNonQuery();
            foreach (var slot in row.OpenSlots)
            {
                using var opened = Command(connection, transaction,
                    "INSERT INTO save_star_plate_slot (account, role_id, slot_group) " +
                    "VALUES (@account, @roleId, @slot)");
                AddWithValue(opened, "@account", account);
                AddWithValue(opened, "@roleId", row.RoleId);
                AddWithValue(opened, "@slot", slot);
                opened.ExecuteNonQuery();
            }
            foreach (var socket in row.Sockets ?? [])
            {
                if (socket.Length < 2) continue;
                using var filled = Command(connection, transaction,
                    "INSERT INTO save_star_plate_socket (account, role_id, socket, stone_sid) " +
                    "VALUES (@account, @roleId, @socket, @sid)");
                AddWithValue(filled, "@account", account);
                AddWithValue(filled, "@roleId", row.RoleId);
                AddWithValue(filled, "@socket", socket[0]);
                AddWithValue(filled, "@sid", socket[1]);
                filled.ExecuteNonQuery();
            }
        }
    }

    private static List<PlayerProgressSnapshot.StarPlateRow> ReadStarPlates(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var plates = new Dictionary<int, (int RoleGroup, int Choose)>();
        using (var select = Command(connection, transaction,
            "SELECT role_id, role_group, choose_slot FROM save_star_plate WHERE account = @account ORDER BY role_id"))
        {
            AddWithValue(select, "@account", account);
            using var reader = select.ExecuteReader();
            while (reader.Read())
                plates[reader.GetInt32(0)] = (reader.GetInt32(1), reader.GetInt32(2));
        }
        if (plates.Count == 0) return [];

        var open = new Dictionary<int, List<int>>();
        using (var select = Command(connection, transaction,
            "SELECT role_id, slot_group FROM save_star_plate_slot WHERE account = @account ORDER BY role_id, slot_group"))
        {
            AddWithValue(select, "@account", account);
            using var reader = select.ExecuteReader();
            while (reader.Read())
            {
                var roleId = reader.GetInt32(0);
                if (!open.TryGetValue(roleId, out var slots)) open[roleId] = slots = [];
                slots.Add(reader.GetInt32(1));
            }
        }
        var sockets = new Dictionary<int, List<int[]>>();
        using (var select = Command(connection, transaction,
            "SELECT role_id, socket, stone_sid FROM save_star_plate_socket " +
            "WHERE account = @account ORDER BY role_id, socket"))
        {
            AddWithValue(select, "@account", account);
            using var reader = select.ExecuteReader();
            while (reader.Read())
            {
                var roleId = reader.GetInt32(0);
                if (!sockets.TryGetValue(roleId, out var filled)) sockets[roleId] = filled = [];
                filled.Add([reader.GetInt32(1), reader.GetInt32(2)]);
            }
        }
        return plates.OrderBy(pair => pair.Key)
            .Select(pair => new PlayerProgressSnapshot.StarPlateRow(
                pair.Key, pair.Value.RoleGroup, pair.Value.Choose,
                open.TryGetValue(pair.Key, out var slots) ? slots : new List<int>(),
                sockets.TryGetValue(pair.Key, out var pairs) ? pairs : new List<int[]>()))
            .ToList();
    }

    /// <summary>
    /// One row per (craft group, skill). The ledger is account-wide because the client's is
    /// (`PlayerRole._craftGroups`), so two copies of one character share these rows by design.
    /// </summary>
    private static void WriteCrafts(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.CraftRow> rows)
    {
        foreach (var row in rows)
            foreach (var skill in row.Skills)
            {
                using var insert = Command(connection, transaction,
                    "INSERT INTO save_craft (account, craft_group, skill_id) VALUES (@account, @group, @skill)");
                AddWithValue(insert, "@account", account);
                AddWithValue(insert, "@group", row.Group);
                AddWithValue(insert, "@skill", skill);
                insert.ExecuteNonQuery();
            }
    }

    /// <summary>One row per (instance, attribute). A character with no row has no point on it.</summary>
    private static void WriteAttrBonuses(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.AttrBonusRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_attr_bonus (account, role_id, attr_id, point) " +
                "VALUES (@account, @roleId, @attrId, @point)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@roleId", row.RoleId);
            AddWithValue(insert, "@attrId", row.AttrId);
            AddWithValue(insert, "@point", row.Point);
            insert.ExecuteNonQuery();
        }
    }

    private static List<PlayerProgressSnapshot.CraftRow> ReadCrafts(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var groups = new Dictionary<int, List<int>>();
        using var select = Command(connection, transaction,
            "SELECT craft_group, skill_id FROM save_craft WHERE account = @account ORDER BY craft_group, skill_id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var group = reader.GetInt32(0);
            if (!groups.TryGetValue(group, out var skills)) groups[group] = skills = [];
            skills.Add(reader.GetInt32(1));
        }
        return groups.OrderBy(pair => pair.Key)
            .Select(pair => new PlayerProgressSnapshot.CraftRow(pair.Key, pair.Value)).ToList();
    }

    private static List<PlayerProgressSnapshot.AttrBonusRow> ReadAttrBonuses(
        DbConnection connection, DbTransaction transaction, string account)
    {
        var rows = new List<PlayerProgressSnapshot.AttrBonusRow>();
        using var select = Command(connection, transaction,
            "SELECT role_id, attr_id, point FROM save_attr_bonus WHERE account = @account ORDER BY role_id, attr_id");
        AddWithValue(select, "@account", account);
        using var reader = select.ExecuteReader();
        while (reader.Read())
            rows.Add(new PlayerProgressSnapshot.AttrBonusRow(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    /// <summary>
    /// A level of 0 is the copy the character arrived as, so an account that has never fed anybody
    /// writes the rows it wrote before this column existed and nothing has to be backfilled.
    /// </summary>
    private static void WriteRoles(
        DbConnection connection, DbTransaction transaction, string account,
        PlayerProgressSnapshot snapshot)
    {
        foreach (var id in snapshot.OwnedRoles)
        {
            var growth = snapshot.RoleGrowth.FirstOrDefault(row => row.RoleId == id);
            var design = snapshot.RoleDesigns.FirstOrDefault(row => row.Pid == id)?.Design ?? id;
            var avatars = (snapshot.RoleAvatars ?? [])
                .Where(row => row.RoleId == id)
                .ToDictionary(row => row.AvatarId, row => row.Level);
            using var insert = Command(connection, transaction,
                "INSERT INTO save_role (account, id, design_id, level, xp, locked, avatar_json) " +
                "VALUES (@account, @id, @designId, @level, @xp, @locked, @avatars)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@id", id);
            AddWithValue(insert, "@designId", design == id ? 0 : design);
            AddWithValue(insert, "@level", growth?.Level ?? 0);
            AddWithValue(insert, "@xp", growth?.Xp ?? 0);
            AddWithValue(insert, "@locked", snapshot.LockedRoles.Contains(id) ? 1 : 0);
            AddWithValue(insert, "@avatars",
                avatars.Count == 0 ? "" : JsonSerializer.Serialize(avatars));
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteCounts(
        DbConnection connection, DbTransaction transaction, string table, string account,
        IReadOnlyList<PlayerProgressSnapshot.CountRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, $"INSERT INTO {table} (account, id, amount) VALUES (@account, @id, @amount)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@id", row.Id);
            AddWithValue(insert, "@amount", row.Amount);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteGachaRoles(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.GachaRoleRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
                INSERT INTO save_gacha_role (account, box_id, role_id, amount)
                VALUES (@account, @boxId, @roleId, @amount)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@boxId", row.BoxId);
            AddWithValue(insert, "@roleId", row.RoleId);
            AddWithValue(insert, "@amount", row.Amount);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteGachaEver(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<int> roleIds)
    {
        foreach (var roleId in roleIds)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_gacha_ever (account, id) VALUES (@account, @id)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@id", roleId);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteGachaPerfect(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<int> boxIds)
    {
        foreach (var boxId in boxIds)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_gacha_perfect (account, id) VALUES (@account, @id)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@id", boxId);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteGachaPreview(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.GachaPreviewRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
                INSERT INTO save_gacha_preview (account, box_id, pos, role_id)
                VALUES (@account, @boxId, @pos, @roleId)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@boxId", row.BoxId);
            AddWithValue(insert, "@pos", row.Pos);
            AddWithValue(insert, "@roleId", row.RoleId);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteSettledTriggers(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<int> triggerIds)
    {
        foreach (var triggerId in triggerIds)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_settled_trigger (account, id) VALUES (@account, @id)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@id", triggerId);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteSeenTutorials(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<int> tutorialIds)
    {
        foreach (var tutorialId in tutorialIds)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_tutorial (account, id) VALUES (@account, @id)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@id", tutorialId);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteDeployments(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.DeploymentRow> deployments)
    {
        foreach (var row in deployments)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_deployment (account, team, pos, value) VALUES (@account, @team, @pos, @value)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@team", row.Team);
            AddWithValue(insert, "@pos", row.Pos);
            AddWithValue(insert, "@value", row.Value);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteTeams(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.TeamSlotRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_team (account, team, row, pos, pid) VALUES (@account, @team, @row, @pos, @pid)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@team", row.Team);
            AddWithValue(insert, "@row", row.Row);
            AddWithValue(insert, "@pos", row.Slot);
            AddWithValue(insert, "@pid", row.Pid);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteKizuna(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.KizunaRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_kizuna (account, role_id, pos, member_id) VALUES (@account, @roleId, @pos, @memberId)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@roleId", row.RoleId);
            AddWithValue(insert, "@pos", row.Pos);
            AddWithValue(insert, "@memberId", row.MemberId);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteMonsterBook(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.MonsterRow> monsters)
    {
        foreach (var monster in monsters)
        {
            using var insert = Command(connection, transaction,
                """
                INSERT INTO save_monster_book (account, mob_id, meet, watched)
                VALUES (@account, @mobId, @meet, @watched)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@mobId", monster.MobId);
            AddWithValue(insert, "@meet", monster.Meet);
            AddWithValue(insert, "@watched", monster.Watched ? 1 : 0);
            insert.ExecuteNonQuery();
        }
    }

    /// <summary>No row is the state "not in a guild", so a disbanded account writes nothing at all.</summary>
    private static void WriteGuild(
        DbConnection connection, DbTransaction transaction, string account,
        PlayerProgressSnapshot.GuildRow? guild)
    {
        if (guild is null) return;
        using var insert = Command(connection, transaction, """
            INSERT INTO save_guild (account, uid, name, ad_text, qq, comment, area,
                edit_time, update_time, donation_date, donations_used)
            VALUES (@account, @uid, @name, @adText, @qq, @comment, @area,
                @editTime, @updateTime, @donationDate, @donationsUsed)
            """);
        AddWithValue(insert, "@account", account);
        AddWithValue(insert, "@uid", guild.Uid);
        AddWithValue(insert, "@name", guild.Name);
        AddWithValue(insert, "@adText", guild.AdText);
        AddWithValue(insert, "@qq", guild.QQ);
        AddWithValue(insert, "@comment", guild.Comment);
        AddWithValue(insert, "@area", guild.Area);
        AddWithValue(insert, "@editTime", guild.EditTime);
        AddWithValue(insert, "@updateTime", guild.UpdateTime);
        AddWithValue(insert, "@donationDate", guild.DonationDate);
        AddWithValue(insert, "@donationsUsed", guild.DonationsUsed);
        insert.ExecuteNonQuery();
    }

    private static void WriteGuildBuilds(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.GuildBuildRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
                INSERT INTO save_guild_build (account, group_id, type, level, xp, is_active)
                VALUES (@account, @groupId, @type, @level, @xp, @isActive)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@groupId", row.Group);
            AddWithValue(insert, "@type", row.Type);
            AddWithValue(insert, "@level", row.Level);
            AddWithValue(insert, "@xp", row.Xp);
            AddWithValue(insert, "@isActive", row.Active ? 1 : 0);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteGuildRanks(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.GuildRankRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_guild_rank (account, rank_id, label) VALUES (@account, @rankId, @label)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@rankId", row.Rank);
            AddWithValue(insert, "@label", row.Label);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteTowerRoles(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.TowerSlotRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
                INSERT INTO save_tower_team (account, group_id, slot, uid)
                VALUES (@account, @groupId, @slot, @uid)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@groupId", row.Group);
            AddWithValue(insert, "@slot", row.Slot);
            AddWithValue(insert, "@uid", row.Uid);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteTowerCoords(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.TowerCoordRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
                INSERT INTO save_tower_deploy (account, group_id, pos, value)
                VALUES (@account, @groupId, @pos, @value)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@groupId", row.Group);
            AddWithValue(insert, "@pos", row.Pos);
            AddWithValue(insert, "@value", row.Value);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteProgressives(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.ProgressiveRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
                INSERT INTO save_progressive (account, id, count, last_update)
                VALUES (@account, @id, @count, @lastUpdate)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@id", row.Id);
            AddWithValue(insert, "@count", row.Count);
            AddWithValue(insert, "@lastUpdate", row.LastUpdate);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteAirshipGates(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<int> slots)
    {
        foreach (var slot in slots)
        {
            using var insert = Command(connection, transaction, """
                INSERT INTO save_airship_gate (account, slot) VALUES (@account, @slot)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@slot", slot);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteAirshipCabins(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.AirshipCabinRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
                INSERT INTO save_airship_cabin
                    (account, slot, stored, cabin_id, level, expire_stamp,
                     crew_json, tech_json, produce_json, expedition_json)
                VALUES (@account, @slot, @stored, @cabinId, @level, @expireStamp,
                        @crewJson, @techJson, @produceJson, @expeditionJson)
                """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@slot", row.Slot);
            AddWithValue(insert, "@stored", row.Stored ? 1 : 0);
            AddWithValue(insert, "@cabinId", row.CabinId);
            AddWithValue(insert, "@level", row.Level);
            AddWithValue(insert, "@expireStamp", row.ExpireStamp);
            AddWithValue(insert, "@crewJson", row.CrewJson);
            AddWithValue(insert, "@techJson", row.TechJson);
            AddWithValue(insert, "@produceJson", row.ProduceJson);
            AddWithValue(insert, "@expeditionJson", row.ExpeditionJson);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteOrbments(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.OrbmentRow> rows)
    {
        foreach (var row in rows)
        {
            using (var insert = Command(connection, transaction, """
               INSERT INTO save_orbment (account, role_id, layout_id, master_sid)
               VALUES (@account, @roleId, @layoutId, @masterSid)
               """))
            {
                AddWithValue(insert, "@account", account);
                AddWithValue(insert, "@roleId", row.RoleId);
                AddWithValue(insert, "@layoutId", row.LayoutId);
                AddWithValue(insert, "@masterSid", row.MasterSid);
                insert.ExecuteNonQuery();
            }

            foreach (var socket in row.Sockets)
            {
                using var insert = Command(connection, transaction, """
                   INSERT INTO save_orbment_socket (account, role_id, socket, slot_rank, sid)
                   VALUES (@account, @roleId, @socket, @rank, @sid)
                   """);
                AddWithValue(insert, "@account", account);
                AddWithValue(insert, "@roleId", row.RoleId);
                AddWithValue(insert, "@socket", socket.Socket);
                AddWithValue(insert, "@rank", socket.Rank);
                AddWithValue(insert, "@sid", socket.Sid);
                insert.ExecuteNonQuery();
            }
        }
    }

    private static void WriteQuartzCells(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.QuartzRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
               INSERT INTO save_quartz (account, sid, item_id, bag)
               VALUES (@account, @sid, @itemId, @bag)
               """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@sid", row.Sid);
            AddWithValue(insert, "@itemId", row.ItemId);
            AddWithValue(insert, "@bag", row.Bag);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteInnateEquipment(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.InnateEquipmentRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
               INSERT INTO save_innate_equipment (account, role_id, type, equipment_id, level)
               VALUES (@account, @roleId, @type, @equipmentId, @level)
               """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@roleId", row.RoleId);
            AddWithValue(insert, "@type", row.Type);
            AddWithValue(insert, "@equipmentId", row.Id);
            AddWithValue(insert, "@level", row.Level);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteWornEquipment(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.WornEquipmentRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
               INSERT INTO save_worn_equipment
                   (account, role_id, slot, item_id, uid, level, xp, equipped_times)
               VALUES (@account, @roleId, @slot, @itemId, @uid, @level, @xp, @equippedTimes)
               """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@roleId", row.RoleId);
            AddWithValue(insert, "@slot", row.Slot);
            AddWithValue(insert, "@itemId", row.ItemId);
            AddWithValue(insert, "@uid", row.Uid);
            AddWithValue(insert, "@level", row.Level);
            AddWithValue(insert, "@xp", row.Xp);
            AddWithValue(insert, "@equippedTimes", row.EquippedTimes);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteItemEnhancements(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.ItemEnhancementRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
               INSERT INTO save_item_enhancement (account, item_id, level, xp)
               VALUES (@account, @itemId, @level, @xp)
               """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@itemId", row.ItemId);
            AddWithValue(insert, "@level", row.Level);
            AddWithValue(insert, "@xp", row.Xp);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteItemWear(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.ItemWearRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
               INSERT INTO save_item_wear (account, item_id, equipped_times)
               VALUES (@account, @itemId, @equippedTimes)
               """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@itemId", row.ItemId);
            AddWithValue(insert, "@equippedTimes", row.EquippedTimes);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteLoginBonuses(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.LoginBonusRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
               INSERT INTO save_login_bonus (account, group_id, days_claimed, last_claim_date)
               VALUES (@account, @groupId, @daysClaimed, @lastClaimDate)
               """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@groupId", row.Group);
            AddWithValue(insert, "@daysClaimed", row.DaysClaimed);
            AddWithValue(insert, "@lastClaimDate", System.Data.DbType.String, row.LastClaimDate);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteNotifications(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.NotificationRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction,
                "INSERT INTO save_notification (account, id, time, is_read) VALUES (@account, @id, @time, @isRead)");
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@id", row.Id);
            AddWithValue(insert, "@time", row.Time);
            AddWithValue(insert, "@isRead", row.Read ? 1 : 0);
            insert.ExecuteNonQuery();
        }
    }

    private static void WriteMails(
        DbConnection connection, DbTransaction transaction, string account,
        IReadOnlyList<PlayerProgressSnapshot.MailRow> rows)
    {
        foreach (var row in rows)
        {
            using var insert = Command(connection, transaction, """
               INSERT INTO save_mail (account, uid, mail_id, gift_box_id, timestamp, is_read)
               VALUES (@account, @uid, @mailId, @giftBoxId, @timestamp, @isRead)
               """);
            AddWithValue(insert, "@account", account);
            AddWithValue(insert, "@uid", row.Uid);
            AddWithValue(insert, "@mailId", row.MailId);
            AddWithValue(insert, "@giftBoxId", row.GiftBoxId);
            AddWithValue(insert, "@timestamp", row.Timestamp);
            AddWithValue(insert, "@isRead", row.Read ? 1 : 0);
            insert.ExecuteNonQuery();
        }
    }

    private static void AddWithValue(DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = (object?)value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }

    private static void AddWithValue(DbCommand command, string name, System.Data.DbType type, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.DbType = type;
        parameter.Value = (object?)value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }

    private static void Execute(
        DbConnection connection, DbTransaction? transaction, string sql, string? account = null)
    {
        using var command = Command(connection, transaction, sql);
        if (account is not null) AddWithValue(command, "@account", account);
        command.ExecuteNonQuery();
    }

    private static DbCommand Command(
        DbConnection connection, DbTransaction? transaction, string sql)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        if (transaction is not null) command.Transaction = transaction;
        return command;
    }
}

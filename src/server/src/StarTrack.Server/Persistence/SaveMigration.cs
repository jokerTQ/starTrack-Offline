using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Npgsql;

namespace StarTrack.Server.Persistence;

/// <summary>
/// One-off copy of an existing SQLite save archive into PostgreSQL. Every account aggregate
/// (including its in-progress fight), every credential and every operator mark carries over.
/// Re-running is idempotent: players are replaced whole, credentials/marks upserted by key.
/// </summary>
public static class SaveMigration
{
    public static async Task RunAsync(string sqlitePath, string postgresConnectionString, CancellationToken ct = default)
    {
        var fullPath = Path.GetFullPath(sqlitePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("SQLite save archive not found", fullPath);

        var source = new ProgressRepository(
            Options.Create(new SavesOptions { Provider = "sqlite", Database = fullPath }),
            NullLogger<ProgressRepository>.Instance);
        var target = new ProgressRepository(
            Options.Create(new SavesOptions { Provider = "postgres", ConnectionString = postgresConnectionString }),
            NullLogger<ProgressRepository>.Instance);
        if (!source.IsEnabled) throw new InvalidOperationException($"SQLite archive {fullPath} is unusable");
        if (!target.IsEnabled) throw new InvalidOperationException("PostgreSQL target is unusable");

        var accounts = await source.ListAccountsAsync(ct);
        var players = 0;
        foreach (var account in accounts)
        {
            if (!account.HasSave) continue;
            var snapshot = source.Load(account.Account);
            if (snapshot is null) continue;
            await target.SaveAsync(account.Account, snapshot, ct);
            players++;
        }

        var credentials = 0;
        var snapshots = 0;
        await using (var sqlite = new SqliteConnection($"Data Source={fullPath}"))
        await using (var pg = new NpgsqlConnection(postgresConnectionString))
        {
            sqlite.Open();
            pg.Open();

            await using (var select = sqlite.CreateCommand())
            {
                select.CommandText = "SELECT account, salt, hash, set_at FROM save_credential";
                await using var reader = await select.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    await target.SaveCredentialAsync(
                        reader.GetString(0), reader.GetString(1), reader.GetString(2),
                        reader.GetInt64(3), ct);
                    credentials++;
                }
            }

            await using (var select = sqlite.CreateCommand())
            {
                select.CommandText =
                    "SELECT id, account, label, created_at, format, payload FROM save_snapshot ORDER BY id";
                await using var reader = await select.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    await using var insert = pg.CreateCommand();
                    insert.CommandText = """
                        INSERT INTO save_snapshot (id, account, label, created_at, format, payload)
                        VALUES (@id, @account, @label, @createdAt, @format, @payload)
                        ON CONFLICT(id) DO UPDATE SET
                            account = excluded.account, label = excluded.label,
                            created_at = excluded.created_at, format = excluded.format,
                            payload = excluded.payload
                        """;
                    insert.Parameters.AddWithValue("@id", reader.GetInt64(0));
                    insert.Parameters.AddWithValue("@account", reader.GetString(1));
                    insert.Parameters.AddWithValue("@label", reader.GetString(2));
                    insert.Parameters.AddWithValue("@createdAt", reader.GetInt64(3));
                    insert.Parameters.AddWithValue("@format", reader.GetInt32(4));
                    insert.Parameters.AddWithValue("@payload", reader.GetString(5));
                    await insert.ExecuteNonQueryAsync(ct);
                    snapshots++;
                }
            }

            await using (var sync = pg.CreateCommand())
            {
                sync.CommandText =
                    "SELECT setval(pg_get_serial_sequence('save_snapshot','id'), " +
                    "GREATEST(COALESCE(MAX(id), 0) + 1, 1), false) FROM save_snapshot";
                await sync.ExecuteScalarAsync(ct);
            }
        }

        Console.WriteLine(
            $"migrated {players} players, {credentials} credentials, {snapshots} snapshots " +
            $"from {fullPath} to {target.DatabasePath}");
    }
}

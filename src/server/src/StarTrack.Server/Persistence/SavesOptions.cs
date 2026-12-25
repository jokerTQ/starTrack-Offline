namespace StarTrack.Server.Persistence;

public sealed class SavesOptions
{
    /// <summary>
    /// Where the save database lives, relative to the server's content root like
    /// <c>Patch:Root</c>. Left empty, nothing is ever written to disk and progress again dies with
    /// the process -- the switch the pre-persistence tests and a rollback both rely on.
    /// </summary>
    public string Database { get; set; } = "";

    /// <summary>
    /// <c>sqlite</c> (default) or <c>postgres</c>/<c>postgresql</c>. SQLite uses <see cref="Database"/>;
    /// PostgreSQL uses <see cref="ConnectionString"/>.
    /// </summary>
    public string Provider { get; set; } = "sqlite";

    /// <summary>Npgsql connection string, used only when <see cref="Provider"/> is PostgreSQL.</summary>
    public string ConnectionString { get; set; } = "";
}

namespace StarTrack.Server.Persistence;

/// <summary>
/// One account as the operator's lookup page sees it: the name, whether a password was ever
/// claimed for it, and the newest save the server has.
/// </summary>
/// <remarks>
/// <see cref="UpdatedAt"/> is the last time the save was actually rewritten, not the last sign-in:
/// nothing records a login timestamp, and a session that changed nothing writes nothing.
/// <see cref="CredentialSetAt"/> is when the name was claimed, because the credential row is only
/// written while no row exists yet.
///
/// A name that only exists in <c>save_credential</c> signed in but never changed anything, so it
/// still logs in and simply starts from a fresh save.
/// </remarks>
public sealed record AccountSummary(
    string Account,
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

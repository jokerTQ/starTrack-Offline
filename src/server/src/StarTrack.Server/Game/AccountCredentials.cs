using System.Security.Cryptography;
using System.Text;

namespace StarTrack.Server.Game;

/// <summary>
/// The password half of an account.
///
/// PBKDF2-SHA256 rather than a plain digest: the archive this server replaces never stored
/// credentials at all, so anything is an improvement, but a dev server that grows a real account
/// table should not have to re-hash every row first.
///
/// The first sign-in for a name claims it. The client has no signup screen -- `work/repack_apk.py`
/// only flips <c>ConfigSdk._gameSdkType</c> to None to expose the manual form -- so refusing an
/// unknown account outright would leave no way to make one. Accounts that already have progress
/// rows but predate this table are therefore claimed by their next sign-in as well; the old server
/// never kept a password, so there is nothing stricter to check them against.
/// </summary>
public static class AccountCredentials
{
    private const int Iterations = 100_000;
    private const int KeyBytes = 32;

    public static (string Salt, string Hash) Create(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return (Convert.ToBase64String(salt), Convert.ToBase64String(Derive(password, salt)));
    }

    public static bool Matches(string password, string salt, string hash)
    {
        byte[] expected;
        try
        {
            expected = Convert.FromBase64String(hash);
            var derived = Derive(password, Convert.FromBase64String(salt));
            return CryptographicOperations.FixedTimeEquals(derived, expected);
        }
        catch (FormatException)
        {
            // A row written by anything other than Create is not a credential; fail closed.
            return false;
        }
    }

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, Iterations, HashAlgorithmName.SHA256, KeyBytes);
}

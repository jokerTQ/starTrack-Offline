using System.Reflection;

namespace StarTrack.Server;

/// <summary>
/// Maps a channel index back to its generated constant name for logs. Derived by reflection
/// over RpcChannels so it stays in sync with the dictionary generator for free.
/// </summary>
public static class RpcChannelNames
{
    private static readonly Dictionary<int, string> C2s = Load("C2S_");
    private static readonly Dictionary<int, string> S2c = Load("S2C_");

    public static string? ClientName(int index) => C2s.GetValueOrDefault(index);

    public static string? ServerName(int index) => S2c.GetValueOrDefault(index);

    private static Dictionary<int, string> Load(string prefix)
    {
        return typeof(RpcChannels)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.Name.StartsWith(prefix) && f.IsLiteral)
            .GroupBy(f => (int)f.GetRawConstantValue()!)
            .ToDictionary(g => g.Key, g => g.First().Name[prefix.Length..]);
    }
}

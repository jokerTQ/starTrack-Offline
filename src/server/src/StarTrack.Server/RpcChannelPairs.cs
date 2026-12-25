using System.Reflection;

namespace StarTrack.Server;

/// <summary>
/// The two ends of one module are two hashes of its name (work/gen_rpc_channels.py), so the channel
/// that answers a request is the S2C_ constant with the same suffix as the C2S_ one. The gate needs
/// that pairing to tell an answer from a push: only an answer may echo the request's async-op id,
/// because the client resolves that id against the pushing channel's own op type otherwise.
/// Reflection keeps the table from drifting when the generated constants change;
/// RpcChannelPairsTests holds the two lists 1:1.
/// </summary>
public static class RpcChannelPairs
{
    private static readonly Dictionary<int, int> Replies = Build();

    /// <summary>The S2C channel that answers this request, or 0 when the module has no twin.</summary>
    public static int ReplyOf(int requestChannel) => Replies.GetValueOrDefault(requestChannel);

    private static Dictionary<int, int> Build()
    {
        var constants = typeof(RpcChannels)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(int))
            .ToDictionary(field => field.Name, field => (int)field.GetRawConstantValue()!);

        var replies = new Dictionary<int, int>();
        foreach (var (name, value) in constants)
            if (name.StartsWith("C2S_", StringComparison.Ordinal) &&
                constants.TryGetValue($"S2C_{name[4..]}", out var reply))
                replies[value] = reply;
        return replies;
    }
}

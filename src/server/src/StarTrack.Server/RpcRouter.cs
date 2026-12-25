using System.Collections.Frozen;
using StarTrack.Proto;
using StarTrack.Server.Gate;

namespace StarTrack.Server;

public interface IRpcRouter
{
    Task Route(ClientConnection conn, RpcMessage rpc, CancellationToken ct);
}

public delegate Task RpcHandler(ClientConnection conn, RpcMessage rpc, CancellationToken ct);

/// <summary>
/// Routes an inbound rpc.Rpc by its module-hash index. The client's ClientRpc.lookup is the
/// mirror of this table; unknown indices are logged rather than dropped so every channel the
/// client actually uses becomes visible during bring-up.
/// </summary>
public sealed class RpcRouter(IReadOnlyList<RpcChannel> channels, ILogger<RpcRouter> logger) : IRpcRouter
{
    private readonly FrozenDictionary<int, RpcHandler> _handlers =
        channels.ToDictionary(c => c.Index, c => c.Handler).ToFrozenDictionary();
    private readonly ILogger _logger = logger;

    public async Task Route(ClientConnection conn, RpcMessage rpc, CancellationToken ct)
    {
        var name = RpcChannelNames.ClientName(rpc.Index);
        // One line per request so a manual play-through can be read straight off the log: whatever
        // shows up here with no following reply is a command the server does not answer yet. 飞艇 is
        // the one channel whose replies echo no id -- the client matches a reply by the action it
        // names -- so two requests for the same action only differ by their arguments; dump those
        // inline. Only airship gets the dump: it is a handful of lines per session, the rest is not.
        var args = rpc.Index == RpcChannels.C2S_PlayerAirship ? " " + Describe(rpc) : "";
        _logger.LogInformation("→ {Channel} cmd={Cmd}{Args}", name ?? rpc.Index.ToString(), Command(rpc), args);
        if (_handlers.TryGetValue(rpc.Index, out var handler))
        {
            await handler(conn, rpc, ct);
            return;
        }

        _logger.LogInformation("unrouted rpc {Index} ({Name}) {Args}",
            rpc.Index, name ?? "unknown", Describe(rpc));
    }

    private static uint Command(RpcMessage rpc) =>
        rpc.Uint32.Count > 0 && rpc.Uint32[0].Count > 0 ? rpc.Uint32[0][0]
        : rpc.Sint32.Count > 0 && rpc.Sint32[0].Count > 0 ? (uint)rpc.Sint32[0][0]
        : 0;

    /// <summary>
    /// Dumps every bucket with its position, because bucket position is the wire contract: the
    /// client's generated RT classes pop by index, so this is what a handler must mirror.
    /// </summary>
    private static string Describe(RpcMessage rpc)
    {
        var parts = new List<string>();
        void Buckets<T>(string prefix, List<List<T>> buckets)
        {
            for (var i = 0; i < buckets.Count; i++)
            {
                parts.Add($"{prefix}{i}=[{string.Join(",", buckets[i])}]");
            }
        }

        Buckets("u32", rpc.Uint32);
        Buckets("u64", rpc.Uint64);
        Buckets("i32", rpc.Sint32);
        Buckets("i64", rpc.Sint64);
        Buckets("f64", rpc.Double);
        for (var i = 0; i < rpc.String.Count; i++)
        {
            parts.Add($"s{i}=[{string.Join("|", rpc.String[i].Select(System.Text.Encoding.UTF8.GetString))}]");
        }

        return string.Join(" ", parts);
    }
}

public sealed record RpcChannel(int Index, RpcHandler Handler);

namespace StarTrack.Proto;

/// <summary>
/// Bucket helpers mirroring TitanStack.RpcUtil. The protocol is positional: push_uint32
/// opens a NEW uint32 bucket holding one value, push_uint32_array opens one bucket holding
/// the whole list, and pop_uint32(r, i) reads bucket i's element 0. Argument order in the
/// recovered ServerRpc/ClientRpc signatures therefore maps to bucket order per type, not a
/// flat index across types.
/// </summary>
public static class RpcUtil
{
    public const uint ArrayElmMax = 32;

    public static RpcMessage PushUint32(this RpcMessage r, uint v)
    {
        r.Uint32.Add([v]);
        return r;
    }

    public static RpcMessage PushUint32Array(this RpcMessage r, IReadOnlyList<uint> vs)
    {
        Check(vs.Count);
        r.Uint32.Add([.. vs]);
        return r;
    }

    public static RpcMessage PushUint64(this RpcMessage r, ulong v)
    {
        r.Uint64.Add([v]);
        return r;
    }

    public static RpcMessage PushUint64Array(this RpcMessage r, IReadOnlyList<ulong> vs)
    {
        Check(vs.Count);
        r.Uint64.Add([.. vs]);
        return r;
    }

    public static RpcMessage PushSint32(this RpcMessage r, int v)
    {
        r.Sint32.Add([v]);
        return r;
    }

    public static RpcMessage PushSint32Array(this RpcMessage r, IReadOnlyList<int> vs)
    {
        Check(vs.Count);
        r.Sint32.Add([.. vs]);
        return r;
    }

    public static RpcMessage PushSint64(this RpcMessage r, long v)
    {
        r.Sint64.Add([v]);
        return r;
    }

    public static RpcMessage PushDouble(this RpcMessage r, double v)
    {
        r.Double.Add([v]);
        return r;
    }

    public static RpcMessage PushJson(this RpcMessage r, string json)
    {
        r.String.Add([System.Text.Encoding.UTF8.GetBytes(json)]);
        return r;
    }

    public static RpcMessage PushJsonArray(this RpcMessage r, IReadOnlyList<string> jsons)
    {
        Check(jsons.Count);
        r.String.Add([.. jsons.Select(System.Text.Encoding.UTF8.GetBytes)]);
        return r;
    }

    public static uint PopUint32(this RpcMessage r, int bucket) => r.Uint32[bucket][0];

    public static IReadOnlyList<uint> PopUint32Array(this RpcMessage r, int bucket) => r.Uint32[bucket];

    public static ulong PopUint64(this RpcMessage r, int bucket) => r.Uint64[bucket][0];

    public static int PopSint32(this RpcMessage r, int bucket) => r.Sint32[bucket][0];

    public static IReadOnlyList<int> PopSint32Array(this RpcMessage r, int bucket) => r.Sint32[bucket];

    public static double PopDouble(this RpcMessage r, int bucket) => r.Double[bucket][0];

    public static string PopJson(this RpcMessage r, int bucket) =>
        System.Text.Encoding.UTF8.GetString(r.String[bucket][0]);

    public static IReadOnlyList<string> PopJsonArray(this RpcMessage r, int bucket) =>
        [.. r.String[bucket].Select(b => System.Text.Encoding.UTF8.GetString(b))];

    private static void Check(int count)
    {
        if (count > ArrayElmMax)
        {
            throw new ArgumentOutOfRangeException(nameof(count), $"rpc array elm count({count}) limit({ArrayElmMax}) exceeded");
        }
    }
}

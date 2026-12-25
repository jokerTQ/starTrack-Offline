namespace StarTrack.Proto;

internal static class WireTypes
{
    public const int Varint = 0;
    public const int Fixed64 = 1;
    public const int LengthDelimited = 2;
    public const int Fixed32 = 5;
}

/// <summary>
/// Byte-exact codec for the titan.Client / rpc.Rpc graph, transcribed from the
/// hand-generated serializer recovered in TitanProtoRT.dll. Written by hand rather
/// than with a protobuf library because that build emits unpacked repeated scalars
/// and zigzag-signed variants a generic encoder may not reproduce.
/// </summary>
public static class TitanCodec
{
    private static class Field
    {
        internal const int ClientCmd = 1, ClientLogin = 11, ClientLoginReply = 12, ClientQueueReply = 13, ClientRpcPack = 31;
        internal const int LoginUsername = 1, LoginPassword = 2, LoginJson = 3;
        internal const int LoginReplySuccess = 1, LoginReplyErrno = 2;
        internal const int QueueStatus = 1, QueueIndex = 2, QueueWaitTime = 3;
        internal const int RpcIndex = 1, RpcUid = 2;
        internal const int RpcUint32 = 11, RpcUint64 = 12, RpcDouble = 13, RpcString = 14, RpcSint32 = 15, RpcSint64 = 16;
    }

    public static byte[] Encode(ClientMessage msg)
    {
        var w = new WireWriter();
        WriteClient(w, msg);
        return w.ToArray();
    }

    public static ClientMessage Decode(ReadOnlySpan<byte> payload)
    {
        var r = new WireReader(payload);
        return ReadClient(ref r);
    }

    private static void WriteClient(WireWriter w, ClientMessage m)
    {
        w.VarintField(Field.ClientCmd, m.Cmd);
        if (m.Login != null) w.MessageField(Field.ClientLogin, ww => WriteLogin(ww, m.Login));
        if (m.LoginReply != null) w.MessageField(Field.ClientLoginReply, ww => WriteLoginReply(ww, m.LoginReply));
        if (m.QueueReply != null) w.MessageField(Field.ClientQueueReply, ww => WriteQueueReply(ww, m.QueueReply));
        foreach (var rpc in m.RpcPack) w.MessageField(Field.ClientRpcPack, ww => WriteRpc(ww, rpc));
    }

    private static void WriteLogin(WireWriter w, LoginMessage m)
    {
        w.StringField(Field.LoginUsername, m.Username);
        w.BytesField(Field.LoginPassword, m.Password);
        w.StringField(Field.LoginJson, m.JsonData);
    }

    private static void WriteLoginReply(WireWriter w, LoginReplyMessage m)
    {
        w.BoolField(Field.LoginReplySuccess, m.Success);
        w.VarintField(Field.LoginReplyErrno, m.Errno);
    }

    private static void WriteQueueReply(WireWriter w, QueueReplyMessage m)
    {
        w.VarintFieldAlways(Field.QueueStatus, m.Status);
        w.VarintField(Field.QueueIndex, m.Index);
        w.VarintField(Field.QueueWaitTime, m.WaitTime);
    }

    private static void WriteRpc(WireWriter w, RpcMessage m)
    {
        w.ZigZagField(Field.RpcIndex, m.Index);
        if (m.Uid is { Length: > 0 }) w.BytesField(Field.RpcUid, m.Uid);
        foreach (var bucket in m.Uint32) w.UnpackedUint32(Field.RpcUint32, bucket);
        foreach (var bucket in m.Uint64) w.UnpackedUint64(Field.RpcUint64, bucket);
        foreach (var bucket in m.Double) w.UnpackedDouble(Field.RpcDouble, bucket);
        foreach (var bucket in m.String) w.UnpackedBytes(Field.RpcString, bucket);
        foreach (var bucket in m.Sint32) w.UnpackedSint32(Field.RpcSint32, bucket);
        foreach (var bucket in m.Sint64) w.UnpackedSint64(Field.RpcSint64, bucket);
    }

    private static ClientMessage ReadClient(ref WireReader r)
    {
        var m = new ClientMessage();
        while (r.ReadFieldHeader(out var field, out var wt))
        {
            switch (field)
            {
                case Field.ClientCmd: m.Cmd = (uint)r.ReadVarint(wt); break;
                case Field.ClientLogin: { var s = r.ReadSub(); m.Login = ReadLogin(ref s); break; }
                case Field.ClientLoginReply: { var s = r.ReadSub(); m.LoginReply = ReadLoginReply(ref s); break; }
                case Field.ClientQueueReply: { var s = r.ReadSub(); m.QueueReply = ReadQueueReply(ref s); break; }
                case Field.ClientRpcPack: { var s = r.ReadSub(); m.RpcPack.Add(ReadRpc(ref s)); break; }
                default: r.Skip(wt); break;
            }
        }
        return m;
    }

    private static LoginMessage ReadLogin(ref WireReader r)
    {
        var m = new LoginMessage();
        while (r.ReadFieldHeader(out var field, out var wt))
        {
            switch (field)
            {
                case Field.LoginUsername: m.Username = r.ReadString(wt); break;
                case Field.LoginPassword: m.Password = r.ReadBytes(wt); break;
                case Field.LoginJson: m.JsonData = r.ReadString(wt); break;
                default: r.Skip(wt); break;
            }
        }
        return m;
    }

    private static LoginReplyMessage ReadLoginReply(ref WireReader r)
    {
        var m = new LoginReplyMessage();
        while (r.ReadFieldHeader(out var field, out var wt))
        {
            switch (field)
            {
                case Field.LoginReplySuccess: m.Success = r.ReadVarint(wt) != 0; break;
                case Field.LoginReplyErrno: m.Errno = (uint)r.ReadVarint(wt); break;
                default: r.Skip(wt); break;
            }
        }
        return m;
    }

    private static QueueReplyMessage ReadQueueReply(ref WireReader r)
    {
        var m = new QueueReplyMessage();
        while (r.ReadFieldHeader(out var field, out var wt))
        {
            switch (field)
            {
                case Field.QueueStatus: m.Status = (uint)r.ReadVarint(wt); break;
                case Field.QueueIndex: m.Index = (uint)r.ReadVarint(wt); break;
                case Field.QueueWaitTime: m.WaitTime = (uint)r.ReadVarint(wt); break;
                default: r.Skip(wt); break;
            }
        }
        return m;
    }

    private static RpcMessage ReadRpc(ref WireReader r)
    {
        var m = new RpcMessage();
        while (r.ReadFieldHeader(out var field, out var wt))
        {
            switch (field)
            {
                case Field.RpcIndex: m.Index = r.ReadZigZag32(wt); break;
                case Field.RpcUid: m.Uid = r.ReadBytes(wt); break;
                case Field.RpcUint32:
                {
                    var s = r.ReadSub();
                    var args = new List<uint>();
                    while (s.ReadFieldHeader(out var f, out var w2))
                    {
                        if (f == 1) args.Add((uint)s.ReadVarint(w2)); else s.Skip(w2);
                    }
                    m.Uint32.Add(args);
                    break;
                }
                case Field.RpcUint64:
                {
                    var s = r.ReadSub();
                    var args = new List<ulong>();
                    while (s.ReadFieldHeader(out var f, out var w2))
                    {
                        if (f == 1) args.Add(s.ReadVarint(w2)); else s.Skip(w2);
                    }
                    m.Uint64.Add(args);
                    break;
                }
                case Field.RpcDouble:
                {
                    var s = r.ReadSub();
                    var args = new List<double>();
                    while (s.ReadFieldHeader(out var f, out var w2))
                    {
                        if (f == 1) args.Add(s.ReadDouble(w2)); else s.Skip(w2);
                    }
                    m.Double.Add(args);
                    break;
                }
                case Field.RpcString:
                {
                    var s = r.ReadSub();
                    var args = new List<byte[]>();
                    while (s.ReadFieldHeader(out var f, out var w2))
                    {
                        if (f == 1) args.Add(s.ReadBytes(w2)); else s.Skip(w2);
                    }
                    m.String.Add(args);
                    break;
                }
                case Field.RpcSint32:
                {
                    var s = r.ReadSub();
                    var args = new List<int>();
                    while (s.ReadFieldHeader(out var f, out var w2))
                    {
                        if (f == 1) args.Add(s.ReadZigZag32(w2)); else s.Skip(w2);
                    }
                    m.Sint32.Add(args);
                    break;
                }
                case Field.RpcSint64:
                {
                    var s = r.ReadSub();
                    var args = new List<long>();
                    while (s.ReadFieldHeader(out var f, out var w2))
                    {
                        if (f == 1) args.Add((long)s.ReadZigZag64(w2)); else s.Skip(w2);
                    }
                    m.Sint64.Add(args);
                    break;
                }
                default: r.Skip(wt); break;
            }
        }
        return m;
    }
}

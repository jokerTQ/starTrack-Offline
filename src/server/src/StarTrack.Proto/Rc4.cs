namespace StarTrack.Proto;

/// <summary>RC4 with a per-direction static key, exactly as NetCore instantiates it.</summary>
public sealed class Rc4
{
    private readonly byte[] _s = new byte[256];
    private int _i;
    private int _j;

    public Rc4(ReadOnlySpan<byte> key)
    {
        for (var n = 0; n < 256; n++) _s[n] = (byte)n;
        var j = 0;
        for (var n = 0; n < 256; n++)
        {
            j = (j + _s[n] + key[n % key.Length]) & 0xFF;
            (_s[n], _s[j]) = (_s[j], _s[n]);
        }
    }

    public void Crypt(Span<byte> buffer)
    {
        for (var n = 0; n < buffer.Length; n++)
        {
            _i = (_i + 1) & 0xFF;
            _j = (_j + _s[_i]) & 0xFF;
            (_s[_i], _s[_j]) = (_s[_j], _s[_i]);
            buffer[n] ^= _s[(_s[_i] + _s[_j]) & 0xFF];
        }
    }

    public byte[] Crypt(byte[] buffer)
    {
        Crypt(buffer.AsSpan());
        return buffer;
    }
}

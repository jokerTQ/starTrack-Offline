namespace StarTrack.Server.Game;

/// <summary>
/// A small xorshift64* generator whose whole state is one number, so a battle snapshot can carry
/// the main, hit and AT streams and a resumed fight continues the same sequence. A reconnect must
/// not turn into a free re-roll of the next attack.
/// </summary>
internal sealed class BattleRandom : Random
{
    private ulong _state;

    public BattleRandom(ulong seed) =>
        _state = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;

    public ulong State => _state;

    public static BattleRandom FromState(ulong state) => new(state);

    private ulong NextUInt64()
    {
        var value = _state;
        value ^= value >> 12;
        value ^= value << 25;
        value ^= value >> 27;
        _state = value;
        return value * 2685821657736338717UL;
    }

    public override int Next() => (int)(NextUInt64() >> 33);

    public override int Next(int maxValue) =>
        maxValue <= 0 ? 0 : (int)(NextUInt64() % (ulong)maxValue);

    public override int Next(int minValue, int maxValue)
    {
        if (minValue >= maxValue) return minValue;
        var range = (ulong)((long)maxValue - minValue);
        return (int)(minValue + (long)(NextUInt64() % range));
    }

    public override double NextDouble() =>
        (NextUInt64() >> 11) * (1.0 / (1UL << 53));

    public override float NextSingle() => (float)NextDouble();

    public override long NextInt64() => (long)(NextUInt64() & 0x7FFF_FFFF_FFFF_FFFFUL);

    public override long NextInt64(long maxValue) =>
        maxValue <= 0 ? 0 : (long)(NextUInt64() % (ulong)maxValue);

    public override long NextInt64(long minValue, long maxValue)
    {
        if (minValue >= maxValue) return minValue;
        var range = (ulong)(maxValue - minValue);
        return minValue + (long)(NextUInt64() % range);
    }

    public override void NextBytes(byte[] buffer) => NextBytes(buffer.AsSpan());

    public override void NextBytes(Span<byte> buffer)
    {
        for (var offset = 0; offset < buffer.Length; offset += 8)
        {
            var word = NextUInt64();
            for (var index = 0; index < 8 && offset + index < buffer.Length; index++)
                buffer[offset + index] = (byte)(word >> (index * 8));
        }
    }
}

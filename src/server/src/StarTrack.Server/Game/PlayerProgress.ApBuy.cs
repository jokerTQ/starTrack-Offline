namespace StarTrack.Server.Game;

/// <summary>
/// The 行动力购买 ledger: the 06:00 cycle key and how many 游击士币 purchases it has charged.
/// The client prices the next purchase from BuyApTimes, which the server answers as Bought + 1
/// against progressive_price's CN AP ladder (50,150,200,250,300,350,400,500,600,700,800 and then 800).
/// </summary>
public sealed class ApBuyProgress
{
    /// <summary>The 06:00-cycle day the count belongs to; empty means never bought.</summary>
    public string Day { get; set; } = "";

    /// <summary>Purchases already charged in <see cref="Day"/>; next price row is Bought + 1.</summary>
    public int Bought { get; set; }
}
namespace StarTrack.Server.Game;

/// <summary>
/// The server clock the client's own window arithmetic expects.
///
/// PlayerTrainingEvent.RealTime is built as `1970-01-01 + TrainingEvent.Sync intArgs[1]` with no
/// timezone applied afterwards (Game.Player.TrainingEvent/PlayerTrainingEvent.cs:72,88-94,239), and
/// LimitedRewardUtil then reads Year/Month/Day/Hour off it to rebuild today's free-AP window
/// (Game.Player.LimitedReward/LimitedRewardUtil.cs:19-27). So that field is a *local wall clock*
/// reading, not a true UTC instant. The mall countdown closes the same way: it adds the language
/// offset to the goods row's epoch and subtracts RealTime's epoch (Game.Gui.Panel/PanelMenuBtn.cs:
/// 92-105,108,409,412) — only consistent if RealTime already carries the offset.
///
/// Only the fields the client compares against RealTime live in this frame. Mail and login-bonus
/// group boundaries run the epoch through ToLocalTime() themselves (Game.Player.Mail/Mail.cs:181,
/// Game.Player.LoginBonus/PlayerLoginBonus.cs:288-289) and last-login hours use DateTime.UtcNow
/// (Game.Common/CommonUtil.cs:45-55), so those stay true UTC seconds.
/// </summary>
public static class ServerClock
{
    /// <summary>Seconds between UTC and the server's wall clock: CN/Zh is 28800 (PanelMenuBtn.cs:96-104).</summary>
    public const int ToLocalSeconds = 28800;

    /// <summary>Wall clock as a bare DateTime, independent of the host's own timezone.</summary>
    public static DateTime Now => Of(WireEpoch);

    /// <summary>The value the client feeds into RealTime: local wall-clock seconds since 1970-01-01.</summary>
    public static int WireEpoch => (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + ToLocalSeconds;

    public static int EpochOf(DateTime wallClock) => (int)(wallClock - DateTime.UnixEpoch).TotalSeconds;

    public static DateTime Of(int epoch) => DateTime.UnixEpoch.AddSeconds(epoch);
}

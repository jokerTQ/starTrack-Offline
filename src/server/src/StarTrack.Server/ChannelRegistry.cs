using StarTrack.Server.Channels;

namespace StarTrack.Server;

/// <summary>
/// The channels this server answers. Stage 1 only needs the session keep-alive and whatever
/// SceneSync blocks on; every other recovered channel is registered here as it gets a handler.
/// </summary>
public static class ChannelRegistry
{
    /// <summary>
    /// The channels this server answers. Stage 1 needs the session keep-alive, whatever SceneSync
    /// blocks on, and the trigger approvals that drive the story; every other recovered channel is
    /// added here as it gets a handler.
    /// </summary>
    public static IReadOnlyList<RpcChannel> Build(ILoggerFactory loggerFactory, ServerMode mode)
    {
        var channels = new List<RpcChannel>
        {
            SessionChannel.Bind(),
            AchievementChannel.Bind(),
            TriggerChannel.Bind(loggerFactory.CreateLogger("story")),
            BattleChannel.Bind(loggerFactory.CreateLogger("battle")),
        };
        // Development and Test keep the client console bridge for the connection's own session;
        // Production must not route C2S_PlayerGm at all, so GM commands fall through unrouted.
        if (mode.AllowsClientGmChannel())
        {
            channels.Add(GmChannel.Bind(loggerFactory.CreateLogger("gm")));
        }
        channels.Add(TrainingEventChannel.Bind());
        channels.AddRange(SyncChannels.Bind());
        return channels;
    }
}

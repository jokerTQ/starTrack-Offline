using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 活动副本的公开列表: the one frame `PanelDungeonSelect` asks for before it can draw a dungeon.
///
/// The client's panel does not read `dgn_instance_info` itself. It calls
/// `PlayerEventDungeon.SendPublicEventListReq` (17) and builds its instance tabs from the reply's
/// dictionary, keyed by event key. Each value is a small object the client turns into an
/// <c>EventDungeon</c>:
///
///   1  start time (unix seconds)   2  remaining seconds   3  unlock status per section
///   9  pass limit per section      10 whether the event is over
///
/// The instance id, banner and section count are then looked up client-side from `event_dungeon`
/// using the key as the event id. The reply is one segment (`intargs[1] = 1`) and carries the
/// request's echo id, because the panel's request is an async op.
/// </summary>
public sealed partial class GameSession
{
    private const uint EventDungeonListRequest = 17;
    private const uint EventDungeonListReply = 18;

    /// <summary>A long window: the package's event rows carry no end time, so the panel's countdown is not a gate.</summary>
    private const int EventDungeonRestSeconds = 30 * 24 * 60 * 60;

    public IReadOnlyList<SyncChannels.Reply> HandleEventDungeonRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            if (rpc.Cmd() != EventDungeonListRequest) return [];
            var now = Now();
            var events = new Dictionary<string, object>();
            foreach (var eventRow in DungeonTables.Events)
            {
                var sections = DungeonTables.SectionsOf(eventRow.id);
                events[eventRow.id.ToString()] = new Dictionary<string, object>
                {
                    // A public event is type 1, so the client never reads a member map (5).
                    ["1"] = now,
                    ["2"] = EventDungeonRestSeconds,
                    ["3"] = Enumerable.Repeat(-1L, sections.Count).ToArray(),
                    ["9"] = eventRow.pass_limit,
                    ["10"] = 0,
                };
            }
            return
            [
                new(RpcChannels.S2C_PlayerEventDungeon, EventDungeonListReply,
                    IntArgs: [0, 1], Json: [JsonSerializer.Serialize(events)], EchoId: true),
            ];
        }
    }
}

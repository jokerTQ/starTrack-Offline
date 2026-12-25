using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 征服 (Conquering): the panel's sync, the wave ladder and the deliberately refused battle.
///
/// The client's wire shape is one command word, the async-op id, a uint32 bucket and a string
/// bucket. Every reply therefore echoes the id (<c>EchoId</c>); <c>ConqueringRpcReq</c> completes
/// its managed async op by that id. Sync is segmented: <c>intargs[0]</c> is the errno and
/// <c>intargs[1] == intargs[2]</c> tells the client the one segment is complete.
///
/// The stage ladder comes from <c>conquering_CNAN</c> (3 waves x 9 stages); the base
/// <c>conquering</c> table only has the contentType-2 config row. The enemy roster is not in any
/// design table, so the sync carries empty enemy rows (enough to stop the client's automatic
/// NewRound retry) and the battle, team edit and reward commands are refused. This is a view-only
/// slice: the panel can draw the ladder and the account's team, but it cannot start a fight whose
/// score and rewards would be invented.
/// </summary>
public sealed partial class GameSession
{
    private const uint ConqueringSyncRequest = 1;
    private const uint ConqueringNewRoundRequest = 2;
    private const uint ConqueringBattleStartRequest = 3;
    private const uint ConqueringBattleEndRequest = 4;
    private const uint ConqueringRewardRequest = 5;
    private const uint ConqueringRestartRequest = 6;
    private const uint ConqueringTeamEditRequest = 7;
    private const uint ConqueringBcRestartRequest = 8;
    private const uint ConqueringRecommendRequest = 9;

    private const uint ConqueringSyncReply = 17;
    private const uint ConqueringNewRoundReply = 18;
    private const uint ConqueringBattleStartReply = 19;
    private const uint ConqueringBattleEndReply = 20;
    private const uint ConqueringRewardReply = 21;
    private const uint ConqueringRestartReply = 22;
    private const uint ConqueringTeamEditReply = 23;
    private const uint ConqueringBcRestartReply = 25;
    private const uint ConqueringRecommendReply = 32;

    // ConqueringRpcErrno.
    private const uint ConqueringBattleStartError = 19;
    private const uint ConqueringBattleEndError = 20;
    private const uint ConqueringRewardError = 21;
    private const uint ConqueringRestartError = 22;
    private const uint ConqueringTeamEditError = 23;

    private const int ConqueringWave = 1;
    private const int ConqueringTeamCredit = 5;

    public IReadOnlyList<SyncChannels.Reply> HandleConqueringRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            return rpc.Cmd() switch
            {
                ConqueringSyncRequest => [ConqueringReply(ConqueringSyncReply, [0u, 1u, 1u],
                    ConqueringSyncJson())],
                // The client asks for a new round when EnemyData is empty. Answering with the same
                // ladder (nine empty enemy rows) is what stops that retry; it does not start a fight.
                ConqueringNewRoundRequest => [ConqueringReply(ConqueringNewRoundReply, [0u],
                    ConqueringSyncJson())],
                ConqueringBattleStartRequest => [ConqueringReply(ConqueringBattleStartReply,
                    [ConqueringBattleStartError])],
                ConqueringBattleEndRequest => [ConqueringReply(ConqueringBattleEndReply,
                    [ConqueringBattleEndError])],
                ConqueringRewardRequest => [ConqueringReply(ConqueringRewardReply,
                    [ConqueringRewardError])],
                ConqueringRestartRequest => [ConqueringReply(ConqueringRestartReply,
                    [ConqueringRestartError])],
                ConqueringBcRestartRequest => [ConqueringReply(ConqueringBcRestartReply,
                    [ConqueringRestartError])],
                ConqueringTeamEditRequest => [ConqueringReply(ConqueringTeamEditReply,
                    [ConqueringTeamEditError])],
                ConqueringRecommendRequest => [ConqueringReply(ConqueringRecommendReply, [0u, 1u, 1u],
                    ConqueringRecommendJson())],
                _ => [],
            };
        }
    }

    /// <summary>
    /// One ConqueringSyncData. The ladder is wave 1's nine stages; the account's fielded party is
    /// both the prototype map and the default team. Enemy rows carry no roles or levels because no
    /// design table names them; the panel only needs the rows to exist, and the battle is refused.
    /// </summary>
    private string ConqueringSyncJson()
    {
        var party = TrainingParty();
        var roles = new JsonObject();
        var uids = new JsonArray();
        foreach (var roleId in party)
        {
            var (orbment, quartz) = OrbmentState.CardArrays(_progress, roleId);
            var (equipment, equipmentLevels) = EquipmentState.InnateArrays(_progress, roleId);
            var payload = JsonNode.Parse(StarterData.RoleUpdateFor(
                roleId, orbment, quartz, equipment, equipmentLevels,
                EquipmentState.WornItemsJson(_progress, roleId), _progress.RoleLevel(roleId),
                _progress.IsRoleLocked(roleId), _progress.DesignOf,
                behavior: RoleBehaviorFor(roleId),
                kizuna: RoleStats.KizunaCardOf(_progress, roleId)))!;
            roles[roleId.ToString()] = payload["roles_data"]![roleId.ToString()]!.DeepClone();
            uids.Add(roleId.ToString());
        }

        var team = new JsonObject
        {
            ["id"] = 0,
            ["credit"] = ConqueringTeamCredit,
            ["ori_role_uids"] = uids.DeepClone(),
            ["cur_role_uids"] = uids.DeepClone(),
        };

        var enemies = new JsonArray();
        foreach (var _ in ConqueringTables.StagesOf(ConqueringWave))
        {
            enemies.Add(new JsonObject
            {
                ["score"] = 0,
                ["gift_box"] = 0,
                ["roles"] = new JsonArray(),
                ["levels"] = new JsonArray(),
            });
        }

        var root = new JsonObject
        {
            ["in_period"] = 1,
            ["max_credit"] = ConqueringTeamCredit,
            ["cur_credit"] = ConqueringTeamCredit,
            ["stage"] = 0,
            ["reward"] = 0,
            ["count"] = 0,
            ["roles_prototype"] = roles,
            ["roles_status"] = new JsonObject(),
            ["enemy_data"] = enemies,
            ["team_data"] = new JsonObject { ["0"] = team },
            ["bc_refresh_count"] = 0,
            ["stage_wave"] = ConqueringWave,
            ["shop_id"] = 0,
            ["team_credit_max"] = ConqueringTeamCredit,
            ["helper_role_data"] = new JsonObject(),
            ["use_helper_role"] = new JsonObject(),
        };
        return root.ToJsonString();
    }

    /// <summary>
    /// The recommend reply has no roster to recommend. The shape still has to be complete because
    /// <c>ConqueringRecommendSyncData.ConvertSyncData</c> walks <c>team_data</c> unconditionally.
    /// </summary>
    private static string ConqueringRecommendJson() => new JsonObject
    {
        ["stage_id"] = 1,
        ["stage_wave"] = ConqueringWave,
        ["team_data"] = new JsonObject(),
        ["player_data"] = new JsonObject(),
        ["player_level"] = new JsonObject(),
    }.ToJsonString();

    private static SyncChannels.Reply ConqueringReply(uint cmd, uint[] ints, params string[] json) =>
        new(RpcChannels.S2C_PlayerConquering, cmd, IntArgs: ints, Json: json, EchoId: true);
}

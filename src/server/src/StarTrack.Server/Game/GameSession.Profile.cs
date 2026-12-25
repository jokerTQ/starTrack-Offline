using System.Text.Json;
using StarTrack.Server.Channels;
using static StarTrack.Server.Game.EarlyMainlineData;

namespace StarTrack.Server.Game;

/// <summary>
/// The account's 行动代号 (General sync + the profile's 保存 -> 确定 request).
///
/// The client owns the profile screen and reads every field back off one general sync frame:
/// <c>PlayerGeneral.HandleSyncCmd</c> copies <c>name</c> and <c>change_name_cnt</c> out of it, the
/// profile locks the name field and hides 保存 once the count is not 0, and the guild roster prints
/// the same name. Nothing else in the protocol carries it, so the save is the only copy and the
/// sync is the only way back.
/// </summary>
public sealed partial class GameSession
{
    private const uint GeneralSyncReply = 512;
    private const uint NameReply = 529;
    private const int NameRefused = 2;

    /// <summary>
    /// What the client shows for this account's name. The empty save is the pre-naming state, which
    /// keeps the placeholder every earlier build was synced with.
    /// </summary>
    internal string PlayerDisplayName =>
        string.IsNullOrEmpty(_progress.PlayerName) ? SyncChannels.GeneralName : _progress.PlayerName;

    /// <summary>
    /// PlayerGeneral sync. The frame is a plain object rather than System.Text.Json's anonymous-type
    /// naming, because every key is read verbatim by Newtonsoft and any rename (change_name_cnt,
    /// checkpoint_id) would silently reset what the client believes.
    /// </summary>
    public string GeneralSyncData()
    {
        lock (_progress)
        {
            var name = JsonSerializer.Serialize(PlayerDisplayName);
            // CheckpointId.ExplorationBattle = 17. SceneSync reads this once after the login syncs
            // and routes to the exploration scene, which waits for the battle-start event that the
            // 214 answer to 144 provides.
            var checkpoint = _battleResumePending ? 17 : 0;
            return $$"""{"acc":{{JsonSerializer.Serialize(Account)}},"uid":"{{SyncChannels.GeneralUid}}","ptype":0,"pid":"","authority":{"acc_enabled":false,"gm_enabled":true,"console_enabled":true},"checkpoint_id":{{checkpoint}},"name":{{name}},"teamname":"","context":"","tutorial":{{JsonSerializer.Serialize(TutorialSyncJson())}},"login":0,"first_login":0,"last_login":0,"last_lv_up_time":0,"change_name_cnt":{{_progress.NameChangeCount}},"design_timestamps":null,"is_first_login":0,"age":0,"sex":0,"area":0,"icon":0,"servers":{},"acc_enabled":0,"gm_enabled":0,"console_enabled":0}""";
        }
    }

    /// <summary>
    /// The battle guide's entry page. It stays in the read set even on a fresh account: the opening
    /// fight pushes 7/8/32/38 over 528 itself, and panel_battle would queue 32 on its own the first
    /// time it opens, which would make that book five pages long.
    /// </summary>
    private const int BattlePanelTutorial = 32;

    /// <summary>
    /// The `tutorial` field of the general sync: a JSON object the client reads as its dictionary of
    /// pages already shown (<c>PlayerGeneral.HandleSyncCmd</c> deserializes it into
    /// <c>Dictionary&lt;string, uint&gt;</c>). It is the only thing that stops
    /// <c>OnTutorialByPanelName</c> from queueing a panel's book again, and it is the only way the
    /// server can tell the client a page was seen -- the 272 the client sends is not recorded on its
    /// side. Values are 1 for every page, the shape the package shipped with.
    /// </summary>
    private string TutorialSyncJson()
    {
        var pages = new SortedSet<int>(_progress.SeenTutorials) { BattlePanelTutorial };
        return "{" + string.Join(",", pages.Select(page => $"\"{page}\":1")) + "}";
    }

    /// <summary>
    /// RequestServerChangeName (General 275), the 保存 -> 确定 click of the naming beat. The name is
    /// saved exactly once: the client's own gate is <c>change_name_cnt == 0</c>, and the second
    /// attempt is refused with the reply the client draws message 147 from. A name another account
    /// already holds is refused the same way, which is the same duplicate-name warning.
    ///
    /// The 512 sync rides in the same batch so <c>NameSubmitCallBack</c>'s listener runs
    /// <c>ProfileSync</c> with the new name and the count: that is what locks the field and takes
    /// 保存 away, without waiting for the next scene. The beat's own completion and the 支援 guide
    /// (9004) follow, exactly as a later login would settle them.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleNameChange(string? requested)
    {
        lock (_progress)
        {
            var name = requested?.Trim() ?? "";
            if (name.Length == 0 || _progress.NameChangeCount > 0)
                return
                [
                    new(RpcChannels.S2C_PlayerGeneral, NameReply,
                        IntArgs: [(uint)NameRefused]),
                ];

            if (_claimPlayerName is { } claim)
            {
                if (!claim(name))
                    return
                    [
                        new(RpcChannels.S2C_PlayerGeneral, NameReply,
                            IntArgs: [(uint)NameRefused]),
                    ];
            }
            else
            {
                _progress.PlayerName = name;
            }
            _progress.NameChangeCount++;
            var replies = new List<SyncChannels.Reply>
            {
                // SetName_Reply: one int (0 = ok, 2 = refused) and two strings, where an empty first
                // string is what makes UICardProfile send its own 95099 marker.
                new(RpcChannels.S2C_PlayerGeneral, NameReply, IntArgs: [0], Json: ["", ""]),
                new(RpcChannels.S2C_PlayerGeneral, GeneralSyncReply, Json: [GeneralSyncData()]),
            };

            var beat = NamingTutorialStep;
            if (beat is { Enabled: true } &&
                _progress.Quests.TryGetValue(beat.Quest, out var quest) &&
                quest.Status == QuestPending && LastStepIsSettled(beat.Quest, quest))
            {
                CompleteQuest(beat.Quest, replies);
            }

            // The 支援/招募 hint (9004) opens behind the naming beat; StartMapTutorial is the one
            // place that chain lives, and it is idempotent for an account already past it.
            replies.AddRange(StartMapTutorial());
            return replies;
        }
    }
}

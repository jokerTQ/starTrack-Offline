using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// One server-scripted battle, whichever board it is running.
///
/// The client owns the battle state machine but not its content: every unit action is a replay the
/// server streams back, so a board is a script plus the cast it was staffed from. Both scripts this
/// server has -- CN01's opening fight and a training stage's board -- are the same N-vs-N engine and
/// take their cast through <see cref="OpeningBattleScript.Start(OpeningBattleCast.Cast,
/// IReadOnlyDictionary{int, BattleTiming.Growth})"/>, so this is the part the channel drives without
/// knowing which fight it is holding.
/// </summary>
public interface IBattleScript
{
    bool Started { get; }
    bool Victory { get; }
    bool Finished { get; }
    string OpeningTimeline { get; }

    /// <summary>The cast this script runs; the channel reads it for account-gated opening frames.</summary>
    OpeningBattleCast.Cast Cast { get; }

    /// <summary>
    /// The frames 114 is answered with, alongside the opening timeline: the stats the board authors
    /// and the statuses standing at battle start. Empty for a board that authors neither.
    /// </summary>
    IReadOnlyList<SyncChannels.Reply> OpeningStatusFrames { get; }

    /// <summary>BattleInput's map_deployment, keyed by board order -- the tiles this script attacks from.</summary>
    string MapDeployment { get; }

    /// <summary>BattleInput's at_bonus array, which seeds the window every EndTurn rotates.</summary>
    string AtBonusSeedJson { get; }

    /// <summary>The role id of the unit at the front of the timeline, whose tutorial beat is up.</summary>
    int FrontRoleId { get; }

    void Start();

    /// <summary>
    /// 109: the turn starts. The AT bonus's restore rows are played here as one BattleAttackInfo in
    /// the 211 payload, because the client's HUD only refreshes an AttrUpdate when an attack perform
    /// command runs. The non-restore rows still arm their flags in the action's BeginTurn.
    /// </summary>
    IReadOnlyList<SyncChannels.Reply> PlayTurnStart();

    IReadOnlyList<SyncChannels.Reply> PlayTurn(int aiMode);

    /// <summary>
    /// 101: the player committed to a row off the command wheel, named in strargs[2]. The attacker
    /// is strargs[0]'s first order (1-based): for a normal pick it is the timeline's front, but an
    /// S BREAK lets the player spend another party member's bar on an ally's beat.
    /// </summary>
    IReadOnlyList<SyncChannels.Reply> PlayManualAttack(
        int skillId, IReadOnlyList<int>? targetOrders = null, int? targetX = null, int? targetY = null,
        int? attackerOrder = null);

    /// <summary>103: the player committed to an art, whose row may carry a chant before the damage.</summary>
    IReadOnlyList<SyncChannels.Reply> PlaySpell(int skillId, int? targetX = null, int? targetY = null);

    /// <summary>
    /// 108: the player picked the unit that will S BREAK, named by intargs[0] as a 1-based board
    /// order. The scraft itself arrives as the following 101.
    /// </summary>
    IReadOnlyList<SyncChannels.Reply> PlaySBreak(int spellerOrder = 0);

    /// <summary>106: ItemUIState's Param1 skill, paid with the item's own Delay instead of CP/EP.</summary>
    IReadOnlyList<SyncChannels.Reply> PlayItem(int skillId, int delay,
        IReadOnlyList<int>? targetOrders = null, int? targetX = null, int? targetY = null);

    /// <summary>
    /// The item-use passive roll: true means the bag cell is not spent. Read before PlayItem, while
    /// the active unit still belongs to the request.
    /// </summary>
    bool RollItemSave();

    IReadOnlyList<SyncChannels.Reply> PlayRetreat();
    IReadOnlyList<SyncChannels.Reply> PlayWait();
    IReadOnlyList<SyncChannels.Reply> PlayMove(int x, int y);
    IReadOnlyList<SyncChannels.Reply> ForceEnd();
    bool TryFinish();
}

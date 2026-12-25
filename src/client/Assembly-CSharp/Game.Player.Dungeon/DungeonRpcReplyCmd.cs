using Game.Player.Dungeon.Handler;

namespace Game.Player.Dungeon
{
	public class DungeonRpcReplyCmd
	{
		[DungeonRpcHandle(typeof(EnterDungeonHandler))]
		public const int REPLY_ENTER_DUNGEON = 256;

		[DungeonRpcHandle(typeof(GoToNextFloorHandler))]
		public const int REPLY_GO_TO_NEXT = 257;

		[DungeonRpcHandle(typeof(ReplyInteractHandler))]
		public const int REPLY_INTERACT = 258;

		[DungeonRpcHandle(typeof(RewardHandler))]
		public const int REPLY_REWARD = 259;

		[DungeonRpcHandle(typeof(UpdateSectionHandler))]
		public const int REPLY_UPDATE_SECTION_INFO = 260;

		[DungeonRpcHandle(typeof(ExitGameHandler))]
		public const int REPLY_EXIT_DUNGEON = 261;

		[DungeonRpcHandle(typeof(ReplyInstanceListHandler))]
		public const int REPLY_LIST = 262;

		[DungeonRpcHandle(typeof(RoleStatusUpdateHandler))]
		public const int REPLY_ROLE_STATUS_UPDATE = 264;

		[DungeonRpcHandle(typeof(SkillHandler))]
		public const int REPLY_SKILL = 272;

		[DungeonRpcHandle(typeof(LeavePressureHandler))]
		public const int REPLY_LEAVE_PRESSURE = 273;

		[DungeonRpcHandle(typeof(ReplyGameStart))]
		public const int REPLY_GAME_START = 276;

		[DungeonRpcHandle(typeof(ReplyBreakBoxHandler))]
		public const int REPLY_BREAK_BOX = 278;

		[DungeonRpcHandle(typeof(ReplyWipeOutHandler))]
		public const int REPLY_WIPE_OUT = 281;

		[DungeonRpcHandle(typeof(ReplyAddSkillIdHandler))]
		public const int REPLY_ADD_SKILL_ID = 288;

		[DungeonRpcHandle(typeof(ReplyCheckSkillIdHandler))]
		public const int REPLY_CHECK_SKILL_ID = 289;

		[DungeonRpcHandle(typeof(RemoveInteractHandler))]
		public const int REMOVE_INTERACT = 514;

		[DungeonRpcHandle(typeof(SalvageHandler))]
		public const int REPLY_SALVAGE = 515;

		[DungeonRpcHandle(typeof(BattleEndTriggerHandler))]
		public const int REPLY_BATTLE_END_TRIGGER = 516;

		[DungeonRpcHandle(typeof(PlayerBehaviorStatusHandler))]
		public const int REPLY_PLAYER_STATUS = 519;

		[DungeonRpcHandle(typeof(PlayerBehaviorStatusHandler))]
		public const int REPLY_PLAYER_STATUS_END = 520;

		[DungeonRpcHandle(typeof(LoseItemHandler))]
		public const int REPLY_LOSE_ITEM = 529;

		[DungeonRpcHandle(typeof(TeamOrderModifyHandler))]
		public const int REPLY_TEAM_ORDER_MODIFY = 532;

		[DungeonRpcHandle(typeof(InteractTriggerCached))]
		public const int INTERACT_TRIGGER_CACHED = 533;

		[DungeonRpcHandle(typeof(ReplyPlayerTransport))]
		public const int REPLY_PLAYER_TRANSPORT = 534;

		[DungeonRpcHandle(typeof(TimeCtrlHandler))]
		public const int REPLY_TIME_CTRL = 768;

		[DungeonRpcHandle(typeof(ErrorHandler))]
		public const int REPLY_ERROR = 2457;

		[DungeonRpcHandle(typeof(InfoDumpHandler))]
		public const int REPLY_DUMP_INFO = 4096;
	}
}

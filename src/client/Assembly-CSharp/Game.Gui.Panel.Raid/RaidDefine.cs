namespace Game.Gui.Panel.Raid
{
	public static class RaidDefine
	{
		public enum ROOM
		{
			STAGE = 1,
			DIFFICULTY,
			CONDICTION,
			MEMBER_COUNT,
			ROOM_UID,
			OWNER_UID,
			ENTER_KEY,
			FIGHTING
		}

		public const int STAGE_MENU_SHOW_LIMIT = 6;

		public const int STAGE_NUM = 10;

		public const int ROOM_PLAYER_MAX = 4;

		public const string ATTACKER_ICON = "ui_teambattle_attacker";

		public const string MAGICIAN_ICON = "ui_teambattle_magicain";

		public const string DEFENDER_ICON = "ui_teambattle_defender";

		public const string LEADER_ICON = "ui_teambattle_leader";

		public const int ATTACKER_TEXT = 200009601;

		public const int MAGICIAN_TEXT = 200009602;

		public const int DEFENDER_TEXT = 200009603;

		public const int LEADER_TEXT = 200009604;

		public const int PREPARING_TEXT = 200009605;

		public const int READY_TEXT = 200009606;

		public const int READY_CANCEL_TEXT = 200009607;

		public const int GO_TEXT = 200009608;

		public static int[] raidCondition = new int[3] { 1, 2, 4 };

		public static int[] raidDifficulty = new int[3] { 1, 2, 4 };
	}
}

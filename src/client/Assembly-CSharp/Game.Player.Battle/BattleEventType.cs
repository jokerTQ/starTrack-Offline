namespace Game.Player.Battle
{
	public static class BattleEventType
	{
		public const int SERVER_END_RECEIVED = 1;

		public const int SERVER_START_RECEIVED = 2;

		public const int SERVER_ATTACK_RECEIVED = 3;

		public const int SERVER_RETREAT_RECEIVED = 4;

		public const int SERVER_SPELL_RECEIVED = 5;

		public const int SERVER_MOVE_RECEIVED = 6;

		public const int SERVER_WAIT_RECEIVED = 7;

		public const int SERVER_SBREAK_RECEIVED = 8;

		public const int SERVER_END_REWARD_RECEIVED = 9;

		public const int SERVER_START_TURN_RECEIVED = 10;

		public const int SERVER_CONTINUE_RECEIVED = 11;

		public const int SERVER_ROLE_STATUS_FLAG_RECEIVED = 12;

		public const int SERVER_SINGLE_RETREAT_RECEIVED = 13;

		public const int SERVER_RETARGET_RECEIVED = 14;

		public const int SERVER_OPENING_SKILL_RECEIVED = 15;

		public const int SERVER_CHANGE_RECEIVED = 16;

		public const int SERVER_TARRY_CHANGE_RECEIVED = 17;

		public const int SERVER_SPELLING_TARRY_CHANGE_RECEIVED = 18;

		public const int SERVER_RETREAT_RATE_CHANGE_RECEIVED = 19;

		public const int SERVER_ITEM_RANGE_RECEIVED = 20;

		public const int SERVER_TOTAL_DAMAGE_RECEIVED = 21;

		public const int SERVER_RESET_CHECKPOINT = 22;

		public const int SERVER_SHOW_LOADING = 23;

		public const int SERVER_REQUEST_ACTION = 24;

		public const int CLIENT_LOADING_START = 65533;

		public const int CLIENT_LOADING_END = 65534;

		public const int SERVER_BATTLE_RPC_ERROR = 65535;
	}
}

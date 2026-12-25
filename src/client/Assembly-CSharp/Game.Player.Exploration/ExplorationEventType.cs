namespace Game.Player.Exploration
{
	public static class ExplorationEventType
	{
		public const int SERVER_SYNC_RECEIVED = 1;

		public const int SERVER_MAP_STATUS_CHANGE = 2;

		public const int SERVER_CITY_STATUS_CHANGE = 3;

		public const int SERVER_DISTRICT_STAUTS_CHANGE = 4;

		public const int EXPLORATION_RPC_ERROR = 5;

		public const int DISTRICT_EVENT_CHECK_SUCCESS = 9;

		public const int DISTRICT_EVENT_CHECK_FAIL = 16;

		public const int WORLD_EVENT_CHECK_SUCCESS = 17;

		public const int WORLD_EVENT_CHECK_FAIL = 18;
	}
}

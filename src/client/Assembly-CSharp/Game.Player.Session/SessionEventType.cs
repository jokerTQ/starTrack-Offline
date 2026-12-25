namespace Game.Player.Session
{
	public static class SessionEventType
	{
		public const int SESSION_DISCONNECTED = 1;

		public const int SESSION_LOGGED_IN = 2;

		public const int SESSION_LOGGED_OUT = 3;

		public const int SESSION_CONCURRENT = 4;

		public const int SESSION_TOO_MANY_HEARTBEATS_LOST = 5;

		public const int SESSION_QUEUE_NORMAL = 6;

		public const int SESSION_QUEUE_CLIENT_CHANGED = 7;

		public const int SESSION_QUEUE_ERROR = 8;

		public const int SESSION_RECONNECT = 9;
	}
}

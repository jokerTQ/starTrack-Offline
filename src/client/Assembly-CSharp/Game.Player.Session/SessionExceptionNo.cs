namespace Game.Player.Session
{
	public static class SessionExceptionNo
	{
		public const int SESSION_ASYNC_OP_TIMEOUT = 1;

		public const int SESSION_ASYNC_OP_ERROR = 2;

		public const int ALREADY_ESTABLISHING = 3;

		public const int ALREADY_ESTABLISHED = 4;

		public const int ALREADY_DISCONNECTED = 5;

		public const int ALREADY_CONNECTING = 16;

		public const int ALREADY_CONNECTED = 17;

		public const int CONNECT_TIMEOUT = 18;

		public const int CONNECT_ERROR = 19;

		public const int NOT_YET_CONNECTED = 32;

		public const int ALREADY_LOGGING_IN = 33;

		public const int ALREADY_LOGGED_IN = 34;

		public const int LOGIN_TIMEOUT = 35;

		public const int LOGIN_LIMIT_REACHED = 36;

		public const int LOGIN_AUTH_FAILED = 37;

		public const int LOGIN_ERROR = 38;

		public const int QUEUE_INVALID_STATUS = 48;

		public const int QUEUE_ERROR = 49;
	}
}

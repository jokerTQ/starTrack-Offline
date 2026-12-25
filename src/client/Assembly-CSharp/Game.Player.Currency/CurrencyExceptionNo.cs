namespace Game.Player.Currency
{
	public static class CurrencyExceptionNo
	{
		public const int BAD_DEPOSIT_AMOUNT = 1;

		public const int BAD_WITHDRAW_AMOUNT = 2;

		public const int BALANCE_OVERFLOW = 3;

		public const int BALANCE_UNDERFLOW = 4;

		public const int RPC_ASYNC_OP_TIMEOUT = 16;

		public const int RPC_ASYNC_OP_ERROR = 17;

		public const int RPC_COOLDOWN_NOT_OVER = 32;

		public const int RPC_UNKNOWN_ERROR = 33;
	}
}

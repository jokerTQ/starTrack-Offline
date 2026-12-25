using Game.Core.Common;

namespace Game.Player.Currency
{
	public sealed class CurrencyException : ExceptionBase
	{
		public CurrencyException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return "Bad deposit amount";
			case 2:
				return "Bad withdraw amount";
			case 3:
				return "Balance will overflow";
			case 4:
				return "Balance will underflow";
			case 16:
				return "RPC async operation timeout";
			case 17:
				return $"RPC async operation error: {args[0]}";
			case 32:
				return "RPC cooldown is not over";
			case 33:
				return $"RPC unknown error: (0x{(int)args[0]:X4})";
			default:
				return string.Empty;
			}
		}
	}
}

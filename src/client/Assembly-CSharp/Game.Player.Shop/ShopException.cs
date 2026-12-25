using Game.Core.Common;

namespace Game.Player.Shop
{
	public sealed class ShopException : ExceptionBase
	{
		public ShopException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 18:
				return "open shop error";
			case 19:
				return "buy item error";
			case 20:
				return "sell item error";
			case 21:
				return "sell sepith error";
			case 22:
				return "combine quartz error";
			case 16:
				return "RPC cooldown is not over";
			case 17:
				return $"RPC unknown error: (0x{(int)args[0]:X4})";
			default:
				return string.Empty;
			}
		}
	}
}

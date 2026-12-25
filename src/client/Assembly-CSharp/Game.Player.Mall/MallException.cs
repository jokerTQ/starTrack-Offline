using Game.Core.Common;

namespace Game.Player.Mall
{
	public sealed class MallException : ExceptionBase
	{
		public MallException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 18:
				return "sync error";
			case 19:
				return "buy illegal goods error";
			case 20:
				return "buy illegal preiod error";
			case 21:
				return "buy illegal times error";
			case 22:
				return "buy insufficient error";
			case 23:
				return "bonus mail id not exist";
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

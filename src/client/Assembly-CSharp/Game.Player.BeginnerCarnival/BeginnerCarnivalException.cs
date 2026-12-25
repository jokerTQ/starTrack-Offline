using Game.Core.Common;

namespace Game.Player.BeginnerCarnival
{
	public sealed class BeginnerCarnivalException : ExceptionBase
	{
		public BeginnerCarnivalException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 16:
				return "RPC async operation timeout";
			case 17:
				return $"RPC async operation error: {args[0]}";
			case 32:
				return "RPC cooldown is not over";
			case 33:
				return $"RPC unknown error: (0x{(int)args[0]:X4})";
			case 34:
				return "beginner carnival data sync error";
			case 35:
				return "beginner carnival receiving error";
			case 36:
				return "beginner carnival start error";
			default:
				return string.Empty;
			}
		}
	}
}

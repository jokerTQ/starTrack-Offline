using Game.Core.Common;

namespace Game.Player.Conquering
{
	public sealed class ConqueringException : ExceptionBase
	{
		public ConqueringException(int no, params object[] args)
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
				return "conquering data sync error";
			case 35:
				return "conquering new round error";
			case 36:
				return "conquering start battle error";
			case 37:
				return "conquering end battle error";
			case 38:
				return "conquering reward receiving error";
			case 39:
				return "conquering restarting error";
			default:
				return string.Empty;
			}
		}
	}
}

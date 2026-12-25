using Game.Core.Common;

namespace Game.Player.Status
{
	public sealed class StatusException : ExceptionBase
	{
		public StatusException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return $"Status '{args[0]}' not found in pool '{args[1]}'";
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

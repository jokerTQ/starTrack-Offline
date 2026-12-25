using Game.Core.Common;

namespace Game.Player.General
{
	public sealed class GeneralException : ExceptionBase
	{
		public GeneralException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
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

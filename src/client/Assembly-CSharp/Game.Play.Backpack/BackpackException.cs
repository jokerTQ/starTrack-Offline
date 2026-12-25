using Game.Core.Common;

namespace Game.Play.Backpack
{
	public class BackpackException : ExceptionBase
	{
		public BackpackException(int no, params object[] args)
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
				return $"RPC json decode error: {args[0]}";
			case 35:
				return "RPC include not feedable item";
			default:
				return string.Empty;
			}
		}
	}
}

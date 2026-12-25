using Game.Core.Common;

namespace Game.Player.TrainingEvent
{
	public sealed class TrainingEventException : ExceptionBase
	{
		public TrainingEventException(int no, params object[] args)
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
				return "training event sync error";
			case 35:
				return "training event execute error";
			case 36:
				return "training event purchase error";
			case 37:
				return "training event rush error";
			default:
				return string.Empty;
			}
		}
	}
}

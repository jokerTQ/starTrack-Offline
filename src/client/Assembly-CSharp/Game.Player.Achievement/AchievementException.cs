using Game.Core.Common;

namespace Game.Player.Achievement
{
	public sealed class AchievementException : ExceptionBase
	{
		public AchievementException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return "invalid achievement handler";
			case 2:
				return "achievement model is not yet ready";
			case 16:
				return "RPC async operation timeout";
			case 17:
				return $"RPC async operation error: {args[0]}";
			case 32:
				return $"RPC {(int)args[0]} cooldown is not over";
			case 33:
				return $"RPC unknown error: (0x{(int)args[0]:X4})";
			case 34:
				return "achievement initial error";
			case 35:
				return "achievement poll error";
			case 36:
				return "achievement reward error";
			case 37:
				return "achievement reward all error";
			case 38:
				return "achievement role exchange data receiving error";
			case 39:
				return "achievement sharing notification error";
			default:
				return string.Empty;
			}
		}
	}
}

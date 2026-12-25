using Game.Core.Common;

namespace Game.Player.Level
{
	public sealed class LevelException : ExceptionBase
	{
		public LevelException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return $"level type '{(LevelType)(int)args[0]}' not found";
			case 2:
				return $"level UID '{(string)args[0]}' not found";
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

using Game.Core.Common;

namespace Game.Player.MonsterBook
{
	public sealed class MonsterBookException : ExceptionBase
	{
		public MonsterBookException(int no, params object[] args)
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
			case 18:
				return "RPC combat info all error";
			case 19:
				return "RPC combat info part error";
			default:
				return string.Empty;
			}
		}
	}
}

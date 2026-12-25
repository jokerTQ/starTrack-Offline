using Game.Core.Common;

namespace Game.Player.Arena
{
	public sealed class ArenaException : ExceptionBase
	{
		public ArenaException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}

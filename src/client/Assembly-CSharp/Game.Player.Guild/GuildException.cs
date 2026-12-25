using Game.Core.Common;

namespace Game.Player.Guild
{
	public sealed class GuildException : ExceptionBase
	{
		public GuildException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}

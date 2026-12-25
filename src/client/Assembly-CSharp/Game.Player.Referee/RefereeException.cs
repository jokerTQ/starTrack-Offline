using Game.Core.Common;

namespace Game.Player.Referee
{
	public sealed class RefereeException : ExceptionBase
	{
		public RefereeException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}

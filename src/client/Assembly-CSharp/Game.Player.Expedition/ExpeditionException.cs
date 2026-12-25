using Game.Core.Common;

namespace Game.Player.Expedition
{
	public sealed class ExpeditionException : ExceptionBase
	{
		public ExpeditionException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}

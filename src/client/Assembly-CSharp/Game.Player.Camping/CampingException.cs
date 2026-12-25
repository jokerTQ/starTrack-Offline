using Game.Core.Common;

namespace Game.Player.Camping
{
	public sealed class CampingException : ExceptionBase
	{
		public CampingException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}

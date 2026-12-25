using Game.Core.Common;

namespace Game.Player.Challenge
{
	public sealed class ChallengeException : ExceptionBase
	{
		public ChallengeException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}

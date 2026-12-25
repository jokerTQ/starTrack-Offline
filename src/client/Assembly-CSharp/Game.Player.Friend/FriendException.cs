using Game.Core.Common;

namespace Game.Player.Friend
{
	public sealed class FriendException : ExceptionBase
	{
		public FriendException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}

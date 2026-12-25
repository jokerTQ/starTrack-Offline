using Game.Core.Common;

namespace Game.Player.ChatRoom
{
	public sealed class ChatRoomException : ExceptionBase
	{
		public ChatRoomException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			return string.Empty;
		}
	}
}

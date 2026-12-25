using TitanStack;

namespace Game.Player.Session
{
	public class SessionQueueEventArgs
	{
		public QueueReplyStatus Status { get; set; }

		public int Index { get; set; }

		public int WaitTime { get; set; }
	}
}

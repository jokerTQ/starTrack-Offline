using Game.Core.Event;

namespace Game.Player.EndlessTower
{
	public sealed class PlayerEndlessTowerEvent : EventBase
	{
		public int ErrorNo { get; private set; }

		public bool WipeOut { get; set; }

		public object[] Args { get; private set; }

		public PlayerEndlessTowerEvent(int errorNo, params object[] args)
		{
			ErrorNo = errorNo;
			Args = args;
		}

		public T GetArgs<T>(int index)
		{
			if (Args == null || index >= Args.Length)
			{
				return default(T);
			}
			return (T)Args[index];
		}
	}
}

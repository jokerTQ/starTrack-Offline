using Game.Core.Event;

namespace Game.Player.Battle
{
	public sealed class BattleEvent : EventBase
	{
		public object EventArg { get; private set; }

		public object[] EventArgs { get; private set; }

		public BattleEvent(params object[] eventArgs)
		{
			if (eventArgs != null && eventArgs.Length > 0)
			{
				EventArg = eventArgs[0];
			}
			EventArgs = eventArgs;
		}
	}
}

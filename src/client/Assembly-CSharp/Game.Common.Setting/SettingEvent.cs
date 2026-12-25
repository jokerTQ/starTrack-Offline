using Game.Core.Event;

namespace Game.Common.Setting
{
	public sealed class SettingEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public SettingEvent()
		{
		}

		public SettingEvent(object eventArgs)
		{
			EventArgs = eventArgs;
		}
	}
}

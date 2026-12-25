using Game.Core.Event;

namespace Game.Gui.Component.Common
{
	public class UILvExpEvent : EventBase
	{
		public bool IsLvUp { get; private set; }

		public UILvExpEvent(bool lvUp)
		{
			IsLvUp = lvUp;
		}
	}
}

using Game.Core.Event;

namespace Game.Core.Gui.Panel
{
	public sealed class PanelGroupEvent : EventBase
	{
		public int Group { get; private set; }

		public PanelRes PanelRes { get; private set; }

		public PanelGroupEvent(int group, PanelRes res)
		{
			Group = group;
			PanelRes = res;
		}
	}
}

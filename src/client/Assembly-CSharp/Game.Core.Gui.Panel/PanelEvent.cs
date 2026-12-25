using Game.Core.Event;

namespace Game.Core.Gui.Panel
{
	public sealed class PanelEvent : EventBase
	{
		public string PanelName { get; private set; }

		public PanelEvent(string panelName)
		{
			PanelName = panelName;
		}
	}
}

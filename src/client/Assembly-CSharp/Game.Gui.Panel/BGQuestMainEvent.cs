using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class BGQuestMainEvent : EventBase
	{
		public int Id;

		public BGQuestMainEvent()
		{
		}

		public BGQuestMainEvent(int id)
		{
			Id = id;
		}
	}
}

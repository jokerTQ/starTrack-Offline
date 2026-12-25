using Game.Core.Event;

namespace Game.Exploration
{
	public sealed class DistrictObjEvent : EventBase
	{
		public int id;

		public int eventID;

		public DistrictObjEvent(int id, int eventID)
		{
			this.id = id;
			this.eventID = eventID;
		}
	}
}

using System;

namespace Game.Avg
{
	[Serializable]
	public class Option
	{
		public int strID;

		public int avgID;

		public int eventID;

		public Option()
		{
		}

		public Option(int strID, int avgID, int eventID)
		{
			this.avgID = avgID;
			this.strID = strID;
			this.eventID = eventID;
		}
	}
}

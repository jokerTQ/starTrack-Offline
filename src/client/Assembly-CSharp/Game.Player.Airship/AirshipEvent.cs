using System.Collections.Generic;
using Game.Core.Event;

namespace Game.Player.Airship
{
	public sealed class AirshipEvent : EventBase
	{
		public int ItemID;

		public int Count;

		public int ProductType;

		public Dictionary<int, int> ProductionList;

		public Dictionary<int, Dictionary<int, int>> resultList;

		public object EventArgs { get; private set; }

		public AirshipEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}

		public AirshipEvent(Dictionary<int, Dictionary<int, int>> resultList)
		{
			this.resultList = resultList;
		}

		public AirshipEvent(int itemID, int count)
		{
			ItemID = itemID;
			Count = count;
		}

		public AirshipEvent(Dictionary<int, int> list, int prductType)
		{
			ProductionList = list;
			ProductType = prductType;
		}
	}
}

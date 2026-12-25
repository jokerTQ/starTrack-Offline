using System.Collections.Generic;
using Game.Core.Event;

namespace Game.Player.Backpack
{
	public sealed class BackpackEvent : EventBase
	{
		public int cbpType;

		public int slotId;

		public int itemId;

		public int amount;

		public Dictionary<int, int> modifyItems;

		public object EventArgs { get; private set; }

		public BackpackEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}

		public BackpackEvent(int cbpType, int slotId, int itemId, int amount)
		{
			this.cbpType = cbpType;
			this.slotId = slotId;
			this.itemId = itemId;
			this.amount = amount;
		}

		public BackpackEvent(int cbpType, Dictionary<int, int> items)
		{
			EventArgs = cbpType;
			modifyItems = items;
		}
	}
}

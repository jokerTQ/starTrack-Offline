using System.Collections.Generic;
using Game.Item;

namespace Game.Player.Backpack
{
	public class BackpackStruct
	{
		public Dictionary<int, ItemStruct> items;

		public BackpackStruct()
		{
			items = new Dictionary<int, ItemStruct>();
		}
	}
}

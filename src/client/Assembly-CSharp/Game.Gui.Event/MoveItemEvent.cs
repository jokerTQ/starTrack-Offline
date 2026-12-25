using Game.Core.Event;
using UnityEngine;

namespace Game.Gui.Event
{
	public class MoveItemEvent : EventBase
	{
		public static readonly int ITEM_ON_DRAG = 1;

		public static readonly int ITEM_ON_DROP = 2;

		public static readonly int ITEM_ON_MOVE = 3;

		public static readonly int ITEM_ON_LONG_PRESS = 4;

		public GameObject source { get; private set; }

		public GameObject clone { get; private set; }

		public GameObject dropSurface { get; private set; }

		public MoveItemEvent(GameObject go, GameObject clone)
		{
			source = go;
			this.clone = clone;
		}

		public MoveItemEvent(GameObject go, GameObject clone, GameObject surface)
		{
			source = go;
			this.clone = clone;
			dropSurface = surface;
		}
	}
}

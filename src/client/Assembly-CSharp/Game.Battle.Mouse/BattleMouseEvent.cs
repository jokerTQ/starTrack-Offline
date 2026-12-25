using Game.Battle.Map;
using Game.Core.Event;
using UnityEngine;

namespace Game.Battle.Mouse
{
	public class BattleMouseEvent : EventBase
	{
		public static readonly int LEFT_CLICK = 1;

		public static readonly int RIGHT_CLICK = 2;

		public static readonly int MOUSE_DRAG = 3;

		public static readonly int CLICK_LOCK = 4;

		public static readonly int TARGET_CANCEL = 5;

		public GameObject MouseTarget { get; set; }

		public GameObject ScreenCenter { get; set; }

		public MapTile Tile { get; set; }

		public BattleMouseEvent()
		{
		}

		public BattleMouseEvent(GameObject currObject)
		{
			MouseTarget = currObject;
			Tile = currObject.GetComponent<MapTile>();
		}

		public BattleMouseEvent(GameObject currObject, GameObject screenObject)
		{
			MouseTarget = currObject;
			ScreenCenter = screenObject;
			Tile = currObject.GetComponent<MapTile>();
		}
	}
}

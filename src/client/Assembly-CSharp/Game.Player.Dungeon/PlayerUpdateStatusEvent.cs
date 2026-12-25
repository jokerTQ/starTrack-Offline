using System.Collections.Generic;

namespace Game.Player.Dungeon
{
	public class PlayerUpdateStatusEvent
	{
		public List<int> StatusList { get; private set; }

		public bool IsAdd { get; private set; }

		public PlayerUpdateStatusEvent(List<int> statusList, bool isAdd)
		{
			StatusList = statusList;
			IsAdd = isAdd;
		}
	}
}

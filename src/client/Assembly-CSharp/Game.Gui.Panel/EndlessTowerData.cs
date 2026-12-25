using System.Collections.Generic;

namespace Game.Gui.Panel
{
	public class EndlessTowerData
	{
		public int cronID;

		public string titleName;

		public int bgID;

		public int energyType;

		public int progressiveDesignID;

		public int groupID;

		public int limitType;

		public List<int> limitParams = new List<int>();

		public string openTimeStr;

		public int lastClearStage;

		public int maxStage;
	}
}

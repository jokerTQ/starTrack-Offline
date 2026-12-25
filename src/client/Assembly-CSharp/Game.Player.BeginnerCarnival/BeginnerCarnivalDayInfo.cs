using System.Collections.Generic;

namespace Game.Player.BeginnerCarnival
{
	public class BeginnerCarnivalDayInfo
	{
		public int Day;

		public int DayBCID;

		public int ClearReward;

		public string MainTitle;

		public string SubTitle;

		public Dictionary<int, List<int>> RequestList;

		public Dictionary<int, int> CategoryTitle;

		public BeginnerCarnivalDayInfo()
		{
			Day = 0;
			DayBCID = 0;
			ClearReward = 0;
			MainTitle = string.Empty;
			SubTitle = string.Empty;
			RequestList = new Dictionary<int, List<int>>();
			CategoryTitle = new Dictionary<int, int>();
		}
	}
}

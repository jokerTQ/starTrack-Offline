using System.Collections.Generic;

namespace Game.Battle.TimeLine
{
	public class TimeLinePreData
	{
		public List<TimeLineData> New { get; private set; }

		public List<TimeLineData> Old { get; private set; }

		public TimeLinePreData(List<TimeLineData> newDatas, List<TimeLineData> oldDatas)
		{
			New = new List<TimeLineData>(newDatas);
			Old = new List<TimeLineData>(oldDatas);
		}
	}
}

using System;
using System.Collections.Generic;

namespace Game.Battle.Common
{
	public static class StateTimer
	{
		private static List<TimeData> TimeTabel = new List<TimeData>();

		private static List<TimeData> RemoveTabel = new List<TimeData>();

		public static void WaitForSeconds(float time, Action callBack)
		{
			if (callBack != null)
			{
				TimeTabel.Add(new TimeData(time, callBack));
			}
		}

		public static void Update()
		{
			for (int i = 0; i < TimeTabel.Count; i++)
			{
				TimeData timeData = TimeTabel[i];
				if (timeData.TimeOut)
				{
					timeData.Excute();
					RemoveTabel.Add(timeData);
				}
			}
			for (int j = 0; j < RemoveTabel.Count; j++)
			{
				TimeTabel.Remove(RemoveTabel[j]);
			}
			RemoveTabel.Clear();
		}

		public static void Quit()
		{
			TimeTabel.Clear();
		}
	}
}

using Game.Battle.Role;

namespace Game.Battle.TimeLine
{
	public class TimeLineData
	{
		private string Tag { get; set; }

		public BattleUnit Unit { get; private set; }

		public int Delay { get; set; }

		public string ViewDelay { get; private set; }

		public int ID { get; set; }

		public string Name => $"{Unit.Name} {Tag}";

		public string Log => $"{Name} {Delay}";

		public TimeLineData(BattleUnit unit, int delay)
		{
			Unit = unit;
			Delay = delay;
			Tag = string.Empty;
		}

		private TimeLineData(TimeLineData data, int delay)
		{
			Unit = data.Unit;
			ViewDelay = delay.ToString();
			Delay = data.Delay + delay;
			if (Delay < 0)
			{
				Delay = 0;
			}
			Tag = $"{data.Tag} (C)";
			ID = data.ID + 10000;
		}

		public void ClearTag()
		{
			Tag = string.Empty;
		}

		public TimeLineData Clone(int delay)
		{
			return new TimeLineData(this, delay);
		}
	}
}

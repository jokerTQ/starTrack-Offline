namespace Game.Common
{
	public class ExecuteCounter : LimitCounter
	{
		public int Interval
		{
			get
			{
				return base.MaxLimit;
			}
			set
			{
				base.MaxLimit = value;
			}
		}

		public ExecuteCounter(int interval)
			: base(interval)
		{
		}

		public ExecuteCounter()
			: this(0)
		{
		}

		public bool CountAndCheck()
		{
			Accumulate();
			bool isOverLimit = base.IsOverLimit;
			if (isOverLimit)
			{
				Reset();
			}
			return isOverLimit;
		}
	}
}

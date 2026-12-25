namespace Game.Common
{
	public class LimitCounter
	{
		protected int MaxLimit { get; set; }

		public int CurrCount { get; private set; }

		public bool IsOverLimit => CurrCount >= MaxLimit;

		public LimitCounter(int maxLimit)
		{
			MaxLimit = maxLimit;
		}

		public void Accumulate()
		{
			if (!IsOverLimit)
			{
				CurrCount++;
			}
		}

		public void Reset()
		{
			CurrCount = 0;
		}
	}
}

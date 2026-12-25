using TitanUtil;

namespace Game.Core.Common
{
	public class InstanceCounter
	{
		public string Name { get; private set; }

		public long Value { get; private set; }

		public InstanceCounter(string name)
		{
			Name = name;
			Value = 0L;
		}

		public void Increase()
		{
			Value++;
		}

		public void Decrease()
		{
			Value--;
			if (Value < 0)
			{
				Log.Warn("Counter '{0}' has negative value", Name);
			}
		}
	}
}

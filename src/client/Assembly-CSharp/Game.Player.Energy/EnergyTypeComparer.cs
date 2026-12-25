using System.Collections.Generic;

namespace Game.Player.Energy
{
	public class EnergyTypeComparer : IEqualityComparer<EnergyType>
	{
		private static EnergyTypeComparer _inst;

		public static EnergyTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new EnergyTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(EnergyType x, EnergyType y)
		{
			return x == y;
		}

		public int GetHashCode(EnergyType x)
		{
			return (int)x;
		}
	}
}

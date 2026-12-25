using System.Collections.Generic;

namespace Game.Core.Gui.Panel
{
	public class PanelControlOptionComparer : IEqualityComparer<PanelControlOption>
	{
		private static PanelControlOptionComparer _inst;

		public static PanelControlOptionComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new PanelControlOptionComparer();
				}
				return _inst;
			}
		}

		public bool Equals(PanelControlOption x, PanelControlOption y)
		{
			return x == y;
		}

		public int GetHashCode(PanelControlOption x)
		{
			return (int)x;
		}
	}
}

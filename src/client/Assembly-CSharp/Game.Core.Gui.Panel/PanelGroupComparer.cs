using System.Collections.Generic;

namespace Game.Core.Gui.Panel
{
	public class PanelGroupComparer : IEqualityComparer<PanelGroup>
	{
		private static PanelGroupComparer _inst;

		public static PanelGroupComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new PanelGroupComparer();
				}
				return _inst;
			}
		}

		public bool Equals(PanelGroup x, PanelGroup y)
		{
			return x == y;
		}

		public int GetHashCode(PanelGroup x)
		{
			return (int)x;
		}
	}
}

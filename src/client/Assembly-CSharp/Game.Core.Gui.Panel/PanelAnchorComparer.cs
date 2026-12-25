using System.Collections.Generic;

namespace Game.Core.Gui.Panel
{
	public class PanelAnchorComparer : IEqualityComparer<PanelAnchor>
	{
		private static PanelAnchorComparer _inst;

		public static PanelAnchorComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new PanelAnchorComparer();
				}
				return _inst;
			}
		}

		public bool Equals(PanelAnchor x, PanelAnchor y)
		{
			return x == y;
		}

		public int GetHashCode(PanelAnchor x)
		{
			return (int)x;
		}
	}
}

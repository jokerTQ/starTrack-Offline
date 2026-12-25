using System.Collections.Generic;

namespace Game.Gui.Component.Dungeon.ToolMenu
{
	public class ToolMenuButtonTypeComparer : IEqualityComparer<ToolMenuButtonType>
	{
		public bool Equals(ToolMenuButtonType x, ToolMenuButtonType y)
		{
			return x == y;
		}

		public int GetHashCode(ToolMenuButtonType x)
		{
			return (int)x;
		}
	}
}

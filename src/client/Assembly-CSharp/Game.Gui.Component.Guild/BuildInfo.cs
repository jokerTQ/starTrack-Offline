using System.Collections.Generic;

namespace Game.Gui.Component.Guild
{
	public struct BuildInfo
	{
		public bool credibility;

		public uint group;

		public int nameID;

		public int lockLV;

		public int level;

		public int nowXP;

		public int needXP;

		public string description;

		public Dictionary<int, int[]> itemToXP;
	}
}

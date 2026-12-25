using System;
using System.Collections.Generic;

namespace Game.Gui.Panel
{
	[Serializable]
	public class NPCInfoHolder
	{
		public string npcName = string.Empty;

		public int npcIcon;

		public int npcID;

		public List<uint> eventID = new List<uint>();
	}
}

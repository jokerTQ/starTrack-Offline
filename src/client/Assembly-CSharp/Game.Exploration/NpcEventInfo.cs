using System.Collections.Generic;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Exploration
{
	public class NpcEventInfo : MonoBehaviour
	{
		public UILabel NpcNme;

		public UISprite Icon;

		public int npcId;

		public List<uint> evenList;

		public void SetInfo(int npcId, List<uint> evenList, string npcName, int npcIcon)
		{
			this.npcId = npcId;
			this.evenList = evenList;
			NpcNme.text = npcName;
			AtlasUtil.LoadAtlas(npcIcon, Icon);
		}
	}
}

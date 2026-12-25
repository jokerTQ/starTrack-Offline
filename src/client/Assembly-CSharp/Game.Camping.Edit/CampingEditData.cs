using System.Collections.Generic;
using UnityEngine;

namespace Game.Camping.Edit
{
	public class CampingEditData : ScriptableObject
	{
		public Object walkCollider;

		public Object npcMarker;

		public Object campingCamera;

		public List<string> sceneNameList = new List<string>();

		public List<NPCeditSet> npcSetList = new List<NPCeditSet>();

		public NPCeditSet GetOrAddNPCset(string scenename)
		{
			int num = sceneNameList.FindIndex((string s) => s == scenename);
			NPCeditSet nPCeditSet = null;
			if (num >= 0)
			{
				nPCeditSet = npcSetList[num];
			}
			else
			{
				sceneNameList.Add(scenename);
				nPCeditSet = new NPCeditSet();
				nPCeditSet.player.position = Vector2.one;
				nPCeditSet.store.position = new Vector2(1f, 0f);
				nPCeditSet.capua.position = new Vector2(-1f, 0f);
				for (int i = 0; i < 8; i++)
				{
					nPCeditSet.teamMembers[i] = new NPCeditData();
					nPCeditSet.teamMembers[i].position = new Vector2(-8f + (float)i * 2f, 5f);
				}
				npcSetList.Add(nPCeditSet);
			}
			return nPCeditSet;
		}

		public CampingEditData Clone()
		{
			CampingEditData campingEditData = new CampingEditData();
			campingEditData.walkCollider = walkCollider;
			campingEditData.npcMarker = npcMarker;
			campingEditData.campingCamera = campingCamera;
			for (int i = 0; i < sceneNameList.Count; i++)
			{
				campingEditData.sceneNameList.Add(sceneNameList[i]);
			}
			for (int j = 0; j < npcSetList.Count; j++)
			{
				campingEditData.npcSetList.Add(npcSetList[j].Clone());
			}
			return campingEditData;
		}
	}
}

using System;
using UnityEngine;

namespace Game.Camping.Edit
{
	[Serializable]
	public class NPCeditData
	{
		public Vector2 position = Vector2.zero;

		public float facing;

		public NPCeditData Clone()
		{
			NPCeditData nPCeditData = new NPCeditData();
			nPCeditData.position = position;
			nPCeditData.facing = facing;
			return nPCeditData;
		}

		public void CopyFrom(NPCeditData src)
		{
			position = src.position;
			facing = src.facing;
		}
	}
}

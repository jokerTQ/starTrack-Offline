using System;

namespace Game.Camping.Edit
{
	[Serializable]
	public class NPCeditSet
	{
		public const int TEAM_MAX = 8;

		public NPCeditData player = new NPCeditData();

		public NPCeditData[] teamMembers = new NPCeditData[8];

		public NPCeditData store = new NPCeditData();

		public NPCeditData capua = new NPCeditData();

		public NPCeditSet Clone()
		{
			NPCeditSet nPCeditSet = new NPCeditSet();
			nPCeditSet.player = player.Clone();
			nPCeditSet.teamMembers = new NPCeditData[8];
			for (int i = 0; i < 8; i++)
			{
				nPCeditSet.teamMembers[i] = teamMembers[i].Clone();
			}
			nPCeditSet.store = store.Clone();
			nPCeditSet.capua = capua.Clone();
			return nPCeditSet;
		}

		public void CopyFrom(NPCeditSet src)
		{
			player.CopyFrom(src.player);
			for (int i = 0; i < 8; i++)
			{
				teamMembers[i].CopyFrom(src.teamMembers[i]);
			}
			store.CopyFrom(src.store);
			capua.CopyFrom(src.capua);
		}
	}
}

using System.Collections.Generic;

namespace Game.Player.Conquering
{
	public class ConqueringRivalInfo
	{
		public int CombatScore;

		public int StageID;

		public List<int> RoleIDs;

		public List<int> RoleLevels;

		public ConqueringRivalInfo()
		{
			CombatScore = 0;
			StageID = 0;
			RoleIDs = new List<int>();
			RoleLevels = new List<int>();
		}
	}
}

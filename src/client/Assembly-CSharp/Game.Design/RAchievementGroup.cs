namespace Game.Design
{
	public struct RAchievementGroup
	{
		internal int GroupAchievementID;

		internal int[][] DataID;

		internal RAchievementGroup(int iGrpId, int[][] aryData)
		{
			GroupAchievementID = iGrpId;
			DataID = aryData;
		}
	}
}

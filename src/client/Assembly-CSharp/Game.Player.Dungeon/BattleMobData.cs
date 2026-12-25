namespace Game.Player.Dungeon
{
	public class BattleMobData
	{
		public bool IsAct;

		public int CombatStatus;

		public BattleMobData(bool isAct, int cbStatus)
		{
			IsAct = isAct;
			CombatStatus = cbStatus;
		}
	}
}

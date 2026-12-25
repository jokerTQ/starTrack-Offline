using Game.Battle.Role;

namespace Game.Battle.Perform.Command
{
	public class SpellPerformCmd : PerformCmdBase
	{
		private BattleUnitManager UnitMng;

		private AttackData Data;

		public SpellPerformCmd(BattleUnitManager unitMng, AttackData data)
		{
			UnitMng = unitMng;
			Data = data;
		}

		protected override void OnDataUpdate()
		{
		}

		protected override void OnExecute()
		{
			UnitMng.PlaySpell(Data, base.PlayEnd);
		}

		protected override void ToResult()
		{
			UnitMng.ForcedEnd();
		}
	}
}

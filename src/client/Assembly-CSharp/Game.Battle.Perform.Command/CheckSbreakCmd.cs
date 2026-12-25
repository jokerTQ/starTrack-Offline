using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Common.FSM;
using Game.Gui.Panel;

namespace Game.Battle.Perform.Command
{
	public class CheckSbreakCmd : PerformCmdBase
	{
		private BattleUnitManager UnitMng;

		private PanelBattle PanelBattle;

		public CheckSbreakCmd(StateUserData userData)
		{
			UnitMng = userData.Get<BattleUnitManager>("UnitManager");
			PanelBattle = userData.Get<PanelBattle>("PanelBattle");
		}

		protected override void OnDataUpdate()
		{
			List<BattleUnit> appearEnemys = UnitMng.GetAppearEnemys();
			int num = 0;
			for (int i = 0; i < appearEnemys.Count; i++)
			{
				if (appearEnemys[i].IsInvisible || appearEnemys[i].IsDeath)
				{
					num++;
				}
			}
			PanelBattle.SBreak.NonSbreakTarget = num == appearEnemys.Count;
		}

		protected override void OnExecute()
		{
			PlayEnd();
		}

		protected override void ToResult()
		{
			PlayEnd();
		}
	}
}

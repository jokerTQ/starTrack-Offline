using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Core.Common.FSM;
using Game.Gui.Panel;

namespace Game.Battle.Perform.Command
{
	public class ChangePerformCmd : PerformCmdBase
	{
		private BattleUnitManager UnitMng;

		private AppearSetter _appearSetter;

		private SkillAreaCtrl _areaCtrl;

		private PanelBattle PanelBattle;

		private ChangeData Data;

		public ChangePerformCmd(StateUserData userData, ChangeData data)
		{
			UnitMng = userData.Get<BattleUnitManager>("UnitManager");
			_appearSetter = userData.Get<AppearSetter>("AppearSetter");
			_areaCtrl = userData.Get<SkillAreaCtrl>("SkillAreaCtrl");
			PanelBattle = userData.Get<PanelBattle>("PanelBattle");
			Data = data;
		}

		protected override void OnDataUpdate()
		{
			PanelBattle.UIBattleInfo.ChangeRole(Data.Current, Data.Target);
			PanelBattle.SBreak.ChangeRole(Data.Current, Data.Target);
			PanelBattle.IconCtrl.ClearStatus(Data.Current);
			_appearSetter.ChangeRole(Data.Current, Data.Target);
			Data.Current.Property.IsAppear = false;
			Data.Target.Property.IsAppear = true;
		}

		protected override void OnExecute()
		{
			UnitMng.PlayChange(Data, UpdateStatus);
		}

		protected override void ToResult()
		{
			UnitMng.ForcedEndChange();
			UpdateStatus();
		}

		private void UpdateStatus()
		{
			PanelBattle.IconCtrl.UpdateStatus(Data.Target);
			PanelBattle.UIBattleInfo.Refresh();
			for (int i = 0; i < UnitMng.UnitsCount; i++)
			{
				PanelBattle.BattleHpBarCtrl.ResetHpBar(UnitMng.GetUnit(i));
			}
			_areaCtrl.UpdateAreaTarget(UnitMng.Units);
			PlayEnd();
		}
	}
}

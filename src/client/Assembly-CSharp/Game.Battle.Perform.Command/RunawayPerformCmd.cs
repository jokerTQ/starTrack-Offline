using Game.Battle.Map;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Battle.TimeLine;
using Game.Core.Common.FSM;
using Game.Gui.Panel;

namespace Game.Battle.Perform.Command
{
	public class RunawayPerformCmd : PerformCmdBase
	{
		private BattleUnitManager UnitMng;

		private TimeLineManager TimeLineMng;

		private TeamCtrl TeamCtrl;

		private MapManager MapManager;

		private PanelBattle PanelBattle;

		private SkillAreaCtrl AreaCtrl;

		private AttackData Data;

		public RunawayPerformCmd(StateUserData userData, AttackData data)
		{
			UnitMng = userData.Get<BattleUnitManager>("UnitManager");
			TimeLineMng = userData.Get<TimeLineManager>("TimeLineManager");
			MapManager = userData.Get<MapManager>("MapManager");
			TeamCtrl = userData.Get<TeamCtrl>("TeamCtrl");
			AreaCtrl = userData.Get<SkillAreaCtrl>("SkillAreaCtrl");
			PanelBattle = userData.Get<PanelBattle>("PanelBattle");
			Data = data;
		}

		protected override void OnDataUpdate()
		{
		}

		protected override void OnExecute()
		{
			UnitMng.PlayRunAway(Data, OnRunAwayEnd);
		}

		protected override void ToResult()
		{
			UnitMng.ForcedEndRunAway();
			OnRunAwayEnd();
		}

		private void OnRunAwayEnd()
		{
			AreaCtrl.UpdateAreaTarget(UnitMng.Units);
			BattleUnit getFirst = TimeLineMng.GetFirst;
			MapManager.PickUnitFromMap(getFirst);
			TimeLineMng.RemoveUnit(getFirst);
			TeamCtrl.RemoveMember(getFirst);
			PanelBattle.IconCtrl.ClearStatus(getFirst);
			PanelBattle.IconCtrl.RemoveBar(getFirst);
			UnitMng.DestroyUnit(getFirst);
			getFirst.IsRunaway = true;
			PlayEnd();
		}
	}
}

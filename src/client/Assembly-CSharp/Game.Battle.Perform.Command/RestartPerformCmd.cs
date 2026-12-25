using Game.Battle.Cameras;
using Game.Battle.Role;
using Game.Battle.TimeLine;
using Game.Core.Common.FSM;
using Game.Gui.Panel;

namespace Game.Battle.Perform.Command
{
	public class RestartPerformCmd : PerformCmdBase
	{
		private TimeLineManager _timeLineMng;

		private BatCameraCtrl _cameraCtrl;

		private BattleUnitManager _unitManager;

		private PanelBattle _panelBattle;

		public RestartPerformCmd(StateUserData userData)
		{
			_unitManager = userData.Get<BattleUnitManager>("UnitManager");
			_timeLineMng = userData.Get<TimeLineManager>("TimeLineManager");
			_cameraCtrl = userData.Get<BatCameraCtrl>("CameraCtrl");
			_panelBattle = userData.Get<PanelBattle>("PanelBattle");
		}

		protected override void OnDataUpdate()
		{
			_timeLineMng.Restart(_unitManager.Units);
			_cameraCtrl.ChangeState(EnBCState.NVLinearState);
			_cameraCtrl.Target = _timeLineMng.GetFirst.Doll.CameraHP;
			ResetFlag();
			ResetHp();
		}

		protected override void OnExecute()
		{
			PlayEnd();
		}

		protected override void ToResult()
		{
			PlayEnd();
		}

		private void ResetFlag()
		{
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				BattleUnit unit = _unitManager.GetUnit(i);
				if (unit.GameTeam == EnTeam.Player && unit.Property.Hp > 0f)
				{
					unit.IsDeath = false;
				}
			}
		}

		private void ResetHp()
		{
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				BattleUnit unit = _unitManager.GetUnit(i);
				_panelBattle.BattleHpBarCtrl.ResetHpBar(unit);
			}
		}
	}
}

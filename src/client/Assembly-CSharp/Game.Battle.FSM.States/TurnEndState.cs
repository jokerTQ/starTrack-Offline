#define LOG_DEBUG
using System.Collections.Generic;
using Game.Battle.Cameras;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Gui.Component.Battle.ContinueMenu;
using Game.Gui.Panel;
using Game.Player.Battle;
using TitanUtil;

namespace Game.Battle.FSM.States
{
	public class TurnEndState : BattleSimpleState
	{
		public TurnEndState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			SingletonBase<PlayerBattle>.Instance.SendRolesHpRecord();
			OnGameJudge();
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnLeave()
		{
			_condParams.IsTurnStart = false;
			_condParams.IsWin = false;
			_condParams.IsLose = false;
			_condParams.IsSBreakUI = false;
		}

		private void OnGameJudge()
		{
			if (SingletonBase<PlayerBattle>.Instance.IsBattleFinish)
			{
				if (BR.GDeveLogBattle)
				{
					Log.Debug("PlayerBattle.Instance.IsBattleFinish");
				}
				OnGameOver();
			}
			else
			{
				OnSBreakJudge();
			}
		}

		private void OnGameOver()
		{
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				BattleUnit unit = _unitManager.GetUnit(i);
				if (unit.IsSpell)
				{
					_areaCtrl.RemoveArea(unit);
				}
				unit.Doll.RemoveAllStatusFx();
			}
			if (SingletonBase<PlayerBattle>.Instance.BattlePacket.NotShowVictory)
			{
				Deinitialize();
				return;
			}
			if (SingletonBase<PlayerBattle>.Instance.IsGameWin)
			{
				NormalGameWin();
			}
			else
			{
				_condParams.IsLose = true;
			}
			CheckCondition();
		}

		private void NormalGameWin()
		{
			List<BattleUnit> teamUnits = _teamCtrl.GetTeamUnits(EnTeam.Enemy);
			for (int i = 0; i < teamUnits.Count; i++)
			{
				_unitManager.DestroyUnit(teamUnits[i]);
			}
			_unitManager.VictoryMember = _unitManager.GetAppearPlayers();
			_condParams.IsWin = true;
			PanelBattle.BackPanelType = BattleBackPanelType.QuickBattle;
		}

		private void OnSBreakJudge()
		{
			_cameraCtrl.ChangeState(EnBCState.NVLinearState);
			_cameraCtrl.Target = _timeLineMng.GetFirst.Doll.CameraHP;
			if (!_panelBattle.SBreak.IsOrder)
			{
				_condParams.IsTurnStart = true;
				CheckCondition();
			}
			else
			{
				_condParams.IsSBreakUI = true;
				CheckCondition();
			}
		}
	}
}

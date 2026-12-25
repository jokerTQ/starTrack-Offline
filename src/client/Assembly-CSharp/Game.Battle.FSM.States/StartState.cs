using System.Collections.Generic;
using Game.Battle.Cameras;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class StartState : BattleSimpleState
	{
		private float countTime;

		private int count;

		private List<BattleUnit> _players;

		private bool _showRole;

		public StartState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			List<BattleUnit> teamUnits = _teamCtrl.GetTeamUnits(EnTeam.Enemy);
			_players = _teamCtrl.GetTeamUnits(EnTeam.Player);
			for (int i = 0; i < teamUnits.Count; i++)
			{
				teamUnits[i].Doll.gameObject.SetGoActive(bActive: true);
			}
			_cameraCtrl.ClipName = SingletonBase<PlayerBattle>.Instance.BattlePacket.CameraClip;
			_cameraCtrl.OnAnimateEnd = OnCameraAnimateFinish;
			_cameraCtrl.ChangeState(EnBCState.StartState);
			_timeLineMng.RefreshMainQueue();
		}

		protected override void OnUpdate()
		{
			if (!_showRole)
			{
				return;
			}
			if (count >= _players.Count)
			{
				_showRole = false;
				_panelBattle.Show();
				_panelBattle.Vantage.OnFinish = OnShowVantageEnd;
				_panelBattle.Vantage.Play(SingletonBase<PlayerBattle>.Instance.BattlePacket.CombteState);
				return;
			}
			countTime += Time.deltaTime;
			if (countTime >= 0.05f)
			{
				_players[count].Doll.gameObject.SetGoActive(bActive: true);
				_players[count].Doll.PlayLand();
				count++;
				countTime = 0f;
			}
		}

		protected override void OnLeave()
		{
			_condParams.IsTurnStart = false;
			_panelBattle.UIBattleInfo.Focus(_timeLineMng.GetFirst);
		}

		private void OnCameraAnimateFinish()
		{
			_cameraCtrl.ChangeState(EnBCState.NVDirectState);
			_showRole = true;
		}

		private void OnShowVantageEnd()
		{
			_panelBattle.Vantage.OnFinish = null;
			GameStart();
		}

		private void GameStart()
		{
			_condParams.IsTurnStart = true;
			CheckCondition();
		}
	}
}

using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Battle.TimeLine;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Gui.Panel;
using Game.Player.Battle;

namespace Game.Battle.Perform.Command
{
	public class DeathPerformCmd : PerformCmdBase
	{
		private MapManager _mapManager;

		private TimeLineManager _timeLineMng;

		private TeamCtrl _teamCtrl;

		protected PanelBattle PanelBattle;

		private BattleUnitManager _unitManager;

		private SkillAreaCtrl _areaCtrl;

		private BattleUnit NowUnit;

		private bool _needAcceptPreview = true;

		private List<BattleUnit> _deathRoles = new List<BattleUnit>();

		private bool IsPlayerAllDeath
		{
			get
			{
				List<BattleUnit> appearPlayers = _unitManager.GetAppearPlayers();
				for (int i = 0; i < appearPlayers.Count; i++)
				{
					if (!appearPlayers[i].IsDeath)
					{
						return false;
					}
				}
				return true;
			}
		}

		public DeathPerformCmd(StateUserData userData, bool needAcceptPreview)
		{
			_unitManager = userData.Get<BattleUnitManager>("UnitManager");
			_mapManager = userData.Get<MapManager>("MapManager");
			_timeLineMng = userData.Get<TimeLineManager>("TimeLineManager");
			_teamCtrl = userData.Get<TeamCtrl>("TeamCtrl");
			_areaCtrl = userData.Get<SkillAreaCtrl>("SkillAreaCtrl");
			PanelBattle = userData.Get<PanelBattle>("PanelBattle");
			NowUnit = _timeLineMng.GetFirst;
			_needAcceptPreview = needAcceptPreview;
		}

		protected override void OnDataUpdate()
		{
			if (!NowUnit.IsRunaway)
			{
				PanelBattle.IconCtrl.UpdateStatus(NowUnit);
			}
			SyncHpBar();
			if (_needAcceptPreview)
			{
				_timeLineMng.AcceptPreView();
				PanelBattle.ATBonus.Next(SingletonBase<PlayerBattle>.Instance.LastATBonusData);
			}
			UpdateDeathData();
		}

		protected override void OnExecute()
		{
			if (_unitManager.Deaths.Count > 0)
			{
				bool isLast = _teamCtrl.GetTeamLength(EnTeam.Enemy) == 0 || IsPlayerAllDeath;
				_unitManager.PlayDeath(_unitManager.Deaths, isLast, base.PlayEnd);
			}
			else
			{
				PlayEnd();
			}
		}

		protected override void ToResult()
		{
			if (_unitManager.Deaths.Count > 0)
			{
				_unitManager.ForcedEndPlayDeath(_unitManager.Deaths);
			}
			PlayEnd();
		}

		protected override void OnPlayEnd()
		{
			for (int i = 0; i < _deathRoles.Count; i++)
			{
				_unitManager.Deaths.Remove(_deathRoles[i]);
			}
		}

		private void SyncHpBar()
		{
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				BattleUnit unit = _unitManager.GetUnit(i);
				PanelBattle.BattleHpBarCtrl.ResetHpBar(unit);
			}
		}

		private void UpdateDeathData()
		{
			_areaCtrl.UpdateAreaTarget(_unitManager.Units);
			for (int i = 0; i < _unitManager.Deaths.Count; i++)
			{
				BattleUnit battleUnit = _unitManager.Deaths[i];
				if (battleUnit.GameTeam == EnTeam.Enemy)
				{
					_timeLineMng.RemoveUnit(battleUnit);
					_teamCtrl.RemoveMember(battleUnit);
					PanelBattle.IconCtrl.ClearStatus(battleUnit);
					PanelBattle.IconCtrl.RemoveBar(battleUnit);
					_mapManager.PickUnitFromMap(battleUnit);
					_deathRoles.Add(battleUnit);
				}
			}
		}
	}
}

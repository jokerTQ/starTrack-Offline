using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.FSM.States
{
	public class DeathCheckState : BattleSimpleState
	{
		private List<BattleUnit> _unAppearRoles = new List<BattleUnit>();

		private bool HasSpare
		{
			get
			{
				_unAppearRoles.Clear();
				for (int i = 0; i < _unitManager.UnitsCount; i++)
				{
					BattleUnit unit = _unitManager.GetUnit(i);
					unit.IsDeath = unit.Property.Hp <= 0f;
					if (!unit.Property.IsAppear && !unit.IsDeath)
					{
						_unAppearRoles.Add(unit);
					}
				}
				return _unAppearRoles.Count > 0;
			}
		}

		private bool IsBattleWin => SingletonBase<PlayerBattle>.Instance.IsBattleFinish && SingletonBase<PlayerBattle>.Instance.IsGameWin;

		public DeathCheckState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			if (_unitManager.Deaths.Count > 0 && HasSpare && !IsBattleWin)
			{
				ToAskChange();
				return;
			}
			for (int i = 0; i < _unitManager.Deaths.Count; i++)
			{
				BattleUnit unit = _unitManager.Deaths[i];
				_timeLineMng.RemoveUnit(unit);
				_teamCtrl.RemoveMember(unit);
				_panelBattle.IconCtrl.ClearStatus(unit);
				_teamCtrl.AddMember(EnTeam.Death, unit);
			}
			_unitManager.Deaths.Clear();
			_timeLineMng.LastUpdate();
			_timeLineMng.Sync(_unitManager.Units);
			ToTurnEnd();
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnLeave()
		{
			_condParams.IsPerformEnd = false;
			_condParams.IsChangeBtn = false;
		}

		private void ToTurnEnd()
		{
			_condParams.IsPerformEnd = true;
			CheckCondition();
		}

		private void ToAskChange()
		{
			_condParams.IsChangeBtn = true;
			CheckCondition();
		}
	}
}

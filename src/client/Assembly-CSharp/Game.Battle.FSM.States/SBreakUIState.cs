using Game.Battle.Role;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public abstract class SBreakUIState : BattleSimpleState
	{
		private BattleUnit _sbreakTarget;

		private float _timeCounter;

		public SBreakUIState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			_panelBattle.CancelBtnCtrl.OnShow();
			EventDelegate.Add(_panelBattle.CancelBtnCtrl.CancelBtn.onClick, OnCancelBtnClick);
			_panelBattle.SBreak.OnSbreakCancelCB = OnSBreakCancel;
			_panelBattle.SBreak.OnClickCharCB = OnSelectChar;
			_panelBattle.SBreak.ShowSBreak();
			_timeCounter = 0f;
		}

		protected override void OnUpdate()
		{
			MouseTimeUpdate();
		}

		protected override void OnLeave()
		{
			_panelBattle.CancelBtnCtrl.OnHide();
			EventDelegate.Remove(_panelBattle.CancelBtnCtrl.CancelBtn.onClick, OnCancelBtnClick);
			_sbreakTarget = null;
			_condParams.IsJudge = false;
			_condParams.IsTurnStart = false;
			_condParams.IsCancel = false;
		}

		protected abstract void OnCancel();

		protected abstract void OnRPCSuccess();

		protected abstract void OnRPCFail();

		private void OnSBreakCancel()
		{
			_panelBattle.SBreak.ClearCallBack();
			OnCancel();
		}

		private void OnSelectChar(BattleUnit unit)
		{
			_sbreakTarget = unit;
			_panelBattle.SBreak.ClearCallBack();
			SingletonBase<PlayerBattle>.Instance.Event.AddNotExistListener(8, OnSBreakRPCReceive);
			SingletonBase<PlayerBattle>.Instance.SBreak(unit.Property.Order);
		}

		private void OnSBreakRPCReceive(BattleEvent e)
		{
			SingletonBase<PlayerBattle>.Instance.Event.RemoveExistListener(8, OnSBreakRPCReceive);
			if ((bool)e.EventArg)
			{
				RPCSuccess();
			}
			else
			{
				OnRPCFail();
			}
		}

		private void RPCSuccess()
		{
			if (_sbreakTarget.IsSpell)
			{
				_areaCtrl.RemoveArea(_sbreakTarget);
			}
			_sbreakTarget.IsSBreak = true;
			_timeLineMng.SBreak(_sbreakTarget);
			OnRPCSuccess();
		}

		private void OnCancelBtnClick()
		{
			_panelBattle.SBreak.Cancel();
		}

		private void MouseTimeUpdate()
		{
			if (_timeCounter <= 0.2f)
			{
				_timeCounter += Time.deltaTime;
			}
			else if (Input.GetMouseButtonUp(1))
			{
				_panelBattle.SBreak.Cancel();
			}
		}

		protected void StartJudgeSBreak()
		{
			_condParams.IsJudge = true;
			CheckCondition();
		}

		protected void StartNextTurn()
		{
			_condParams.IsTurnStart = true;
			CheckCondition();
		}

		protected void StartCancel()
		{
			_condParams.IsCancel = true;
			CheckCondition();
		}
	}
}

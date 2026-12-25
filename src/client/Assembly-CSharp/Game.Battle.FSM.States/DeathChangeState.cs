using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Common;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class DeathChangeState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
			public const int OnClick = 1;
		}

		protected BattleUnit ChangeUnit => _unitManager.Deaths[0];

		private bool CancaelFlag { get; set; }

		public DeathChangeState(StateMachineBase machine)
			: base(machine)
		{
			AddHandler(1, EnHandler.RPCHandler);
		}

		protected override void OnEnter()
		{
			_panelBattle.ChangeRole.OnClickCb = ChangeTo;
			_panelBattle.ChangeRole.OnCancelCb = CancelChange;
			_panelBattle.ChangeRole.Show(ChangeUnit);
			_panelBattle.IconCtrl.Hide();
			CancaelFlag = false;
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
		}

		protected override void OnLeave()
		{
			base.OnLeave();
			_condParams.IsCancel = false;
		}

		protected override void OnHandleCB()
		{
			_unitManager.Deaths.Remove(ChangeUnit);
		}

		protected void OnHandleCancelCB()
		{
			_timeLineMng.RemoveUnit(ChangeUnit);
			_teamCtrl.RemoveMember(ChangeUnit);
			_panelBattle.IconCtrl.ClearStatus(ChangeUnit);
			_teamCtrl.AddMember(EnTeam.Death, ChangeUnit);
			_unitManager.Deaths.Remove(ChangeUnit);
		}

		private void ChangeTo(BattleUnit target)
		{
			if (!target.IsDeath)
			{
				Reset();
				base.Request = new HandlerRequest();
				base.Request.AttackData = new AttackData(value: true);
				base.Request.AttackData.Attacker = ChangeUnit;
				base.Request.CastTargets = new List<BattleUnit>();
				base.Request.CastTargets.Add(target);
				base.Request.RPCType = RPCType.Change;
				base.Request.OnHandleCB = OnHandleCB;
				base.Request.OnRPCEndCB = base.StartPerform;
				ExcuteHandler(1);
			}
		}

		private void CancelChange()
		{
			if (!CancaelFlag)
			{
				CancaelFlag = true;
				BR.GSceneMgr.ShowConfirmCacelMsg(9604, ConfirmCancel, UnCancel);
			}
		}

		private void ConfirmCancel(UnitSettingOption[] option)
		{
			Reset();
			base.Request = new HandlerRequest();
			base.Request.AttackData = new AttackData(value: true);
			base.Request.AttackData.Attacker = ChangeUnit;
			base.Request.RPCType = RPCType.Change;
			base.Request.OnHandleCB = OnHandleCancelCB;
			base.Request.OnRPCEndCB = OnCancel;
			ExcuteHandler(1);
		}

		private void UnCancel(UnitSettingOption[] option)
		{
			CancaelFlag = false;
		}

		private void Reset()
		{
			_panelBattle.ChangeRole.OnClickCb = null;
			_panelBattle.ChangeRole.OnCancelCb = null;
			_panelBattle.ChangeRole.Hide();
			_panelBattle.IconCtrl.Show();
		}

		private void OnCancel()
		{
			_condParams.IsCancel = true;
			CheckCondition();
		}
	}
}

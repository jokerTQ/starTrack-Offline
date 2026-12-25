using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class ChangeState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
			public const int OnClick = 1;
		}

		public ChangeState(StateMachineBase machine)
			: base(machine)
		{
			AddHandler(1, EnHandler.RPCHandler);
		}

		protected override void OnEnter()
		{
			_panelBattle.ChangeRole.OnClickCb = ChangeTo;
			_panelBattle.ChangeRole.OnCancelCb = OnCancel;
			_panelBattle.ChangeRole.gameObject.SetGoActive(bActive: true);
			_panelBattle.ChangeRole.Show(_timeLineMng.GetFirst);
			_panelBattle.IconCtrl.Hide();
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
		}

		protected override void OnLeave()
		{
			base.OnLeave();
			_panelBattle.ChangeRole.gameObject.SetGoActive(bActive: false);
			_condParams.IsCancel = false;
		}

		protected override void OnHandleCB()
		{
		}

		private void ChangeTo(BattleUnit target)
		{
			Reset();
			base.Request = new HandlerRequest();
			base.Request.AttackData = new AttackData(value: true);
			base.Request.AttackData.Attacker = _timeLineMng.GetFirst;
			base.Request.CastTargets = new List<BattleUnit>();
			base.Request.CastTargets.Add(target);
			base.Request.RPCType = RPCType.Change;
			base.Request.OnHandleCB = OnHandleCB;
			base.Request.OnRPCEndCB = base.StartPerform;
			ExcuteHandler(1);
		}

		private void OnCancel()
		{
			Reset();
			_condParams.IsCancel = true;
			CheckCondition();
		}

		private void Reset()
		{
			_panelBattle.ChangeRole.OnClickCb = null;
			_panelBattle.ChangeRole.OnCancelCb = null;
			_panelBattle.ChangeRole.Hide();
			_panelBattle.IconCtrl.Show();
		}
	}
}

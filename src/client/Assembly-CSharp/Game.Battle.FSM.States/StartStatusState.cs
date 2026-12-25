using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class StartStatusState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
		}

		public StartStatusState(StateMachineBase machine)
			: base(machine)
		{
			AddHandler(0, EnHandler.RPCHandler);
		}

		protected override void OnEnter()
		{
			if (BR.GBattleStartTurnDelay5Sec)
			{
				WaitForSeconds(5.2f, Start);
			}
			else
			{
				WaitForSeconds(0.2f, Start);
			}
			_panelBattle.SBreak.OnSbreakingCB = OnSbreakClick;
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
		}

		protected override void OnLeave()
		{
			base.OnLeave();
		}

		protected override void OnHandleCB()
		{
		}

		private void Start()
		{
			base.Request = new HandlerRequest();
			base.Request.RPCType = RPCType.StartStatus;
			base.Request.OnHandleCB = OnHandleCB;
			base.Request.OnRPCEndCB = base.StartPerform;
			ExcuteHandler(0);
		}

		private void OnSbreakClick()
		{
			_timeLineMng.GetFirst.Doll.Selected = false;
			_panelBattle.BattleDisc.Hide();
			_panelBattle.EntrustAI.Hide();
			_condParams.IsSBreakUI = true;
		}
	}
}

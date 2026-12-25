using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class AIState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
		}

		public AIState(StateMachineBase machine)
			: base(machine)
		{
			base.Request = new HandlerRequest();
			base.Request.OnHandleCB = OnHandleCB;
			base.Request.OnRPCEndCB = base.StartPerform;
			base.Request.RPCType = RPCType.AI;
			AddHandler(0, EnHandler.RPCHandler);
		}

		protected override void OnEnter()
		{
			_timeLineMng.GetFirst.Doll.Selected = true;
			_cameraCtrl.ChangeToNomalCenter();
			_cameraCtrl.IsAiMode = true;
			ExcuteHandler(0);
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
		}

		protected override void OnLeave()
		{
			_timeLineMng.GetFirst.Doll.Selected = false;
			_cameraCtrl.IsAiMode = false;
			base.OnLeave();
		}

		protected override void OnHandleCB()
		{
		}
	}
}

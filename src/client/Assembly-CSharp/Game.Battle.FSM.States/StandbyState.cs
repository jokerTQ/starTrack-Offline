using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class StandbyState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
			public const int OnUpdate = 1;
		}

		public StandbyState(StateMachineBase machine)
			: base(machine)
		{
			AddHandler(0, EnHandler.MovePreviewHandler);
			AddHandler(1, EnHandler.RPCHandler);
		}

		protected override void OnEnter()
		{
			base.Request = new HandlerRequest();
			base.Request.AttackData = new AttackData(value: true);
			ExcuteHandler(0);
			WaitForSeconds(0.25f, Start);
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
			_timeLineMng.GetFirst.Doll.Selected = false;
		}

		private void Start()
		{
			base.Request = new HandlerRequest();
			base.Request.OnHandleCB = OnHandleCB;
			base.Request.OnRPCEndCB = base.StartPerform;
			base.Request.RPCType = RPCType.Standby;
			ExcuteHandler(1);
		}
	}
}

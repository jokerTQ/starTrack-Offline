using System;

namespace Game.Core.Common.FSM
{
	public abstract class StateBase : IDisposable
	{
		public StateUserData UserData => StateMachine.UserData;

		private StateMachineBase StateMachine { get; set; }

		public StateBase(StateMachineBase stateMachine)
		{
			StateMachine = stateMachine;
		}

		protected abstract void DoChildDispose();

		public void Dispose()
		{
			DoChildDispose();
			StateMachine = null;
		}

		public void Enter()
		{
			OnEnter();
		}

		public void Update()
		{
			OnUpdate();
		}

		public void Leave()
		{
			OnLeave();
		}

		protected abstract void OnEnter();

		protected abstract void OnUpdate();

		protected abstract void OnLeave();

		protected void CheckCondition()
		{
			StateMachine.CheckCondition();
		}
	}
}

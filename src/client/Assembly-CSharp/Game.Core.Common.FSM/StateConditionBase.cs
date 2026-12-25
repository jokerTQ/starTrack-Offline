using System;

namespace Game.Core.Common.FSM
{
	public abstract class StateConditionBase : IDisposable
	{
		protected StateUserData UserData { get; private set; }

		public bool IsAccomplish => OnCheckCondition();

		public StateConditionBase(StateUserData userData)
		{
			UserData = userData;
		}

		public void Dispose()
		{
			UserData = null;
		}

		protected abstract bool OnCheckCondition();
	}
}

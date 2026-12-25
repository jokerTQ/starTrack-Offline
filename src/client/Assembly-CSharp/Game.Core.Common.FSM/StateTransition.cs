using System;
using System.Collections.Generic;

namespace Game.Core.Common.FSM
{
	public class StateTransition : IDisposable
	{
		public bool IsCondition
		{
			get
			{
				for (int i = 0; i < Conditions.Count; i++)
				{
					if (!Conditions[i].IsAccomplish)
					{
						return false;
					}
				}
				return true;
			}
		}

		public StateBase From { get; private set; }

		public StateBase To { get; private set; }

		private List<StateConditionBase> Conditions { get; set; }

		public StateTransition(StateBase from, StateBase to, List<StateConditionBase> conditions)
		{
			From = from;
			To = to;
			Conditions = conditions;
		}

		public void Dispose()
		{
			From = null;
			To = null;
			if (Conditions != null && Conditions.Count > 0)
			{
				for (int i = 0; i < Conditions.Count; i++)
				{
					Conditions[i].Dispose();
				}
				Conditions.Clear();
			}
			Conditions = null;
		}
	}
}

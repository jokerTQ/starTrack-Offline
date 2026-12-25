using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Common.FSM
{
	public class StateMachineBase : CBaseSmallObj
	{
		private List<StateBase> _states;

		private List<StateTransition> _transitions;

		public StateUserData UserData { get; private set; }

		protected StateBase CurrentState { get; private set; }

		public static void OnBaseCreate(StateMachineBase current, StateUserData userData)
		{
			current.UserData = userData;
			current._states = new List<StateBase>();
			current._transitions = new List<StateTransition>();
			DefaultState defaultState = new DefaultState(current);
			current.AddState(defaultState);
			current.CurrentState = defaultState;
		}

		protected override void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown && CurrentState != null)
			{
				CurrentState.Dispose();
			}
			CurrentState = null;
			if (_states != null && _states.Count > 0)
			{
				for (int i = 0; i < _states.Count; i++)
				{
					_states[i].Dispose();
				}
				_states.Clear();
			}
			_states = null;
			if (_transitions != null && _transitions.Count > 0)
			{
				for (int j = 0; j < _transitions.Count; j++)
				{
					_transitions[j].Dispose();
				}
				_transitions.Clear();
			}
			_transitions = null;
			UserData = null;
			base.OnDestroy();
		}

		public void Update()
		{
			CheckCondition();
			CurrentState.Update();
		}

		public void CheckCondition()
		{
			for (int i = 0; i < _transitions.Count; i++)
			{
				if (_transitions[i].From == CurrentState && _transitions[i].IsCondition)
				{
					Transit(_transitions[i].To);
					break;
				}
			}
		}

		protected void AddState(StateBase state)
		{
			if (state != null && !_states.Contains(state))
			{
				_states.Add(state);
			}
		}

		protected void RemoveState(StateBase state)
		{
			if (_states.Contains(state))
			{
				_states.Remove(state);
			}
		}

		protected void CreateTransition(StateBase from, StateBase to, List<StateConditionBase> conditions)
		{
			for (int i = 0; i < _transitions.Count; i++)
			{
				if (_transitions[i].From == from && _transitions[i].To == to)
				{
					return;
				}
			}
			_transitions.Add(new StateTransition(from, to, conditions));
		}

		protected void CreateTransition(StateBase from, StateBase to, params StateConditionBase[] conditions)
		{
			CreateTransition(from, to, new List<StateConditionBase>(conditions));
		}

		protected void RemoveTransition(StateBase from, StateBase to)
		{
			for (int i = 0; i < _transitions.Count; i++)
			{
				if (_transitions[i].From == from && _transitions[i].To == to)
				{
					_transitions[i].Dispose();
					_transitions.RemoveAt(i);
					break;
				}
			}
		}

		protected void OnCreate(StateBase state)
		{
			if (CurrentState == _states[0])
			{
				Transit(state);
			}
		}

		private void Transit(StateBase state)
		{
			if (!_states.Contains(state))
			{
				Log.Warn("{0} is not add in!", state);
				return;
			}
			CurrentState.Leave();
			CurrentState = state;
			if (BR.GDeveLogBattle)
			{
				Debug.Log("Now State : " + state.GetType().ToString());
			}
			CurrentState.Enter();
		}
	}
}

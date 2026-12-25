using System;
using UnityEngine;

namespace Game.Res.Common
{
	[Serializable]
	public class AnimatePerform
	{
		[SerializeField]
		private string _parameter;

		[SerializeField]
		private string _value;

		[SerializeField]
		private string _startState;

		[SerializeField]
		private string _endState;

		public string Parameter
		{
			get
			{
				return _parameter;
			}
			private set
			{
				_parameter = value;
			}
		}

		public string ParameterValue
		{
			get
			{
				return _value;
			}
			private set
			{
				_value = value;
			}
		}

		public string StartState
		{
			get
			{
				return _startState;
			}
			private set
			{
				_startState = value;
			}
		}

		public string EndState
		{
			get
			{
				return _endState;
			}
			private set
			{
				_endState = value;
			}
		}

		public AnimatePerform(string parameter, string value, string enterState, string exitState)
		{
			Parameter = parameter;
			ParameterValue = value;
			StartState = enterState;
			EndState = exitState;
		}
	}
}

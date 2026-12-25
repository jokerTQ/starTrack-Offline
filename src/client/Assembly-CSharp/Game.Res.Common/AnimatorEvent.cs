using Game.Core.Event;

namespace Game.Res.Common
{
	public class AnimatorEvent : EventBase
	{
		public const int OnEnter = 1;

		public const int OnLeave = 2;

		public const int OnParameterEnter = 3;

		public const int OnParameterLeave = 4;

		public string StateName { get; private set; }

		public string Parameter { get; private set; }

		public string ParameterValue { get; private set; }

		public AnimatorEvent(string stateName)
		{
			Parameter = string.Empty;
			StateName = stateName;
		}

		public AnimatorEvent(AnimatePerform perform, string stateName)
		{
			Parameter = perform.Parameter;
			ParameterValue = perform.ParameterValue;
			StateName = stateName;
		}

		public bool IsParameter(string parameter)
		{
			return Parameter == parameter;
		}

		public bool GetBool()
		{
			bool result = false;
			if (ParameterValue == string.Empty)
			{
				return result;
			}
			bool.TryParse(ParameterValue, out result);
			return result;
		}

		public bool GetTrigger()
		{
			bool result = false;
			if (ParameterValue == string.Empty)
			{
				return result;
			}
			bool.TryParse(ParameterValue, out result);
			return result;
		}

		public int GetInt()
		{
			int result = 0;
			if (ParameterValue == string.Empty)
			{
				return result;
			}
			int.TryParse(ParameterValue, out result);
			return result;
		}

		public float GetFloat()
		{
			float result = 0f;
			if (ParameterValue == string.Empty)
			{
				return result;
			}
			float.TryParse(ParameterValue, out result);
			return result;
		}
	}
}

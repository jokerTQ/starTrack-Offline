using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.RoleProperty
{
	public class PropertyInfo<T>
	{
		public List<PropertyArgument<T>> Effects { get; private set; }

		public EnEffectState State { get; set; }

		public T Value { get; set; }

		public float Max { get; private set; }

		public float Current { get; set; }

		public PropertyInfo(float maxPercent)
		{
			Effects = new List<PropertyArgument<T>>();
			Max = maxPercent;
		}

		public bool CheckStateChange(PropertyArgument<T> propertyEffect)
		{
			if (State != propertyEffect.State)
			{
				State = propertyEffect.State;
				return true;
			}
			return false;
		}

		public bool CheckCurrentIsMax()
		{
			if (Mathf.Abs(Current) == Max)
			{
				return true;
			}
			return false;
		}
	}
}

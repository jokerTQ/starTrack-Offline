using System;
using System.Collections.Generic;
using Game.Player.Trigger;

namespace Game.Design.Trigger
{
	public abstract class BaseTriggerInfoParser
	{
		private static readonly Dictionary<int, CompareFunc> _COMPARE_FUNC_LOOKUP = new Dictionary<int, CompareFunc>(4)
		{
			{
				1,
				TriggerUtil.IsLargeEqual
			},
			{
				2,
				TriggerUtil.IsLessThan
			},
			{
				3,
				TriggerUtil.IsEqualThan
			},
			{
				4,
				TriggerUtil.IsNotEqualThan
			}
		};

		public virtual void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
		}

		protected void CheckEnum(Type enumType, object v)
		{
			if (!Enum.IsDefined(enumType, v))
			{
				throw new Exception($"Value {v} is not a valid '{enumType}' enum");
			}
		}

		protected CompareFunc GetCompareFunc(int id)
		{
			if (!_COMPARE_FUNC_LOOKUP.ContainsKey(id))
			{
				throw new Exception($"Invalid compare function ID {id} detected");
			}
			return _COMPARE_FUNC_LOOKUP[id];
		}
	}
}

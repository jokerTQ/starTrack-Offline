using System;
using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	public abstract class BaseTriggerConditionParser<T> : BaseTriggerInfoParser where T : ITriggerCondition
	{
		public override void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
			if (CheckEnable(dataRow))
			{
				T val = Activator.CreateInstance<T>();
				OnParse(val, dataRow);
				rtRow.AddCondition(val);
			}
		}

		protected abstract bool CheckEnable(IDesignTriggerDataRow row);

		protected abstract void OnParse(T condition, IDesignTriggerDataRow row);
	}
}

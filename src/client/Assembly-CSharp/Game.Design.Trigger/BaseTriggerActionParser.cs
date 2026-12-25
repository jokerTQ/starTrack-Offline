using System;
using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	public abstract class BaseTriggerActionParser<T> : BaseTriggerInfoParser where T : ITriggerAction
	{
		public override void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
			if (CheckEnable(dataRow))
			{
				T val = Activator.CreateInstance<T>();
				OnParse(val, dataRow);
				rtRow.AddAction(val);
			}
		}

		protected abstract bool CheckEnable(IDesignTriggerDataRow row);

		protected abstract void OnParse(T action, IDesignTriggerDataRow row);
	}
}

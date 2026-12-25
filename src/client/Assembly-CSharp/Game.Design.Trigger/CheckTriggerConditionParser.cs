using System.Collections.Generic;
using Game.Player.Trigger;
using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CheckTriggerConditionParser))]
	public class CheckTriggerConditionParser : BaseTriggerConditionParser<CheckTriggerCondition>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.CTriggerEnabled;
		}

		protected override void OnParse(CheckTriggerCondition condition, IDesignTriggerDataRow row)
		{
			CheckEnum(typeof(TriggerCtype), row.CTriggerCtype);
			condition.Ctype = (TriggerCtype)row.CTriggerCtype;
			condition.Ids = new List<int>();
			if (row.CTrigger1Id > 0)
			{
				condition.Ids.Add(row.CTrigger1Id);
			}
			if (row.CTrigger2Id > 0)
			{
				condition.Ids.Add(row.CTrigger2Id);
			}
			if (row.CTrigger3Id > 0)
			{
				condition.Ids.Add(row.CTrigger3Id);
			}
		}
	}
}

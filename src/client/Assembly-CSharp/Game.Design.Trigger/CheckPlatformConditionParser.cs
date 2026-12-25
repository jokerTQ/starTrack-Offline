using System;
using Game.Player.General;
using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CheckPlatformConditionParser))]
	public class CheckPlatformConditionParser : BaseTriggerConditionParser<CheckPlatformCondition>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.CPlatformEnabled;
		}

		protected override void OnParse(CheckPlatformCondition condition, IDesignTriggerDataRow row)
		{
			CheckEnum(typeof(PlatformType), row.CPlatformType);
			if (row.CPlatformCmp != 3 && row.CPlatformCmp != 4)
			{
				throw new Exception(string.Format("CPlatformType only accept value IsEqualThan(3) or IsNotEqualThan(4)", row.CPlatformCmp));
			}
			condition.Type = row.CPlatformType;
			condition.Cmp = GetCompareFunc(row.CPlatformCmp);
		}
	}
}

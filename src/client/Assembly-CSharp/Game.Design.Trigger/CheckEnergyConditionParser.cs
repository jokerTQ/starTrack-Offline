using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CheckEnergyConditionParser))]
	public class CheckEnergyConditionParser : BaseTriggerConditionParser<CheckEnergyCondition>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.CEnergyEnabled;
		}

		protected override void OnParse(CheckEnergyCondition condition, IDesignTriggerDataRow row)
		{
			condition.Cmp = GetCompareFunc(row.CEnergyCmp);
			condition.Val = row.CEnergyVal;
		}
	}
}

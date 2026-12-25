using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CheckFunctionActiveConditionParser))]
	public class CheckFunctionActiveConditionParser : BaseTriggerConditionParser<CheckFunctionActiveCondition>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.CFunctionActiveEnabled;
		}

		protected override void OnParse(CheckFunctionActiveCondition condition, IDesignTriggerDataRow row)
		{
			condition.FunctionActive = row.CFunctionActive;
		}
	}
}

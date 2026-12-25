using Game.Player.Currency;
using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CheckCurrencyConditionParser))]
	public class CheckCurrencyConditionParser : BaseTriggerConditionParser<CheckCurrencyCondition>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.CCurrEnabled;
		}

		protected override void OnParse(CheckCurrencyCondition condition, IDesignTriggerDataRow row)
		{
			CheckEnum(typeof(CurrencyType), row.CCurrType);
			condition.Type = (CurrencyType)row.CCurrType;
			condition.Cmp = GetCompareFunc(row.CCurrCmp);
			condition.Val = row.CCurrVal;
		}
	}
}

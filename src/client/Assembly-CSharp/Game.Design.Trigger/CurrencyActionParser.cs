using Game.Player.Currency;
using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CurrencyActionParser))]
	public class CurrencyActionParser : BaseTriggerActionParser<ModifyCurrencyAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.ACurrEnabled;
		}

		protected override void OnParse(ModifyCurrencyAction action, IDesignTriggerDataRow row)
		{
			CheckEnum(typeof(CurrencyType), row.ACurrType);
			action.Type = (CurrencyType)row.ACurrType;
			action.Val = row.ACurrVal;
		}
	}
}

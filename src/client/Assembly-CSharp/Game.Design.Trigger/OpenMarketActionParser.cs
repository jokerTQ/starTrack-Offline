using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(OpenMarketActionParser))]
	public class OpenMarketActionParser : BaseTriggerActionParser<OpenMarketAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.OpenMarketEnabled;
		}

		protected override void OnParse(OpenMarketAction action, IDesignTriggerDataRow row)
		{
			action.Id = row.OpenMarketId;
		}
	}
}

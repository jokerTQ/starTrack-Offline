using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(OpenGiftBoxActionParser))]
	public class OpenGiftBoxActionParser : BaseTriggerActionParser<OpenGiftboxAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.GiftboxEnabled && row.GiftboxId > 0;
		}

		protected override void OnParse(OpenGiftboxAction action, IDesignTriggerDataRow row)
		{
			action.Id = row.GiftboxId;
		}
	}
}

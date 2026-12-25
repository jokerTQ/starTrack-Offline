using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(OpenShopActionParser))]
	public class OpenShopActionParser : BaseTriggerActionParser<OpenShopAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.OpenShopEnabled;
		}

		protected override void OnParse(OpenShopAction action, IDesignTriggerDataRow row)
		{
			action.Id = row.OpenShopId;
		}
	}
}

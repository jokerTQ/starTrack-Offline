using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(OpenUrlActionParser))]
	public class OpenUrlActionParser : BaseTriggerActionParser<OpenUrlAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.OpenUrlEnabled;
		}

		protected override void OnParse(OpenUrlAction action, IDesignTriggerDataRow row)
		{
			action.Name = row.OpenUrlName;
		}
	}
}

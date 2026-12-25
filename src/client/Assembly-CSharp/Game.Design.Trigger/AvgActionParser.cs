using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(AvgActionParser))]
	public class AvgActionParser : BaseTriggerActionParser<ShowAvgAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.AvgEnabled;
		}

		protected override void OnParse(ShowAvgAction action, IDesignTriggerDataRow row)
		{
			action.Id = row.AvgId;
		}
	}
}

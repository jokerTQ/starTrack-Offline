using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(EnergyActionParser))]
	public class EnergyActionParser : BaseTriggerActionParser<ModifyEnergyAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.AEnergyEnabled;
		}

		protected override void OnParse(ModifyEnergyAction action, IDesignTriggerDataRow row)
		{
			action.Val = row.AEnergyVal;
		}
	}
}

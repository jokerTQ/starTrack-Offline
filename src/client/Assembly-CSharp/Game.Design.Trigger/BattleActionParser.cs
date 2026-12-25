namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(BattleActionParser))]
	public class BattleActionParser : BaseTriggerInfoParser, ITriggerPostProcess
	{
		public void OnPostProcess(IDesignTriggerDataRow row)
		{
		}
	}
}

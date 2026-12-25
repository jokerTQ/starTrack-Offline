namespace Game.Player.Trigger.Condition
{
	public interface ITriggerCondition
	{
		bool Check();

		int GetConditionId();
	}
}

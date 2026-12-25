namespace Game.Player.Trigger.Condition
{
	public sealed class CheckFunctionActiveCondition : ITriggerCondition
	{
		public bool FunctionActive { get; set; }

		public bool Check()
		{
			return FunctionActive;
		}

		public int GetConditionId()
		{
			return 4177;
		}
	}
}

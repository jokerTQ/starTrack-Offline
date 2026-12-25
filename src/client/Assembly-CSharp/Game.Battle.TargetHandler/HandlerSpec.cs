namespace Game.Battle.TargetHandler
{
	public class HandlerSpec
	{
		public EnHandler EnHandler { get; private set; }

		public HandlerConditionBase[] Conditions { get; private set; }

		public HandlerSpec(EnHandler enHandler, params HandlerConditionBase[] conditions)
		{
			EnHandler = enHandler;
			Conditions = conditions;
		}
	}
}

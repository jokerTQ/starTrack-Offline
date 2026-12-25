namespace Game.Player.Trigger.Action
{
	public sealed class AddCarouselAction : ITriggerAction
	{
		public int CarouselType { get; set; }

		public int Order { get; set; }

		public object[] Params { get; set; }

		public int GetActionId()
		{
			return 61442;
		}
	}
}

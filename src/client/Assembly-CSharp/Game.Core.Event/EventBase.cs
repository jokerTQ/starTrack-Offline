namespace Game.Core.Event
{
	public abstract class EventBase
	{
		public int EventType { get; set; }

		public override string ToString()
		{
			return $"{GetType().FullName}({EventType.ToString()})";
		}
	}
}

using Game.Core.Event;

public sealed class SystemEvent : EventBase
{
	public object EventArgs { get; private set; }

	public SystemEvent()
	{
	}

	public SystemEvent(object eventArgs)
	{
		EventArgs = eventArgs;
	}
}

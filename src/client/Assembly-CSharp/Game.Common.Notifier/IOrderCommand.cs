using Game.Tool.Pattern.Command;

namespace Game.Common.Notifier
{
	public interface IOrderCommand : ICommand
	{
		int Priority { get; }
	}
}

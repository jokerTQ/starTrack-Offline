namespace Game.Tool.Pattern.Command
{
	public class IdleCommand : ICommand
	{
		private ICommandHolder _receiver;

		public IdleCommand(ICommandHolder receiver)
		{
			_receiver = receiver;
		}

		public void Execute()
		{
			_receiver.AddCommand(this);
		}
	}
}

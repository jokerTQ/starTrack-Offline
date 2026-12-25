using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Tool.Pattern.Command;

namespace Game.Common.Notifier
{
	public class RewardNotifierCommand : IOrderCommand, ICommand
	{
		private ICommandChecker[] _cmdCheckers;

		private ICommandHolder _receiver;

		private object[] _args;

		public int Priority { get; private set; }

		public RewardNotifierCommand(ICommandHolder receiver, int priority, object[] args, params ICommandChecker[] cmdCheckers)
		{
			_receiver = receiver;
			Priority = priority;
			_args = args;
			_cmdCheckers = cmdCheckers;
		}

		public void Execute()
		{
			PanelRewardNotifier panel = BR.GCorePanelMgr.GetPanel<PanelRewardNotifier>("panel_rewardnotifier");
			if (panel.IsWork || !ExecuteCmdChecker())
			{
				_receiver.AddCommand(this);
			}
			else
			{
				BR.GCorePanelMgr.LaunchPanel("panel_rewardnotifier", PanelAnchor.Center, null, PanelControlOption.ActivePanel, 1, PanelGroup.GameTopUI, _args);
			}
		}

		public override string ToString()
		{
			return $"[RewardNotifierCommand: Priority={Priority}, Type:{_args[0].ToString()}]";
		}

		private bool ExecuteCmdChecker()
		{
			if (_cmdCheckers == null)
			{
				return true;
			}
			for (int i = 0; i < _cmdCheckers.Length; i++)
			{
				ICommandChecker commandChecker = _cmdCheckers[i];
				if (!commandChecker.CheckExecutable())
				{
					return false;
				}
			}
			return true;
		}
	}
}

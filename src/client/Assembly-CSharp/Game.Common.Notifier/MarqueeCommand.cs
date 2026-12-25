using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Tool.Pattern.Command;
using TitanUtil;

namespace Game.Common.Notifier
{
	public class MarqueeCommand : IOrderCommand, ICommand
	{
		private ICommandHolder _receiver;

		private string _txt;

		private int _repeat;

		public int Priority { get; private set; }

		public MarqueeCommand(ICommandHolder receiver, int priority, object[] args)
		{
			_receiver = receiver;
			Priority = priority;
			if (args != null)
			{
				_txt = GetTxt(args);
				_repeat = GetTimes(args);
			}
		}

		public void Execute()
		{
			PanelMarquee panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelMarquee>("panel_marquee");
			if (panel == null)
			{
				Log.Warn("Marquee Panel is Null");
				return;
			}
			if (!panel.IsActive)
			{
				SingletonBase<PanelManager>.Instance.LaunchPanel("panel_marquee", PanelAnchor.Top, PanelControlOption.ActivePanel, 500, PanelGroup.GameTopUI);
			}
			if (panel.Isbusy())
			{
				_receiver.AddCommand(this);
			}
			else if (CheckEmpty())
			{
				Log.Warn("txt:{0} or times:{1} is empty or 0 do not display marquee", _txt, _repeat);
			}
			else
			{
				AddMsg(panel);
			}
		}

		public override string ToString()
		{
			return $"[MarqueeCommand: Priority={Priority}, TxtId:{_txt}, Times:{_repeat}]";
		}

		private string GetTxt(object[] args)
		{
			if (args.Length > 0)
			{
				string text = args[0].ToString();
				int result = 0;
				if (int.TryParse(text, out result))
				{
					return CommonUtil.GetText(result);
				}
				return text;
			}
			return string.Empty;
		}

		private int GetTimes(object[] args)
		{
			if (args.Length > 1)
			{
				int result = 0;
				int.TryParse(args[1].ToString(), out result);
				return result;
			}
			return 0;
		}

		private bool CheckEmpty()
		{
			return _txt == string.Empty;
		}

		private void AddMsg(PanelMarquee panel)
		{
			if (!CheckEmpty())
			{
				int num = _repeat + 1;
				for (int i = 0; i < num; i++)
				{
					panel.AddMsg(_txt);
				}
			}
		}
	}
}

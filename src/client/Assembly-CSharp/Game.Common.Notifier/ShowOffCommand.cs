using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Achievement;
using Game.Player.ChatRoom;
using Game.Tool.Pattern.Command;
using TitanUtil;

namespace Game.Common.Notifier
{
	public class ShowOffCommand : IOrderCommand, ICommand
	{
		private ICommandHolder _receiver;

		private string _playerName;

		private int _showOffID;

		private int _repeat;

		private int[] _intArgs;

		private string _txt;

		public int Priority { get; private set; }

		public ShowOffCommand(ICommandHolder receiver, int priority, object[] args)
		{
			_receiver = receiver;
			Priority = priority;
			if (args != null)
			{
				_playerName = GetPlayerName(args);
				_showOffID = GetShowOffID(args);
				_repeat = GetRepeatCount(args);
				_intArgs = GetIntArgs(args);
				_txt = GetTxt();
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
				SingletonBase<PanelManager>.Instance.OpenPanel("panel_marquee", PanelAnchor.Top, PanelControlOption.ActivePanel, 500, PanelGroup.GameTopUI);
			}
			if (panel.Isbusy())
			{
				_receiver.AddCommand(this);
			}
			else
			{
				AddMsg(panel);
			}
		}

		private string GetPlayerName(object[] args)
		{
			if (args.Length < 1)
			{
				Log.Warn("Unexpected length of argument array to get player name");
				return string.Empty;
			}
			return args[0].ToString();
		}

		private int GetShowOffID(object[] args)
		{
			if (args.Length < 2)
			{
				Log.Warn("Unexpected length of argument array to get show off ID");
				return 0;
			}
			int result = 0;
			if (!int.TryParse(args[1].ToString(), out result))
			{
				Log.Warn("Unexpected show off id argument: {0}", args[1]);
				return 0;
			}
			return result;
		}

		private int GetRepeatCount(object[] args)
		{
			if (args.Length < 3)
			{
				Log.Warn("Unexpected length of argument array to get repeat count");
				return 0;
			}
			int result = 0;
			if (!int.TryParse(args[2].ToString(), out result))
			{
				Log.Warn("Unexpected repeat count argument: {0}", args[2]);
				return 0;
			}
			return result;
		}

		private int[] GetIntArgs(object[] args)
		{
			if (args.Length < 4)
			{
				Log.Warn("Unexpected length of argument array to get str arguments");
				return null;
			}
			return (int[])args[3];
		}

		private string GetTxt()
		{
			if (!RTDesignUtil.ShowOffForm.HasRow(_showOffID))
			{
				Log.Warn("Invalid show off ID {0}", _showOffID);
				return string.Empty;
			}
			R_DesignShowOffRow row = RTDesignUtil.ShowOffForm.GetRow(_showOffID);
			string text = CommonUtil.GetText(row.SysMsg);
			int[] argType = row.ArgType;
			List<object> list = new List<object>();
			for (int i = 0; i < argType.Length; i++)
			{
				int value = 0;
				if (_intArgs != null && i != 0 && i < _intArgs.Length)
				{
					value = _intArgs[i];
				}
				string content = GetContent((ShowOffArgType)argType[i], value);
				if (!string.IsNullOrEmpty(content))
				{
					list.Add(content);
				}
			}
			return string.Format(text, list.ToArray());
		}

		private void AddMsg(PanelMarquee panel)
		{
			if (CheckEmpty())
			{
				Log.Warn("Get empty message, abort message adding");
				return;
			}
			int num = _repeat + 1;
			for (int i = 0; i < num; i++)
			{
				panel.AddMsg(_txt);
			}
		}

		private bool CheckEmpty()
		{
			return string.IsNullOrEmpty(_txt);
		}

		private string GetContent(ShowOffArgType type, int value)
		{
			string result = string.Empty;
			switch (type)
			{
			case ShowOffArgType.PlayerName:
				result = _playerName;
				break;
			case ShowOffArgType.RoleName:
				if (!RTDesignUtil.RoleForm.HasRow(value))
				{
					Log.Warn("Invalid role ID {0} to get role name", value);
				}
				else
				{
					result = RTDesignUtil.RoleForm.GetRow(value).Name;
				}
				break;
			case ShowOffArgType.ItemName:
				if (!RTDesignUtil.ItemForm.HasRow(value))
				{
					Log.Warn("Invalid item ID {0} to get item name", value);
				}
				else
				{
					result = RTDesignUtil.ItemForm.GetRow(value).ItemName;
				}
				break;
			case ShowOffArgType.EquipmentName:
				if (!RTDesignUtil.EquipmentForm.HasRow(value))
				{
					Log.Warn("Invalid equipment ID {0} to get equipment name", value);
				}
				else
				{
					result = RTDesignUtil.EquipmentForm.GetRow(value).Name;
				}
				break;
			case ShowOffArgType.AchievementName:
			{
				Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(value);
				if (achievement == null)
				{
					Log.Warn("Invalid achivement ID {0} to get achievement name", value);
				}
				else
				{
					result = achievement.Name;
				}
				break;
			}
			case ShowOffArgType.Number:
				result = value.ToString();
				break;
			default:
				Log.Warn("Unexpected show off argument type {0}", type);
				break;
			case ShowOffArgType.None:
				break;
			}
			return result;
		}
	}
}

using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class TeamMenuRule : UIRoleRule
	{
		private enum StateType
		{
			None,
			Bar,
			Menu
		}

		private UIRoleData _selected;

		private UIRoleIcon Icon { get; set; }

		private StateType Type { get; set; }

		private Action ShowMenuAction { get; set; }

		private Action<UIRoleIcon> BarAction { get; set; }

		private Action<UIRoleIcon> MenuAction { get; set; }

		public List<RoleData> TeamRoles { get; set; }

		public UIRoleData SelectRole
		{
			get
			{
				return _selected;
			}
			set
			{
				UIRoleData selected = _selected;
				_selected = value;
				Parse(_selected);
				if (selected != null)
				{
					Parse(selected);
				}
			}
		}

		public void Init(Action showMenuAction, Action<UIRoleIcon> barAction, Action<UIRoleIcon> menuAction)
		{
			SelectRole = null;
			ShowMenuAction = showMenuAction;
			BarAction = barAction;
			MenuAction = menuAction;
		}

		public virtual void CheckShowMenu()
		{
			ShowMenu();
		}

		public void BarIconSelect(UIRoleIcon icon)
		{
			Icon = icon;
			Type = StateType.Bar;
			OnRoleSelect(icon.UIRole.Role);
		}

		public void MenuIconSelect(UIRoleIcon icon)
		{
			Icon = icon;
			Type = StateType.Menu;
			OnRoleSelect(icon.UIRole.Role);
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = CheckIsFiltered(data.Role);
			if (data.IsFiltered)
			{
				if (data.Role.IsInTeam(isReal: true))
				{
					return Define.Normal | Define.Select;
				}
				return Define.Normal | UIRoleType.Mask;
			}
			if (SelectRole != null && SelectRole.Role.uid == data.Role.uid)
			{
				return Define.Normal | Define.Select;
			}
			return Define.Normal;
		}

		protected virtual bool CheckIsFiltered(RoleData role)
		{
			for (int i = 0; i < TeamRoles.Count; i++)
			{
				if (TeamRoles[i].uid == role.uid)
				{
					return true;
				}
			}
			return false;
		}

		protected virtual void OnRoleSelect(RoleData role)
		{
			SelectResult(value: true);
		}

		protected void SelectResult(bool value)
		{
			if (value && Type != 0 && !(Icon == null))
			{
				if (Type == StateType.Bar)
				{
					BarAction.SafeInvoke(Icon);
				}
				else if (Type == StateType.Menu)
				{
					MenuAction.SafeInvoke(Icon);
				}
				Type = StateType.None;
				Icon = null;
			}
		}

		protected void ShowMenu()
		{
			ShowMenuAction.SafeInvoke();
		}
	}
}

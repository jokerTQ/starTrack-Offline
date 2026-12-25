using System;
using Game.Core.Extension;
using Game.Gui.Component.BracerGuild;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	[RequireComponent(typeof(UIButton))]
	public class UITeamRoleListUnit : UIRoleListUnit
	{
		private UIButton _button;

		public new RoleData Role
		{
			get
			{
				return base.Role;
			}
			set
			{
				Button.isEnabled = value != null;
				SetRole(value);
			}
		}

		public Action<UITeamRoleListUnit> OnClicked { get; set; }

		public Action<UITeamRoleListUnit, bool> OnHovered { get; set; }

		private UIButton Button
		{
			get
			{
				if (_button == null)
				{
					_button = GetComponent<UIButton>();
				}
				return _button;
			}
		}

		private void OnClick()
		{
			OnClicked.SafeInvoke(this);
		}

		private new void OnHover(bool isOver)
		{
			OnHovered.SafeInvoke(this, isOver);
		}
	}
}

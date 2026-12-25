using Game.Core.Event;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleIconEvent : EventBase
	{
		public const int ON_HOVER_ENTER = 1;

		public const int ON_HOVER_EXIT = 2;

		public const int ON_CLICK = 3;

		public const int ON_DROP = 4;

		public const int ON_LONG_PRESS = 5;

		public UIRoleIcon Icon { get; private set; }

		public GameObject DropTarget { get; private set; }

		public UIRoleIconEvent(UIRoleIcon icon)
		{
			Icon = icon;
		}

		public UIRoleIconEvent(UIRoleIcon icon, GameObject dropTarget)
		{
			Icon = icon;
			DropTarget = dropTarget;
		}
	}
}

using Game.Core.Event;
using Game.Player.Role;

namespace Game.Gui.Component.Role
{
	public class UIRoleTeamMenuEvent : EventBase
	{
		public const int ON_SHOW_MENU = 1;

		public const int ON_HIDE_MENU = 2;

		public const int ON_SELECT = 3;

		public const int ON_HOVER_IN = 4;

		public const int ON_HOVER_OUT = 5;

		public const int ON_ROLE_UPDATE = 6;

		public static readonly UIRoleTeamMenuEvent Empty = new UIRoleTeamMenuEvent();

		public RoleData HoverRole { get; private set; }

		public UIRoleTeamMenuEvent()
		{
		}

		public UIRoleTeamMenuEvent(RoleData role)
		{
			HoverRole = role;
		}
	}
}

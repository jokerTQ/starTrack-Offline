using System.Collections.Generic;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class HoverObject
	{
		public int Score => (Role != null) ? Role.GetRoleOriginScore() : 0;

		public RoleData Role { get; set; }

		public Dictionary<RoleAttribute, int> Attributes { get; set; }

		public bool IsFiltered { get; set; }
	}
}

using System.Collections.Generic;

namespace Game.Player.Role
{
	public sealed class ServerRoleUpdateEventArgs
	{
		public List<RoleData> Roles { get; set; }

		public RoleCreateType CreateType { get; set; }
	}
}

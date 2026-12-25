using Game.Player.Role;

namespace Game.Gui.Component.Role
{
	public class UIRoleData
	{
		public static UIRoleData Empty = new UIRoleData(null);

		public UIRoleType Type;

		public bool IsFiltered;

		public string UnLockText = string.Empty;

		public int SelectOrder;

		public RoleData Role { get; set; }

		public UIRoleData(RoleData role)
		{
			Role = role;
			Type = Define.Normal;
			UnLockText = string.Empty;
		}

		~UIRoleData()
		{
			Role = null;
		}
	}
}

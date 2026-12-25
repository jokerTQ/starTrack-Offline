using Game.Player.Role;

namespace Game.Gui.Component.Role
{
	public abstract class UIRoleRule
	{
		public SortType SortType { get; set; }

		public void Parse(UIRoleData data)
		{
			if (data != null)
			{
				data.Type = OnParse(data) | Define.GetUIRoleType(SortType);
			}
		}

		protected abstract UIRoleType OnParse(UIRoleData data);
	}
}

using Game.Gui.Component.Role;

namespace Game.Console.Role
{
	public class UIRolesMenuRule : UIRoleRule
	{
		private UIRoleData _selected;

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

		public bool IsRoleGroup { get; set; }

		public int RoleGroupID { get; set; }

		public bool IsRarity { get; set; }

		public int Rarity { get; set; }

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = CheckIsFiltered(data);
			if (SelectRole != null && SelectRole.Role.id == data.Role.id)
			{
				return Define.Normal | Define.Select;
			}
			return Define.Normal;
		}

		private bool CheckIsFiltered(UIRoleData data)
		{
			bool result = false;
			if (IsRoleGroup && RoleGroupID != data.Role.RoleGroup)
			{
				result = true;
			}
			if (IsRarity && Rarity != data.Role.Rarity)
			{
				result = true;
			}
			return result;
		}
	}
}

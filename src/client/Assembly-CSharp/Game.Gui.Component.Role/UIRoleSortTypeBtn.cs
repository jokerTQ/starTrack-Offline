using Game.Gui.Component.Common.Dropdown;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleSortTypeBtn : UIDropdownBtnBase
	{
		[SerializeField]
		private SortType _type;

		public override int ID => (int)_type;
	}
}

using Game.Gui.Component.Common.Dropdown;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIDropdownBtnCommon : UIDropdownBtnBase
	{
		[SerializeField]
		private int _id;

		public override int ID => _id;
	}
}

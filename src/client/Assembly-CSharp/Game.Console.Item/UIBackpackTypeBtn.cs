using Game.Gui.Component.Common.Dropdown;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Console.Item
{
	public class UIBackpackTypeBtn : UIDropdownBtnBase
	{
		[SerializeField]
		private BackpackType _type;

		public override int ID => (int)_type;
	}
}

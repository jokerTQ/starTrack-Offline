using Game.Gui.Component.Common.Dropdown;
using UnityEngine;

namespace Game.Console.Item
{
	public class UIItemRarityTypeBtn : UIDropdownBtnBase
	{
		[SerializeField]
		private RarityType _type;

		public override int ID => (int)_type;
	}
}

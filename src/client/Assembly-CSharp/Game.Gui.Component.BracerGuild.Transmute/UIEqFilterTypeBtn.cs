using Game.Gui.Component.Common.Dropdown;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Transmute
{
	public class UIEqFilterTypeBtn : UIDropdownBtnBase
	{
		[SerializeField]
		private EqFilterType _type;

		public override int ID => (int)_type;
	}
}

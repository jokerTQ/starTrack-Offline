using Game.Gui.Component.Common.Dropdown;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UICombatStateBtn : UIDropdownBtnBase
	{
		[SerializeField]
		private EnCombatState _type;

		public override int ID => (int)_type;
	}
}

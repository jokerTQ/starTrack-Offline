using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.Vantage
{
	public class UIVantageType : MonoBehaviour
	{
		[SerializeField]
		private EnCombatState _state;

		public EnCombatState State => _state;
	}
}

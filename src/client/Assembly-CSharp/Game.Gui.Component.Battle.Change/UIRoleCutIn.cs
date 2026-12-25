using Game.Battle.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Change
{
	public class UIRoleCutIn : MonoBehaviour
	{
		[SerializeField]
		private Transform HardPoint;

		private BattleUnit _unit;

		public void Show(BattleUnit unit)
		{
			if (unit != null)
			{
				_unit = unit;
				SetCutIn(_unit.CharUI.CutIn);
				HardPoint.gameObject.SetGoActive(bActive: true);
			}
		}

		public void Hide()
		{
			if (_unit != null)
			{
				_unit.CharUI.ResetCutIn();
				_unit = null;
				HardPoint.gameObject.SetGoActive(bActive: false);
			}
		}

		private void SetCutIn(GameObject cutIn)
		{
			if ((bool)cutIn)
			{
				cutIn.transform.SetParent(HardPoint, worldPositionStays: false);
			}
		}
	}
}

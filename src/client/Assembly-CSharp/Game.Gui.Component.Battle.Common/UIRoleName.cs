using Game.Battle.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Common
{
	public class UIRoleName : MonoBehaviour
	{
		[SerializeField]
		private UILabel _label;

		public void Show(BattleUnit unit)
		{
			if (unit != null)
			{
				_label.text = unit.Name;
				base.gameObject.SetGoActive(bActive: true);
			}
		}

		public void Hide()
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void Awake()
		{
			base.gameObject.SetGoActive(bActive: false);
		}
	}
}

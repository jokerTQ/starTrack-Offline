using UnityEngine;

namespace Game.Gui.Component.Battle.Common
{
	public class UIHelperTag : MonoBehaviour
	{
		[SerializeField]
		private UIWidget _widget;

		private bool _initialSet;

		public void Show()
		{
			_initialSet = true;
			base.gameObject.SetGoActive(bActive: true);
		}

		public void Hide()
		{
			_initialSet = true;
			base.gameObject.SetGoActive(bActive: false);
		}

		private void Awake()
		{
			if (!_initialSet)
			{
				Hide();
			}
		}
	}
}

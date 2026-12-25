using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIButtonActiveEffect : MonoBehaviour
	{
		public GameObject onEffect;

		public GameObject offEffect;

		private UIButton _uiButton;

		private void Awake()
		{
			_uiButton = GetComponent<UIButton>();
		}

		public void SetGoActiveEffect(bool active)
		{
			if (onEffect != null)
			{
				onEffect.SetActive(active);
			}
			if (offEffect != null)
			{
				offEffect.SetActive(!active);
			}
			_uiButton.enabled = active;
		}
	}
}

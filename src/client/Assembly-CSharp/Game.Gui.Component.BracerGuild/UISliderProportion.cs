using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UISliderProportion : MonoBehaviour
	{
		[SerializeField]
		private int _maxValue = 1000;

		private UISlider _uiSlider;

		public void SetValue(int value)
		{
			UpdateStatus(value);
		}

		private void UpdateStatus(int value)
		{
			_uiSlider.value = (float)value / (float)_maxValue;
		}

		private void Awake()
		{
			_uiSlider = GetComponent<UISlider>();
		}
	}
}

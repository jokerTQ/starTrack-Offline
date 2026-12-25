using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Console.TimeScale
{
	public class UITimeScaleConsole : MonoBehaviour
	{
		[SerializeField]
		private UISliderInput _slider;

		private void Start()
		{
			Timing.RunCoroutine(Init());
		}

		private void OnEnable()
		{
			_slider.InputValue = Time.timeScale;
			_slider.OnChange = OnSliderChange;
		}

		private IEnumerator<float> Init()
		{
			yield return Timing.WaitForOneFrame;
			_slider.InputValue = 1f;
		}

		private void OnSliderChange()
		{
			Time.timeScale = _slider.InputValue;
		}
	}
}

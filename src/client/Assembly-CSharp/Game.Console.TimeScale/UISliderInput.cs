using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Console.TimeScale
{
	public class UISliderInput : MonoBehaviour
	{
		[SerializeField]
		private UISlider _slider;

		[SerializeField]
		private UIInput _input;

		[SerializeField]
		private float _min;

		[SerializeField]
		private float _max = 1f;

		private float _inputValue;

		private bool _isSelected;

		private float Total => _max - _min;

		public float InputValue
		{
			get
			{
				return _inputValue;
			}
			set
			{
				_inputValue = value * 100f;
				_inputValue = Mathf.Round(_inputValue) / 100f;
				_input.value = _inputValue.ToString();
				_inputValue = value;
				_input.Submit();
			}
		}

		public Action OnChange { get; set; }

		private void Awake()
		{
			EventDelegate.Add(_slider.onChange, OnSliderChange);
			EventDelegate.Add(_input.onSubmit, OnInput);
		}

		private void Update()
		{
			if (_input.isSelected)
			{
				_isSelected = true;
			}
			if (!_input.isSelected && _isSelected)
			{
				_input.Submit();
				_isSelected = false;
			}
		}

		private void OnSliderChange()
		{
			InputValue = Total * _slider.value;
			OnChange.SafeInvoke();
		}

		private void OnInput()
		{
			InputValue = Mathf.Clamp(float.Parse(_input.value), _min, _max);
			_slider.value = InputValue / Total;
			OnChange.SafeInvoke();
		}
	}
}

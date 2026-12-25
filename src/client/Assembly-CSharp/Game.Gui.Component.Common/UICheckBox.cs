using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UICheckBox : MonoBehaviour
	{
		[SerializeField]
		private UISprite _sprite;

		[SerializeField]
		private bool _startValue;

		private bool _value;

		private bool _init = true;

		public bool Value
		{
			get
			{
				if (_init)
				{
					Value = _startValue;
				}
				return _value;
			}
			set
			{
				_init = false;
				if ((bool)_sprite)
				{
					_sprite.alpha = (value ? 1 : 0);
				}
				_value = value;
			}
		}

		public Action OnValueChange { get; set; }

		private void Start()
		{
			if (_init)
			{
				Value = _startValue;
			}
		}

		private void OnClick()
		{
			Value = !Value;
			OnValueChange.SafeInvoke();
		}
	}
}

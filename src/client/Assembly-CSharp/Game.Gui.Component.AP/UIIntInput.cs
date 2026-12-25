using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.AP
{
	public class UIIntInput : MonoBehaviour
	{
		[SerializeField]
		private UIInput _input;

		private Collider _collider;

		private UIInput Input
		{
			get
			{
				if (!_input)
				{
					_input = GetComponent<UIInput>();
				}
				return _input;
			}
		}

		private Collider Collider
		{
			get
			{
				if (!_collider)
				{
					_collider = GetComponent<Collider>();
				}
				return _collider;
			}
		}

		public int Value
		{
			get
			{
				int result = 0;
				if ((bool)Input)
				{
					int.TryParse(Input.value, out result);
				}
				return result;
			}
			set
			{
				if ((bool)Input)
				{
					Input.value = value.ToString();
				}
			}
		}

		public bool Active
		{
			get
			{
				return Collider.enabled;
			}
			set
			{
				Collider.enabled = value;
				if (value)
				{
					Value = 1;
				}
				else
				{
					Value = 0;
				}
			}
		}

		public Action OnSubmit { get; set; }

		private void Start()
		{
			Input.onSubmit.Add(new EventDelegate(OnInput));
		}

		private void OnInput()
		{
			OnSubmit.SafeInvoke();
		}

		protected void OnSelect(bool isSelected)
		{
			if (!isSelected && (bool)Input)
			{
				Input.value = Value.ToString();
				Input.Submit();
			}
		}
	}
}

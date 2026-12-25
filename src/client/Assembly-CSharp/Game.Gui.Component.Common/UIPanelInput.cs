using System;
using Game.Core.Event;
using Game.Core.Util;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIPanelInput : MonoBehaviour
	{
		[SerializeField]
		private GameObject _objInputLever;

		[SerializeField]
		private UIPanel _panelInput;

		[SerializeField]
		private UIInput _inputNumber;

		[SerializeField]
		private UIButton _btnInputAdd;

		[SerializeField]
		private UIButton _btnInputReduce;

		private EventDispatcher<UIPanelInputEvent> _event;

		private int _inputDigit;

		private int _defaultMax;

		public int InputShowNumber;

		public int MaxNumber;

		private double _isPress;

		private bool _isAdd;

		private double _speed;

		private double _limit = 0.25;

		public EventDispatcher<UIPanelInputEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<UIPanelInputEvent>();
				}
				return _event;
			}
		}

		private void Awake()
		{
			MaxNumber = 0;
			_defaultMax = 999999;
		}

		private unsafe void Start()
		{
			_btnInputAdd.AddOnClickEvent(new EventDelegate.Callback(() => InputAdd()));
			_btnInputReduce.AddOnClickEvent(new EventDelegate.Callback(() => InputReduce()));
			_inputNumber.AddEvent(E_DelegateType.OnSubmit, InputSubmit);
			_inputNumber.AddEvent(E_DelegateType.OnChange, InputSubmit);
		}

		private void OnEnable()
		{
			Reset();
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void Update()
		{
			if (_btnInputAdd.state != UIButtonColor.State.Pressed && _btnInputReduce.state != UIButtonColor.State.Pressed)
			{
				_isPress = 0.0;
				return;
			}
			if (_btnInputAdd.state == UIButtonColor.State.Pressed && _isPress <= 0.1)
			{
				_isPress = EpochTime.Current;
				_isAdd = true;
			}
			if (_btnInputReduce.state == UIButtonColor.State.Pressed && _isPress <= 0.1)
			{
				_isPress = EpochTime.Current;
				_isAdd = false;
			}
			_speed = EpochTime.Current - _isPress;
			if (_isPress >= 0.1 && _speed >= _limit)
			{
				if (_isAdd)
				{
					InputAdd((int)Math.Ceiling(_speed));
				}
				else
				{
					InputReduce((int)Math.Ceiling(_speed));
				}
			}
		}

		public void Reset()
		{
			_inputDigit = 0;
			InputShowNumber = 0;
			MaxNumber = 0;
			_inputNumber.value = InputShowNumber.ToString();
		}

		public void SetDefaultValue(int value)
		{
			InputShowNumber = value;
			_inputNumber.value = InputShowNumber.ToString();
			_inputNumber.gameObject.SetGoActive(bActive: true);
		}

		private void InputAdd(int num = 1)
		{
			int num2 = Mathf.Min(MaxNumber, _defaultMax);
			if (InputShowNumber < num2)
			{
				if (num == 0)
				{
					num = 1;
				}
				InputShowNumber += num;
				if (InputShowNumber > num2)
				{
					InputShowNumber = num2;
				}
				_inputNumber.value = InputShowNumber.ToString();
				Event.Dispatch(1, new UIPanelInputEvent(Convert.ToInt32(_inputNumber.value)));
			}
		}

		private void InputReduce(int num = 1)
		{
			int num2 = 0;
			if (InputShowNumber > num2)
			{
				if (num == 0)
				{
					num = 1;
				}
				InputShowNumber -= num;
				if (InputShowNumber < num2)
				{
					InputShowNumber = num2;
				}
				_inputNumber.value = InputShowNumber.ToString();
				Event.Dispatch(1, new UIPanelInputEvent(Convert.ToInt32(_inputNumber.value)));
			}
		}

		private void InputSubmit()
		{
			int num = Mathf.Min(MaxNumber, _defaultMax);
			int num2 = 0;
			if (_inputNumber.value == string.Empty)
			{
				_inputNumber.value = num2.ToString();
			}
			InputShowNumber = Convert.ToInt32(_inputNumber.value);
			if (InputShowNumber > num)
			{
				InputShowNumber = num;
			}
			else if (InputShowNumber < num2)
			{
				InputShowNumber = num2;
			}
			_inputNumber.value = InputShowNumber.ToString();
			Event.Dispatch(1, new UIPanelInputEvent(Convert.ToInt32(_inputNumber.value)));
		}
	}
}

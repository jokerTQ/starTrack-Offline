using UnityEngine;

namespace Game.Gui.Component
{
	public class UIDynamicBar : UIProgressBar
	{
		public float duration;

		public UILabel valueLbl;

		[SerializeField]
		[HideInInspector]
		protected int _value;

		[SerializeField]
		[HideInInspector]
		protected int _maxValue;

		[HideInInspector]
		[SerializeField]
		protected int _minValue;

		[SerializeField]
		[HideInInspector]
		protected string _valueFormat;

		private bool _update;

		private float _updateFromValue;

		private float _updateToValue;

		private float _updatePerValue;

		private float _dirtyDuration;

		public new int value
		{
			get
			{
				return _value;
			}
			set
			{
				UpdateValue(value);
			}
		}

		public int max
		{
			get
			{
				return _maxValue;
			}
			set
			{
				_maxValue = value;
			}
		}

		public int min
		{
			get
			{
				return _minValue;
			}
			set
			{
				_minValue = value;
			}
		}

		public string valueFormat
		{
			get
			{
				return _valueFormat;
			}
			set
			{
				_valueFormat = value;
				UpdateValue(this.value);
			}
		}

		protected new void Update()
		{
			OnUpdate();
		}

		private void OnUpdate()
		{
			if (_update)
			{
				_dirtyDuration += Time.deltaTime;
				float num = _updateFromValue + _updatePerValue * _dirtyDuration;
				if (_dirtyDuration >= duration || num >= _updateToValue)
				{
					_update = false;
					num = _updateToValue;
				}
				UpdateValue(Mathf.RoundToInt(num));
			}
		}

		private void StartUpdate(int val)
		{
			_update = true;
			_updateFromValue = value;
			_updateToValue = val;
			_updatePerValue = (float)(val - value) / duration;
			_dirtyDuration = 0f;
		}

		private void UpdateValue(int val)
		{
			_value = val;
			if (max != 0)
			{
				base.value = (float)val / (float)max;
			}
			else
			{
				base.value = 0f;
			}
			if (valueLbl != null && !string.IsNullOrEmpty(valueFormat))
			{
				string text = valueFormat;
				text = text.Replace("[val]", value.ToString());
				text = text.Replace("[min]", min.ToString());
				text = text.Replace("[max]", max.ToString());
				valueLbl.text = text;
			}
		}

		public void UpdateToValue(int val)
		{
			if (duration == 0f)
			{
				UpdateValue(val);
			}
			else
			{
				StartUpdate(val);
			}
		}
	}
}

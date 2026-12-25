using System;
using Game.Common;
using UnityEngine;

namespace Game.Gui.Component.Common.Bar
{
	public class UIBar : TweenBase
	{
		private const int MAX_ZERO_TEXT = 200003321;

		[SerializeField]
		private UISprite _bar;

		[SerializeField]
		private UILabel _text;

		[SerializeField]
		private bool _displayPercentage;

		[SerializeField]
		private bool _allowMaxZero = true;

		private float _max;

		private float _currValue;

		private float _from;

		private float _to;

		private float _gap;

		public float Max
		{
			get
			{
				return _max;
			}
			set
			{
				_max = value;
				UpdateBar();
			}
		}

		public float Value
		{
			get
			{
				return _currValue;
			}
			set
			{
				_currValue = value;
				UpdateBar();
			}
		}

		public Action OnFinish { get; set; }

		public void UpdateToValue(float val)
		{
			_from = Value;
			_to = val;
			_gap = val - Value;
			Play();
		}

		public void Skip()
		{
			Cancel();
		}

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
			_invert = false;
		}

		protected override void OnTween(float amount)
		{
			Value = _from + _gap * amount;
			UpdateBar();
		}

		protected override void OnTweenFinish()
		{
			Value = _to;
			_from = _to;
			_gap = 0f;
			UpdateBar();
			if (OnFinish != null)
			{
				OnFinish();
			}
		}

		private void UpdateBar()
		{
			UpdateBar(Value, Max);
		}

		private void UpdateBar(float nowV, float maxV)
		{
			if ((bool)_bar)
			{
				if (maxV == 0f)
				{
					_bar.fillAmount = (_allowMaxZero ? 1 : 0);
				}
				else
				{
					_bar.fillAmount = nowV / maxV;
				}
			}
			if ((bool)_text)
			{
				if (maxV == 0f && _allowMaxZero)
				{
					_text.text = CommonUtil.GetText(200003321);
					return;
				}
				float num = ((!_displayPercentage) ? nowV : (_bar.fillAmount * 100f));
				_text.text = num.ToString("F0");
			}
		}
	}
}

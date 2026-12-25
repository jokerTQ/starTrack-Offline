using System;
using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UINumeralMotion : MonoBehaviour
	{
		[SerializeField]
		private UILabel _uiLabel;

		public int numeral;

		public float motionTimeInterval = 0.1f;

		public bool onEnablePlay;

		private int _countQuantity;

		private int _numeralMotion;

		private float _countTime;

		private string _numeralDeputy;

		public bool InUse { get; private set; }

		private void OnEnable()
		{
			if (onEnablePlay && int.TryParse(_uiLabel.text, out var _))
			{
				numeral = Convert.ToInt32(_uiLabel.text);
				PlayJumpNumber();
			}
		}

		public void PlayJumpNumber(bool uesUILabelValue = true)
		{
			if (uesUILabelValue && _uiLabel != null && int.TryParse(_uiLabel.text, out var _))
			{
				numeral = Convert.ToInt32(_uiLabel.text);
			}
			PlayNumeral(numeral.ToString());
		}

		public void PlayJumpNumber(int number)
		{
			numeral = number;
			PlayNumeral(numeral.ToString());
		}

		public void SetTextAndStopJumping(string text)
		{
			numeral = 0;
			Timing.KillCoroutines(GetInstanceID());
			if (_uiLabel != null)
			{
				_uiLabel.text = text;
			}
		}

		private void PlayNumeral(string price)
		{
			_countTime = 0f;
			_countQuantity = 0;
			_numeralDeputy = string.Empty;
			InUse = true;
			Timing.RunCoroutine(NumeralMotion(price), GetInstanceID());
		}

		private IEnumerator<float> NumeralMotion(string price)
		{
			while (_countQuantity < price.Length)
			{
				_numeralMotion += 3;
				_numeralMotion %= 10;
				_uiLabel.text = $"{_numeralMotion + _numeralDeputy}";
				if (_countTime > motionTimeInterval)
				{
					_countQuantity++;
					_numeralDeputy = price[price.Length - _countQuantity] + _numeralDeputy;
					_countTime = 0f;
				}
				else
				{
					_countTime += Time.deltaTime;
				}
				yield return Timing.WaitForOneFrame;
			}
			InUse = false;
			_uiLabel.text = $"{numeral}";
		}
	}
}

using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIAttributeBar : MonoBehaviour
	{
		[SerializeField]
		private int _maxLength;

		[SerializeField]
		private UIPlayTween _playTween;

		[SerializeField]
		private TweenWidth _twLength;

		[SerializeField]
		private UILabel _lbValue;

		[SerializeField]
		private UINumeralMotion _numMotion;

		private int _value;

		private int _maxValue;

		public void PlayUpdateBarZero()
		{
			if (_value <= 0)
			{
				_twLength.gameObject.SetGoActive(bActive: false);
			}
		}

		public void SetValue(int value, int maxValue)
		{
			_value = value;
			_maxValue = maxValue;
			_lbValue.text = _value.ToString();
		}

		public void UpdateSetValue(int value, int maxValue)
		{
			_value = value;
			_maxValue = maxValue;
			_lbValue.text = _value.ToString();
			if (_maxValue != 0)
			{
				UpdateExpLength();
			}
			else
			{
				PlayUpdateBarLength(_twLength, 0);
			}
		}

		public void PlayTo(float width)
		{
			int width2 = (int)((float)_maxLength * width);
			PlayUpdateBarLength(_twLength, width2);
		}

		public void PlayZeroTo(float width)
		{
			int width2 = (int)((float)_maxLength * width);
			PlayUpdateBarZeroToLength(_twLength, width2);
		}

		private void UpdateExpLength()
		{
			int spriteWidth = GetSpriteWidth(_value, _maxValue);
			PlayUpdateBarZeroToLength(_twLength, spriteWidth);
		}

		private int GetSpriteWidth(int exp, int maxExp)
		{
			float num = (float)exp / (float)maxExp;
			if (num > 1f)
			{
				num = 1f;
			}
			int maxLength = _maxLength;
			return (int)((float)maxLength * num);
		}

		private void PlayUpdateBarLength(TweenWidth twLength, int width)
		{
			if (twLength != null)
			{
				twLength.gameObject.SetGoActive(bActive: true);
				twLength.from = twLength.cachedWidget.width;
				twLength.to = width;
				_playTween.Play(forward: true);
				_numMotion.PlayJumpNumber();
			}
		}

		private void PlayUpdateBarZeroToLength(TweenWidth twLength, int width)
		{
			if (twLength != null)
			{
				twLength.gameObject.SetGoActive(bActive: true);
				twLength.from = 0;
				twLength.to = width;
				_playTween.Play(forward: true);
				_numMotion.PlayJumpNumber();
			}
		}
	}
}

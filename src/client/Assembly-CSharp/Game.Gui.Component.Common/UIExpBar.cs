using System.Collections.Generic;
using Game.Player.Level;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIExpBar : MonoBehaviour
	{
		[SerializeField]
		private int _maxLength;

		[SerializeField]
		private TweenWidth _twLength;

		[SerializeField]
		private TweenWidth _twAddLength;

		[SerializeField]
		private UIPlayTween _ptExp;

		[SerializeField]
		private UIPlayTween _ptNextExp;

		[SerializeField]
		private UINumeralMotion _numMotionExp;

		[SerializeField]
		private UINumeralMotion _numMotionNextExp;

		public bool expPerformance;

		public float performPeriod;

		private int _addExp;

		private Level _baseLevel;

		private void Awake()
		{
			_addExp = 0;
			_baseLevel = null;
		}

		public void SetBaseLevel(Level baseLevel)
		{
			_baseLevel = baseLevel;
			_addExp = 0;
			if (_baseLevel == null)
			{
				PlayUpdateExpZeroToLength(_ptExp, _twLength, 0);
				PlayUpdateExpZeroToLength(_ptNextExp, _twAddLength, 0);
				if ((bool)_numMotionExp)
				{
					SetNumeralAndPlayJumping(_numMotionExp, 0, playJumping: true);
				}
				if ((bool)_numMotionNextExp)
				{
					SetNumeralAndPlayJumping(_numMotionNextExp, 0, playJumping: true);
				}
				return;
			}
			if (_baseLevel.Lv == _baseLevel.LvMax)
			{
				PlayUpdateExpLength(_ptExp, _twLength, _maxLength);
				PlayUpdateExpLength(_ptNextExp, _twAddLength, 0);
				if ((bool)_numMotionExp)
				{
					SetTextAndStopJumping(_numMotionExp, "MAX");
				}
				if ((bool)_numMotionNextExp)
				{
					SetTextAndStopJumping(_numMotionNextExp, "---");
				}
				return;
			}
			int spriteWidth = GetSpriteWidth(_baseLevel.Xp, _baseLevel.XpCap);
			PlayUpdateExpZeroToLength(_ptExp, _twLength, spriteWidth);
			PlayUpdateExpZeroToLength(_ptNextExp, _twAddLength, spriteWidth);
			if ((bool)_numMotionExp)
			{
				SetNumeralAndPlayJumping(_numMotionExp, _baseLevel.Xp, playJumping: true);
			}
			if ((bool)_numMotionNextExp)
			{
				SetNumeralAndPlayJumping(_numMotionNextExp, _baseLevel.XpRequiredForLevelUp, playJumping: true);
			}
		}

		public void SetIncreasedExp(int addExp)
		{
			if (addExp >= 0)
			{
				if (_baseLevel == null)
				{
					Log.Warn("Invalid base level");
				}
				else if (_baseLevel.Lv != _baseLevel.LvMax)
				{
					Timing.KillCoroutines(GetInstanceID());
					Timing.RunCoroutine(PerfromIncreasingExp(addExp), GetInstanceID());
					SetIncreaseExpLabel(addExp);
				}
			}
		}

		public void PlayUpdateExpZero()
		{
			if (_twLength != null)
			{
				UISprite component = _twLength.GetComponent<UISprite>();
				if (component != null && _twLength.to == 0)
				{
					_twLength.gameObject.SetGoActive(bActive: false);
				}
			}
			if (_twAddLength != null)
			{
				UISprite component2 = _twAddLength.GetComponent<UISprite>();
				if (component2 != null && _twAddLength.to == 0)
				{
					_twAddLength.gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private IEnumerator<float> PerfromIncreasingExp(int newIncreaseExp)
		{
			UISprite spExp = _twLength.GetComponent<UISprite>();
			UISprite spAddExp = _twAddLength.GetComponent<UISprite>();
			if (spExp == null || spAddExp == null)
			{
				Log.Warn("Invalid UISprite to perform");
				yield break;
			}
			float period = 0f;
			int startAddExp = _addExp;
			int diffExp = newIncreaseExp - _addExp;
			if (expPerformance && diffExp != 0)
			{
				while (period < performPeriod)
				{
					period += Time.deltaTime;
					if (period >= performPeriod || _baseLevel == null)
					{
						break;
					}
					_addExp = startAddExp + (int)(period / performPeriod * (float)diffExp);
					int tempNewExp = 0;
					int tempLevel = _baseLevel.CalcNewLv(_addExp, out tempNewExp);
					if (tempLevel == _baseLevel.LvMax)
					{
						break;
					}
					int tempBaseExpWidth = GetSpriteWidth(_baseLevel.Xp, _baseLevel.XpCap);
					CGlobalExtansions.SetGoActive(bActive: tempLevel <= _baseLevel.Lv && tempBaseExpWidth > 0, go: spExp.gameObject);
					int tempWidth = GetSpriteWidth(maxExp: _baseLevel.GetXpCapLookup()[tempLevel], exp: tempNewExp);
					spAddExp.gameObject.SetGoActive(bActive: true);
					spAddExp.width = tempWidth;
					yield return Timing.WaitForOneFrame;
				}
			}
			if (_baseLevel != null)
			{
				_addExp = newIncreaseExp;
				int newExp = 0;
				int level = _baseLevel.CalcNewLv(_addExp, out newExp);
				int baseExpWidth = GetSpriteWidth(_baseLevel.Xp, _baseLevel.XpCap);
				CGlobalExtansions.SetGoActive(bActive: level <= _baseLevel.Lv && baseExpWidth > 0, go: spExp.gameObject);
				if (level == _baseLevel.LvMax)
				{
					spAddExp.gameObject.SetGoActive(bActive: true);
					spAddExp.width = _maxLength;
				}
				else
				{
					CGlobalExtansions.SetGoActive(bActive: (spAddExp.width = GetSpriteWidth(maxExp: _baseLevel.GetXpCapLookup()[level], exp: newExp)) != 0, go: spAddExp.gameObject);
				}
			}
		}

		private void SetIncreaseExpLabel(int addExp)
		{
			int newXp = 0;
			int num = _baseLevel.CalcNewLv(addExp, out newXp);
			if (num == _baseLevel.LvMax)
			{
				if ((bool)_numMotionExp)
				{
					SetTextAndStopJumping(_numMotionExp, "MAX");
				}
				if ((bool)_numMotionNextExp)
				{
					SetTextAndStopJumping(_numMotionNextExp, "---");
				}
				return;
			}
			int num2 = _baseLevel.GetXpCapLookup()[num];
			if ((bool)_numMotionExp)
			{
				SetNumeralAndPlayJumping(_numMotionExp, newXp, playJumping: false);
			}
			if ((bool)_numMotionNextExp)
			{
				SetNumeralAndPlayJumping(_numMotionNextExp, num2 - newXp, playJumping: false);
			}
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

		private void PlayUpdateExpLength(UIPlayTween uiPlayTween, TweenWidth twLength, int width)
		{
			if (!(twLength == null))
			{
				twLength.gameObject.SetGoActive(bActive: true);
				UISprite component = twLength.GetComponent<UISprite>();
				if (component != null)
				{
					twLength.from = component.width;
					twLength.to = width;
					uiPlayTween.Play(forward: true);
				}
			}
		}

		private void PlayUpdateExpZeroToLength(UIPlayTween uiPlayTween, TweenWidth twLength, int width)
		{
			if (!(twLength == null))
			{
				if (width == 0)
				{
					twLength.gameObject.SetGoActive(bActive: false);
					return;
				}
				twLength.gameObject.SetGoActive(bActive: true);
				twLength.from = 0;
				twLength.to = width;
				uiPlayTween.Play(forward: true);
			}
		}

		private void SetNumeralAndPlayJumping(UINumeralMotion uiNumMotion, int value, bool playJumping)
		{
			UILabel component = uiNumMotion.GetComponent<UILabel>();
			component.text = $"{value}";
			if (playJumping)
			{
				uiNumMotion.PlayJumpNumber();
			}
		}

		private void SetTextAndStopJumping(UINumeralMotion numeralMotion, string text)
		{
			if (!(numeralMotion == null))
			{
				numeralMotion.SetTextAndStopJumping(text);
			}
		}
	}
}

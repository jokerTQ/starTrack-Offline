using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using Game.Player.Dungeon;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class UICompleteReward : MonoBehaviour
	{
		private int _gemGetStatus;

		private int _exp;

		private int _bp;

		private int _cashCount;

		[SerializeField]
		private UINumeralMotion _labelEXP;

		[SerializeField]
		private UINumeralMotion _labelBP;

		[SerializeField]
		private UIPlayTween _gemTween;

		[SerializeField]
		private UISprite _spriteGemRed;

		[SerializeField]
		private UISprite _spriteGemGrey;

		[SerializeField]
		private UILabel _labelGemHave;

		[SerializeField]
		private UILabel _labelGemReached;

		[SerializeField]
		private UILabel _labelGemNotReached;

		[SerializeField]
		private UILabel _labelGemEffect;

		[SerializeField]
		private GameObject _nowGetGemPanel;

		public Action PlayEnd { get; set; }

		public int GemGetStatus
		{
			get
			{
				return _gemGetStatus;
			}
			set
			{
				_gemGetStatus = value;
				InitGemGetStatus();
			}
		}

		public int Exp
		{
			get
			{
				return _exp;
			}
			set
			{
				_exp = value;
				InitExp();
			}
		}

		public int Bp
		{
			get
			{
				return _bp;
			}
			set
			{
				_bp = value;
				InitBp();
			}
		}

		public int CashCount
		{
			get
			{
				return _cashCount;
			}
			set
			{
				_cashCount = value;
				InitCashCount();
			}
		}

		public void PlayCompleteReward()
		{
			PlayBgRewardEXP();
		}

		private void OnEnable()
		{
			EventDelegate.Add(_gemTween.onFinished, OnGemTweenPlayerFinished);
		}

		private void OnDisable()
		{
			EventDelegate.Remove(_gemTween.onFinished, OnGemTweenPlayerFinished);
		}

		private void InitGemGetStatus()
		{
			switch (GemGetStatus)
			{
			case 0:
			{
				_spriteGemRed.gameObject.SetActive(value: false);
				_spriteGemGrey.gameObject.SetActive(value: true);
				Color color = _labelGemNotReached.color;
				color.a = 0f;
				_labelGemNotReached.color = color;
				_labelGemNotReached.gameObject.SetActive(value: true);
				_labelGemEffect.text = _labelGemNotReached.text;
				break;
			}
			case 1:
			{
				_spriteGemRed.gameObject.SetActive(value: false);
				_spriteGemGrey.gameObject.SetActive(value: true);
				Color color = _labelGemNotReached.color;
				color.a = 0f;
				_labelGemNotReached.color = color;
				_labelGemReached.gameObject.SetActive(value: true);
				_labelGemEffect.text = _labelGemReached.text;
				break;
			}
			case 2:
			{
				_spriteGemRed.gameObject.SetActive(value: true);
				_spriteGemGrey.gameObject.SetActive(value: false);
				Color color = _labelGemNotReached.color;
				color.a = 1f;
				_labelGemNotReached.color = color;
				_labelGemHave.gameObject.SetActive(value: true);
				_labelGemEffect.text = _labelGemHave.text;
				break;
			}
			case 3:
				_spriteGemRed.gameObject.SetActive(value: false);
				_spriteGemGrey.gameObject.SetActive(value: false);
				_labelGemHave.gameObject.SetActive(value: false);
				_labelGemEffect.text = string.Empty;
				break;
			}
		}

		private void InitCashCount()
		{
			_labelGemReached.text = $"+{CashCount.ToString()}";
		}

		private void InitExp()
		{
			_labelEXP.GetComponent<UILabel>().text = string.Empty;
			_labelEXP.numeral = Exp;
		}

		private void InitBp()
		{
			_labelBP.GetComponent<UILabel>().text = string.Empty;
			_labelBP.numeral = Bp;
		}

		private void PlayBgRewardEXP()
		{
			_labelEXP.PlayJumpNumber();
			Timing.RunCoroutine(PlayRewardEXP());
		}

		private IEnumerator<float> PlayRewardEXP()
		{
			while (_labelEXP.InUse)
			{
				yield return Timing.WaitForOneFrame;
			}
			PlayBgRewardBP();
		}

		private void PlayBgRewardBP()
		{
			_labelBP.PlayJumpNumber();
			Timing.RunCoroutine(PlayRewardBP());
		}

		private IEnumerator<float> PlayRewardBP()
		{
			while (_labelBP.InUse)
			{
				yield return Timing.WaitForOneFrame;
			}
			PlayGemTween();
		}

		private void PlayGemTween()
		{
			Log.Info("Player gem tween");
			_gemTween.Play(forward: true);
			RewardHolder rewardHolder = SingletonBase<PlayerDungeon>.Instance.RewardHolder;
			if (rewardHolder.CashGetStatus == 1)
			{
				_spriteGemRed.gameObject.SetActive(value: true);
				_spriteGemRed.GetComponent<UIPlayTween>().Play(forward: true);
			}
		}

		private void OnGemTweenPlayerFinished()
		{
			PlayEnd.SafeInvoke();
		}
	}
}

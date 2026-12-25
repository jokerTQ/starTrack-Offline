using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.LoginBonus
{
	public class UILoginBonusRewardItem : MonoBehaviour
	{
		public enum GradeType
		{
			Common,
			Medium,
			High
		}

		private const int _ANIMATION_TWEEN_GROUP = 2;

		[SerializeField]
		private UILabel _lbDay;

		[SerializeField]
		private UISprite _titleSprite;

		[SerializeField]
		private UISprite _bgSprite;

		[SerializeField]
		private UISprite _chestCloseSprite;

		[SerializeField]
		private UISprite _chestOpenSprite;

		[SerializeField]
		private GameObject _frame;

		[SerializeField]
		private GameObject _particle;

		[SerializeField]
		private GameObject _available;

		[SerializeField]
		private GameObject _collected;

		private Action<int> _gotNewAnimationOnFinishedAction;

		public int RewardIndex { get; private set; }

		private void Awake()
		{
			Init();
		}

		private void OnDestroy()
		{
			CleanCache();
		}

		public void SetGotNewAnimationOnFinishedAction(Action<int> action)
		{
			_gotNewAnimationOnFinishedAction = action;
		}

		public void SetInfo(int index, int day, int type, bool collected)
		{
			SetRewardIndex(index);
			SetAndShowDayText(day);
			SetGradeAndShowGradeObjectType(type, collected);
			DisableAllUITweeners();
			RecoverUISpriteAlpha(collected);
		}

		public void PlayGotNewAnimation()
		{
			ActivateAndPlayParticalSystem();
			PlayTweenGroup();
		}

		private void Init()
		{
		}

		private void CleanCache()
		{
			_gotNewAnimationOnFinishedAction = null;
		}

		private void SetRewardIndex(int index)
		{
			RewardIndex = index;
		}

		private void SetAndShowDayText(int day)
		{
			_lbDay.gameObject.SetGoActive(bActive: true);
			_lbDay.text = $"第{day}日";
		}

		private void SetGradeAndShowGradeObjectType(int type, bool collected)
		{
			_titleSprite.spriteName = $"DailyBonus_button0{type + 1}";
			_frame.SetActive(type != 0);
			_chestCloseSprite.spriteName = $"DailyBonus_box{type + 1}_close";
			_chestOpenSprite.spriteName = $"DailyBonus_box{type + 1}_open";
			if (type == 0)
			{
				_bgSprite.color = new Color32(201, 178, 142, byte.MaxValue);
			}
			else
			{
				_bgSprite.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
			_available.SetGoActive(!collected);
			_collected.SetGoActive(collected);
			_particle.gameObject.SetGoActive(bActive: false);
		}

		private void DisableAllUITweeners()
		{
			UITweener[] componentsInChildren = base.gameObject.GetComponentsInChildren<UITweener>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
		}

		private void RecoverUISpriteAlpha(bool collected)
		{
			if (_collected != null)
			{
				UISprite[] componentsInChildren = _collected.GetComponentsInChildren<UISprite>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].alpha = 1f;
				}
			}
		}

		private void ActivateAndPlayParticalSystem()
		{
			_available.gameObject.SetGoActive(bActive: true);
			_particle.transform.parent = base.transform;
			_particle.transform.position = base.transform.position;
			_particle.gameObject.SetGoActive(bActive: true);
		}

		private void PlayTweenGroup()
		{
			UIPlayTween orAddComponent = base.gameObject.GetOrAddComponent<UIPlayTween>();
			orAddComponent.tweenGroup = 2;
			orAddComponent.includeChildren = true;
			orAddComponent.resetOnPlay = true;
			EventDelegate.Add(orAddComponent.onFinished, OnPlayTweenFinishDo, oneShot: true);
			orAddComponent.Play(forward: true);
			orAddComponent.enabled = false;
		}

		private void OnPlayTweenFinishDo()
		{
			if (_gotNewAnimationOnFinishedAction != null)
			{
				_gotNewAnimationOnFinishedAction(RewardIndex);
			}
		}
	}
}

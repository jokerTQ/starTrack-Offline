using System;
using AnimationOrTween;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class TweenCtrl
	{
		private Action _onTweenFinished;

		private UIPlayTween _playTween;

		private UIPlayTween _endTween;

		private GameObject _target;

		private Action _acts;

		public GameObject AvatarTarget => _target;

		public TweenCtrl(GameObject go, Action tweenFinished, UIPlayTween endTween = null, bool bDisabledPlayOn = false)
		{
			_target = go;
			_onTweenFinished = tweenFinished;
			_endTween = endTween;
			if (_endTween != null)
			{
				_endTween.resetOnPlay = true;
			}
			InitPlayTween(bDisabledPlayOn);
		}

		public void SetPlayTween(UIPlayTween tween)
		{
			_playTween = tween;
		}

		public UIPlayTween GetTween()
		{
			return _playTween;
		}

		public void SetTweenGroup(int group)
		{
			_playTween.tweenGroup = group;
		}

		public void PlayTween(bool forward, Action act = null)
		{
			if (!_playTween.enabled)
			{
				_playTween.enabled = true;
			}
			if (!forward)
			{
				if (GetTotal() <= 0)
				{
					_acts = (Action)Delegate.Combine(_acts, act);
					OnFinished();
					return;
				}
				UIPlayTween tween = ((!(_endTween != null)) ? _playTween : _endTween);
				SetCloseAction(tween, act);
			}
			if (forward)
			{
				_playTween.Play(forward: true);
			}
			else if (_endTween != null)
			{
				_endTween.Play(forward: true);
			}
			else
			{
				_playTween.Play(forward: false);
			}
		}

		private int GetTotal()
		{
			return (!_playTween.includeChildren) ? _target.GetComponents<UITweener>().Length : _target.GetComponentsInChildren<UITweener>().Length;
		}

		private void SetCloseAction(UIPlayTween tween, Action act)
		{
			_acts = (Action)Delegate.Combine(_acts, act);
			EventDelegate.Add(tween.onFinished, OnFinished, oneShot: true);
		}

		private void InitPlayTween(bool bDisabledPlayOn)
		{
			if (_target.GetComponent<UIPlayTween>() == null)
			{
				_playTween = _target.GetOrAddComponent<UIPlayTween>();
				_playTween.playDirection = Direction.Forward;
				_playTween.resetOnPlay = true;
				_playTween.trigger = Trigger.OnActivate;
				if (bDisabledPlayOn)
				{
					_playTween.ifDisabledOnPlay = EnableCondition.EnableThenPlay;
				}
			}
			else
			{
				_playTween = _target.GetComponent<UIPlayTween>();
			}
		}

		private void OnFinished()
		{
			if (_acts != null)
			{
				_acts();
			}
			_acts = null;
			if (_onTweenFinished != null)
			{
				_onTweenFinished();
			}
		}
	}
}

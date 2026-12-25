using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UICompleteEffect : MonoBehaviour
	{
		private Dictionary<int, UIPlayTween> _completePt = new Dictionary<int, UIPlayTween>();

		public readonly int UPGRADE_DONE_LV_UP = 502;

		public readonly int UPGRADE_DONE = 501;

		private bool _initFlag = true;

		private void InitCompletePlayTween()
		{
			if (!_initFlag)
			{
				return;
			}
			UIPlayTween[] components = base.gameObject.GetComponents<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in components)
			{
				if (!_completePt.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_completePt[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
			_initFlag = false;
		}

		public void ShowUpgradeDoneTween(bool isLvUp, MonoBehaviour target, Action onFinishCallBack)
		{
			InitCompletePlayTween();
			base.gameObject.SetActive(value: true);
			int key = ((!isLvUp) ? UPGRADE_DONE : UPGRADE_DONE_LV_UP);
			if (_completePt.ContainsKey(key))
			{
				UIPlayTween uIPlayTween = _completePt[key];
				uIPlayTween.onFinished.Clear();
				if (onFinishCallBack != null)
				{
					EventDelegate eventDelegate = new EventDelegate();
					eventDelegate.Set(target, onFinishCallBack.Method.Name);
					uIPlayTween.onFinished.Add(eventDelegate);
				}
				uIPlayTween.Play(forward: true);
			}
		}
	}
}

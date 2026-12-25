using AnimationOrTween;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Common.StatusFx
{
	public class StatusFxSoundCtrl : MonoBehaviour
	{
		private UIPlayTween _playTween;

		private void Awake()
		{
			_playTween = base.gameObject.GetOrAddComponent<UIPlayTween>();
			_playTween.resetOnPlay = true;
			_playTween.resetIfDisabled = true;
			_playTween.includeChildren = false;
			_playTween.ifDisabledOnPlay = EnableCondition.EnableThenPlay;
		}

		private void Start()
		{
			_playTween.Play(forward: true);
		}
	}
}

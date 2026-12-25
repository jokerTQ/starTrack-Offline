using System.Collections;
using UnityEngine;

namespace Game.Gui.Component.Common.FloatingText
{
	[RequireComponent(typeof(UIFollow))]
	public abstract class UIFloatingText : MonoBehaviour
	{
		[SerializeField]
		private bool _autoDestroy = true;

		private float _counter;

		private float _timeOut;

		private bool _isPlay;

		private UITweener[] _tweens;

		private UIFollow _follower;

		private UITweener[] Tweens
		{
			get
			{
				if (_tweens == null)
				{
					_tweens = GetComponentsInChildren<UITweener>();
				}
				return _tweens;
			}
		}

		private UIFollow Follower
		{
			get
			{
				if (!_follower)
				{
					_follower = GetComponent<UIFollow>();
				}
				return _follower;
			}
		}

		public void Play(FTData data)
		{
			OnPlay(data);
			_timeOut = data.delay;
			_counter = 0f;
			_isPlay = true;
			Follower.SetTarget(data.target, data.camera);
		}

		protected void Update()
		{
			UpdateTime();
		}

		protected virtual void OnPlay(FTData data)
		{
		}

		protected virtual void OnPlayEnd()
		{
		}

		private void UpdateTime()
		{
			if (!_isPlay)
			{
				return;
			}
			if (_counter <= _timeOut)
			{
				_counter += Time.deltaTime;
				return;
			}
			if (Tweens != null)
			{
				PlayTweens(Tweens);
			}
			_isPlay = false;
		}

		private void PlayTweens(IList tweens)
		{
			AddCallBack(tweens);
			for (int i = 0; i < tweens.Count; i++)
			{
				UITweener uITweener = (UITweener)tweens[i];
				uITweener.ResetToBeginning();
				uITweener.Play(forward: true);
			}
		}

		private void AddCallBack(IList tweens)
		{
			UITweener uITweener = null;
			float num = 0f;
			for (int i = 0; i < tweens.Count; i++)
			{
				UITweener uITweener2 = (UITweener)tweens[i];
				if (uITweener2.delay + uITweener2.duration > num)
				{
					uITweener = uITweener2;
					num = uITweener2.delay + uITweener2.duration;
				}
			}
			if ((bool)uITweener)
			{
				EventDelegate eventDelegate = new EventDelegate(OnPlayEndCB);
				eventDelegate.oneShot = true;
				uITweener.AddOnFinished(eventDelegate);
			}
		}

		private void OnPlayEndCB()
		{
			OnPlayEnd();
			if (_autoDestroy)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}

using Game.Avg.Event;
using Game.Core.Event;
using TitanUtil;
using UnityEngine;

namespace Game.Avg.Fx
{
	public sealed class FxFade : MonoBehaviour
	{
		private EventDispatcher<FxFadeEvent> _event;

		private bool _initDone;

		private UISprite _fadeSprite;

		private TweenAlpha _taFadein;

		private TweenAlpha _taFadeout;

		public EventDispatcher<FxFadeEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<FxFadeEvent>();
				}
				return _event;
			}
		}

		public bool IsFading { get; private set; }

		private void Awake()
		{
			if (!_initDone)
			{
				OnInit();
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_fadeSprite = null;
			_taFadein = null;
			_taFadeout = null;
		}

		private void OnInit()
		{
			_fadeSprite = base.gameObject.GetComponent<UISprite>();
			TweenAlpha[] components = base.gameObject.GetComponents<TweenAlpha>();
			foreach (TweenAlpha tweenAlpha in components)
			{
				if (tweenAlpha.from == 0f)
				{
					_taFadein = tweenAlpha;
				}
				else
				{
					_taFadeout = tweenAlpha;
				}
				tweenAlpha.enabled = false;
			}
			base.gameObject.SetGoActive(bActive: false);
			_initDone = true;
		}

		private void PlayTween(TweenAlpha ta, EventDelegate.Callback cbFinished)
		{
			ta.enabled = true;
			ta.ResetToBeginning();
			ta.PlayForward();
			EventDelegate.Add(ta.onFinished, cbFinished, oneShot: true);
		}

		public void FadeIn()
		{
			if (IsFading)
			{
				Log.Error("Already fade in");
				return;
			}
			if (!_initDone)
			{
				OnInit();
			}
			IsFading = true;
			if (!base.gameObject.activeInHierarchy)
			{
				_fadeSprite.alpha = 1f;
				base.gameObject.SetGoActive(bActive: true);
				PlayTween(_taFadein, OnPlayFadeInFinish);
			}
		}

		private void OnPlayFadeInFinish()
		{
			Event.Dispatch(1, new FxFadeEvent());
		}

		public void FadeOut()
		{
			if (!IsFading)
			{
				Log.Error("Must fade in first");
				return;
			}
			if (!_initDone)
			{
				OnInit();
			}
			PlayTween(_taFadeout, OnPlayFadeOutFinish);
		}

		private void OnPlayFadeOutFinish()
		{
			Event.Dispatch(2, new FxFadeEvent());
			IsFading = false;
			_fadeSprite.gameObject.SetGoActive(bActive: false);
		}

		public void FadeStop()
		{
			if (IsFading)
			{
				if (!_initDone)
				{
					OnInit();
				}
				_taFadein.enabled = false;
				_taFadein.onFinished.Clear();
				_taFadeout.enabled = false;
				_taFadeout.onFinished.Clear();
				_fadeSprite.gameObject.SetGoActive(bActive: false);
				IsFading = false;
			}
		}
	}
}

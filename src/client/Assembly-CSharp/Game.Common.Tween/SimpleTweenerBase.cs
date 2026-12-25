using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Common.Tween
{
	public abstract class SimpleTweenerBase : MonoBehaviour
	{
		[SerializeField]
		private AnimationCurve _curve = new AnimationCurve();

		[SerializeField]
		private float _duration;

		[SerializeField]
		private bool _removeOnFinish = true;

		private float _startTime;

		private bool IsPlay { get; set; }

		private float During => Time.time - _startTime;

		private float Progress => SaveDivide(During, _duration, 1f);

		public Action CallBack { get; set; }

		public AnimationCurve Curve
		{
			get
			{
				return _curve;
			}
			set
			{
				_curve = value;
			}
		}

		public float Duration
		{
			get
			{
				return _duration;
			}
			set
			{
				_duration = value;
			}
		}

		public bool RemoveOnFinish
		{
			get
			{
				return _removeOnFinish;
			}
			set
			{
				_removeOnFinish = value;
			}
		}

		public void Play()
		{
			IsPlay = true;
			_startTime = Time.time;
			OnPlay();
		}

		private void Awake()
		{
			OnAwake();
		}

		private void Start()
		{
			OnStart();
		}

		private void Update()
		{
			TweenUpdate();
			OnUpdate();
		}

		protected abstract void OnAwake();

		protected abstract void OnStart();

		protected abstract void OnUpdate();

		protected abstract void OnPlay();

		protected abstract void OnTween(float amount);

		protected abstract void OnTweenFinish();

		protected void Cancel()
		{
			IsPlay = false;
			OnTweenFinish();
		}

		private void TweenUpdate()
		{
			if (!IsPlay)
			{
				return;
			}
			OnTween(Curve.Evaluate(Progress));
			if (During >= Duration)
			{
				IsPlay = false;
				OnTweenFinish();
				CallBack.SafeInvoke();
				if (RemoveOnFinish)
				{
					UnityEngine.Object.Destroy(this);
				}
			}
		}

		private static float SaveDivide(float dividend, float divisor, float defaultValue = 0f)
		{
			return (divisor != 0f) ? (dividend / divisor) : defaultValue;
		}
	}
}

using UnityEngine;

namespace Game.Gui.Component.Common
{
	public abstract class TweenBase : MonoBehaviour
	{
		[SerializeField]
		protected float _duration = 1f;

		[SerializeField]
		protected bool _invert;

		[SerializeField]
		protected AnimationCurve _curve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		private bool _isUpdate;

		private float _duringTime;

		private float _invertDuration;

		private int Sign
		{
			get
			{
				if (_invert)
				{
					return 1;
				}
				return -1;
			}
		}

		private int BaseValue
		{
			get
			{
				if (_invert)
				{
					return 1;
				}
				return 0;
			}
		}

		protected void Play()
		{
			_isUpdate = true;
			if (_duration != 0f)
			{
				_invertDuration = 1f / _duration;
			}
			else
			{
				_invertDuration = 0f;
			}
			_duringTime = 0f;
		}

		protected void Cancel()
		{
			_isUpdate = false;
			OnTweenFinish();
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

		protected abstract void OnTween(float amount);

		protected abstract void OnTweenFinish();

		private void TweenUpdate()
		{
			if (_isUpdate)
			{
				_duringTime += Time.deltaTime;
				float time = (float)BaseValue - (float)Sign * _duringTime * _invertDuration;
				OnTween(_curve.Evaluate(time));
				if (_duringTime >= _duration)
				{
					_duringTime = 0f;
					_isUpdate = false;
					OnTweenFinish();
				}
			}
		}
	}
}

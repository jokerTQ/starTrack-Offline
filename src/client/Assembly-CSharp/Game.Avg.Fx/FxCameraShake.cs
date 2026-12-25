using Game.Avg.Event;
using Game.Core.Event;
using UnityEngine;

namespace Game.Avg.Fx
{
	public class FxCameraShake : MonoBehaviour
	{
		public AnimationCurve shakeCurve;

		public float shakeTime = 2f;

		public float restTime = 0.02f;

		public float rangeX = 20f;

		public float rangeY = 20f;

		private EventDispatcher<FxCameraShakeEvent> _event;

		private Transform _target;

		private Vector3 _originalPos;

		private bool _startShake;

		private float _curShakeTime;

		private float _curRestTime;

		public EventDispatcher<FxCameraShakeEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<FxCameraShakeEvent>();
				}
				return _event;
			}
		}

		private void Update()
		{
			if (_startShake)
			{
				CameraShake();
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_target = null;
		}

		public void Play(Transform target)
		{
			if (_startShake)
			{
				Stop();
			}
			_target = target;
			_originalPos = target.localPosition;
			_curShakeTime = 0f;
			_curRestTime = 0f;
			_startShake = true;
		}

		public void Stop()
		{
			if (_startShake)
			{
				_startShake = false;
				_target.localPosition = _originalPos;
			}
		}

		private void CameraShake()
		{
			if (_curRestTime > 0f)
			{
				_curRestTime -= Time.deltaTime;
			}
			else
			{
				float x = Random.Range(0f, rangeX) * shakeCurve.Evaluate(_curShakeTime / shakeTime);
				float y = Random.Range(0f, rangeY) * shakeCurve.Evaluate(_curShakeTime / shakeTime);
				_target.localPosition = new Vector3(x, y, _target.localPosition.z);
				_curRestTime = restTime;
			}
			_curShakeTime += Time.deltaTime;
			if (_curShakeTime >= shakeTime)
			{
				Stop();
				Event.Dispatch(1, new FxCameraShakeEvent());
			}
		}
	}
}

using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIElasticity : MonoBehaviour
	{
		public delegate void EndPlayMethod();

		public bool useGradually;

		[SerializeField]
		private bool _loop;

		public float duration = 1f;

		public float delayed;

		[SerializeField]
		private AnimationCurve _XSize = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		[SerializeField]
		private AnimationCurve _YSize = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		private bool _isUpdate;

		private float _duringTime;

		private float _delayedTime;

		private float _invertDuration;

		public EndPlayMethod OnEndPlay { get; set; }

		public bool Loop
		{
			get
			{
				return _loop;
			}
			set
			{
				_loop = value;
				if (_loop)
				{
					Play();
				}
			}
		}

		public void Play()
		{
			base.enabled = true;
			_isUpdate = true;
			if (duration != 0f)
			{
				_invertDuration = 1f / duration;
			}
			else
			{
				_invertDuration = 0f;
			}
			_duringTime = 0f;
			_delayedTime = 0f;
		}

		public void SetInUpdate(bool be)
		{
			_isUpdate = be;
		}

		private void Start()
		{
			if (Loop)
			{
				Play();
			}
		}

		private void LateUpdate()
		{
			UpdateElasticity();
		}

		private void UpdateElasticity()
		{
			if (!_isUpdate || !CheckDelayed())
			{
				return;
			}
			_duringTime += Time.deltaTime;
			float time = _duringTime * _invertDuration;
			base.gameObject.transform.localScale = GraduallyAdjust(new Vector3(_XSize.Evaluate(time), _YSize.Evaluate(time), 1f), 0.05f, useGradually);
			if (_duringTime >= duration)
			{
				_duringTime = 0f;
				_isUpdate = false;
				if (Loop)
				{
					Play();
				}
				if (!_isUpdate && OnEndPlay != null)
				{
					OnEndPlay();
				}
				if (!Loop)
				{
					base.enabled = false;
				}
			}
		}

		private Vector3 GraduallyAdjust(Vector3 targetSize, float smoothTime, bool uesAdjust = true)
		{
			if (uesAdjust)
			{
				Vector3 currentVelocity = Vector3.zero;
				return Vector3.SmoothDamp(base.transform.localScale, targetSize, ref currentVelocity, smoothTime);
			}
			return targetSize;
		}

		private bool CheckDelayed()
		{
			bool result = false;
			if (delayed <= _delayedTime)
			{
				result = true;
			}
			else
			{
				_delayedTime += Time.deltaTime;
			}
			return result;
		}
	}
}

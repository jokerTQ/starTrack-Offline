using System;
using System.Collections.Generic;
using Game.Gui.Component.Common;
using MovementEffects;
using UnityEngine;

namespace Game.Common
{
	public class TwoPositionMove : MonoBehaviour
	{
		public float timeLength;

		public AnimationCurve timeCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		private Transform _start;

		private Transform _end;

		private Vector3 _startVec3;

		private Vector3 _endVec3;

		private float _nowTime;

		private Action<Vector3> _doPositionWork;

		private Action _doMoveEnd;

		private bool isPlaying;

		private bool disableInputWhenPlaying;

		public bool IsPlaying => isPlaying;

		public bool DisableInputWhenPlaying
		{
			get
			{
				return disableInputWhenPlaying;
			}
			set
			{
				disableInputWhenPlaying = value;
			}
		}

		private void OnDisable()
		{
			Timing.KillCoroutines(GetInstanceID());
			isPlaying = false;
		}

		public void Play(Transform start, Transform end, Action<Vector3> doPositionWork, Action doMoveEnd = null)
		{
			_start = start;
			_end = end;
			_doPositionWork = doPositionWork;
			_doMoveEnd = doMoveEnd;
			if (!(_start == null) && !(_end == null))
			{
				_nowTime = 0f;
				Timing.RunCoroutine(PlayMove(), GetInstanceID());
			}
		}

		public void Play(Vector3 startVec3, Vector3 endVec3, Action<Vector3> doPositionWork, Action doMoveEnd = null)
		{
			_startVec3 = startVec3;
			_endVec3 = endVec3;
			_doPositionWork = doPositionWork;
			_doMoveEnd = doMoveEnd;
			_nowTime = 0f;
			Timing.RunCoroutine(PlayMoveVec3(), GetInstanceID());
		}

		private IEnumerator<float> PlayMove()
		{
			if (disableInputWhenPlaying)
			{
				InputBlocker.ForceDisableInput();
			}
			isPlaying = true;
			while (PositionMove())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (_doMoveEnd != null)
			{
				_doMoveEnd();
			}
			isPlaying = false;
			if (disableInputWhenPlaying)
			{
				InputBlocker.ForceEnableInput();
			}
		}

		private bool PositionMove()
		{
			if (_doPositionWork == null)
			{
				return false;
			}
			_nowTime += Time.deltaTime;
			if (_nowTime < timeLength)
			{
				float t = timeCurve.Evaluate(_nowTime / timeLength);
				_doPositionWork(Vector3.Lerp(_start.position, _end.position, t));
				return true;
			}
			_doPositionWork(Vector3.Lerp(_start.position, _end.position, 1f));
			return false;
		}

		private IEnumerator<float> PlayMoveVec3()
		{
			if (disableInputWhenPlaying)
			{
				InputBlocker.ForceDisableInput();
			}
			isPlaying = true;
			while (PositionMoveVec3())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (_doMoveEnd != null)
			{
				_doMoveEnd();
			}
			isPlaying = false;
			if (disableInputWhenPlaying)
			{
				InputBlocker.ForceEnableInput();
			}
		}

		private bool PositionMoveVec3()
		{
			if (_doPositionWork == null)
			{
				return false;
			}
			_nowTime += Time.deltaTime;
			if (_nowTime < timeLength)
			{
				float t = timeCurve.Evaluate(_nowTime / timeLength);
				_doPositionWork(Vector3.Lerp(_startVec3, _endVec3, t));
				return true;
			}
			return false;
		}
	}
}

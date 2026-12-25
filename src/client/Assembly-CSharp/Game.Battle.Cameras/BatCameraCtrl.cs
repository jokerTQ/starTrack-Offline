using System;
using System.Collections.Generic;
using Game.Common.Cameras;
using Game.Core.Extension;
using MovementEffects;
using UnityEngine;

namespace Game.Battle.Cameras
{
	public class BatCameraCtrl : CameraBase<EnBCState, BatCameraState>
	{
		private Animator _animator;

		private float _originTouchDis;

		private bool _zoomStart;

		private bool _isAiMode;

		public string ClipName { get; set; }

		public Action OnAnimateEnd { get; set; }

		public bool IsAiMode
		{
			get
			{
				return _isAiMode;
			}
			set
			{
				_isAiMode = value;
			}
		}

		public void ChangeToRightCenter()
		{
			CenterType = CameraCenterType.Right;
		}

		public void ChangeToNomalCenter()
		{
			CenterType = CameraCenterType.Center;
		}

		protected override void OnAwake()
		{
			_animator = GetComponent<Animator>();
			Input.multiTouchEnabled = true;
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
			CameraZoomUpdate();
		}

		protected override void OnLateUpdate()
		{
		}

		protected override void OnEnteringState()
		{
			if (_currState.ID == EnBCState.StartState)
			{
				Timing.RunCoroutine(coruRunAnimate(ClipName));
			}
			if (_currState.ID == EnBCState.VictoryState)
			{
				Timing.RunCoroutine(coruRunAnimate(ClipName));
			}
			CameraCenterCheck();
		}

		protected override void OnLeavingState()
		{
			if (_currState.IsFreedom)
			{
				_animator.enabled = false;
			}
		}

		private IEnumerator<float> coruRunAnimate(string strClipName)
		{
			_animator.enabled = true;
			yield return Timing.WaitForOneFrame;
			_animator.SetTrigger(ClipName);
			Timing.RunCoroutine(WaitAnimateEnd(ClipName));
		}

		private IEnumerator<float> WaitAnimateEnd(string clipName)
		{
			while (!_animator.IsStateFinished(clipName) && _animator.IsStatePlaying(clipName))
			{
				yield return Timing.WaitForOneFrame;
			}
			yield return Timing.WaitForSeconds(0.5f);
			if (OnAnimateEnd != null)
			{
				OnAnimateEnd();
			}
		}

		private void CameraZoomUpdate()
		{
			if (!_currState.AllowZoom)
			{
				return;
			}
			if (Input.touchCount == 2)
			{
				Vector2 vector = Input.GetTouch(0).position - Input.GetTouch(1).position;
				float num = vector.x * vector.x + vector.y * vector.y;
				if (!_zoomStart)
				{
					_zoomStart = true;
					_originTouchDis = num;
				}
				else if (num != _originTouchDis)
				{
					ExcuteZoom(num);
				}
			}
			else
			{
				_zoomStart = false;
			}
		}

		private void ExcuteZoom(float newTouchDis)
		{
			float distance = _currState.Distance;
			distance += ((!(newTouchDis > _originTouchDis)) ? _currState.ZoomSpeed : (0f - _currState.ZoomSpeed));
			if (distance < _currState.ZoomInLimit)
			{
				distance = _currState.ZoomInLimit;
			}
			else if (distance > _currState.ZoomOutLimit)
			{
				distance = _currState.ZoomOutLimit;
			}
			_currState.Distance = distance;
			_originTouchDis = newTouchDis;
		}

		private void CameraCenterCheck()
		{
			if (!_isAiMode)
			{
				if (_currState.ID == EnBCState.AttackViewState)
				{
					CenterType = CameraCenterType.LittleRight;
				}
				else
				{
					CenterType = CameraCenterType.Center;
				}
			}
		}
	}
}

using System;
using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Common.Cameras
{
	[Serializable]
	public abstract class CameraBase<T, U> : MonoBehaviour where U : CameraStateBase<T>
	{
		public enum CameraCenterType
		{
			Center,
			Right,
			LittleRight
		}

		private const float _MENU_CAMERA_CENTER_OFFSET_X = 1.5f;

		private const float _MENU_CAMERA_CENTER_OFFSET_Z = 1.2f;

		private const float _BATTLE_CAMERA_CENTER_OFFSET_X = 1.3f;

		private const float _BATTLE_CAMERA_CENTER_OFFSET_Z = 1.6f;

		public CameraCenterType CenterType = CameraCenterType.Right;

		[SerializeField]
		protected List<U> _states;

		protected Dictionary<T, U> _nary;

		protected U _currState;

		private Transform _target;

		private Vector3 _posData = Vector3.zero;

		private Vector3 _rotData = Vector3.zero;

		private bool _IsFreedom;

		private bool IsCallback;

		public Transform Target
		{
			get
			{
				return _target;
			}
			set
			{
				_target = value;
				UpdateCenterPosition();
			}
		}

		public Vector3 CenterPosition { get; set; }

		public Color BackgroundColor
		{
			get
			{
				return base.camera.backgroundColor;
			}
			set
			{
				base.camera.backgroundColor = value;
			}
		}

		public T CurrStateID => _currState.ID;

		public Action OnApproachStopCB { get; set; }

		public bool IsApproachStop => Vector3.Distance(LastPos, base.transform.position) <= 0.025f;

		private Vector3 CameraCenter { get; set; }

		private Vector3 LastPos { get; set; }

		public void ChangeState(T id)
		{
			if (_nary.ContainsKey(id))
			{
				LeavingState();
				_currState = _nary[id];
				EnteringState();
			}
		}

		public void UpdateCenterPosition()
		{
			if (CenterType == CameraCenterType.Right)
			{
				Vector3 position = _target.position;
				position.x += 1.5f;
				position.z -= 1.2f;
				CenterPosition = position;
			}
			else if (CenterType == CameraCenterType.LittleRight)
			{
				Vector3 position2 = _target.position;
				position2.x += 1.3f;
				position2.z -= 1.6f;
				CenterPosition = position2;
			}
		}

		private void Awake()
		{
			Init();
			OnAwake();
		}

		private void Start()
		{
			OnStart();
		}

		private void Update()
		{
			OnUpdate();
		}

		private void LateUpdate()
		{
			OnLateUpdate();
			CameraBehavior();
		}

		private void Init()
		{
			_nary = new Dictionary<T, U>();
			CameraCenter = Vector3.zero;
			for (int i = 0; i < _states.Count; i++)
			{
				Dictionary<T, U> nary = _nary;
				U val = _states[i];
				if (nary.ContainsKey(val.ID))
				{
					U val2 = _states[i];
					Log.Error(string.Format("State: {0} , {1} ", val2.ID, " key Is already have!"));
				}
				else
				{
					Dictionary<T, U> nary2 = _nary;
					U val3 = _states[i];
					nary2.Add(val3.ID, _states[i]);
				}
			}
			if (_states.Count > 0)
			{
				_currState = _states[0];
			}
		}

		private void LeavingState()
		{
			if (_currState.IsFreedom)
			{
				_IsFreedom = true;
				_posData = base.transform.position;
				_rotData = base.transform.rotation.eulerAngles;
			}
			else
			{
				_IsFreedom = false;
			}
			OnLeavingState();
		}

		private void EnteringState()
		{
			IsCallback = false;
			OnEnteringState();
		}

		private void CameraBehavior()
		{
			if (!_currState.IsFreedom)
			{
				TweenFOV();
				if (_IsFreedom)
				{
					AniStateToNState();
				}
				else
				{
					NStateToNState();
				}
			}
		}

		private void NStateToNState()
		{
			TweenFollow();
			TweenPos();
			TweenRot();
			Vector3 point = _posData + CameraCenter;
			base.transform.position = RotateAroundPivot(point, CameraCenter, _rotData);
			base.transform.LookAt(CameraCenter);
			if (IsApproachStop && !IsCallback && OnApproachStopCB != null)
			{
				OnApproachStopCB();
				IsCallback = true;
			}
			LastPos = base.transform.position;
		}

		private void AniStateToNState()
		{
			Vector3 finalWorldPos = GetFinalWorldPos();
			Quaternion finalWorldRot = GetFinalWorldRot(finalWorldPos);
			base.transform.position = TweenerV3(EnTween.EaseIn, base.transform.position, finalWorldPos, _currState.TuneSpeed);
			base.transform.rotation = TweenerQuat(EnTween.EaseIn, base.transform.rotation, finalWorldRot, _currState.TuneSpeed);
			bool flag = ((base.transform.position == finalWorldPos) ? true : false);
			bool flag2 = ((base.transform.rotation == finalWorldRot) ? true : false);
			if (flag && flag2)
			{
				base.transform.LookAt(CameraCenter);
				_IsFreedom = false;
			}
		}

		private Vector3 GetFinalWorldPos()
		{
			CameraCenter = ((!(Target != null)) ? CameraCenter : Target.position);
			_posData = new Vector3(_currState.Distance, _currState.Distance, 0f);
			_rotData = new Vector3(0f, _currState.HorzAng, _currState.VertAng);
			return RotateAroundPivot(_posData + CameraCenter, CameraCenter, _rotData);
		}

		private Quaternion GetFinalWorldRot(Vector3 finalPos)
		{
			return Quaternion.LookRotation(CameraCenter - finalPos);
		}

		protected abstract void OnAwake();

		protected abstract void OnStart();

		protected abstract void OnUpdate();

		protected abstract void OnLateUpdate();

		protected virtual void OnLeavingState()
		{
		}

		protected virtual void OnEnteringState()
		{
		}

		private void TweenPos()
		{
			Vector3 vector = new Vector3(_currState.Distance, _currState.Distance, 0f);
			if (!(_posData == vector))
			{
				_posData = TweenerV3(EnTween.EaseIn, _posData, vector, _currState.TuneSpeed);
			}
		}

		private void TweenRot()
		{
			Vector3 vector = new Vector3(0f, _currState.HorzAng, _currState.VertAng);
			if (!(_rotData == vector))
			{
				_rotData = TweenerV3(EnTween.EaseIn, _rotData, vector, _currState.TuneSpeed);
			}
		}

		private void TweenFOV()
		{
			if (base.camera.fieldOfView != _currState.FOV)
			{
				base.camera.fieldOfView = Tweener(EnTween.EaseIn, base.camera.fieldOfView, _currState.FOV, _currState.TuneSpeed);
			}
		}

		private void TweenFollow()
		{
			if (!Target)
			{
				return;
			}
			if (CenterType == CameraCenterType.Center)
			{
				if (CameraCenter != Target.position)
				{
					CameraCenter = TweenerV3(_currState.EnMove, CameraCenter, Target.position, _currState.Speed);
				}
			}
			else if ((CenterType == CameraCenterType.Right || CenterType == CameraCenterType.LittleRight) && CameraCenter != CenterPosition)
			{
				CameraCenter = TweenerV3(_currState.EnMove, CameraCenter, CenterPosition, _currState.Speed);
			}
		}

		protected Vector3 RotateAroundPivot(Vector3 point, Vector3 pivot, Vector3 angles)
		{
			Vector3 vector = point - pivot;
			vector = Quaternion.Euler(angles) * vector;
			return vector + pivot;
		}

		protected float Tweener(EnTween tween, float start, float end, float speed)
		{
			switch (tween)
			{
			case EnTween.Linear:
				return Linear(start, end, speed);
			case EnTween.EaseIn:
				return EaseIn(start, end, speed);
			default:
				return Linear(start, end, speed);
			}
		}

		private float Linear(float start, float end, float speed)
		{
			float num = end - start;
			float num2 = Mathf.Sign(num) * Time.deltaTime * speed;
			if (num > 0f)
			{
				if (end <= start + num2)
				{
					return end;
				}
			}
			else if (end >= start + num2)
			{
				return end;
			}
			return start + num2;
		}

		private float EaseIn(float start, float end, float speed)
		{
			float num = end - start;
			float num2 = num * 0.3f * Time.deltaTime * speed;
			if (num > 0f)
			{
				if (end <= start + num2 + 0.05f)
				{
					return end;
				}
			}
			else if (end >= start + num2 - 0.05f)
			{
				return end;
			}
			return start + num2;
		}

		protected Vector3 TweenerV3(EnTween tween, Vector3 start, Vector3 end, float speed)
		{
			switch (tween)
			{
			case EnTween.Linear:
				return LinearV3(start, end, speed);
			case EnTween.EaseIn:
				return EaseInV3(start, end, speed);
			default:
				return end;
			}
		}

		private Vector3 LinearV3(Vector3 start, Vector3 end, float speed)
		{
			if (start == end)
			{
				return end;
			}
			if (speed <= 0f)
			{
				return start;
			}
			Vector3 vector = (end - start).normalized * Time.deltaTime * speed;
			float num = (float)Math.Round(Vector3.Distance(end, start), 2);
			float num2 = (float)Math.Round(Vector3.Distance(start, start + vector), 2);
			if (Vector3.Distance(end, start + vector) == 0f || num <= num2)
			{
				return end;
			}
			return start + vector;
		}

		private Vector3 EaseInV3(Vector3 start, Vector3 end, float speed)
		{
			if (start == end)
			{
				return end;
			}
			if (speed <= 0f)
			{
				return start;
			}
			Vector3 vector = end - start;
			Vector3 vector2 = vector * Time.deltaTime * speed * 0.2f;
			if (Vector3.Distance(Vector3.zero, vector) < 0.01f)
			{
				vector2 = vector2.normalized;
			}
			float num = (float)Math.Round(Vector3.Distance(end, start), 2);
			float num2 = (float)Math.Round(Vector3.Distance(start, start + vector2), 2);
			if (Vector3.Distance(end, start + vector2) == 0f || num <= num2)
			{
				return end;
			}
			return start + vector2;
		}

		protected Quaternion TweenerQuat(EnTween tween, Quaternion start, Quaternion end, float speed)
		{
			Vector3 euler = TweenerV3(tween, start.eulerAngles, end.eulerAngles, speed);
			return Quaternion.Euler(euler);
		}
	}
}

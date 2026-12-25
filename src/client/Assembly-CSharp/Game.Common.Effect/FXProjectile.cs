using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Common.Effect
{
	public class FXProjectile : MonoBehaviour
	{
		public enum ProjectileMode
		{
			homing,
			boomerang
		}

		public enum OnHitProcess
		{
			keepAlive,
			destroy
		}

		public const float _STEERING_SPEED_MAX = 80f;

		public ProjectileMode projectileMode;

		public OnHitProcess onHitProcess = OnHitProcess.destroy;

		public GameObject targetObject;

		public float lifetime;

		public float projectileOnHitLifetime;

		public float forwardSpeedUp = 1f;

		public float forwardSpeedMax;

		[SerializeField]
		[Range(0f, 80f)]
		private float _steeringSpeed = 10f;

		public GameObject onHitObject;

		public float onHitObjectLifetime = 1f;

		public int onHitCount = 1;

		private Vector3 _targetPos;

		private GameObject _projectorObject;

		private GameObject _projectileObject;

		private FXProjector _fxProjector;

		private bool _useFixedAngle;

		private Vector3 _fixedAngle;

		private Vector3 _baseAngle;

		private Vector3 _projectileBasePos;

		private Quaternion _projectileBaseAngle;

		private bool _useTrack;

		private float _trackLifetime;

		private float _trackGiveUpRadius;

		private AnimationCurve _xTrack;

		private AnimationCurve _yTrack;

		private AnimationCurve _zTrack;

		private Vector3 _trackPos;

		private Collider _collider;

		private float _deltaTime;

		private bool _bOnHit;

		private float _forwardSpeed;

		private float _turnX;

		private float _turnY;

		public Action OnHitted { get; set; }

		public float SteeringSpeed
		{
			get
			{
				return _steeringSpeed;
			}
			set
			{
				_steeringSpeed = Mathf.Clamp(value, 0f, 80f);
			}
		}

		public void SetTrack(float trackLifetime, float trackGiveUpRadius, AnimationCurve xTrack, AnimationCurve yTrack, AnimationCurve zTrack, Vector3 trackPos, Quaternion trackAngle)
		{
			_useTrack = true;
			_trackLifetime = trackLifetime;
			_trackGiveUpRadius = trackGiveUpRadius;
			_xTrack = xTrack;
			_yTrack = yTrack;
			_zTrack = zTrack;
			_projectileBasePos = trackPos;
			_projectileBaseAngle = trackAngle;
		}

		public void SetFixedAngle(Vector3 angle)
		{
			_useFixedAngle = true;
			_fixedAngle = angle;
		}

		public void SetFXProjectorDedicatedDataProjector(GameObject ProjectorObj)
		{
			_projectorObject = ProjectorObj;
		}

		public void SetFXProjectorDedicatedDataProjectile(GameObject projectileObj)
		{
			_projectileObject = projectileObj;
		}

		private void Start()
		{
			forwardSpeedMax = forwardSpeedUp * 30f;
			_baseAngle = base.transform.eulerAngles;
			_fxProjector = _projectorObject.GetComponent<FXProjector>();
			switch (projectileMode)
			{
			case ProjectileMode.homing:
				onHitProcess = OnHitProcess.destroy;
				break;
			case ProjectileMode.boomerang:
				onHitProcess = OnHitProcess.keepAlive;
				break;
			}
		}

		private void LateUpdate()
		{
			if (lifetime > 0f && lifetime <= _deltaTime)
			{
				LifetimeEnd();
			}
			else
			{
				MaintainAngle();
				Homing();
				OnHit();
				MaintainFixedAngle();
			}
			_deltaTime += Time.deltaTime;
		}

		private void OnTriggerEnter(Collider other)
		{
			_bOnHit = true;
		}

		private void OnHit()
		{
			if (_bOnHit)
			{
				switch (onHitProcess)
				{
				case OnHitProcess.keepAlive:
					TriggerOnHit();
					OnHitted.SafeInvoke();
					break;
				case OnHitProcess.destroy:
					TriggerOnHit();
					LifetimeEnd();
					break;
				}
				ProjectileMode projectileMode = this.projectileMode;
				if (projectileMode != 0 && projectileMode == ProjectileMode.boomerang)
				{
					_bOnHit = true;
					targetObject = _projectorObject;
					onHitObject = null;
					onHitProcess = OnHitProcess.destroy;
				}
				_bOnHit = false;
			}
		}

		private void Homing()
		{
			if (_bOnHit)
			{
				return;
			}
			if (targetObject != null)
			{
				_targetPos = targetObject.transform.position;
			}
			Vector3 vector = _targetPos - base.transform.position;
			float num = _forwardSpeed * Time.deltaTime;
			float num2 = SteeringSpeed * Time.deltaTime * 20f;
			float magnitude = vector.magnitude;
			if (magnitude < num * 0.8f && _collider == null)
			{
				base.transform.position = _targetPos;
				_bOnHit = true;
				return;
			}
			bool flag = RunTrack(magnitude);
			if (flag)
			{
				vector = _trackPos - base.transform.position;
			}
			float num3 = Vector3.Dot(base.transform.right, new Vector3(1f, 0f, 0f));
			float num4 = Vector3.Dot(base.transform.up, new Vector3(0f, 1f, 0f));
			float num5 = Vector3.Dot(base.transform.forward, vector.normalized);
			Vector3 vector2 = Vector3.Cross(base.transform.forward, vector.normalized);
			float num6 = 1f - num2 / 360f;
			float num7 = forwardSpeedMax * Time.deltaTime / (num2 * 0.015f);
			if (num5 < num6)
			{
				if (!(num5 < 0f) || !(magnitude < num7))
				{
					if (num3 > 0f)
					{
						if (vector2.x < 0f)
						{
							_turnX = 0f - num2;
							vector2.x = 0f - vector2.x;
						}
						else
						{
							_turnX = num2;
						}
					}
					else if (vector2.x > 0f)
					{
						_turnX = 0f - num2;
					}
					else
					{
						_turnX = num2;
						vector2.x = 0f - vector2.x;
					}
					if (num4 > 0f)
					{
						if (vector2.y < 0f)
						{
							_turnY = 0f - num2;
							vector2.y = 0f - vector2.y;
						}
						else
						{
							_turnY = num2;
						}
					}
					else if (vector2.y > 0f)
					{
						_turnY = 0f - num2;
					}
					else
					{
						_turnY = num2;
						vector2.y = 0f - vector2.y;
					}
					float num8 = vector2.x + vector2.y + 0.0001f;
					_turnX *= vector2.x / num8;
					_turnY *= vector2.y / num8;
					base.transform.Rotate(_turnX, _turnY, 0f - base.transform.eulerAngles.z);
				}
			}
			else if (!flag)
			{
				base.transform.LookAt(_targetPos);
			}
			else
			{
				base.transform.LookAt(_trackPos);
			}
			if (0f > num5 && magnitude > num7)
			{
				_forwardSpeed -= forwardSpeedUp * Time.deltaTime;
				_forwardSpeed += forwardSpeedUp * Time.deltaTime;
			}
			AdjustSpeed();
			base.transform.position += base.transform.forward * num;
		}

		private void LifetimeEnd()
		{
			if (projectileOnHitLifetime > 0f)
			{
				if (_projectileObject != null)
				{
					_projectileObject.SetGoActive(bActive: false);
				}
				projectileOnHitLifetime -= Time.deltaTime;
			}
			else
			{
				if (_fxProjector != null)
				{
					_fxProjector.ProjectileEnd();
				}
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		private bool RunTrack(float targetDistance)
		{
			bool result = false;
			if (_useTrack)
			{
				float num = _deltaTime / _trackLifetime;
				if (num > 1f || targetDistance < _trackGiveUpRadius)
				{
					_useTrack = false;
				}
				else if (num <= 1f)
				{
					_trackPos = new Vector3(_xTrack.Evaluate(num), _yTrack.Evaluate(num), _zTrack.Evaluate(num));
					_trackPos = _projectileBaseAngle * _trackPos;
					_trackPos += _projectileBasePos;
					result = true;
				}
			}
			return result;
		}

		private void AdjustSpeed()
		{
			if (forwardSpeedMax < _forwardSpeed)
			{
				_forwardSpeed = forwardSpeedMax;
			}
			else if (_forwardSpeed < forwardSpeedMax * 0.5f)
			{
				_forwardSpeed = forwardSpeedMax * 0.5f;
			}
		}

		private void MaintainAngle()
		{
			if (_useFixedAngle)
			{
				base.transform.eulerAngles = _baseAngle;
			}
		}

		private void MaintainFixedAngle()
		{
			if (_useFixedAngle)
			{
				_baseAngle = base.transform.eulerAngles;
				base.transform.eulerAngles = _fixedAngle;
			}
		}

		private void TriggerOnHit()
		{
			if (onHitObject != null && onHitCount > 0)
			{
				GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(onHitObject, base.transform.position, base.transform.rotation);
				gameObject.SetGoActive(bActive: true);
				gameObject.AddComponent<SelfDestruct>().lifetime = onHitObjectLifetime;
			}
			if (onHitCount > 0)
			{
				OnHitted.SafeInvoke();
				if (_fxProjector != null)
				{
					_fxProjector.OnHitEvent(base.gameObject);
				}
				onHitCount--;
			}
			else
			{
				targetObject = null;
			}
		}
	}
}

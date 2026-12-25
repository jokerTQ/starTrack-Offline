#define LOG_DEBUG
using System.Collections.Generic;
using Game.Core.Event;
using TitanUtil;
using UnityEngine;

namespace Game.Common.Effect
{
	public class FXProjector : MonoBehaviour
	{
		public FXProjectile.ProjectileMode projectileMode;

		public GameObject projectileObject;

		public GameObject projectileTrailObject;

		public GameObject projectileStart;

		public GameObject projectileEnd;

		public float lifetime;

		public float projectileOnHitLifetime = 0.5f;

		public float forwardSpeedUp = 1f;

		[Range(0f, 80f)]
		[SerializeField]
		private float _steeringSpeed = 10f;

		public float initialAngleRange;

		public int projectileCount = 1;

		public float successiveInterval = 0.1f;

		public bool useSelfAngleThrow = true;

		public bool useFixedAngle;

		public Vector3 fixedAngle = new Vector3(0f, 0f, 0f);

		public bool useTrack;

		public float trackLifetime = 2f;

		public float trackHomingRadius = 3f;

		public AnimationCurve rightTrack = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 0f, 0f, 0f));

		public AnimationCurve upTrack = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 0f, 0f, 0f));

		public AnimationCurve forwardTrack = new AnimationCurve(new Keyframe(0f, 0f, 0f, 20f), new Keyframe(1f, 20f, 20f, 0f));

		public GameObject hitObject;

		public float hitObjectLifetime = 1f;

		public bool playButton;

		private bool useCollider;

		private int _deltaBullet = 30000;

		private float _deltaTimeSI = 999f;

		private List<GameObject> _ProjectileObjList;

		private EventDispatcher<FxProjectorEvent> _evnet;

		private bool _playButtonTest;

		private int _count;

		private GameObject _dummyObj;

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

		public EventDispatcher<FxProjectorEvent> Event
		{
			get
			{
				if (_evnet == null)
				{
					_evnet = new EventDispatcher<FxProjectorEvent>();
				}
				return _evnet;
			}
		}

		public void Play()
		{
			_deltaBullet = 0;
			_deltaTimeSI = 0f;
		}

		public void DestroyProjectileObject()
		{
			if (_count > 0 && _ProjectileObjList != null)
			{
				for (int i = 0; i < _ProjectileObjList.Count; i++)
				{
					if (_ProjectileObjList[i] != null)
					{
						Object.DestroyImmediate(_ProjectileObjList[i]);
					}
				}
			}
			_ProjectileObjList = null;
		}

		public void OnHitEvent(GameObject projectile)
		{
			Event.Dispatch(1, new FxProjectorEvent(projectile));
		}

		public void ProjectileEnd()
		{
			_count--;
		}

		private void Start()
		{
			InitProjectileObject();
		}

		private void Update()
		{
			if (playButton && !_playButtonTest)
			{
				Play();
				_playButtonTest = true;
			}
			else if (!playButton && _playButtonTest)
			{
				Play();
				_playButtonTest = false;
			}
			Throw();
			ClearUp();
		}

		private void OnDestroy()
		{
			DestroyProjectileObject();
			BR.KillObject(_dummyObj);
		}

		private void Throw()
		{
			if (_deltaBullet >= projectileCount)
			{
				return;
			}
			if (successiveInterval > 0f)
			{
				if (_deltaTimeSI >= successiveInterval)
				{
					FlightToChase();
					_deltaBullet++;
					_deltaTimeSI = 0f;
				}
				_deltaTimeSI += Time.deltaTime;
			}
			else
			{
				int i;
				for (i = 0; i < projectileCount; i++)
				{
					FlightToChase();
				}
				_deltaBullet += i;
			}
		}

		private void FlightToChase()
		{
			if (projectileEnd != null)
			{
				if (!(projectileObject == null) || !(projectileTrailObject == null))
				{
					Vector3 position = base.transform.position;
					Quaternion quaternion = base.transform.rotation;
					if (projectileStart != null)
					{
						position = projectileStart.transform.position;
						quaternion = projectileStart.transform.rotation;
					}
					if (!useSelfAngleThrow)
					{
						quaternion = FaceTargetRotation(position);
					}
					if (initialAngleRange > 0f)
					{
						quaternion.eulerAngles += new Vector3(Random.Range(initialAngleRange, 0f - initialAngleRange), Random.Range(initialAngleRange, 0f - initialAngleRange), 0f);
					}
					GameObject gameObject = (GameObject)Object.Instantiate(_dummyObj, position, quaternion);
					gameObject.SetGoActive(bActive: true);
					FXProjectile component = gameObject.GetComponent<FXProjectile>();
					component.targetObject = projectileEnd;
					component.lifetime = lifetime;
					component.projectileOnHitLifetime = projectileOnHitLifetime;
					component.forwardSpeedUp = forwardSpeedUp;
					component.SteeringSpeed = SteeringSpeed;
					component.projectileMode = projectileMode;
					if (projectileObject != null)
					{
						GameObject gameObject2 = (GameObject)Object.Instantiate(projectileObject, gameObject.transform.position, gameObject.transform.rotation);
						gameObject2.SetGoActive(bActive: true);
						gameObject2.transform.parent = gameObject.transform;
						component.SetFXProjectorDedicatedDataProjectile(gameObject2);
					}
					if (projectileTrailObject != null)
					{
						GameObject gameObject3 = (GameObject)Object.Instantiate(projectileTrailObject, gameObject.transform.position, gameObject.transform.rotation);
						gameObject3.SetGoActive(bActive: true);
						gameObject3.transform.parent = gameObject.transform;
					}
					component.SetFXProjectorDedicatedDataProjector(base.gameObject);
					InitTrack(component, quaternion);
					InitHitObject(component);
					InitFixedAngle(component);
					if (useCollider)
					{
						gameObject.GetComponent<BoxCollider>().enabled = true;
						Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
						rigidbody.useGravity = false;
					}
					if (_ProjectileObjList == null)
					{
						_ProjectileObjList = new List<GameObject>();
					}
					_ProjectileObjList.Add(gameObject);
					_count++;
				}
			}
			else
			{
				Log.Debug("Target Object == null");
			}
		}

		private void InitTrack(FXProjectile flightObj, Quaternion thisRotation)
		{
			if (useTrack)
			{
				flightObj.SetTrack(trackAngle: (!useSelfAngleThrow) ? FaceTargetRotation(base.transform.position) : thisRotation, trackLifetime: trackLifetime, trackGiveUpRadius: trackHomingRadius, xTrack: rightTrack, yTrack: upTrack, zTrack: forwardTrack, trackPos: base.transform.position);
			}
		}

		private void InitHitObject(FXProjectile flightObj)
		{
			if (hitObject != null)
			{
				flightObj.onHitObject = hitObject;
				flightObj.onHitObjectLifetime = hitObjectLifetime;
			}
		}

		private void InitFixedAngle(FXProjectile flightObj)
		{
			if (useFixedAngle)
			{
				flightObj.SetFixedAngle(fixedAngle);
			}
		}

		private void InitProjectileObject()
		{
			GameObject gameObject = new GameObject("Projectile");
			gameObject.AddComponent<FXProjectile>();
			gameObject.AddComponent<BoxCollider>().enabled = false;
			_dummyObj = gameObject;
			gameObject.transform.parent = base.transform;
			_dummyObj.SetGoActive(bActive: false);
		}

		private Quaternion FaceTargetRotation(Vector3 position)
		{
			Vector3 vector = projectileEnd.transform.position - position;
			if (vector != Vector3.zero)
			{
				return Quaternion.LookRotation(vector);
			}
			return base.transform.rotation;
		}

		private void ClearUp()
		{
			if (_count < 1 && _ProjectileObjList != null)
			{
				DestroyProjectileObject();
			}
		}
	}
}

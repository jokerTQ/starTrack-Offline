using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscHitTimeline : BscTimeline
	{
		private const float _FIXED_DELTA_TIME = 0.01f;

		private GameObject _hitter;

		private GameObject _hittee;

		private float _originalFixedDeltaTime;

		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public BscTransformTarget TargetHitter { get; set; }

		public BscTransformTarget TargetHittee { get; set; }

		public Vector3 HitterColliderSize { get; set; }

		public Vector3 HitteeColliderSize { get; set; }

		public BscHitTimeline(BscHitTimelineData data = null)
			: base(BscTimelineType.Hit, data)
		{
			_hitter = null;
			_hittee = null;
			TargetHitter = ((!(data != null) || data.TargetHitter == null) ? new BscTransformTarget() : data.TargetHitter.Deserialize());
			TargetHittee = ((!(data != null) || data.TargetHittee == null) ? new BscTransformTarget() : data.TargetHittee.Deserialize());
			HitterColliderSize = ((!(data != null)) ? Vector3.zero : data.HitterColliderSize);
			HitteeColliderSize = ((!(data != null)) ? Vector3.zero : data.HitteeColliderSize);
		}

		protected override void OnTimelineReset()
		{
			if (_hitter != null)
			{
				Object.Destroy(_hitter);
				_hitter = null;
			}
			if (_hittee != null)
			{
				Object.Destroy(_hittee);
				_hittee = null;
			}
		}

		protected override void OnTimelineEnter()
		{
			if (!TryGetTargetTransform(TargetHitter, out var tran))
			{
				return;
			}
			_hitter = CreateHitter();
			tran.AddChild(_hitter.transform, resetLocal: true);
			if (!TryGetTargetTransform(TargetHittee, out tran))
			{
				return;
			}
			_hittee = CreateHittee();
			tran.AddChild(_hittee.transform, resetLocal: true);
			BoxCollider collider = _hitter.GetComponent<BoxCollider>();
			BscHitDetector bscHitDetector = _hittee.AddComponent<BscHitDetector>();
			bool hitted = false;
			_originalFixedDeltaTime = UnityEngine.Time.fixedDeltaTime;
			UnityEngine.Time.fixedDeltaTime = 0.01f;
			bscHitDetector.OnHit = delegate(Collider other)
			{
				if (!hitted && other == collider)
				{
					HitDetectedEventArgs eventArgs = new HitDetectedEventArgs
					{
						Hitter = (GetTarget(TargetHitter.TargetUid) as Object),
						Hittee = (GetTarget(TargetHittee.TargetUid) as Object)
					};
					base.ParentRuntime.Event.Dispatch(16, new BscRuntimeEvent(eventArgs));
					hitted = true;
				}
			};
		}

		protected override void OnTimelineLeave()
		{
			UnityEngine.Time.fixedDeltaTime = _originalFixedDeltaTime;
			OnTimelineReset();
		}

		protected override BscTimelineData OnSerialize()
		{
			BscHitTimelineData bscHitTimelineData = ScriptableObject.CreateInstance<BscHitTimelineData>();
			bscHitTimelineData.TargetHitter = TargetHitter.Serialize();
			bscHitTimelineData.TargetHittee = TargetHittee.Serialize();
			bscHitTimelineData.HitterColliderSize = HitterColliderSize;
			bscHitTimelineData.HitteeColliderSize = HitteeColliderSize;
			return bscHitTimelineData;
		}

		private GameObject CreateHitter()
		{
			GameObject gameObject = new GameObject("Hitter");
			Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.size = HitterColliderSize;
			return gameObject;
		}

		private GameObject CreateHittee()
		{
			GameObject gameObject = new GameObject("Hittee");
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.size = HitteeColliderSize;
			return gameObject;
		}
	}
}

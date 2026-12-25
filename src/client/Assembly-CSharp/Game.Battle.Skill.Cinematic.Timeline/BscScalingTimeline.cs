using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Util;
using Game.Common.Curve;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscScalingTimeline : BscTimeline
	{
		private Transform _tran;

		public override bool AutoRollbackSupport => true;

		public override bool ConcurrencySupport => true;

		public bool Parent { get; set; }

		public AnimationCurve X { get; set; }

		public AnimationCurve Y { get; set; }

		public AnimationCurve Z { get; set; }

		public AnimationCurve Ease { get; set; }

		public BscScalingTimeline(BscScalingTimelineData data = null)
			: base(BscTimelineType.Scaling, data)
		{
			_tran = null;
			base.AutoRollback = data != null && data.AutoRollback;
			base.Concurrency = data != null && data.Concurrency;
			Parent = data != null && data.Parent;
			X = ((!(data != null) || data.X == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.X));
			Y = ((!(data != null) || data.Y == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.Y));
			Z = ((!(data != null) || data.Z == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.Z));
			Ease = ((!(data != null) || data.Ease == null) ? SimpleEaseCurve.Linear : BscUtil.CopyAnimationCurve(data.Ease));
		}

		public new Transform GetAffectedTarget()
		{
			Transform transform = BscUtil.TryGetComponent<Transform>(base.GetAffectedTarget());
			if (transform == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(Transform).Name, base.ParentTrack.AffectedTargetUid);
			}
			return transform;
		}

		public override IList<IBscSnapshoter> GetRollbackSnapshoters()
		{
			return new IBscSnapshoter[1]
			{
				new BscScalingSnapshoter()
			};
		}

		protected override void OnTimelineReset()
		{
			_tran = null;
		}

		protected override void OnTimelineEnter()
		{
			Transform transform = GetAffectedTarget();
			if (!(transform == null))
			{
				if (Parent && transform.parent != null)
				{
					transform = transform.parent.transform;
				}
				_tran = transform;
			}
		}

		protected override void OnTimelineTick()
		{
			if (!(_tran == null))
			{
				float time = Mathf.Clamp01(Ease.Evaluate(base.NormalizedTime));
				float x = X.Evaluate(time);
				float y = Y.Evaluate(time);
				float z = Z.Evaluate(time);
				_tran.localScale = new Vector3(x, y, z);
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscScalingTimelineData bscScalingTimelineData = ScriptableObject.CreateInstance<BscScalingTimelineData>();
			bscScalingTimelineData.Parent = Parent;
			bscScalingTimelineData.X = BscUtil.CopyAnimationCurve(X);
			bscScalingTimelineData.Y = BscUtil.CopyAnimationCurve(Y);
			bscScalingTimelineData.Z = BscUtil.CopyAnimationCurve(Z);
			bscScalingTimelineData.Ease = BscUtil.CopyAnimationCurve(Ease);
			return bscScalingTimelineData;
		}
	}
}

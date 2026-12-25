using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Util;
using Game.Common.Effect;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscFxProjectorTimeline : BscTimeline
	{
		private FXProjector _projector;

		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public BscTransformTarget TargetFrom { get; set; }

		public BscTransformTarget TargetTo { get; set; }

		public BscFxProjectorTimeline(BscFxProjectorTimelineData data = null)
			: base(BscTimelineType.FxProjector, data)
		{
			_projector = null;
			TargetFrom = ((!(data != null) || data.TargetFrom == null) ? new BscTransformTarget() : data.TargetFrom.Deserialize());
			TargetTo = ((!(data != null) || data.TargetTo == null) ? new BscTransformTarget() : data.TargetTo.Deserialize());
		}

		public new FXProjector GetAffectedTarget()
		{
			FXProjector fXProjector = BscUtil.TryGetComponent<FXProjector>(base.GetAffectedTarget());
			if (fXProjector == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(FXProjector).Name, base.ParentTrack.AffectedTargetUid);
			}
			return fXProjector;
		}

		protected override void OnTimelineReset()
		{
			if (_projector != null)
			{
				_projector.Event.RemoveExistListener(1, OnProjectileHit);
				_projector.DestroyProjectileObject();
			}
			_projector = null;
		}

		protected override void OnTimelineEnter()
		{
			_projector = GetAffectedTarget();
			if (!(_projector == null) && TryGetTargetTransform(TargetFrom, out var tran) && TryGetTargetTransform(TargetTo, out var tran2))
			{
				_projector.projectileStart = tran.gameObject;
				_projector.projectileEnd = tran2.gameObject;
				_projector.gameObject.SetGoActive(bActive: true);
				_projector.Event.AddNotExistListener(1, OnProjectileHit);
				_projector.Play();
			}
		}

		protected override void OnTimelineTick()
		{
			if (!(_projector == null))
			{
			}
		}

		protected override void OnTimelineLeave()
		{
			if (!(_projector == null))
			{
				_projector.gameObject.SetGoActive(bActive: false);
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscFxProjectorTimelineData bscFxProjectorTimelineData = ScriptableObject.CreateInstance<BscFxProjectorTimelineData>();
			bscFxProjectorTimelineData.TargetFrom = TargetFrom.Serialize();
			bscFxProjectorTimelineData.TargetTo = TargetTo.Serialize();
			return bscFxProjectorTimelineData;
		}

		private void OnProjectileHit(FxProjectorEvent e)
		{
			if (base.ParentRuntime != null)
			{
				HitDetectedEventArgs hitDetectedEventArgs = new HitDetectedEventArgs();
				hitDetectedEventArgs.Hitter = e.gameObject;
				hitDetectedEventArgs.Hittee = GetTarget(TargetTo.TargetUid) as Object;
				base.ParentRuntime.Event.Dispatch(16, new BscRuntimeEvent(hitDetectedEventArgs));
			}
		}
	}
}

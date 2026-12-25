using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Util;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscCameraFovTimeline : BscTimeline
	{
		private Camera _cam;

		public override bool AutoRollbackSupport => true;

		public override bool ConcurrencySupport => false;

		public AnimationCurve Fov { get; set; }

		public BscCameraFovTimeline(BscCameraFovTimelineData data = null)
			: base(BscTimelineType.CameraFov, data)
		{
			_cam = null;
			base.AutoRollback = data != null && data.AutoRollback;
			Fov = ((!(data != null) || data.Fov == null) ? AnimationCurve.Linear(0f, 0f, 1f, 0f) : BscUtil.CopyAnimationCurve(data.Fov));
		}

		public new Camera GetAffectedTarget()
		{
			Camera camera = BscUtil.TryGetComponent<Camera>(base.GetAffectedTarget());
			if (camera == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(Camera).Name, base.ParentTrack.AffectedTargetUid);
			}
			return camera;
		}

		public override IList<IBscSnapshoter> GetRollbackSnapshoters()
		{
			return new IBscSnapshoter[1]
			{
				new BscCameraFovSnapshoter()
			};
		}

		protected override void OnTimelineReset()
		{
			_cam = null;
		}

		protected override void OnTimelineEnter()
		{
			_cam = GetAffectedTarget();
		}

		protected override void OnTimelineTick()
		{
			if (!(_cam == null))
			{
				_cam.fieldOfView = Fov.Evaluate(base.NormalizedTime);
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscCameraFovTimelineData bscCameraFovTimelineData = ScriptableObject.CreateInstance<BscCameraFovTimelineData>();
			bscCameraFovTimelineData.Fov = BscUtil.CopyAnimationCurve(Fov);
			return bscCameraFovTimelineData;
		}
	}
}

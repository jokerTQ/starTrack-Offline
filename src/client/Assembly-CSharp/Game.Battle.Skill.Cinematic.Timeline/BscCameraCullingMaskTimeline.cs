using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Util;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscCameraCullingMaskTimeline : BscTimeline
	{
		private Camera _cam;

		public override bool AutoRollbackSupport => true;

		public override bool ConcurrencySupport => false;

		public int CullingMask { get; set; }

		public BscCameraCullingMaskTimeline(BscCameraCullingMaskTimelineData data = null)
			: base(BscTimelineType.CameraCullingMask, data)
		{
			_cam = null;
			CullingMask = ((data != null) ? data.CullingMask : 0);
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
				new BscCameraCullingMaskSnapshoter()
			};
		}

		protected override void OnTimelineReset()
		{
			_cam = null;
		}

		protected override void OnTimelineEnter()
		{
			_cam = GetAffectedTarget();
			if (!(_cam == null))
			{
				_cam.cullingMask = CullingMask;
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscCameraCullingMaskTimelineData bscCameraCullingMaskTimelineData = ScriptableObject.CreateInstance<BscCameraCullingMaskTimelineData>();
			bscCameraCullingMaskTimelineData.CullingMask = CullingMask;
			return bscCameraCullingMaskTimelineData;
		}
	}
}

using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Timeline;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscCameraTrack : BscTrack
	{
		public BscCameraTrack(BscCameraTrackData data = null)
			: base(BscTrackType.Camera, data)
		{
		}

		public override IList<BscTimelineType> GetCompatibleTimelineTypes()
		{
			List<BscTimelineType> list = new List<BscTimelineType>();
			list.Add(BscTimelineType.Animation);
			list.Add(BscTimelineType.CameraCullingMask);
			list.Add(BscTimelineType.CameraFov);
			list.Add(BscTimelineType.Hit);
			list.Add(BscTimelineType.Position);
			list.Add(BscTimelineType.Rotation);
			return list;
		}

		public override IList<BscSnapshoterType> GetCompatibleSnapshoterTypes()
		{
			return new BscSnapshoterType[5]
			{
				BscSnapshoterType.Animation,
				BscSnapshoterType.CameraCullingMask,
				BscSnapshoterType.CameraFov,
				BscSnapshoterType.Position,
				BscSnapshoterType.Rotation
			};
		}

		protected override BscTrackData OnSerialize()
		{
			return ScriptableObject.CreateInstance<BscCameraTrackData>();
		}
	}
}

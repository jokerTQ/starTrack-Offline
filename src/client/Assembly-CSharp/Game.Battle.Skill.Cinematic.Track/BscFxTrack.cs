using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Util;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscFxTrack : BscTrack
	{
		public BscFxTrack(BscFxTrackData data = null)
			: base(BscTrackType.Fx, data)
		{
		}

		public override IList<BscTimelineType> GetCompatibleTimelineTypes()
		{
			List<BscTimelineType> list = new List<BscTimelineType>();
			list.Add(BscTimelineType.Fx);
			list.Add(BscTimelineType.FxMask);
			list.Add(BscTimelineType.FxProjector);
			list.Add(BscTimelineType.FxTrail);
			list.Add(BscTimelineType.Hit);
			list.Add(BscTimelineType.Layer);
			list.Add(BscTimelineType.Position);
			list.Add(BscTimelineType.Rotation);
			list.Add(BscTimelineType.Scaling);
			return list;
		}

		public override IList<BscSnapshoterType> GetCompatibleSnapshoterTypes()
		{
			return new BscSnapshoterType[4]
			{
				BscSnapshoterType.Layer,
				BscSnapshoterType.Position,
				BscSnapshoterType.Rotation,
				BscSnapshoterType.Scaling
			};
		}

		protected override void OnTrackReset()
		{
			GameObject gameObject = BscUtil.TryGetGameObject(GetAffectedTarget());
			if (gameObject != null)
			{
				gameObject.SetGoActive(bActive: false);
			}
		}

		protected override BscTrackData OnSerialize()
		{
			return ScriptableObject.CreateInstance<BscFxTrackData>();
		}
	}
}

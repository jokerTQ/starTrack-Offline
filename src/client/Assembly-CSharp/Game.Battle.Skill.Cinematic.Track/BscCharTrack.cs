using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Timeline;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscCharTrack : BscTrack
	{
		public BscCharTrack(BscCharTrackData data = null)
			: base(BscTrackType.Char, data)
		{
		}

		public override IList<BscTimelineType> GetCompatibleTimelineTypes()
		{
			List<BscTimelineType> list = new List<BscTimelineType>();
			list.Add(BscTimelineType.Animation);
			list.Add(BscTimelineType.CharMaterial);
			list.Add(BscTimelineType.Hit);
			list.Add(BscTimelineType.Knockback);
			list.Add(BscTimelineType.Layer);
			list.Add(BscTimelineType.Position);
			list.Add(BscTimelineType.Rotation);
			list.Add(BscTimelineType.Scaling);
			return list;
		}

		public override IList<BscSnapshoterType> GetCompatibleSnapshoterTypes()
		{
			return new BscSnapshoterType[6]
			{
				BscSnapshoterType.Animation,
				BscSnapshoterType.CharMaterial,
				BscSnapshoterType.Layer,
				BscSnapshoterType.Position,
				BscSnapshoterType.Rotation,
				BscSnapshoterType.Scaling
			};
		}

		protected override BscTrackData OnSerialize()
		{
			return ScriptableObject.CreateInstance<BscCharTrackData>();
		}
	}
}

using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Timeline;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscWorldTrack : BscTrack
	{
		public BscWorldTrack(BscWorldTrackData data = null)
			: base(BscTrackType.World, data)
		{
		}

		public override IList<BscTimelineType> GetCompatibleTimelineTypes()
		{
			List<BscTimelineType> list = new List<BscTimelineType>();
			list.Add(BscTimelineType.Hit);
			list.Add(BscTimelineType.Tag);
			list.Add(BscTimelineType.WorldRendering);
			list.Add(BscTimelineType.WorldSpeed);
			return list;
		}

		public override IList<BscSnapshoterType> GetCompatibleSnapshoterTypes()
		{
			return new BscSnapshoterType[2]
			{
				BscSnapshoterType.WorldRendering,
				BscSnapshoterType.WorldSpeed
			};
		}

		protected override BscTrackData OnSerialize()
		{
			return ScriptableObject.CreateInstance<BscWorldTrackData>();
		}
	}
}

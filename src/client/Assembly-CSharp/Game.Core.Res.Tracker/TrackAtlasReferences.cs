using Game.Core.Common;
using Game.Res.Atlas;

namespace Game.Core.Res.Tracker
{
	public sealed class TrackAtlasReferences : ResTrackerBase
	{
		public override bool IsTargetTrackable(TrackedTarget target)
		{
			return SingletonBase<AtlasLoader>.FInstanced;
		}

		public override bool IsTargetAlive(TrackedTarget target)
		{
			if (!SingletonBase<AtlasLoader>.FInstanced)
			{
				return false;
			}
			return SingletonBase<AtlasLoader>.FInstanced.CheckAtlasReferences(target.resObj);
		}
	}
}

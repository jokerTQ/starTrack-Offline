namespace Game.Core.Res.Tracker
{
	public sealed class TrackForever : ResTrackerBase
	{
		public override bool IsTargetTrackable(TrackedTarget target)
		{
			return true;
		}

		public override bool IsTargetAlive(TrackedTarget target)
		{
			return true;
		}
	}
}

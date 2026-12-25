namespace Game.Core.Res.Tracker
{
	public sealed class None : ResTrackerBase
	{
		public override bool IsTargetTrackable(TrackedTarget target)
		{
			return false;
		}

		public override bool IsTargetAlive(TrackedTarget target)
		{
			return false;
		}
	}
}

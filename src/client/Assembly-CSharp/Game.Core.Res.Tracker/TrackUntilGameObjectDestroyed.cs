using Game.Core.Extension;
using UnityEngine;

namespace Game.Core.Res.Tracker
{
	public sealed class TrackUntilGameObjectDestroyed : ResTrackerBase
	{
		public override bool IsTargetTrackable(TrackedTarget target)
		{
			GameObject gameObject = ResUtil.TryGetGameObject(target.resObj);
			return gameObject != null;
		}

		public override bool IsTargetAlive(TrackedTarget target)
		{
			GameObject gameObject = ResUtil.TryGetGameObject(target.resObj);
			return gameObject != null && !gameObject.IsDestroyed();
		}
	}
}

using System;
using System.Collections.Generic;
using Game.Core.Common;
using TitanUtil;

namespace Game.Core.Res.Tracker
{
	public sealed class TrackUntilSceneChanged : ResTrackerBase
	{
		private Dictionary<int, Guid> _uids = new Dictionary<int, Guid>();

		public override bool IsTargetTrackable(TrackedTarget target)
		{
			return true;
		}

		public override bool IsTargetAlive(TrackedTarget target)
		{
			if (target.resObj == null)
			{
				return false;
			}
			int instanceID = target.resObj.GetInstanceID();
			if (!_uids.TryGetValue(instanceID, out var value))
			{
				return false;
			}
			return value == GameRuntime.LastLoadedSceneUid;
		}

		protected override void OnTrack(TrackedTarget target)
		{
			int instanceID = target.resObj.GetInstanceID();
			if (_uids.ContainsKey(instanceID))
			{
				Log.Warn("Instance ID {0} already existed", instanceID);
			}
			_uids[instanceID] = GameRuntime.LastLoadedSceneUid;
		}

		protected override void OnPurge(TrackedTarget target)
		{
			int instanceID = target.resObj.GetInstanceID();
			if (!_uids.ContainsKey(instanceID))
			{
				Log.Warn("Instance ID {0} doesn't exist", instanceID);
			}
			else
			{
				_uids.Remove(instanceID);
			}
		}
	}
}

using System.Collections.Generic;

namespace Game.Battle.Skill.Cinematic.Util
{
	public static class BscDirectorUtil
	{
		public static object UnsetAndDetachTrackTargetFromAnchor(BscDirector dir, BscDirectorMetaTrack meta)
		{
			object obj = dir.TrackMgr.UnsetTrackTarget(meta);
			if (obj != null)
			{
				dir.AnchorMgr.DetachAnchorTarget(meta.AffectedTargetName, obj);
			}
			return obj;
		}

		public static void SetAndAttachTrackTargetToAnchor(BscDirector dir, BscDirectorMetaTrack meta, object target)
		{
			dir.TrackMgr.SetTrackTarget(meta, target);
			dir.AnchorMgr.AttachAnchorTarget(meta.AffectedTargetName, target, dir.transform);
		}

		public static void AttachAllTrackTargetsToAnchor(BscDirector dir)
		{
			using (IEnumerator<BscDirectorMetaTrack> enumerator = dir.TrackMgr.Repo.IEnuMetaTracks())
			{
				while (enumerator.MoveNext())
				{
					object target = dir.Runtime.ObjectPool.TryGet(enumerator.Current.AffectedTargetUid);
					dir.AnchorMgr.AttachAnchorTarget(enumerator.Current.AffectedTargetName, target);
				}
			}
		}

		public static void DetachAllTrackTargetsFromAnchor(BscDirector dir)
		{
			using (IEnumerator<BscDirectorMetaTrack> enumerator = dir.TrackMgr.Repo.IEnuMetaTracks())
			{
				while (enumerator.MoveNext())
				{
					object target = dir.Runtime.ObjectPool.TryGet(enumerator.Current.AffectedTargetUid);
					dir.AnchorMgr.DetachAnchorTarget(enumerator.Current.AffectedTargetName, target);
				}
			}
		}
	}
}

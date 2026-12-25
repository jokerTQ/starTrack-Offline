using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Res.Anchor;
using Game.Battle.Skill.Cinematic.Track;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Extension;
using Game.Core.Util;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	public static class BscDirectorCreater
	{
		public static BscDirector Create()
		{
			return GameObjectUtil.CreateAndAddComponent<BscDirector>();
		}

		public static BscDirector Create(BscDirector dir)
		{
			BscDirector bscDirector = Create();
			if (dir.IsInitialized)
			{
				if (dir.SkillData != null)
				{
					bscDirector.Initialize(dir.SkillData, dir.SkillName);
					SetAnchorRes(dir, bscDirector);
					SetAllTrackRes(dir, bscDirector);
					SetAllTakeRes(dir, bscDirector);
				}
				else
				{
					bscDirector.Initialize(dir.CinemaKind, dir.name);
				}
			}
			return bscDirector;
		}

		private static void SetAnchorRes(BscDirector oldDir, BscDirector newDir)
		{
			if (oldDir.AnchorMgr.AnchorPrototype != null && oldDir.AnchorMgr.AnchorPrototype != null)
			{
				BscAnchorRes bscAnchorRes = (BscAnchorRes)Object.Instantiate(oldDir.AnchorMgr.AnchorPrototype);
				bscAnchorRes.gameObject.SetGoActive(oldDir.AnchorMgr.Anchor.gameObject.activeSelf);
				newDir.AnchorMgr.Anchor = bscAnchorRes;
				newDir.transform.AddChild(newDir.AnchorMgr.Anchor.transform);
				newDir.AnchorMgr.KeepAnchorPrototype();
				newDir.AnchorMgr.SetAllAnchorHardpoints();
				BscDirectorUtil.AttachAllTrackTargetsToAnchor(newDir);
			}
		}

		private static void SetAllTrackRes(BscDirector oldDir, BscDirector newDir)
		{
			using (IEnumerator<BscDirectorMetaTrack> enumerator = oldDir.TrackMgr.Repo.IEnuMetaTracks())
			{
				while (enumerator.MoveNext())
				{
					BscTrack track = oldDir.TrackMgr.GetTrack(enumerator.Current);
					if (track.GetAffectedTarget() != null)
					{
						Object target = Object.Instantiate(track.GetAffectedTarget());
						BscDirectorUtil.SetAndAttachTrackTargetToAnchor(newDir, enumerator.Current, target);
					}
					track.Reset(clearSnapshoters: true);
				}
			}
		}

		private static void SetAllTakeRes(BscDirector oldDir, BscDirector newDir)
		{
			using (IEnumerator<KeyValuePair<int, BscDirectorMetaTake>> enumerator = oldDir.TakeMgr.Repo.IterateMetaTakes().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					BscDirector takeDirector = oldDir.TakeMgr.GetTakeDirector(enumerator.Current.Key);
					if (takeDirector != null)
					{
						BscDirector bscDirector = Create(takeDirector);
						newDir.TakeMgr.SetTakeDirector(enumerator.Current.Key, bscDirector);
						newDir.transform.AddChild(bscDirector.transform, resetLocal: true);
					}
				}
			}
		}
	}
}

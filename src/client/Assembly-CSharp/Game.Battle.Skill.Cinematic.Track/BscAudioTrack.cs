using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Util;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscAudioTrack : BscTrack
	{
		public BscAudioTrack(BscAudioTrackData data = null)
			: base(BscTrackType.Audio, data)
		{
		}

		public override IList<BscTimelineType> GetCompatibleTimelineTypes()
		{
			List<BscTimelineType> list = new List<BscTimelineType>();
			list.Add(BscTimelineType.Audio);
			return list;
		}

		public override IList<BscSnapshoterType> GetCompatibleSnapshoterTypes()
		{
			return new BscSnapshoterType[1] { BscSnapshoterType.Audio };
		}

		protected override void OnTrackReset()
		{
			AudioSource audioSource = BscUtil.TryGetComponent<AudioSource>(GetAffectedTarget());
			if (audioSource != null)
			{
				if (audioSource.isPlaying)
				{
					audioSource.Stop();
				}
				audioSource.playOnAwake = false;
			}
		}

		protected override BscTrackData OnSerialize()
		{
			return ScriptableObject.CreateInstance<BscAudioTrackData>();
		}
	}
}

using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Track;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntimeIdleState : BscRuntimeState
	{
		public BscRuntimeIdleState(BscRuntimeCore core)
			: base(core)
		{
		}

		public override void Reset(bool clearSnapshoters = false)
		{
			List<BscTrack> tracks = core.Tracks;
			if (tracks != null && tracks.Count > 0)
			{
				for (int i = 0; i < tracks.Count; i++)
				{
					tracks[i].Reset(clearSnapshoters);
				}
			}
		}

		public override void Play()
		{
			Reset(clearSnapshoters: true);
			core.CurrTime = core.StartTime;
			List<BscTrack> tracks = core.Tracks;
			if (tracks != null && tracks.Count > 0)
			{
				for (int i = 0; i < tracks.Count; i++)
				{
					tracks[i].Snpashot();
				}
				for (int j = 0; j < tracks.Count; j++)
				{
					tracks[j].Tick(core.CurrTime, isFirstTick: true);
				}
			}
			core.CurrState = new BscRuntimeTickState(core);
		}
	}
}

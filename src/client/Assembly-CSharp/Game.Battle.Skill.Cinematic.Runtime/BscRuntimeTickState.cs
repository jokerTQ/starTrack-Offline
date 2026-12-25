using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Track;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntimeTickState : BscRuntimeState
	{
		public override bool IsPlaying => true;

		public BscRuntimeTickState(BscRuntimeCore core)
			: base(core)
		{
		}

		public override void Tick()
		{
			core.CurrTime += Time.deltaTime;
			List<BscTrack> tracks = core.Tracks;
			if (tracks != null && tracks.Count > 0)
			{
				for (int i = 0; i < tracks.Count; i++)
				{
					tracks[i].Tick(core.CurrTime, isFirstTick: false);
				}
			}
			BscRuntimeState currState = ((!(core.CurrTime < core.StopTime)) ? ((BscRuntimeState)new BscRuntimeFinalState(core)) : ((BscRuntimeState)new BscRuntimeTickState(core)));
			core.CurrState = currState;
		}
	}
}

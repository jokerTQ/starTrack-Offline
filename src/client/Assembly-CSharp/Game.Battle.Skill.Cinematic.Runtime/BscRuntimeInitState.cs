using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Track;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntimeInitState : BscRuntimeState
	{
		public BscRuntimeInitState(BscRuntimeCore core)
			: base(core)
		{
		}

		public override void Init(List<BscTrack> tracks, float startTime, float stopTime)
		{
			core.Tracks = tracks;
			core.CurrTime = startTime;
			core.StartTime = startTime;
			core.StopTime = stopTime;
			core.CurrState = new BscRuntimeIdleState(core);
		}

		public override void Stop()
		{
		}
	}
}

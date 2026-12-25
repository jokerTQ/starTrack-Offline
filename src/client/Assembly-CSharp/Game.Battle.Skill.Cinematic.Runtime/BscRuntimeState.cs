using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Track;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public class BscRuntimeState
	{
		protected BscRuntimeCore core;

		public virtual bool IsPlaying => false;

		public BscRuntimeState(BscRuntimeCore core)
		{
			this.core = core;
		}

		~BscRuntimeState()
		{
			core = null;
		}

		public virtual void Init(List<BscTrack> tracks, float startTime, float stopTime)
		{
		}

		public virtual void Reset(bool clearSnapshoters = false)
		{
		}

		public virtual void Play()
		{
		}

		public virtual void Tick()
		{
		}

		public virtual void Stop()
		{
			core.CurrTime = core.StartTime;
			core.CurrState = new BscRuntimeIdleState(core);
		}
	}
}

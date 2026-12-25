using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Track;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntimeCore
	{
		private float _currTime;

		public bool IsPlaying => CurrState.IsPlaying;

		public List<BscTrack> Tracks { get; set; }

		public BscRuntimeState CurrState { get; set; }

		public float CurrTime
		{
			get
			{
				return _currTime;
			}
			set
			{
				_currTime = Mathf.Clamp(value, StartTime, StopTime);
			}
		}

		public float StartTime { get; set; }

		public float StopTime { get; set; }

		public BscRuntimeCore()
		{
			Tracks = null;
			CurrState = new BscRuntimeInitState(this);
			CurrTime = 0f;
			StartTime = 0f;
			StopTime = 0f;
		}

		~BscRuntimeCore()
		{
			Tracks = null;
			CurrState = null;
		}

		public void Init(List<BscTrack> tracks, float startTime, float stopTime)
		{
			CurrState.Init(tracks, startTime, stopTime);
		}

		public void Reset(bool clearSnapshoters = false)
		{
			CurrState.Reset(clearSnapshoters);
		}

		public void Play()
		{
			CurrState.Play();
		}

		public void Tick()
		{
			CurrState.Tick();
		}

		public void Stop()
		{
			CurrState.Stop();
		}
	}
}

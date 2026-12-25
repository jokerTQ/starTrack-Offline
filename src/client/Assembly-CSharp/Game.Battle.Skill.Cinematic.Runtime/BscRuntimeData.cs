using System.Collections.Generic;
using System.Linq;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Track;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntimeData : ScriptableObject, IBscDataDeserializable<BscRuntime>
	{
		[NonEditableField]
		[SerializeField]
		private int _numFrames;

		[NonEditableField]
		[SerializeField]
		private BscTrackData[] _tracks = new BscTrackData[0];

		public int NumFrames
		{
			get
			{
				return _numFrames;
			}
			set
			{
				_numFrames = value;
			}
		}

		public BscTrackData[] Tracks
		{
			get
			{
				return _tracks;
			}
			set
			{
				_tracks = value;
			}
		}

		public IEnumerable<T> IterateTracks<T>() where T : BscTrackData
		{
			return Tracks.ToList().FindAll((BscTrackData tr) => tr is T).Cast<T>()
				.AsEnumerable();
		}

		public BscRuntime Deserialize()
		{
			BscRuntime bscRuntime = BscRuntime.Instantiate();
			bscRuntime.NumFrames = NumFrames;
			for (int i = 0; i < Tracks.Length; i++)
			{
				bscRuntime.AddTrack(Tracks[i].Deserialize());
			}
			return bscRuntime;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Track
{
	public class BscTrackData : ScriptableObject, IBscDataDeserializable<BscTrack>
	{
		[SerializeField]
		[NonEditableField]
		private string _description = string.Empty;

		[NonEditableField]
		[SerializeField]
		private bool _enabled;

		[NonEditableField]
		[SerializeField]
		private int _snapshoterMask;

		[SerializeField]
		[NonEditableField]
		private BscTimelineData[] _timelines = new BscTimelineData[0];

		public string Description
		{
			get
			{
				return _description;
			}
			set
			{
				_description = value;
			}
		}

		public bool Enabled
		{
			get
			{
				return _enabled;
			}
			set
			{
				_enabled = value;
			}
		}

		public int SnapshoterMask
		{
			get
			{
				return _snapshoterMask;
			}
			set
			{
				_snapshoterMask = value;
			}
		}

		public BscTimelineData[] Timelines
		{
			get
			{
				return _timelines;
			}
			set
			{
				_timelines = value;
			}
		}

		public IEnumerable<T> IterateTimelines<T>() where T : BscTimelineData
		{
			return Timelines.ToList().FindAll((BscTimelineData tl) => tl is T).Cast<T>()
				.AsEnumerable();
		}

		public BscTrack Deserialize()
		{
			BscTrack bscTrack = OnDeserialize();
			for (int i = 0; i < Timelines.Length; i++)
			{
				bscTrack.AddTimeline(Timelines[i].Deserialize());
			}
			return bscTrack;
		}

		protected virtual BscTrack OnDeserialize()
		{
			throw new NotImplementedException();
		}
	}
}

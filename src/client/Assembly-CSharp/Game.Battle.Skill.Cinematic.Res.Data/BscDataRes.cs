using System.Collections.Generic;
using System.Linq;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Track;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Res.Data
{
	public sealed class BscDataRes : ScriptableObject
	{
		[SerializeField]
		[NonEditableField]
		private BscCinemaKind _cinemaKind;

		[NonEditableField]
		[SerializeField]
		private BscRuntimeData _runtime;

		[NonEditableField]
		[SerializeField]
		private BscDirectorMetaAnchorData _metaAnchor;

		[SerializeField]
		[NonEditableField]
		private BscDirectorMetaTrackData[] _metaTracks = new BscDirectorMetaTrackData[0];

		[NonEditableField]
		[SerializeField]
		private BscDirectorMetaTakeData[] _metaTakes = new BscDirectorMetaTakeData[0];

		[NonEditableField]
		[SerializeField]
		private int _numHitsInCurrentTake;

		public BscCinemaKind CinemaKind
		{
			get
			{
				return _cinemaKind;
			}
			set
			{
				_cinemaKind = value;
			}
		}

		public BscRuntimeData Runtime
		{
			get
			{
				return _runtime;
			}
			set
			{
				_runtime = value;
			}
		}

		public BscDirectorMetaAnchorData MetaAnchor
		{
			get
			{
				return _metaAnchor;
			}
			set
			{
				_metaAnchor = value;
			}
		}

		public BscDirectorMetaTrackData[] MetaTracks
		{
			get
			{
				return _metaTracks;
			}
			set
			{
				_metaTracks = value;
			}
		}

		public BscDirectorMetaTakeData[] MetaTakes
		{
			get
			{
				return _metaTakes;
			}
			set
			{
				_metaTakes = value;
			}
		}

		public int NumHitsInCurrentTake
		{
			get
			{
				return _numHitsInCurrentTake;
			}
			set
			{
				_numHitsInCurrentTake = value;
			}
		}

		public int CountTracks<T1>(bool includeDisabled = false) where T1 : BscTrackData
		{
			return (Runtime != null) ? Runtime.IterateTracks<T1>().Count((T1 tr) => includeDisabled || tr.Enabled) : 0;
		}

		public int CountTimelines<T1, T2>(bool includeDisabled = false) where T1 : BscTrackData where T2 : BscTimelineData
		{
			int num = 0;
			if (Runtime != null)
			{
				List<T1> list = new List<T1>();
				using (IEnumerator<T1> enumerator = Runtime.IterateTracks<T1>().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!includeDisabled)
						{
							T1 current = enumerator.Current;
							if (!current.Enabled)
							{
								continue;
							}
						}
						list.Add(enumerator.Current);
					}
				}
				for (int i = 0; i < list.Count; i++)
				{
					int num2 = num;
					T1 val = list[i];
					num = num2 + val.IterateTimelines<T2>().Count((T2 tl) => includeDisabled || tl.Enabled);
				}
				list.Clear();
				list = null;
			}
			return num;
		}
	}
}

using System;
using System.Collections.Generic;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorMetaTrackRepo : IDisposable
	{
		private List<BscDirectorMetaTrack> _metaTracks;

		private Dictionary<byte, List<int>> _metaTrackLookup;

		public BscDirectorMetaTrackRepo(IList<BscDirectorMetaTrackData> data = null)
		{
			_metaTracks = new List<BscDirectorMetaTrack>();
			if (data != null)
			{
				for (int i = 0; i < data.Count; i++)
				{
					_metaTracks.Add(data[i].Deserialize());
				}
			}
			_metaTrackLookup = new Dictionary<byte, List<int>>();
			byte b = 0;
			for (int j = 0; j < _metaTracks.Count; j++)
			{
				BscDirectorMetaTrack bscDirectorMetaTrack = _metaTracks[j];
				b = (byte)bscDirectorMetaTrack.Kind;
				List<int> value = null;
				if (!_metaTrackLookup.TryGetValue(b, out value))
				{
					value = new List<int>(1);
					_metaTrackLookup[b] = value;
				}
				value.Add(-1);
			}
			for (int k = 0; k < _metaTracks.Count; k++)
			{
				BscDirectorMetaTrack bscDirectorMetaTrack2 = _metaTracks[k];
				b = (byte)bscDirectorMetaTrack2.Kind;
				_metaTrackLookup[b][bscDirectorMetaTrack2.Index] = k;
			}
		}

		public void Dispose()
		{
			if (_metaTracks != null && _metaTracks.Count > 0)
			{
				_metaTracks.Clear();
			}
			_metaTracks = null;
			if (_metaTrackLookup != null && _metaTrackLookup.Count > 0)
			{
				using (Dictionary<byte, List<int>>.ValueCollection.Enumerator enumerator = _metaTrackLookup.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current != null && enumerator.Current.Count > 0)
						{
							enumerator.Current.Clear();
						}
					}
				}
				_metaTrackLookup.Clear();
			}
			_metaTrackLookup = null;
		}

		public bool HasMetaTrack(BscTrackKind kind)
		{
			return _metaTrackLookup.ContainsKey((byte)kind);
		}

		public int CountMetaTrack(BscTrackKind kind)
		{
			List<int> value = null;
			if (!_metaTrackLookup.TryGetValue((byte)kind, out value))
			{
				return 0;
			}
			return value.Count;
		}

		public int IndexOfMetaTrack(BscDirectorMetaTrack meta)
		{
			return _metaTracks.IndexOf(meta);
		}

		public BscDirectorMetaTrack GetMetaTrack(int i)
		{
			return _metaTracks[i];
		}

		public BscDirectorMetaTrack GetMetaTrack(BscTrackKind kind, int i)
		{
			using (IEnumerator<BscDirectorMetaTrack> enumerator = IterateMetaTracks(kind).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Index == i)
					{
						return enumerator.Current;
					}
				}
			}
			return null;
		}

		public BscDirectorMetaTrack GetFirstMetaTrack(BscTrackKind kind)
		{
			return GetMetaTrack(kind, 0);
		}

		public BscDirectorMetaTrack GetLastMetaTrack(BscTrackKind kind)
		{
			int num = CountMetaTrack(kind);
			return GetMetaTrack(kind, num - 1);
		}

		public BscDirectorMetaTrack AddMetaTrack(BscTrackKind kind)
		{
			BscDirectorMetaTrack bscDirectorMetaTrack = CreateMetaTrackToAddNext(kind);
			_metaTracks.Add(bscDirectorMetaTrack);
			_metaTrackLookup[(byte)kind].Add(_metaTracks.Count - 1);
			return bscDirectorMetaTrack;
		}

		public BscDirectorMetaTrack CreateMetaTrackToAddNext(BscTrackKind kind)
		{
			BscDirectorMetaTrack bscDirectorMetaTrack = new BscDirectorMetaTrack();
			bscDirectorMetaTrack.Kind = kind;
			List<int> value = null;
			if (!_metaTrackLookup.TryGetValue((byte)kind, out value))
			{
				value = new List<int>();
				_metaTrackLookup[(byte)kind] = value;
			}
			bscDirectorMetaTrack.Index = value.Count;
			return bscDirectorMetaTrack;
		}

		public void RemoveMetaTrack(int i)
		{
			BscDirectorMetaTrack bscDirectorMetaTrack = _metaTracks[i];
			_metaTracks.RemoveAt(i);
			for (int j = 0; j < _metaTracks.Count; j++)
			{
				BscDirectorMetaTrack bscDirectorMetaTrack2 = _metaTracks[j];
				if (j >= i)
				{
					List<int> list;
					List<int> list2 = (list = _metaTrackLookup[(byte)bscDirectorMetaTrack2.Kind]);
					int index;
					int index2 = (index = bscDirectorMetaTrack2.Index);
					index = list[index];
					list2[index2] = index - 1;
				}
				if (bscDirectorMetaTrack2.Kind == bscDirectorMetaTrack.Kind && bscDirectorMetaTrack2.Index >= bscDirectorMetaTrack.Index)
				{
					bscDirectorMetaTrack2.Index--;
				}
			}
			_metaTrackLookup[(byte)bscDirectorMetaTrack.Kind].RemoveAt(bscDirectorMetaTrack.Index);
		}

		public void ReorderMetaTrack(int from, int to)
		{
			BscDirectorMetaTrack metaTrack = GetMetaTrack(from);
			_metaTracks.RemoveAt(from);
			_metaTracks.Insert(to, metaTrack);
			for (int i = 0; i < _metaTracks.Count; i++)
			{
				BscDirectorMetaTrack bscDirectorMetaTrack = _metaTracks[i];
				_metaTrackLookup[(byte)bscDirectorMetaTrack.Kind][bscDirectorMetaTrack.Index] = i;
			}
		}

		public IEnumerator<byte> IEnuMetaTrackKinds()
		{
			return _metaTrackLookup.Keys.GetEnumerator();
		}

		public IEnumerator<BscDirectorMetaTrack> IEnuMetaTracks()
		{
			return _metaTracks.GetEnumerator();
		}

		public IEnumerable<BscDirectorMetaTrack> IterateMetaTracks(BscTrackKind kind)
		{
			List<int> tmpLst = null;
			if (_metaTrackLookup.TryGetValue((byte)kind, out tmpLst))
			{
				for (int i = 0; i < tmpLst.Count; i++)
				{
					yield return _metaTracks[tmpLst[i]];
				}
			}
		}
	}
}

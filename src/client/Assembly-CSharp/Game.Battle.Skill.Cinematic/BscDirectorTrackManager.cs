using System;
using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Track;
using Game.Core.Extension;
using TitanUtil;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorTrackManager : IDisposable
	{
		public sealed class TrackCopy
		{
			public BscTrackKind Kind { get; set; }

			public BscTrackKind KindMultiplicity { get; set; }

			public int IncrementalDelay { get; set; }

			public string[] ResPaths { get; set; }

			public BscTrackData Data { get; set; }
		}

		public sealed class TimelineCopy
		{
			public BscTimelineKind Kind { get; set; }

			public BscTimelineData Data { get; set; }
		}

		private BscRuntime _rt;

		public BscDirectorMetaTrackRepo Repo { get; private set; }

		public Action<BscTrack> OnTrackAdded { get; set; }

		public Action<object> OnTrackRemoved { get; set; }

		public BscDirectorTrackManager(BscRuntime rt, IList<BscDirectorMetaTrackData> data = null)
		{
			_rt = rt;
			Repo = new BscDirectorMetaTrackRepo(data);
			OnTrackAdded = null;
			OnTrackRemoved = null;
			UpdateTrackTargetPool();
		}

		public void Dispose()
		{
			_rt = null;
			if (Repo != null)
			{
				Repo.Dispose();
			}
			Repo = null;
			OnTrackAdded = null;
			OnTrackRemoved = null;
		}

		public bool HasTrack(BscTrack tr)
		{
			return IndexOfTrack(tr) >= 0;
		}

		public BscTrackKind GetTrackKind(BscTrack tr)
		{
			return GetMetaTrack(tr)?.Kind ?? BscTrackKind.None;
		}

		public BscTrack GetTrack(BscDirectorMetaTrack meta)
		{
			int num = Repo.IndexOfMetaTrack(meta);
			if (num < 0)
			{
				return null;
			}
			return _rt.GetTrack(num);
		}

		public BscTrack GetTrack(int i)
		{
			return (i < 0 || i >= _rt.NumTracks) ? null : _rt.GetTrack(i);
		}

		public BscDirectorMetaTrack GetMetaTrack(BscTrack tr)
		{
			int num = _rt.IndexOfTrack(tr);
			if (num < 0)
			{
				return null;
			}
			return Repo.GetMetaTrack(num);
		}

		public BscTrack AddTrack(BscTrackKind kind)
		{
			if (!IsTrackAddable(kind))
			{
				Log.Warn("Track kind '{0}' is not addable", kind);
				return null;
			}
			BscTrack bscTrack = AddTrackForcibly(kind);
			OnTrackAdded.SafeInvoke(bscTrack);
			return bscTrack;
		}

		public BscTrack AddTrackForcibly(BscTrackKind kind)
		{
			BscTrack bscTrack = CreateTrack(kind);
			if (bscTrack == null)
			{
				return null;
			}
			AddTrackForcibly(kind, bscTrack);
			return bscTrack;
		}

		public void AddTrackForcibly(BscTrackKind kind, BscTrack tr)
		{
			_rt.AddTrack(tr);
			BscDirectorMetaTrack bscDirectorMetaTrack = Repo.AddMetaTrack(kind);
			tr.AffectedTargetUid = bscDirectorMetaTrack.AffectedTargetUid;
		}

		public bool RemoveTrack(BscTrack tr)
		{
			if (!IsTrackRemovable(tr))
			{
				Log.Warn("Track kind '{0}' is not removable", GetTrackKind(tr));
				return false;
			}
			object affectedTarget = tr.GetAffectedTarget();
			RemoveTrackForcibly(tr);
			OnTrackRemoved.SafeInvoke(affectedTarget);
			return true;
		}

		public void RemoveTrackForcibly(BscTrack tr)
		{
			int num = _rt.IndexOfTrack(tr);
			if (num >= 0)
			{
				_rt.RemoveTrack(tr);
				Repo.RemoveMetaTrack(num);
				UpdateTrackTargetPool();
			}
		}

		public void ReorderTrack(int from, int to)
		{
			_rt.ReorderTrack(from, to);
			Repo.ReorderMetaTrack(from, to);
		}

		public TrackCopy CopyTrack(BscTrack tr)
		{
			TrackCopy trackCopy = null;
			BscDirectorMetaTrack metaTrack = GetMetaTrack(tr);
			if (IsTrackAddable(metaTrack.Kind))
			{
				BscTrackData data = tr.Serialize();
				trackCopy = new TrackCopy();
				trackCopy.Kind = metaTrack.Kind;
				trackCopy.KindMultiplicity = metaTrack.Multiplicity;
				trackCopy.IncrementalDelay = metaTrack.IncrementalDelay;
				trackCopy.ResPaths = metaTrack.ResPaths;
				trackCopy.Data = data;
			}
			return trackCopy;
		}

		public BscTrack PasteTrack(TrackCopy copy)
		{
			BscTrack bscTrack = null;
			if (IsTrackAddable(copy.Kind))
			{
				bscTrack = copy.Data.Deserialize();
				int num = 0;
				using (IEnumerator<BscTimeline> enumerator = bscTrack.IEnuTimelines())
				{
					while (enumerator.MoveNext())
					{
						BscTimeline current = enumerator.Current;
						if (current.NumFrames > num)
						{
							num = current.LastFrame;
						}
					}
				}
				if (_rt.NumFrames < num)
				{
					_rt.NumFrames = num;
				}
				AddTrackForcibly(copy.Kind, bscTrack);
				BscDirectorMetaTrack metaTrack = GetMetaTrack(bscTrack);
				metaTrack.Multiplicity = copy.KindMultiplicity;
				metaTrack.IncrementalDelay = copy.IncrementalDelay;
				metaTrack.ResPaths = copy.ResPaths.ToArray();
			}
			return bscTrack;
		}

		public int IndexOfTrack(BscTrack tr)
		{
			return _rt.IndexOfTrack(tr);
		}

		public IEnumerator<BscTrack> IEnuTracks()
		{
			return _rt.IEnuTracks();
		}

		public IEnumerable<BscTrack> IterateTracks(BscTrackKind kind)
		{
			foreach (BscDirectorMetaTrack item in Repo.IterateMetaTracks(kind))
			{
				yield return GetTrack(item);
			}
		}

		public void SetTrackTarget(BscDirectorMetaTrack meta, object target)
		{
			_rt.ObjectPool.Set(meta.AffectedTargetUid, target);
		}

		public void SetTrackTarget(BscTrack tr, object target)
		{
			_rt.ObjectPool.Set(tr.AffectedTargetUid, target);
		}

		public object GetTrackTarget(BscDirectorMetaTrack meta)
		{
			return _rt.ObjectPool.TryGet(meta.AffectedTargetUid);
		}

		public object GetTrackTarget(BscTrack tr)
		{
			return _rt.ObjectPool.TryGet(tr.AffectedTargetUid);
		}

		public object UnsetTrackTarget(BscDirectorMetaTrack meta)
		{
			return _rt.ObjectPool.Unset(meta.AffectedTargetUid);
		}

		public object UnsetTrackTarget(BscTrack tr)
		{
			return _rt.ObjectPool.Unset(tr.AffectedTargetUid);
		}

		private static BscTrack CreateTrack(BscTrackKind kind)
		{
			BscTrack result = null;
			BscTrackType bscTrackType = BscDefine.ToTrackType(kind);
			if (bscTrackType != 0)
			{
				result = BscTrackFactory.Create(bscTrackType);
			}
			else
			{
				Log.Warn("Trying to add unsupported track kind '{0}'", kind);
			}
			return result;
		}

		private bool IsTrackAddable(BscTrackKind kind)
		{
			return BscDefine.GetAddableTrackKinds().Contains(kind);
		}

		private bool IsTrackRemovable(BscTrack tr)
		{
			int num = _rt.IndexOfTrack(tr);
			if (num < 0)
			{
				return false;
			}
			BscDirectorMetaTrack metaTrack = Repo.GetMetaTrack(num);
			if (metaTrack == null)
			{
				return false;
			}
			return BscDefine.GetRemovableTrackKinds().Contains(metaTrack.Kind);
		}

		private void UpdateTrackTargetPool()
		{
			using (IEnumerator<byte> enumerator = Repo.IEnuMetaTrackKinds())
			{
				while (enumerator.MoveNext())
				{
					BscTrackKind current = (BscTrackKind)enumerator.Current;
					foreach (BscDirectorMetaTrack item in Repo.IterateMetaTracks(current))
					{
						BscTrack track = GetTrack(item);
						object obj = UnsetTrackTarget(track);
						track.AffectedTargetUid = item.AffectedTargetUid;
						if (obj != null)
						{
							SetTrackTarget(track, obj);
						}
					}
				}
			}
		}

		public bool HasTimeline(BscTrack tr, BscTimeline tl)
		{
			return HasTrack(tr) && IndexOfTimeline(tr, tl) >= 0;
		}

		public BscTimelineKind GetTimelineKind(BscTimeline tl)
		{
			return BscDefine.ToTimelineKind(tl.Type);
		}

		public BscTimeline GetTimeline(BscTrack tr, int i)
		{
			return (i < 0 || i >= tr.NumTimelines) ? null : tr.GetTimeline(i);
		}

		public BscTimeline AddTimeline(BscTrack tr, BscTimelineKind kind)
		{
			if (!IsTimelineAddable(tr, kind))
			{
				Log.Warn("Timeline kind '{0}' is not addable", kind);
				return null;
			}
			return AddTimelineForcibly(tr, kind);
		}

		public BscTimeline AddTimelineForcibly(BscTrack tr, BscTimelineKind kind)
		{
			BscTimeline bscTimeline = CreateTimeline(kind);
			if (bscTimeline == null)
			{
				return null;
			}
			AddTimelineForcibly(tr, bscTimeline);
			return bscTimeline;
		}

		public void AddTimelineForcibly(BscTrack tr, BscTimeline tl)
		{
			tr.AddTimeline(tl);
		}

		public bool RemoveTimeline(BscTrack tr, BscTimeline tl)
		{
			if (!IsTimelineRemovable(tr, tl))
			{
				BscTimelineKind timelineKind = GetTimelineKind(tl);
				Log.Warn("Timeline kind '{0}' is not removable", timelineKind);
				return false;
			}
			RemoveTimelineForcibly(tr, tl);
			return true;
		}

		public void RemoveTimelineForcibly(BscTrack tr, BscTimeline tl)
		{
			tr.RemoveTimeline(tl);
		}

		public void ReorderTimeline(BscTrack tr, int from, int to)
		{
			tr.ReorderTimeline(from, to);
		}

		public TimelineCopy CopyTimeline(BscTrack tr, BscTimeline tl)
		{
			TimelineCopy timelineCopy = null;
			BscTimelineKind timelineKind = GetTimelineKind(tl);
			if (IsTimelineAddable(tr, timelineKind))
			{
				BscTimelineData data = tl.Serialize();
				timelineCopy = new TimelineCopy();
				timelineCopy.Kind = timelineKind;
				timelineCopy.Data = data;
			}
			return timelineCopy;
		}

		public BscTimeline PasteTimeline(BscTrack tr, TimelineCopy copy)
		{
			BscTimeline bscTimeline = null;
			if (IsTimelineAddable(tr, copy.Kind))
			{
				bscTimeline = copy.Data.Deserialize();
				if (_rt.NumFrames < bscTimeline.LastFrame)
				{
					_rt.NumFrames = bscTimeline.LastFrame;
				}
				AddTimelineForcibly(tr, bscTimeline);
			}
			return bscTimeline;
		}

		public int IndexOfTimeline(BscTrack tr, BscTimeline tl)
		{
			return tr.IndexOfTimeline(tl);
		}

		public IEnumerator<BscTimeline> IEnuTimelines(BscTrack tr)
		{
			return tr.IEnuTimelines();
		}

		public IEnumerable<BscTimeline> IterateTimelines(BscTrack tr, BscTimelineKind kind)
		{
			using (IEnumerator<BscTimeline> tEnu = tr.IEnuTimelines())
			{
				while (tEnu.MoveNext())
				{
					BscTimeline tl = tEnu.Current;
					if (kind == GetTimelineKind(tl))
					{
						yield return tl;
					}
				}
			}
		}

		private static BscTimeline CreateTimeline(BscTimelineKind kind)
		{
			BscTimeline result = null;
			BscTimelineType bscTimelineType = BscDefine.ToTimelineType(kind);
			if (bscTimelineType != 0)
			{
				result = BscTimelineFactory.Create(bscTimelineType);
			}
			else
			{
				Log.Warn("Trying to create unsupported timeline kind '{0}'", kind);
			}
			return result;
		}

		private bool IsTimelineAddable(BscTrack tr, BscTimelineKind kind)
		{
			return BscDefine.GetAddableTimelineKinds(GetTrackKind(tr)).Contains(kind);
		}

		private bool IsTimelineRemovable(BscTrack tr, BscTimeline tl)
		{
			BscTrackKind trackKind = GetTrackKind(tr);
			BscTimelineKind timelineKind = GetTimelineKind(tl);
			return BscDefine.GetRemovableTimelineKinds(trackKind).Contains(timelineKind);
		}
	}
}

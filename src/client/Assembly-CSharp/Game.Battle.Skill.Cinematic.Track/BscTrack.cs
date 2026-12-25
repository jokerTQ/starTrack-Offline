using System;
using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Util;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Track
{
	public abstract class BscTrack : IDisposable, IBscEditorAttachable<object>, IBscDataSerializable<BscTrackData>
	{
		private enum TimeEventType
		{
			Enter,
			Leave
		}

		private sealed class TimeEvent
		{
			public TimeEventType Type { get; private set; }

			public int Index { get; private set; }

			public TimeEvent(TimeEventType type, int index)
			{
				Type = type;
				Index = index;
			}
		}

		private List<BscTimeline> _timelines;

		private IList<IBscSnapshoter> _snapshoters;

		private List<int> _tickingList;

		private List<float> _timeList;

		private Dictionary<float, List<TimeEvent>> _timeTable;

		public BscRuntime ParentRuntime { get; set; }

		public BscTrackType Type { get; private set; }

		public string Description { get; set; }

		public bool Enabled { get; set; }

		public int SnapshoterMask { get; set; }

		public string AffectedTargetUid { get; set; }

		public int NumTimelines => _timelines.Count;

		public object AttachedEditor { get; set; }

		public BscTrack(BscTrackType type, BscTrackData data = null)
		{
			_timelines = new List<BscTimeline>();
			ParentRuntime = null;
			AttachedEditor = null;
			Type = type;
			Description = ((!(data != null)) ? string.Empty : data.Description);
			Enabled = !(data != null) || data.Enabled;
			SnapshoterMask = ((!(data != null)) ? (-1) : data.SnapshoterMask);
			AffectedTargetUid = string.Empty;
		}

		public virtual void Dispose()
		{
			if (_timelines != null)
			{
				_timelines.Clear();
			}
			ParentRuntime = null;
			AttachedEditor = null;
			Description = null;
			AffectedTargetUid = null;
		}

		internal void LeaveEnteredTimeLine()
		{
			while (_timeList.Count > 0)
			{
				float num = _timeList[0];
				_timeList.RemoveAt(0);
				List<TimeEvent> list = _timeTable[num];
				for (int i = 0; i < list.Count; i++)
				{
					if (_timelines[list[i].Index].EnterState == BscTimeline.E_State.Entered)
					{
						LeaveTimeline(list[i].Index, num, isForwarding: true);
					}
				}
			}
		}

		public object GetTarget(string uid)
		{
			if (ParentRuntime == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(uid))
			{
				return null;
			}
			return ParentRuntime.ObjectPool.TryGet(uid);
		}

		public UnityEngine.Object GetAffectedTarget()
		{
			return GetTarget(AffectedTargetUid) as UnityEngine.Object;
		}

		public T GetAffectedTarget<T>() where T : UnityEngine.Object
		{
			return GetAffectedTarget() as T;
		}

		public void AddTimeline(BscTimeline tl)
		{
			if (!GetCompatibleTimelineTypes().Contains(tl.Type))
			{
				Log.Warn("Timeline type '{0}' is not compatible with track type '{1}", tl.Type, Type);
			}
			else
			{
				_timelines.Add(tl);
				tl.ParentTrack = this;
			}
		}

		public void RemoveTimeline(BscTimeline tl)
		{
			if (tl.ParentTrack == this && _timelines.Contains(tl))
			{
				_timelines.Remove(tl);
				tl.ParentTrack = null;
			}
		}

		public void ReorderTimeline(int from, int to)
		{
			BscTimeline item = _timelines[from];
			_timelines.RemoveAt(from);
			_timelines.Insert(to, item);
		}

		public int IndexOfTimeline(BscTimeline tl)
		{
			return _timelines.IndexOf(tl);
		}

		public BscTimeline GetTimeline(int i)
		{
			return _timelines[i];
		}

		public IEnumerator<BscTimeline> IEnuTimelines()
		{
			return _timelines.GetEnumerator();
		}

		public abstract IList<BscTimelineType> GetCompatibleTimelineTypes();

		public abstract IList<BscSnapshoterType> GetCompatibleSnapshoterTypes();

		public void Reset(bool clearSnapshoters = false)
		{
			OnTrackReset();
			if (clearSnapshoters)
			{
				_snapshoters = null;
			}
			if (_snapshoters != null)
			{
				for (int i = 0; i < _snapshoters.Count; i++)
				{
					_snapshoters[i].Apply(GetAffectedTarget());
				}
			}
			_tickingList = new List<int>();
			_timeList = new List<float>();
			_timeTable = new Dictionary<float, List<TimeEvent>>();
			for (int j = 0; j < _timelines.Count; j++)
			{
				BscTimeline bscTimeline = _timelines[j];
				float num = BscUtil.FrameToTime(bscTimeline.FirstFrame);
				List<TimeEvent> value = null;
				if (!_timeTable.TryGetValue(num, out value))
				{
					value = new List<TimeEvent>(1);
					_timeTable[num] = value;
					_timeList.Add(num);
				}
				value.Add(new TimeEvent(TimeEventType.Enter, j));
				num = BscUtil.FrameToTime(bscTimeline.LastFrame);
				if (!_timeTable.TryGetValue(num, out value))
				{
					value = new List<TimeEvent>(1);
					_timeTable[num] = value;
					_timeList.Add(num);
				}
				value.Add(new TimeEvent(TimeEventType.Leave, j));
			}
			_timeList.Sort();
			ResetTimelines();
		}

		public void Tick(float t, bool isFirstTick)
		{
			if (!Enabled || ParentRuntime == null)
			{
				return;
			}
			float num = -1f;
			int num2 = _timeList.BinarySearch(t);
			int num3 = ((num2 >= 0) ? (num2 + 1) : (~num2));
			while (num3-- > 0)
			{
				num = _timeList[0];
				_timeList.RemoveAt(0);
				List<TimeEvent> list = _timeTable[num];
				bool isForwarding = isFirstTick && num != t;
				TickTimelines(num, isForwarding);
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].Type == TimeEventType.Leave)
					{
						LeaveTimeline(list[i].Index, num, isForwarding);
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].Type == TimeEventType.Enter)
					{
						EnterTimeline(list[j].Index, num, isForwarding);
					}
				}
			}
			if (t != num)
			{
				TickTimelines(t, isForwarding: false);
			}
		}

		public void Snpashot()
		{
			if (!Enabled || ParentRuntime == null)
			{
				return;
			}
			IList<BscSnapshoterType> compatibleSnapshoterTypes = GetCompatibleSnapshoterTypes();
			_snapshoters = new List<IBscSnapshoter>();
			for (int i = 0; i < compatibleSnapshoterTypes.Count; i++)
			{
				if (BitwiseFlagHelper.HasFlag(SnapshoterMask, (int)compatibleSnapshoterTypes[i]))
				{
					IBscSnapshoter bscSnapshoter = BscSnapshoterFactory.Create(compatibleSnapshoterTypes[i]);
					bscSnapshoter.Snapshot(GetAffectedTarget());
					_snapshoters.Add(bscSnapshoter);
				}
			}
		}

		protected virtual void OnTrackReset()
		{
		}

		private void ResetTimelines()
		{
			for (int i = 0; i < _timelines.Count; i++)
			{
				_timelines[i].Reset();
			}
		}

		private void EnterTimeline(int i, float t, bool isForwarding)
		{
			BscTimeline bscTimeline = _timelines[i];
			if (bscTimeline.IsEnterable)
			{
				TimelineEnteredEventArgs timelineEnteredEventArgs = new TimelineEnteredEventArgs();
				timelineEnteredEventArgs.Timeline = bscTimeline;
				ParentRuntime.Event.Dispatch(1, new BscRuntimeEvent(timelineEnteredEventArgs));
				bscTimeline.Enter(t, isForwarding);
				_tickingList.Add(i);
			}
		}

		private void TickTimelines(float t, bool isForwarding)
		{
			for (int i = 0; i < _tickingList.Count; i++)
			{
				int index = _tickingList[i];
				if (_timelines[index].IsTickable)
				{
					_timelines[index].Tick(t, isForwarding);
				}
			}
		}

		private void LeaveTimeline(int i, float t, bool isForwarding)
		{
			BscTimeline bscTimeline = _timelines[i];
			if (bscTimeline.IsLeavable)
			{
				bscTimeline.Leave(t, isForwarding);
				_tickingList.Remove(i);
				TimelineLeftEventArgs timelineLeftEventArgs = new TimelineLeftEventArgs();
				timelineLeftEventArgs.Timeline = bscTimeline;
				ParentRuntime.Event.Dispatch(2, new BscRuntimeEvent(timelineLeftEventArgs));
			}
		}

		public BscTrackData Serialize()
		{
			BscTrackData bscTrackData = OnSerialize();
			bscTrackData.Description = Description;
			bscTrackData.Enabled = Enabled;
			bscTrackData.SnapshoterMask = SnapshoterMask;
			bscTrackData.Timelines = new BscTimelineData[_timelines.Count];
			for (int i = 0; i < _timelines.Count; i++)
			{
				bscTrackData.Timelines[i] = _timelines[i].Serialize();
			}
			return bscTrackData;
		}

		protected abstract BscTrackData OnSerialize();
	}
}

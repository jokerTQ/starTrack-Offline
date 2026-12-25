using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Track;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public abstract class BscTimeline : IBscEditorAttachable<object>, IBscDataSerializable<BscTimelineData>
	{
		internal enum E_State
		{
			None,
			Entered,
			Leaved
		}

		private float _enterTime;

		private float _leaveTime;

		private IList<IBscSnapshoter> _rollbackSnapshoters;

		private E_State _state;

		public BscRuntime ParentRuntime => (ParentTrack == null) ? null : ParentTrack.ParentRuntime;

		public BscTrack ParentTrack { get; set; }

		public BscTimelineType Type { get; private set; }

		public string Description { get; set; }

		public bool Enabled { get; set; }

		public int FirstFrame { get; set; }

		public int LastFrame => FirstFrame + NumFrames;

		public int NumFrames { get; set; }

		public abstract bool AutoRollbackSupport { get; }

		public bool AutoRollback { get; set; }

		public abstract bool ConcurrencySupport { get; }

		public bool Concurrency { get; set; }

		public bool Interrupted { get; protected set; }

		public bool IsEnterable => Enabled && !Interrupted && ParentTrack != null && ParentRuntime != null;

		public bool IsTickable => Enabled && !Interrupted && ParentTrack != null && ParentRuntime != null;

		public bool IsLeavable => Enabled && !Interrupted && ParentTrack != null && ParentRuntime != null;

		public bool IsForwarding { get; private set; }

		public float Time { get; private set; }

		public float NormalizedTime { get; private set; }

		protected float DeltaTime { get; private set; }

		protected float DeltaNormalizedTime { get; private set; }

		internal E_State EnterState => _state;

		public object AttachedEditor { get; set; }

		public BscTimeline(BscTimelineType type, BscTimelineData data = null)
		{
			ParentTrack = null;
			AttachedEditor = null;
			Type = type;
			Description = ((!(data != null)) ? string.Empty : data.Description);
			Enabled = !(data != null) || data.Enabled;
			FirstFrame = ((data != null) ? data.FirstFrame : 0);
			NumFrames = ((!(data != null)) ? 90 : data.NumFrames);
			AutoRollback = ((!(data != null)) ? AutoRollbackSupport : data.AutoRollback);
			Concurrency = ((!(data != null)) ? ConcurrencySupport : data.Concurrency);
		}

		public object GetTarget(string uid)
		{
			return ParentTrack.GetTarget(uid);
		}

		public Object GetAffectedTarget()
		{
			return ParentTrack.GetAffectedTarget();
		}

		public T GetAffectedTarget<T>() where T : Object
		{
			return GetAffectedTarget() as T;
		}

		public virtual IList<IBscSnapshoter> GetRollbackSnapshoters()
		{
			return new IBscSnapshoter[0];
		}

		protected bool TryGetTargetTransform(BscTransformTarget tt, out Transform tran)
		{
			object target = GetTarget(tt.TargetUid);
			string hpName = ((!tt.TargetHp) ? string.Empty : tt.TargetHpName);
			return BscUtil.TryGetTransform(target, hpName, out tran);
		}

		protected bool TryGetTargetPosition(BscTransformTarget tt, out Vector3 pos)
		{
			object target = GetTarget(tt.TargetUid);
			string hpName = ((!tt.TargetHp) ? string.Empty : tt.TargetHpName);
			if (!BscUtil.TryGetPosition(target, hpName, out pos))
			{
				return false;
			}
			if (!BscUtil.TryGetRotation(target, hpName, out var rot))
			{
				return false;
			}
			Vector3 vector = tt.TargetOffset;
			if (tt.SphericalOffset)
			{
				vector = BscUtil.SphericalToCartesian(vector.x, vector.y, vector.z);
			}
			pos = ((!tt.GlobalOffset) ? (pos + vector).RotateAroundPivot(pos, rot) : (pos + vector));
			return true;
		}

		protected bool TryGetTargetRotation(BscTransformTarget tt, out Vector3 rot)
		{
			object target = GetTarget(tt.TargetUid);
			string hpName = ((!tt.TargetHp) ? string.Empty : tt.TargetHpName);
			if (!BscUtil.TryGetTransform(target, hpName, out var tran))
			{
				rot = Vector3.zero;
				return false;
			}
			Vector3 axis = ((!tt.GlobalOffset) ? tran.right : Vector3.right);
			Vector3 axis2 = ((!tt.GlobalOffset) ? tran.up : Vector3.up);
			Vector3 axis3 = ((!tt.GlobalOffset) ? tran.forward : Vector3.forward);
			rot = (tran.rotation * Quaternion.AngleAxis(tt.TargetOffset.x, axis) * Quaternion.AngleAxis(tt.TargetOffset.y, axis2) * Quaternion.AngleAxis(tt.TargetOffset.z, axis3)).eulerAngles;
			return true;
		}

		public void Reset()
		{
			IsForwarding = false;
			Interrupted = false;
			if (ParentRuntime != null)
			{
				ParentRuntime.Event.RemoveExistListener(1, OnTimelineEnteredEvent);
				ParentRuntime.Event.RemoveExistListener(2, OnTimelineLeftEvent);
			}
			_state = E_State.None;
			OnTimelineReset();
		}

		public void Enter(float t, bool isForwarding)
		{
			_enterTime = BscUtil.FrameToTime(FirstFrame);
			_leaveTime = BscUtil.FrameToTime(LastFrame);
			IsForwarding = isForwarding;
			Time = t - _enterTime;
			NormalizedTime = Time / (_leaveTime - _enterTime);
			ParentRuntime.Event.AddNotExistListener(1, OnTimelineEnteredEvent);
			ParentRuntime.Event.AddNotExistListener(2, OnTimelineLeftEvent);
			if (AutoRollbackSupport && AutoRollback)
			{
				_rollbackSnapshoters = GetRollbackSnapshoters();
				if (_rollbackSnapshoters != null)
				{
					_rollbackSnapshoters.Map(delegate(IBscSnapshoter snapshoter)
					{
						snapshoter.Snapshot(GetAffectedTarget());
					});
				}
			}
			OnTimelineEnter();
			_state = E_State.Entered;
		}

		public void Tick(float t, bool isForwarding)
		{
			float time = Time;
			float normalizedTime = NormalizedTime;
			IsForwarding = isForwarding;
			Time = t - _enterTime;
			NormalizedTime = Time / (_leaveTime - _enterTime);
			DeltaTime = Time - time;
			DeltaNormalizedTime = NormalizedTime - normalizedTime;
			OnTimelineTick();
		}

		public void Leave(float t, bool isForwarding)
		{
			IsForwarding = isForwarding;
			ParentRuntime.Event.RemoveExistListener(1, OnTimelineEnteredEvent);
			ParentRuntime.Event.RemoveExistListener(2, OnTimelineLeftEvent);
			if (AutoRollbackSupport && AutoRollback && _rollbackSnapshoters != null)
			{
				_rollbackSnapshoters.Map(delegate(IBscSnapshoter snapshoter)
				{
					snapshoter.Apply(GetAffectedTarget());
				});
			}
			OnTimelineLeave();
			_state = E_State.Leaved;
		}

		protected virtual void OnTimelineReset()
		{
		}

		protected virtual void OnTimelineEnter()
		{
		}

		protected virtual void OnTimelineTick()
		{
		}

		protected virtual void OnTimelineLeave()
		{
		}

		protected virtual void OnTimelineInterrupt()
		{
		}

		protected virtual void OnOtherTimelineEntered(BscTimeline tl)
		{
			if (Type == tl.Type)
			{
				Interrupted = !ConcurrencySupport || !Concurrency;
				if (Interrupted)
				{
					OnTimelineInterrupt();
				}
			}
		}

		protected virtual void OnOtherTimelineLeft(BscTimeline tl)
		{
		}

		private void OnTimelineEnteredEvent(BscRuntimeEvent e)
		{
			TimelineEnteredEventArgs timelineEnteredEventArgs = (TimelineEnteredEventArgs)e.EventArgs;
			if (timelineEnteredEventArgs.Timeline.ParentTrack == ParentTrack && timelineEnteredEventArgs.Timeline != this)
			{
				OnOtherTimelineEntered(timelineEnteredEventArgs.Timeline);
			}
		}

		private void OnTimelineLeftEvent(BscRuntimeEvent e)
		{
			TimelineLeftEventArgs timelineLeftEventArgs = (TimelineLeftEventArgs)e.EventArgs;
			if (timelineLeftEventArgs.Timeline.ParentTrack == ParentTrack && timelineLeftEventArgs.Timeline != this)
			{
				OnOtherTimelineLeft(timelineLeftEventArgs.Timeline);
			}
		}

		public BscTimelineData Serialize()
		{
			BscTimelineData bscTimelineData = OnSerialize();
			bscTimelineData.Description = Description;
			bscTimelineData.Enabled = Enabled;
			bscTimelineData.FirstFrame = FirstFrame;
			bscTimelineData.NumFrames = NumFrames;
			bscTimelineData.AutoRollback = AutoRollback;
			bscTimelineData.Concurrency = Concurrency;
			return bscTimelineData;
		}

		protected abstract BscTimelineData OnSerialize();
	}
}

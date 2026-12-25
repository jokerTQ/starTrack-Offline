using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Util;
using Game.Common.Curve;
using Game.Core.Extension;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscRotationTimeline : BscTimeline
	{
		public enum ApproachType
		{
			Keyframe,
			Look,
			Pan,
			Sync,
			VisionPath
		}

		public enum CurveOffsetType
		{
			Zero,
			Current,
			Custom
		}

		public enum CurveAngleType
		{
			Zero,
			Current,
			Custom
		}

		public enum AxisType
		{
			None,
			X,
			Y,
			Z
		}

		public abstract class RotationTweener
		{
			protected BscRotationTimeline tl;

			protected Transform tran;

			protected Vector3 curveEvalValue;

			protected Vector3 curveEvalDeltaValue;

			public CurveBase Curve { get; private set; }

			public RotationTweener(BscRotationTimeline tl)
			{
				this.tl = tl;
				tran = BscUtil.TryGetComponent<Transform>(tl.GetAffectedTarget());
				if (!(tran == null))
				{
					if (tl.Parent && tran.parent != null)
					{
						tran = tran.parent.transform;
					}
					Curve = OnCreateCurve();
					if (Curve != null && Curve.NumNodes > 0)
					{
						curveEvalValue = Curve.GetOrderedNode(0, worldPosition: true);
						curveEvalDeltaValue = Vector3.zero;
					}
				}
			}

			public void Tween(float t)
			{
				if (!(tran == null) && (Curve == null || Curve.NumNodes != 0))
				{
					if (Curve != null)
					{
						Vector3 vector = EvalEasedCurveValue(t);
						curveEvalDeltaValue = vector - curveEvalValue;
						curveEvalValue = vector;
					}
					OnTween(t);
				}
			}

			public void Reset()
			{
				OnReset();
				tran = null;
			}

			protected abstract void OnTween(float t);

			protected virtual void OnReset()
			{
			}

			protected virtual CurveBase OnCreateCurve()
			{
				return null;
			}

			protected Vector3 CalcInitialCurveOffset()
			{
				CurveOffsetType curveOffsetType = tl.CurveOffset;
				if (tran == null)
				{
					curveOffsetType = CurveOffsetType.Zero;
				}
				switch (curveOffsetType)
				{
				case CurveOffsetType.Current:
					return tran.position;
				case CurveOffsetType.Custom:
					return tl.CurveOffsetCustom;
				default:
					return Vector3.zero;
				}
			}

			protected Vector3 CalcInitialCurveAngle()
			{
				CurveAngleType curveAngleType = tl.CurveAngle;
				if (tran == null)
				{
					curveAngleType = CurveAngleType.Zero;
				}
				switch (curveAngleType)
				{
				case CurveAngleType.Current:
					return tran.eulerAngles;
				case CurveAngleType.Custom:
					return tl.CurveAngleCustom;
				default:
					return Vector3.zero;
				}
			}

			protected float EvalEasedCurveTime(float t)
			{
				if (Curve != null)
				{
					return Mathf.Clamp01((!Curve.HasConstantSpeed) ? t : tl.Ease.Evaluate(t));
				}
				return 0f;
			}

			protected Vector3 EvalEasedCurveValue(float t)
			{
				return Curve.Eval(EvalEasedCurveTime(t));
			}
		}

		private sealed class KeyframeRotationTweener : RotationTweener
		{
			public KeyframeRotationTweener(BscRotationTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (base.Curve != null)
				{
					tran.localRotation = Quaternion.Euler(curveEvalValue);
				}
			}

			protected override CurveBase OnCreateCurve()
			{
				return CurveFactory.Create(CurveBase.CurveType.Linear, tl.Nodes);
			}
		}

		private sealed class LookRotationTweener : RotationTweener
		{
			public LookRotationTweener(BscRotationTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (tl.TryGetTargetPosition(tl.Target1, out var pos))
				{
					switch (tl.PivotAxis)
					{
					case AxisType.X:
						pos = new Vector3(tran.position.x, pos.y, pos.z);
						break;
					case AxisType.Y:
						pos = new Vector3(pos.x, tran.position.y, pos.z);
						break;
					case AxisType.Z:
						pos = new Vector3(pos.x, pos.y, tran.position.z);
						break;
					}
					tl.CurrLookAtPosition = pos;
					tran.LookAt(tl.CurrLookAtPosition);
				}
			}
		}

		private sealed class PanRotationTweener : RotationTweener
		{
			public PanRotationTweener(BscRotationTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (base.Curve != null)
				{
					tl.CurrLookAtPosition = curveEvalValue;
					tran.LookAt(tl.CurrLookAtPosition);
				}
			}

			protected override CurveBase OnCreateCurve()
			{
				if (!tl.TryGetTargetPosition(tl.Target1, out var pos))
				{
					return null;
				}
				float num = Vector3.Distance(tran.position, pos);
				if (!tl.TryGetTargetPosition(tl.Target2, out var pos2))
				{
					return null;
				}
				float num2 = Vector3.Distance(tran.position, pos2);
				if (num > num2)
				{
					pos = tran.position.LerpByDistance(pos, num2);
				}
				else if (num < num2)
				{
					pos2 = tran.position.LerpByDistance(pos2, num);
				}
				tl.Nodes = new Vector4[2] { pos, pos2 };
				tl.CurveType = CurveBase.CurveType.Linear;
				return CurveFactory.Create(tl.CurveType, tl.Nodes, constantSpeed: true);
			}
		}

		private sealed class SyncRotationTweener : RotationTweener
		{
			public SyncRotationTweener(BscRotationTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (tl.TryGetTargetRotation(tl.Target1, out var rot))
				{
					tran.eulerAngles = rot;
				}
			}
		}

		private sealed class VisionPathRotationTweener : RotationTweener
		{
			public VisionPathRotationTweener(BscRotationTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (base.Curve != null)
				{
					tl.CurrLookAtPosition = curveEvalValue;
					tran.LookAt(tl.CurrLookAtPosition);
				}
			}

			protected override CurveBase OnCreateCurve()
			{
				CurveBase curveBase = CurveFactory.Create(tl.CurveType, tl.Nodes, constantSpeed: true);
				if (curveBase != null)
				{
					curveBase.Offset = CalcInitialCurveOffset();
					curveBase.Angle = CalcInitialCurveAngle();
				}
				return curveBase;
			}
		}

		public override bool AutoRollbackSupport => true;

		public override bool ConcurrencySupport => true;

		public RotationTweener Tweener { get; private set; }

		public ApproachType Approach { get; set; }

		public bool Parent { get; set; }

		public CurveBase.CurveType CurveType { get; set; }

		public CurveOffsetType CurveOffset { get; set; }

		public Vector3 CurveOffsetCustom { get; set; }

		public CurveAngleType CurveAngle { get; set; }

		public Vector3 CurveAngleCustom { get; set; }

		public Vector4[] Nodes { get; set; }

		public AnimationCurve Ease { get; set; }

		public BscTransformTarget Target1 { get; set; }

		public BscTransformTarget Target2 { get; set; }

		public AxisType PivotAxis { get; set; }

		public Vector3 CurrLookAtPosition { get; private set; }

		public BscRotationTimeline(BscRotationTimelineData data = null)
			: base(BscTimelineType.Rotation, data)
		{
			base.AutoRollback = data != null && data.AutoRollback;
			base.Concurrency = data != null && data.Concurrency;
			Tweener = null;
			Approach = ((data != null) ? data.Approach : ApproachType.Keyframe);
			Parent = data != null && data.Parent;
			CurveType = ((!(data != null)) ? CurveBase.CurveType.Spline : data.CurveType);
			CurveOffset = ((!(data != null)) ? CurveOffsetType.Current : data.CurveOffset);
			CurveOffsetCustom = ((!(data != null)) ? Vector3.zero : data.CurveOffsetCustom);
			CurveAngle = ((!(data != null)) ? CurveAngleType.Current : data.CurveAngle);
			CurveAngleCustom = ((!(data != null)) ? Vector3.zero : data.CurveAngleCustom);
			Nodes = ((!(data != null) || data.Nodes == null) ? new Vector4[0] : data.Nodes.ToArray());
			Ease = ((!(data != null) || data.Ease == null) ? SimpleEaseCurve.Linear : BscUtil.CopyAnimationCurve(data.Ease));
			Target1 = ((!(data != null) || data.Target1 == null) ? new BscTransformTarget() : data.Target1.Deserialize());
			Target2 = ((!(data != null) || data.Target2 == null) ? new BscTransformTarget() : data.Target2.Deserialize());
			PivotAxis = ((data != null) ? data.PivotAxis : AxisType.None);
			CurrLookAtPosition = Vector3.zero;
		}

		public RotationTweener CreateTweener()
		{
			switch (Approach)
			{
			case ApproachType.Keyframe:
				return new KeyframeRotationTweener(this);
			case ApproachType.Look:
				return new LookRotationTweener(this);
			case ApproachType.Pan:
				return new PanRotationTweener(this);
			case ApproachType.Sync:
				return new SyncRotationTweener(this);
			case ApproachType.VisionPath:
				return new VisionPathRotationTweener(this);
			default:
				return null;
			}
		}

		public new Transform GetAffectedTarget()
		{
			Transform transform = BscUtil.TryGetComponent<Transform>(base.GetAffectedTarget());
			if (transform == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(Transform).Name, base.ParentTrack.AffectedTargetUid);
			}
			return transform;
		}

		public override IList<IBscSnapshoter> GetRollbackSnapshoters()
		{
			return new IBscSnapshoter[1]
			{
				new BscRotationSnapshoter()
			};
		}

		protected override void OnTimelineReset()
		{
			if (Tweener != null)
			{
				Tweener.Reset();
				Tweener = null;
			}
		}

		protected override void OnTimelineEnter()
		{
			Transform affectedTarget = GetAffectedTarget();
			if (!(affectedTarget == null))
			{
				Tweener = CreateTweener();
			}
		}

		protected override void OnTimelineTick()
		{
			if (Tweener != null)
			{
				Tweener.Tween(base.NormalizedTime);
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscRotationTimelineData bscRotationTimelineData = ScriptableObject.CreateInstance<BscRotationTimelineData>();
			bscRotationTimelineData.Approach = Approach;
			bscRotationTimelineData.Parent = Parent;
			bscRotationTimelineData.CurveType = CurveType;
			bscRotationTimelineData.CurveOffset = CurveOffset;
			bscRotationTimelineData.CurveOffsetCustom = CurveOffsetCustom;
			bscRotationTimelineData.CurveAngle = CurveAngle;
			bscRotationTimelineData.CurveAngleCustom = CurveAngleCustom;
			bscRotationTimelineData.Nodes = Nodes.ToArray();
			bscRotationTimelineData.Ease = BscUtil.CopyAnimationCurve(Ease);
			bscRotationTimelineData.Target1 = Target1.Serialize();
			bscRotationTimelineData.Target2 = Target2.Serialize();
			bscRotationTimelineData.PivotAxis = PivotAxis;
			return bscRotationTimelineData;
		}
	}
}

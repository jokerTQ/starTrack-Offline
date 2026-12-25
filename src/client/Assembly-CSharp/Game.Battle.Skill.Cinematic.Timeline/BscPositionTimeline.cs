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
	public sealed class BscPositionTimeline : BscTimeline
	{
		public enum ApproachType
		{
			Keyframe,
			MovementPath,
			Pan,
			Projectile,
			Sync,
			Vibrate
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

		public abstract class PositionTweener
		{
			protected BscPositionTimeline tl;

			protected Transform tran;

			protected Vector3 curveEvalValue;

			protected Vector3 curveEvalDeltaValue;

			protected Vector3 offsetEvalValue;

			protected Vector3 offsetEvalDeltaValue;

			public CurveBase Curve { get; private set; }

			public PositionTweener(BscPositionTimeline tl)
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
					offsetEvalValue = Vector3.zero;
					offsetEvalDeltaValue = Vector3.zero;
				}
			}

			public void Tween(float t)
			{
				if (!(tran == null) && (Curve == null || Curve.NumNodes != 0))
				{
					Vector3 vector;
					if (Curve != null)
					{
						vector = EvalEasedCurveValue(t);
						curveEvalDeltaValue = vector - curveEvalValue;
						curveEvalValue = vector;
					}
					vector = EvalOffsetValue(t);
					offsetEvalDeltaValue = vector - offsetEvalValue;
					offsetEvalValue = vector;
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

			protected Vector3 EvalOffsetValue(float t)
			{
				float x = tl.OffsetX.Evaluate(t);
				float y = tl.OffsetY.Evaluate(t);
				float z = tl.OffsetZ.Evaluate(t);
				return tl.OffsetAmplitude * new Vector3(x, y, z);
			}
		}

		private sealed class KeyframePositionTweener : PositionTweener
		{
			public KeyframePositionTweener(BscPositionTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (base.Curve != null)
				{
					tran.localPosition = curveEvalValue;
				}
			}

			protected override CurveBase OnCreateCurve()
			{
				return CurveFactory.Create(CurveBase.CurveType.Linear, tl.Nodes);
			}
		}

		private sealed class MovementPathPositionTweener : PositionTweener
		{
			public MovementPathPositionTweener(BscPositionTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (base.Curve != null)
				{
					tran.Translate(curveEvalDeltaValue, Space.World);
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

		private sealed class PanPositionTweener : PositionTweener
		{
			public PanPositionTweener(BscPositionTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (base.Curve != null)
				{
					tran.Translate(curveEvalDeltaValue, Space.World);
				}
			}

			protected override CurveBase OnCreateCurve()
			{
				if (!tl.TryGetTargetPosition(tl.Target1, out var pos))
				{
					return null;
				}
				if (!tl.TryGetTargetPosition(tl.Target2, out var pos2))
				{
					return null;
				}
				pos2 -= pos;
				pos = Vector3.zero;
				tl.Nodes = new Vector4[2] { pos, pos2 };
				tl.CurveType = CurveBase.CurveType.Linear;
				tl.CurveOffset = CurveOffsetType.Current;
				CurveBase curveBase = CurveFactory.Create(tl.CurveType, tl.Nodes, constantSpeed: true);
				if (curveBase != null)
				{
					curveBase.Offset = CalcInitialCurveOffset();
				}
				return curveBase;
			}
		}

		private sealed class ProjectilePositionTweener : PositionTweener
		{
			private Transform _tangent;

			private float _offsetRatio;

			public ProjectilePositionTweener(BscPositionTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (base.Curve != null)
				{
					tran.position = curveEvalValue;
					Vector3 vector = offsetEvalValue * _offsetRatio;
					if (tl.OffsetLocal)
					{
						tran.Translate(vector, Space.Self);
					}
					else
					{
						tran.Translate(_tangent.TransformVector(vector), Space.World);
					}
				}
			}

			protected override void OnReset()
			{
				if (_tangent != null && _tangent.gameObject != null)
				{
					Object.Destroy(_tangent.gameObject);
				}
			}

			protected override CurveBase OnCreateCurve()
			{
				if (!tl.TryGetTargetPosition(tl.Target1, out var pos))
				{
					return null;
				}
				if (!tl.TryGetTargetPosition(tl.Target2, out var pos2))
				{
					return null;
				}
				UpdateOffsetRatio(pos, pos2);
				CreateTangentObject(pos, pos2);
				tl.Nodes = new Vector4[2] { pos, pos2 };
				tl.CurveType = CurveBase.CurveType.Linear;
				return CurveFactory.Create(tl.CurveType, tl.Nodes, constantSpeed: true);
			}

			private void UpdateOffsetRatio(Vector3 posFrom, Vector3 posTo)
			{
				float num = tl.DynamicOffsetRange.y - tl.DynamicOffsetRange.x;
				if (num <= 0f)
				{
					_offsetRatio = 1f;
					return;
				}
				float value = Vector3.Distance(posFrom, posTo);
				value = Mathf.Clamp(value, tl.DynamicOffsetRange.x, tl.DynamicOffsetRange.y);
				float time = (value - tl.DynamicOffsetRange.x) / num;
				_offsetRatio = tl.DynamicOffsetRatio.Evaluate(time);
			}

			private void CreateTangentObject(Vector3 posFrom, Vector3 posTo)
			{
				GameObject gameObject = new GameObject();
				gameObject.hideFlags = HideFlags.HideInHierarchy;
				gameObject.transform.position = posFrom;
				gameObject.transform.LookAt(posTo);
				_tangent = gameObject.transform;
			}
		}

		private sealed class SyncPositionTweener : PositionTweener
		{
			public SyncPositionTweener(BscPositionTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				if (tl.TryGetTargetPosition(tl.Target1, out var pos))
				{
					tran.position = pos;
				}
			}
		}

		private sealed class VibratePositionTweener : PositionTweener
		{
			public VibratePositionTweener(BscPositionTimeline tl)
				: base(tl)
			{
			}

			protected override void OnTween(float t)
			{
				tran.Translate(offsetEvalDeltaValue, tl.OffsetLocal ? Space.Self : Space.World);
			}
		}

		public override bool AutoRollbackSupport => true;

		public override bool ConcurrencySupport => true;

		public PositionTweener Tweener { get; private set; }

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

		public bool OffsetLocal { get; set; }

		public float OffsetAmplitude { get; set; }

		public AnimationCurve OffsetX { get; set; }

		public AnimationCurve OffsetY { get; set; }

		public AnimationCurve OffsetZ { get; set; }

		public Vector2 DynamicOffsetRange { get; set; }

		public AnimationCurve DynamicOffsetRatio { get; set; }

		public BscPositionTimeline(BscPositionTimelineData data = null)
			: base(BscTimelineType.Position, data)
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
			OffsetLocal = !(data != null) || data.OffsetLocal;
			OffsetAmplitude = ((!(data != null)) ? 0f : data.OffsetAmplitude);
			OffsetX = ((!(data != null) || data.OffsetX == null) ? AnimationCurve.Linear(0f, 0f, 1f, 0f) : BscUtil.CopyAnimationCurve(data.OffsetX));
			OffsetY = ((!(data != null) || data.OffsetY == null) ? AnimationCurve.Linear(0f, 0f, 1f, 0f) : BscUtil.CopyAnimationCurve(data.OffsetY));
			OffsetZ = ((!(data != null) || data.OffsetZ == null) ? AnimationCurve.Linear(0f, 0f, 1f, 0f) : BscUtil.CopyAnimationCurve(data.OffsetZ));
			DynamicOffsetRange = ((!(data != null)) ? Vector2.zero : data.DynamicOffsetRange);
			DynamicOffsetRatio = ((!(data != null) || data.DynamicOffsetRatio == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.DynamicOffsetRatio));
		}

		public PositionTweener CreateTweener()
		{
			switch (Approach)
			{
			case ApproachType.Keyframe:
				return new KeyframePositionTweener(this);
			case ApproachType.MovementPath:
				return new MovementPathPositionTweener(this);
			case ApproachType.Pan:
				return new PanPositionTweener(this);
			case ApproachType.Projectile:
				return new ProjectilePositionTweener(this);
			case ApproachType.Sync:
				return new SyncPositionTweener(this);
			case ApproachType.Vibrate:
				return new VibratePositionTweener(this);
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
				new BscPositionSnapshoter()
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
			BscPositionTimelineData bscPositionTimelineData = ScriptableObject.CreateInstance<BscPositionTimelineData>();
			bscPositionTimelineData.Approach = Approach;
			bscPositionTimelineData.Parent = Parent;
			bscPositionTimelineData.CurveType = CurveType;
			bscPositionTimelineData.CurveOffset = CurveOffset;
			bscPositionTimelineData.CurveOffsetCustom = CurveOffsetCustom;
			bscPositionTimelineData.CurveAngle = CurveAngle;
			bscPositionTimelineData.CurveAngleCustom = CurveAngleCustom;
			bscPositionTimelineData.Nodes = Nodes.ToArray();
			bscPositionTimelineData.Ease = BscUtil.CopyAnimationCurve(Ease);
			bscPositionTimelineData.Target1 = Target1.Serialize();
			bscPositionTimelineData.Target2 = Target2.Serialize();
			bscPositionTimelineData.OffsetLocal = OffsetLocal;
			bscPositionTimelineData.OffsetAmplitude = OffsetAmplitude;
			bscPositionTimelineData.OffsetX = BscUtil.CopyAnimationCurve(OffsetX);
			bscPositionTimelineData.OffsetY = BscUtil.CopyAnimationCurve(OffsetY);
			bscPositionTimelineData.OffsetZ = BscUtil.CopyAnimationCurve(OffsetZ);
			bscPositionTimelineData.DynamicOffsetRange = DynamicOffsetRange;
			bscPositionTimelineData.DynamicOffsetRatio = BscUtil.CopyAnimationCurve(DynamicOffsetRatio);
			return bscPositionTimelineData;
		}
	}
}

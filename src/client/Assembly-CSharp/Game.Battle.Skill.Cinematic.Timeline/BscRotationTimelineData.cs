using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Common.Curve;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscRotationTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private BscRotationTimeline.ApproachType _approach;

		[NonEditableField]
		[SerializeField]
		private bool _parent;

		[SerializeField]
		[NonEditableField]
		private CurveBase.CurveType _curveType;

		[NonEditableField]
		[SerializeField]
		private BscRotationTimeline.CurveOffsetType _curveOffset;

		[NonEditableField]
		[SerializeField]
		private Vector3 _curveOffsetCustom;

		[NonEditableField]
		[SerializeField]
		private BscRotationTimeline.CurveAngleType _curveAngle;

		[NonEditableField]
		[SerializeField]
		private Vector3 _curveAngleCustom;

		[NonEditableField]
		[SerializeField]
		private Vector4[] _nodes = new Vector4[0];

		[NonEditableField]
		[SerializeField]
		private AnimationCurve _ease;

		[NonEditableField]
		[SerializeField]
		private BscTransformTargetData _target1;

		[SerializeField]
		[NonEditableField]
		private BscTransformTargetData _target2;

		[NonEditableField]
		[SerializeField]
		private BscRotationTimeline.AxisType _pivotAxis;

		public BscRotationTimeline.ApproachType Approach
		{
			get
			{
				return _approach;
			}
			set
			{
				_approach = value;
			}
		}

		public bool Parent
		{
			get
			{
				return _parent;
			}
			set
			{
				_parent = value;
			}
		}

		public CurveBase.CurveType CurveType
		{
			get
			{
				return _curveType;
			}
			set
			{
				_curveType = value;
			}
		}

		public BscRotationTimeline.CurveOffsetType CurveOffset
		{
			get
			{
				return _curveOffset;
			}
			set
			{
				_curveOffset = value;
			}
		}

		public Vector3 CurveOffsetCustom
		{
			get
			{
				return _curveOffsetCustom;
			}
			set
			{
				_curveOffsetCustom = value;
			}
		}

		public BscRotationTimeline.CurveAngleType CurveAngle
		{
			get
			{
				return _curveAngle;
			}
			set
			{
				_curveAngle = value;
			}
		}

		public Vector3 CurveAngleCustom
		{
			get
			{
				return _curveAngleCustom;
			}
			set
			{
				_curveAngleCustom = value;
			}
		}

		public Vector4[] Nodes
		{
			get
			{
				return _nodes;
			}
			set
			{
				_nodes = value;
			}
		}

		public AnimationCurve Ease
		{
			get
			{
				return _ease;
			}
			set
			{
				_ease = value;
			}
		}

		public BscTransformTargetData Target1
		{
			get
			{
				return _target1;
			}
			set
			{
				_target1 = value;
			}
		}

		public BscTransformTargetData Target2
		{
			get
			{
				return _target2;
			}
			set
			{
				_target2 = value;
			}
		}

		public BscRotationTimeline.AxisType PivotAxis
		{
			get
			{
				return _pivotAxis;
			}
			set
			{
				_pivotAxis = value;
			}
		}

		public override IList<BscTransformTargetData> GetTransformTargets()
		{
			return new BscTransformTargetData[2] { Target1, Target2 };
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscRotationTimeline(this);
		}
	}
}

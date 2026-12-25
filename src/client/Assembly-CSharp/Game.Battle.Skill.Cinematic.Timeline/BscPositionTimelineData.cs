using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Common.Curve;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscPositionTimelineData : BscTimelineData
	{
		[NonEditableField]
		[SerializeField]
		private BscPositionTimeline.ApproachType _approach;

		[NonEditableField]
		[SerializeField]
		private bool _parent;

		[SerializeField]
		[NonEditableField]
		private CurveBase.CurveType _curveType;

		[SerializeField]
		[NonEditableField]
		private BscPositionTimeline.CurveOffsetType _curveOffset;

		[NonEditableField]
		[SerializeField]
		private Vector3 _curveOffsetCustom;

		[NonEditableField]
		[SerializeField]
		private BscPositionTimeline.CurveAngleType _curveAngle;

		[NonEditableField]
		[SerializeField]
		private Vector3 _curveAngleCustom;

		[SerializeField]
		[NonEditableField]
		private Vector4[] _nodes = new Vector4[0];

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _ease;

		[SerializeField]
		[NonEditableField]
		private BscTransformTargetData _target1;

		[NonEditableField]
		[SerializeField]
		private BscTransformTargetData _target2;

		[NonEditableField]
		[SerializeField]
		private bool _offsetLocal;

		[NonEditableField]
		[SerializeField]
		private float _offsetAmplitude;

		[NonEditableField]
		[SerializeField]
		private AnimationCurve _offsetX;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _offsetY;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _offsetZ;

		[NonEditableField]
		[SerializeField]
		private Vector2 _dynamicOffsetRange;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _dynamicOffsetRatio;

		public BscPositionTimeline.ApproachType Approach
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

		public BscPositionTimeline.CurveOffsetType CurveOffset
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

		public BscPositionTimeline.CurveAngleType CurveAngle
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

		public bool OffsetLocal
		{
			get
			{
				return _offsetLocal;
			}
			set
			{
				_offsetLocal = value;
			}
		}

		public float OffsetAmplitude
		{
			get
			{
				return _offsetAmplitude;
			}
			set
			{
				_offsetAmplitude = value;
			}
		}

		public AnimationCurve OffsetX
		{
			get
			{
				return _offsetX;
			}
			set
			{
				_offsetX = value;
			}
		}

		public AnimationCurve OffsetY
		{
			get
			{
				return _offsetY;
			}
			set
			{
				_offsetY = value;
			}
		}

		public AnimationCurve OffsetZ
		{
			get
			{
				return _offsetZ;
			}
			set
			{
				_offsetZ = value;
			}
		}

		public Vector2 DynamicOffsetRange
		{
			get
			{
				return _dynamicOffsetRange;
			}
			set
			{
				_dynamicOffsetRange = value;
			}
		}

		public AnimationCurve DynamicOffsetRatio
		{
			get
			{
				return _dynamicOffsetRatio;
			}
			set
			{
				_dynamicOffsetRatio = value;
			}
		}

		public override IList<BscTransformTargetData> GetTransformTargets()
		{
			return new BscTransformTargetData[2] { Target1, Target2 };
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscPositionTimeline(this);
		}
	}
}

using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscFxTrailTimelineData : BscTimelineData
	{
		[NonEditableField]
		[SerializeField]
		private float _period;

		[SerializeField]
		[NonEditableField]
		private BscTransformTargetData _targetStart;

		[NonEditableField]
		[SerializeField]
		private BscTransformTargetData _targetEnd;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _width;

		[SerializeField]
		[NonEditableField]
		private BscTweenableColor[] _colors = new BscTweenableColor[0];

		public float Period
		{
			get
			{
				return _period;
			}
			set
			{
				_period = value;
			}
		}

		public BscTransformTargetData TargetStart
		{
			get
			{
				return _targetStart;
			}
			set
			{
				_targetStart = value;
			}
		}

		public BscTransformTargetData TargetEnd
		{
			get
			{
				return _targetEnd;
			}
			set
			{
				_targetEnd = value;
			}
		}

		public AnimationCurve Width
		{
			get
			{
				return _width;
			}
			set
			{
				_width = value;
			}
		}

		public BscTweenableColor[] Colors
		{
			get
			{
				return _colors;
			}
			set
			{
				_colors = value;
			}
		}

		public override IList<BscTransformTargetData> GetTransformTargets()
		{
			return new BscTransformTargetData[2] { TargetStart, TargetEnd };
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscFxTrailTimeline(this);
		}
	}
}

using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscFxProjectorTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private BscTransformTargetData _targetFrom;

		[NonEditableField]
		[SerializeField]
		private BscTransformTargetData _targetTo;

		public BscTransformTargetData TargetFrom
		{
			get
			{
				return _targetFrom;
			}
			set
			{
				_targetFrom = value;
			}
		}

		public BscTransformTargetData TargetTo
		{
			get
			{
				return _targetTo;
			}
			set
			{
				_targetTo = value;
			}
		}

		public override IList<BscTransformTargetData> GetTransformTargets()
		{
			return new BscTransformTargetData[2] { TargetFrom, TargetTo };
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscFxProjectorTimeline(this);
		}
	}
}

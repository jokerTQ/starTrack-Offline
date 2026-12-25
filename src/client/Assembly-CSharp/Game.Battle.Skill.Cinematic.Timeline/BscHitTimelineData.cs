using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscHitTimelineData : BscTimelineData
	{
		[NonEditableField]
		[SerializeField]
		private BscTransformTargetData _targetHitter;

		[SerializeField]
		[NonEditableField]
		private BscTransformTargetData _targetHittee;

		[SerializeField]
		[NonEditableField]
		private Vector3 _hitterColliderSize;

		[SerializeField]
		[NonEditableField]
		private Vector3 _hitteeColliderSize;

		public BscTransformTargetData TargetHitter
		{
			get
			{
				return _targetHitter;
			}
			set
			{
				_targetHitter = value;
			}
		}

		public BscTransformTargetData TargetHittee
		{
			get
			{
				return _targetHittee;
			}
			set
			{
				_targetHittee = value;
			}
		}

		public Vector3 HitterColliderSize
		{
			get
			{
				return _hitterColliderSize;
			}
			set
			{
				_hitterColliderSize = value;
			}
		}

		public Vector3 HitteeColliderSize
		{
			get
			{
				return _hitteeColliderSize;
			}
			set
			{
				_hitteeColliderSize = value;
			}
		}

		public override IList<BscTransformTargetData> GetTransformTargets()
		{
			return new BscTransformTargetData[2] { TargetHitter, TargetHittee };
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscHitTimeline(this);
		}
	}
}

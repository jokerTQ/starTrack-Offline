using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscScalingTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private bool _parent;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _x;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _y;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _z;

		[NonEditableField]
		[SerializeField]
		private AnimationCurve _ease;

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

		public AnimationCurve X
		{
			get
			{
				return _x;
			}
			set
			{
				_x = value;
			}
		}

		public AnimationCurve Y
		{
			get
			{
				return _y;
			}
			set
			{
				_y = value;
			}
		}

		public AnimationCurve Z
		{
			get
			{
				return _z;
			}
			set
			{
				_z = value;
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

		protected override BscTimeline OnDeserialize()
		{
			return new BscScalingTimeline(this);
		}
	}
}

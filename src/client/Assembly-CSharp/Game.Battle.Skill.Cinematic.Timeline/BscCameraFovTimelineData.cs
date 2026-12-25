using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscCameraFovTimelineData : BscTimelineData
	{
		[NonEditableField]
		[SerializeField]
		private AnimationCurve _fov;

		public AnimationCurve Fov
		{
			get
			{
				return _fov;
			}
			set
			{
				_fov = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscCameraFovTimeline(this);
		}
	}
}

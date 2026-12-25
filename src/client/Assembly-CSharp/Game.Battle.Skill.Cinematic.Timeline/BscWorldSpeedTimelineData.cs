using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscWorldSpeedTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private AnimationCurve _timeScale;

		public AnimationCurve TimeScale
		{
			get
			{
				return _timeScale;
			}
			set
			{
				_timeScale = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscWorldSpeedTimeline(this);
		}
	}
}

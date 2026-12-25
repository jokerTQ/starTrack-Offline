using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscFxTimelineData : BscTimelineData
	{
		[NonEditableField]
		[SerializeField]
		private int _emissionStartFrame;

		[SerializeField]
		[NonEditableField]
		private int _emissionEndFrame;

		public int EmissionStartFrame
		{
			get
			{
				return _emissionStartFrame;
			}
			set
			{
				_emissionStartFrame = value;
			}
		}

		public int EmissionEndFrame
		{
			get
			{
				return _emissionEndFrame;
			}
			set
			{
				_emissionEndFrame = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscFxTimeline(this);
		}
	}
}

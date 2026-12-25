using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscFxMaskTimelineData : BscTimelineData
	{
		[NonEditableField]
		[SerializeField]
		private BscTweenableColor[] _colors = new BscTweenableColor[0];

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

		protected override BscTimeline OnDeserialize()
		{
			return new BscFxMaskTimeline(this);
		}
	}
}

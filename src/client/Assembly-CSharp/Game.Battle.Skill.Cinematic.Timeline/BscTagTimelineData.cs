using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscTagTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private BscTagKind _tag;

		public BscTagKind Tag
		{
			get
			{
				return _tag;
			}
			set
			{
				_tag = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscTagTimeline(this);
		}
	}
}

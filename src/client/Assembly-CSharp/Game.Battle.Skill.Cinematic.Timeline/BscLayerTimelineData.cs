using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscLayerTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private int _layer;

		public int Layer
		{
			get
			{
				return _layer;
			}
			set
			{
				_layer = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscLayerTimeline(this);
		}
	}
}

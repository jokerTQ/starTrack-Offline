using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscCameraCullingMaskTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private int _cullingMask;

		public int CullingMask
		{
			get
			{
				return _cullingMask;
			}
			set
			{
				_cullingMask = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscCameraCullingMaskTimeline(this);
		}
	}
}

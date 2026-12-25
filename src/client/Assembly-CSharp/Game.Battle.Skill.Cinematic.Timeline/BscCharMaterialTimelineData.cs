using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscCharMaterialTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private BscCharMaterialTimeline.PartMaterial[] _partMaterials = new BscCharMaterialTimeline.PartMaterial[0];

		public BscCharMaterialTimeline.PartMaterial[] PartMaterials
		{
			get
			{
				return _partMaterials;
			}
			set
			{
				_partMaterials = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscCharMaterialTimeline(this);
		}
	}
}

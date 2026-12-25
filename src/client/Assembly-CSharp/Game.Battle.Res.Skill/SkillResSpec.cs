using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Battle.Res.Skill
{
	public class SkillResSpec : ResSpecBase
	{
		private string _skillName;

		private float _interval;

		public override string SpecName => "SKILL:" + _skillName;

		public override int Type => 20;

		public SkillResSpec(string skillName, float interval)
		{
			_skillName = skillName;
			_interval = interval;
		}

		public override string GetUid()
		{
			return _skillName;
		}

		public float GetInterval()
		{
			return _interval;
		}

		public override IList<AssetUri> GetUris()
		{
			return null;
		}

		public override ResBuilderBase GetBuilder()
		{
			return null;
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.None;
		}
	}
}

using System;
using Game.Core.Util;
using Game.Design;

namespace Game.Battle.Skill
{
	[Serializable]
	public class SkillTargetInfo
	{
		public static readonly SkillTargetInfo MoveInfo = new SkillTargetInfo();

		public EnArea Area { get; private set; }

		public EnShape Shape
		{
			get
			{
				int area = (int)Area;
				if (area <= 8)
				{
					return EnShape.Circle;
				}
				if (area <= 16)
				{
					return EnShape.Rectangle;
				}
				return EnShape.Circle;
			}
		}

		public bool SelectMap { get; private set; }

		public SkillTarget Select { get; private set; }

		public SkillTarget Cast { get; private set; }

		public bool CastEnemy => BitwiseFlagHelper.HasFlag((int)Cast, 64);

		public SkillTargetInfo(R_DesignSkillTargetRow data)
		{
			Area = data.Area;
			SelectMap = data.SelectMap;
			Select = data.SelectTarget;
			Cast = data.CastTarget;
		}

		private SkillTargetInfo()
		{
			Area = EnArea.Circle0;
			SelectMap = true;
			Select = SkillTarget.Map;
			Cast = SkillTarget.Self;
		}

		public bool HasSelectTarget(SkillTarget target)
		{
			if (target == SkillTarget.Map)
			{
				return SelectMap;
			}
			return BitwiseFlagHelper.HasFlag((int)Select, (int)target);
		}

		public bool HasCastTarget(SkillTarget target)
		{
			if (target == SkillTarget.Map)
			{
				return false;
			}
			return BitwiseFlagHelper.HasFlag((int)Cast, (int)target);
		}
	}
}

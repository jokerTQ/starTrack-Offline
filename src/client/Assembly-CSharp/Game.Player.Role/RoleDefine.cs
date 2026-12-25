using System.Collections.Generic;

namespace Game.Player.Role
{
	public static class RoleDefine
	{
		public const int ROLE_MAX_CAPACITY = 300;

		public const int EXPAND_NUMBER = 5;

		public const int EXPAND_COST_CASH = 70;

		public const int MAX_TEAM_NUMBER = 5;

		public const int TRAINING_CONSUMED_ROLES_MIN = 1;

		public const int TRAINING_CONSUMED_ROLES_MAX = 5;

		public const int LUCK_CAP = 100;

		public const int EQUIPMENT_LV_CAP = 9;

		public const int NULL_PREVIEW = -1;

		public const int FOOD_ROLE_ID_MAX = 100;

		public const int PHYISCAL_ATTR_MATERIAL = 21;

		public const int MAGIC_ATTR_MATERIAL = 31;

		public const int LEGEND_PHYISCAL_ATTR_MATERIAL = 85001;

		public const int LEGEND_MAGIC_ATTR_MATERIAL = 85002;

		public const int ROLE_RETURN_COST_ID = 40000;

		public const int ROLE_RARITY_UR_MAX_LV = 40;

		public const int ROLE_RARITY_LE_MAX_LV = 50;

		public const int ROLE_RARITY_EIGHT_MAX_LV = 50;

		public const int SUPER_SPECIAL_ADVANCE_LV = 7;

		public const int SUPER_SPECIAL_ADVANCE_NEED_raity = 6;

		public const int SUPER_SPECIAL_ADVANCE_NEED_COUNT = 2;

		public static readonly Dictionary<RoleAttribute, float> ATTRIBUTE_DEFAULT = new Dictionary<RoleAttribute, float>(44, RoleAttributeComparer.CommInst)
		{
			{
				RoleAttribute.Hp,
				0f
			},
			{
				RoleAttribute.MaxHp,
				0f
			},
			{
				RoleAttribute.Ep,
				0f
			},
			{
				RoleAttribute.MaxEp,
				0f
			},
			{
				RoleAttribute.Cp,
				0f
			},
			{
				RoleAttribute.Str,
				0f
			},
			{
				RoleAttribute.Def,
				0f
			},
			{
				RoleAttribute.Ats,
				0f
			},
			{
				RoleAttribute.Adf,
				0f
			},
			{
				RoleAttribute.Spd,
				0f
			},
			{
				RoleAttribute.Mov,
				0f
			},
			{
				RoleAttribute.Dex,
				0f
			},
			{
				RoleAttribute.Agl,
				0f
			},
			{
				RoleAttribute.Rng,
				0f
			},
			{
				RoleAttribute.Hit,
				0f
			},
			{
				RoleAttribute.HitExtraRate,
				0f
			},
			{
				RoleAttribute.Miss,
				0f
			},
			{
				RoleAttribute.MissExtraRate,
				0f
			},
			{
				RoleAttribute.CriticalExtra,
				0f
			},
			{
				RoleAttribute.CriticalExtraRate,
				0f
			},
			{
				RoleAttribute.ExpExtra,
				0f
			},
			{
				RoleAttribute.ExpExtraRate,
				0f
			},
			{
				RoleAttribute.TotalDamageRate,
				100f
			},
			{
				RoleAttribute.TotalDamagePoint,
				0f
			},
			{
				RoleAttribute.FinalAtkReduceRate,
				0f
			},
			{
				RoleAttribute.FinalAtkReducePoint,
				0f
			},
			{
				RoleAttribute.Friendship,
				0f
			},
			{
				RoleAttribute.Luck,
				0f
			},
			{
				RoleAttribute.EarthEpCostRate,
				100f
			},
			{
				RoleAttribute.WaterEpCostRate,
				100f
			},
			{
				RoleAttribute.FireEpCostRate,
				100f
			},
			{
				RoleAttribute.WindEpCostRate,
				100f
			},
			{
				RoleAttribute.TimeEpCostRate,
				100f
			},
			{
				RoleAttribute.SpaceEpCostRate,
				100f
			},
			{
				RoleAttribute.MirageEpCostRate,
				100f
			},
			{
				RoleAttribute.CpCostRate,
				100f
			},
			{
				RoleAttribute.CpCostPoint,
				0f
			},
			{
				RoleAttribute.EarthAdd,
				0f
			},
			{
				RoleAttribute.WaterAdd,
				0f
			},
			{
				RoleAttribute.FireAdd,
				0f
			},
			{
				RoleAttribute.WindAdd,
				0f
			},
			{
				RoleAttribute.TimeAdd,
				0f
			},
			{
				RoleAttribute.SpaceAdd,
				0f
			},
			{
				RoleAttribute.MirageAdd,
				0f
			}
		};

		public static readonly Dictionary<RoleAttribute, int> ATTRIBUTE_MIN = new Dictionary<RoleAttribute, int>(10, RoleAttributeComparer.CommInst)
		{
			{
				RoleAttribute.Spd,
				1
			},
			{
				RoleAttribute.MaxHp,
				1
			},
			{
				RoleAttribute.Hit,
				-1000
			},
			{
				RoleAttribute.HitExtraRate,
				-1000
			},
			{
				RoleAttribute.Miss,
				-1000
			},
			{
				RoleAttribute.MissExtraRate,
				-1000
			},
			{
				RoleAttribute.ExpExtra,
				-1000
			},
			{
				RoleAttribute.CpCostPoint,
				-1000
			},
			{
				RoleAttribute.FinalAtkReduceRate,
				-1000
			},
			{
				RoleAttribute.FinalAtkReducePoint,
				-1000
			}
		};
	}
}

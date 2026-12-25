using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Core.Util;
using Game.Design;
using Game.Player.Role;

namespace Game.Battle
{
	public static class SkillTargetUtil
	{
		public static List<BattleUnit> GetSkillTargets(BattleUnit unit, TeamCtrl teamCtrl, SkillTarget target)
		{
			List<BattleUnit> list = new List<BattleUnit>();
			if (HasFlag(target, SkillTarget.Self) && teamCtrl.FindUnitTeam(unit) != EnTeam.Death)
			{
				list.Add(unit);
			}
			if (HasFlag(target, SkillTarget.SelfDeath) && teamCtrl.FindUnitTeam(unit) == EnTeam.Death)
			{
				list.Add(unit);
			}
			if (HasFlag(target, SkillTarget.SelfTeam))
			{
				List<BattleUnit> teamUnits = teamCtrl.GetTeamUnits(unit.GameTeam);
				teamUnits.Remove(unit);
				for (int i = 0; i < teamUnits.Count; i++)
				{
					BattleUnit item = teamUnits[i];
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			if (HasFlag(target, SkillTarget.SelfTeamDeaths))
			{
				List<BattleUnit> teamUnits2 = teamCtrl.GetTeamUnits(EnTeam.Death);
				for (int j = 0; j < teamUnits2.Count; j++)
				{
					BattleUnit item2 = teamUnits2[j];
					if (!list.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			if (HasFlag(target, SkillTarget.EnemyTeam))
			{
				EnTeam contraryTeam = GetContraryTeam(unit.GameTeam);
				List<BattleUnit> teamUnits3 = teamCtrl.GetTeamUnits(contraryTeam);
				for (int k = 0; k < teamUnits3.Count; k++)
				{
					BattleUnit item3 = teamUnits3[k];
					if (!list.Contains(item3))
					{
						list.Add(item3);
					}
				}
			}
			return list;
		}

		public static List<BattleUnit> GetSkillTargets(BattleUnit unit, List<BattleUnit> targetUnits, SkillTarget target)
		{
			List<BattleUnit> list = new List<BattleUnit>();
			BattleUnit battleUnit = null;
			for (int i = 0; i < targetUnits.Count; i++)
			{
				battleUnit = targetUnits[i];
				if (IsPossibleTarget(unit, battleUnit, target))
				{
					list.Add(battleUnit);
				}
			}
			return list;
		}

		public static bool HasFlag(SkillTarget target, SkillTarget flag)
		{
			return BitwiseFlagHelper.HasFlag((int)target, (int)flag);
		}

		private static bool IsSelf(BattleUnit unit, BattleUnit targetUnit)
		{
			return unit.Property.UId == targetUnit.Property.UId;
		}

		private static bool IsPossibleTarget(BattleUnit unit, BattleUnit targetUnit, SkillTarget target)
		{
			if (!targetUnit.Property.IsAppear)
			{
				return false;
			}
			if (IsSelf(unit, targetUnit))
			{
				if (HasFlag(target, SkillTarget.Self) && !targetUnit.IsDeath)
				{
					return true;
				}
				if (HasFlag(target, SkillTarget.SelfDeath) && targetUnit.IsDeath)
				{
					return true;
				}
				return false;
			}
			switch ((!unit.HasStatusFlag(RoleStatusFlag.Chaos)) ? RTDesignUtil.FactionRelationForm.GetRelation(unit.GameTeam, targetUnit.GameTeam) : FactionRelation.Opponent)
			{
			case FactionRelation.Opponent:
				if (HasFlag(target, SkillTarget.EnemyTeam) && !targetUnit.IsDeath)
				{
					return true;
				}
				return false;
			case FactionRelation.Friendly:
				if (HasFlag(target, SkillTarget.SelfTeam) && !targetUnit.IsDeath)
				{
					return true;
				}
				if (HasFlag(target, SkillTarget.SelfTeamDeaths) && targetUnit.IsDeath)
				{
					return true;
				}
				return false;
			default:
				return false;
			}
		}

		private static EnTeam GetContraryTeam(EnTeam team)
		{
			if (team == EnTeam.Player)
			{
				return EnTeam.Enemy;
			}
			return EnTeam.Player;
		}
	}
}

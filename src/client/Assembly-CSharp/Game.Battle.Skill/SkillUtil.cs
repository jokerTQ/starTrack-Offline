using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Role.Doll;
using Game.Common;
using Game.Core.Util;
using UnityEngine;

namespace Game.Battle.Skill
{
	public static class SkillUtil
	{
		private class PositiveXAxisComparer : OpponentComparer
		{
			protected override int OnCompare(BattleUnit opponent1, BattleUnit opponent2)
			{
				if (opponent1.Deployment.Center.x < opponent2.Deployment.Center.x)
				{
					return -1;
				}
				if (opponent1.Deployment.Center.x > opponent2.Deployment.Center.x)
				{
					return 1;
				}
				return CompareByDeploymentCenter(opponent1, opponent2);
			}
		}

		private class NegativeXAxisComparer : OpponentComparer
		{
			protected override int OnCompare(BattleUnit opponent1, BattleUnit opponent2)
			{
				if (opponent1.Deployment.Center.x > opponent2.Deployment.Center.x)
				{
					return -1;
				}
				if (opponent1.Deployment.Center.x < opponent2.Deployment.Center.x)
				{
					return 1;
				}
				return CompareByDeploymentCenter(opponent1, opponent2);
			}
		}

		private class PositiveYAxisComparer : OpponentComparer
		{
			protected override int OnCompare(BattleUnit opponent1, BattleUnit opponent2)
			{
				if (opponent1.Deployment.Center.y < opponent2.Deployment.Center.y)
				{
					return -1;
				}
				if (opponent1.Deployment.Center.y > opponent2.Deployment.Center.y)
				{
					return 1;
				}
				return CompareByDeploymentCenter(opponent1, opponent2);
			}
		}

		private class NegativeYAxisComparer : OpponentComparer
		{
			protected override int OnCompare(BattleUnit opponent1, BattleUnit opponent2)
			{
				if (opponent1.Deployment.Center.y > opponent2.Deployment.Center.y)
				{
					return -1;
				}
				if (opponent1.Deployment.Center.y < opponent2.Deployment.Center.y)
				{
					return 1;
				}
				return CompareByDeploymentCenter(opponent1, opponent2);
			}
		}

		private class FromCasterToTargetComparer : OpponentComparer
		{
			protected override int OnCompare(BattleUnit opponent1, BattleUnit opponent2)
			{
				float num = Point.Distance(opponent1.Deployment.Center, base.Caster.Deployment.Center);
				float num2 = Point.Distance(opponent2.Deployment.Center, base.Caster.Deployment.Center);
				float num3 = Point.Distance(opponent1.Deployment.Center, base.Target);
				float num4 = Point.Distance(opponent2.Deployment.Center, base.Target);
				if (num3 > num && num4 > num2)
				{
					if (num3 > num4)
					{
						return -1;
					}
					if (num3 < num4)
					{
						return 1;
					}
					return CompareByDeploymentCenter(opponent1, opponent2);
				}
				if (num3 < num && num4 < num2)
				{
					if (num < num2)
					{
						return -1;
					}
					if (num > num2)
					{
						return 1;
					}
					return CompareByDeploymentCenter(opponent1, opponent2);
				}
				if (num3 > num && num4 < num2)
				{
					return -1;
				}
				if (num3 < num && num4 > num2)
				{
					return 1;
				}
				return CompareByDeploymentCenter(opponent1, opponent2);
			}
		}

		private class FromTargetToOpponentComparer : OpponentComparer
		{
			protected override int OnCompare(BattleUnit opponent1, BattleUnit opponent2)
			{
				float num = Point.Distance(opponent1.Deployment.Center, base.Target);
				float num2 = Point.Distance(opponent2.Deployment.Center, base.Target);
				if (num < num2)
				{
					return -1;
				}
				if (num > num2)
				{
					return 1;
				}
				return CompareByDeploymentCenter(opponent1, opponent2);
			}
		}

		private abstract class OpponentComparer : IComparer<BattleUnit>
		{
			public BattleUnit Caster { get; set; }

			public Point Target { get; set; }

			public bool Inverse { get; set; }

			public int Compare(BattleUnit opponent1, BattleUnit opponent2)
			{
				int num = OnCompare(opponent1, opponent2);
				if (Inverse && num != 0)
				{
					num *= -1;
				}
				return num;
			}

			protected int CompareByDeploymentCenter(BattleUnit opponent1, BattleUnit opponent2)
			{
				return opponent1.Deployment.Center.ToString().CompareTo(opponent2.Deployment.Center.ToString());
			}

			protected abstract int OnCompare(BattleUnit opponent1, BattleUnit opponent2);
		}

		private const float _DAMAGE_BIAS_PROPORTION = 0.05f;

		public static Dictionary<BattleDoll, List<DamageArgs>> NormalizeDamages(AttackData data, int numHits)
		{
			Dictionary<BattleDoll, List<DamageArgs>> dictionary = new Dictionary<BattleDoll, List<DamageArgs>>();
			for (int i = 0; i < data.Damages.Count; i++)
			{
				DamageArgs damageArgs = data.Damages[i];
				dictionary[damageArgs.Defender.Doll] = SplitDamages(damageArgs, numHits);
			}
			return dictionary;
		}

		public static Vector3 NormalizeSkillAimpoint(AttackData data)
		{
			SkillTargetInfo targetInfo = data.Skill.TargetInfo;
			if (targetInfo.Area == EnArea.FullMap)
			{
				return NormalizeFullMapAimpoint(data);
			}
			if (targetInfo.Shape == EnShape.Rectangle)
			{
				return NormalizeRectangleAimpoint(data);
			}
			return data.Aimpoint;
		}

		public static List<BattleUnit> NormalizeSkillAttackOrder(AttackData data)
		{
			List<BattleUnit> list = new List<BattleUnit>();
			for (int i = 0; i < data.Damages.Count; i++)
			{
				list.Add(data.Damages[i].Defender);
			}
			OpponentComparer opponentComparer = CreateOpponentComparer(data.Skill);
			if (opponentComparer != null)
			{
				opponentComparer.Caster = data.Attacker;
				opponentComparer.Target = data.Target;
				opponentComparer.Inverse = data.Skill.KnockbackInfo.Order == KnockbackOrder.Inverse;
				list.Sort(opponentComparer);
			}
			return list;
		}

		private static List<DamageArgs> SplitDamages(DamageArgs dmg, int count)
		{
			List<DamageArgs> list = new List<DamageArgs>();
			for (int i = 0; i < count; i++)
			{
				DamageArgs damageArgs = new DamageArgs(dmg.Defender, dmg.Info);
				damageArgs.IsDamage = dmg.IsDamage;
				list.Add(damageArgs);
			}
			if (dmg.IsHit)
			{
				if (dmg.HasHP)
				{
					List<int> list2 = SplitDamageValues(dmg.HP, count);
					for (int j = 0; j < list2.Count; j++)
					{
						list[j].HP = list2[j];
					}
				}
				if (dmg.HasEP)
				{
					List<int> list3 = SplitDamageValues(dmg.EP, count);
					for (int k = 0; k < list3.Count; k++)
					{
						list[k].EP = list3[k];
					}
				}
				if (dmg.HasCP)
				{
					List<int> list4 = SplitDamageValues(dmg.CP, count);
					for (int l = 0; l < list4.Count; l++)
					{
						list[l].CP = list4[l];
					}
				}
			}
			return list;
		}

		private static List<int> SplitDamageValues(int value, int count)
		{
			List<int> list = new List<int>();
			float min = 0.95f;
			float max = 1.05f;
			for (int num = count; num > 0; num--)
			{
				int num2 = ((num <= 1) ? value : ((int)(Random.Range(min, max) * (float)(value / num))));
				value -= num2;
				list.Add(num2);
			}
			return list;
		}

		private static Vector3 NormalizeFullMapAimpoint(AttackData data)
		{
			return Vector3.zero;
		}

		private static Vector3 NormalizeRectangleAimpoint(AttackData data)
		{
			List<Vector3> list = new List<Vector3>();
			list.Add(data.Attacker.DollPos);
			List<Vector3> list2 = list;
			for (int i = 0; i < data.Damages.Count; i++)
			{
				list2.Add(data.Damages[i].Defender.DollPos);
			}
			if (list2.Count == 1)
			{
				list2.Add(data.Aimpoint);
			}
			Vector3 massCenter = Vector3Util.GetMassCenter(list2);
			Vector3 vector = data.Aimpoint - data.Attacker.DollPos;
			massCenter -= data.Attacker.DollPos;
			massCenter = Vector3.Project(massCenter, vector.normalized);
			return massCenter + data.Attacker.DollPos;
		}

		private static OpponentComparer CreateOpponentComparer(SkillInfo info)
		{
			switch (info.KnockbackInfo.Direction)
			{
			case KnockbackDirection.PositiveXAxis:
				return new PositiveXAxisComparer();
			case KnockbackDirection.NegativeXAxis:
				return new NegativeXAxisComparer();
			case KnockbackDirection.PositiveYAxis:
				return new PositiveYAxisComparer();
			case KnockbackDirection.NegativeYAxis:
				return new NegativeYAxisComparer();
			case KnockbackDirection.FromCasterToTarget:
				return new FromCasterToTargetComparer();
			case KnockbackDirection.FromTargetToOpponent:
				return new FromTargetToOpponentComparer();
			default:
				return null;
			}
		}
	}
}

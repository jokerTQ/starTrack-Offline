#define LOG_DEBUG
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Common;
using Game.Player.Battle;
using TitanUtil;
using UnityEngine;

namespace Game.Battle
{
	public class AttackData
	{
		public static readonly AttackData Empty = new AttackData(value: false);

		public bool CanHit { get; private set; }

		public List<Vector3> Paths { get; private set; }

		public Point FinalPoint { get; private set; }

		public BattleUnit Attacker { get; set; }

		public SkillInfo Skill { get; set; }

		public bool IsMapCenter { get; set; }

		public bool IsItem { get; set; }

		public Point Target { get; set; }

		public Vector3 Aimpoint { get; set; }

		public List<BattleUnit> Defenders { get; set; }

		public List<DamageArgs> Damages { get; private set; }

		public Dictionary<BattleUnit, List<StatusData>> UpdateStatus { get; private set; }

		public RoleDataUpdate RoleCostUpdateData { get; set; }

		public RoleDataUpdate RoleUpdateData { get; set; }

		public int ChallengeScore { get; set; }

		public AttackData(bool value)
		{
			CanHit = value;
			Paths = new List<Vector3>();
			FinalPoint = new Point();
			Damages = new List<DamageArgs>();
			UpdateStatus = new Dictionary<BattleUnit, List<StatusData>>();
		}

		public AttackData(bool value, List<Vector3> paths, Point finalPoint)
		{
			CanHit = value;
			Paths = paths;
			FinalPoint = finalPoint;
			Damages = new List<DamageArgs>();
			UpdateStatus = new Dictionary<BattleUnit, List<StatusData>>();
		}

		~AttackData()
		{
			Skill = null;
			UpdateStatus = null;
			Defenders = null;
			Damages = null;
			Paths = null;
			RoleCostUpdateData = null;
			RoleUpdateData = null;
		}

		public void AddDamages(DamageArgs args)
		{
			args.IsDamage = Skill.IsInjured;
			Damages.Add(args);
		}

		public void AddUpdateStatus(BattleUnit unit, List<StatusData> status)
		{
			if (unit != null && status != null)
			{
				UpdateStatus.Add(unit, status);
			}
		}

		public override string ToString()
		{
			return $"[AttackData:\nCanHit = {CanHit}\nPaths={Paths.ToString()}\nFinalPoint={FinalPoint}\nAttacker={Attacker}\nSkill={Skill}\nAimpoint={Aimpoint}\nDefenders={Defenders}\nDamages={Damages}\nRoleUpdateData={RoleUpdateData}]";
		}

		private void LogDamage(int order, BattleUnit unit, AttackeeInfo info)
		{
			if (unit == null)
			{
				Log.Error("({0}) Defender: is null !", unit.Property.Order);
				return;
			}
			string text = string.Empty;
			if (info.isCritical)
			{
				text = "!!!";
			}
			Log.Debug("({0}) Defender: {1}, IsHit: {2}, Damage: {3}{4}", unit.Property.Order, unit.Name, info.isHit, info.diffHp, text);
		}
	}
}

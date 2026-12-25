using System;
using Game.Battle;
using Game.Battle.Role;
using Game.Battle.Skill;
using UnityEngine;

namespace Game.Common.Role.Doll
{
	public class SpellArgs : DollBehaviourArgs
	{
		public Action OnPlayEnd;

		public BattleUnit Unit => Data.Attacker;

		public Vector3 Aimpoint => Data.Aimpoint;

		public SkillInfo Skill => Data.Skill;

		public AttackData Data { get; set; }
	}
}

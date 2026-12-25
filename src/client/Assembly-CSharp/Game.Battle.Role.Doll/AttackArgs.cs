using System;
using System.Collections.Generic;
using Game.Battle.Skill;
using Game.Battle.Skill.Cinematic;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Track;
using Game.Common.Role.Doll;
using UnityEngine;

namespace Game.Battle.Role.Doll
{
	public class AttackArgs : DollBehaviourArgs
	{
		public BscDirector Director;

		public Action OnPlayEnd;

		public UnityEngine.Object BscCaster { get; private set; }

		public GameObject BscCasterCutIn { get; private set; }

		public List<UnityEngine.Object> BscOpponents { get; private set; }

		public Dictionary<BattleDoll, DamageArgs> DollDamageTable { get; private set; }

		public AttackData Data { get; private set; }

		public bool NeedCamera => Director.SkillData.CountTimelines<BscCameraTrackData, BscPositionTimelineData>() != 0;

		public float Distance
		{
			get
			{
				Vector3 b = SkillUtil.NormalizeSkillAimpoint(Data);
				return Vector3.Distance(Data.Attacker.DollPos, b);
			}
		}

		public DamageArgs GetDamageArgs(BattleDoll doll)
		{
			DamageArgs value = null;
			if (DollDamageTable.TryGetValue(doll, out value))
			{
				return value;
			}
			return null;
		}

		public void AddData(AttackData data)
		{
			Data = data;
			BscCaster = data.Attacker.Doll;
			BscCasterCutIn = data.Attacker.BscCutIn;
			BscOpponents = new List<UnityEngine.Object>();
			List<BattleUnit> list = SkillUtil.NormalizeSkillAttackOrder(data);
			for (int i = 0; i < list.Count; i++)
			{
				BscOpponents.Add(list[i].Doll);
			}
			DollDamageTable = new Dictionary<BattleDoll, DamageArgs>();
			for (int j = 0; j < data.Damages.Count; j++)
			{
				DollDamageTable.Add(data.Damages[j].Defender.Doll, data.Damages[j]);
			}
		}
	}
}

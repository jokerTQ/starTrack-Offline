using System;
using System.Collections.Generic;
using Game.Battle.Skill;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Level;
using Game.Player.Orbment;
using Game.Player.Role;

namespace Game.Battle.Role
{
	public class BattleRoleProperty : IDisposable
	{
		private class DummyLevel : Level
		{
			public new int Lv
			{
				get
				{
					return lv;
				}
				set
				{
					lv = value;
				}
			}
		}

		private Level _level;

		public int Order { get; private set; }

		public string UId => (Data != null) ? Data.uid : string.Empty;

		internal RoleData Data { get; private set; }

		public Level Level
		{
			get
			{
				if (_level == null)
				{
					if (SingletonBase<PlayerLevel>.Instance.HasLevel(Data.uid))
					{
						_level = SingletonBase<PlayerLevel>.Instance.GetLevel(Data.uid);
					}
					else
					{
						DummyLevel dummyLevel = new DummyLevel();
						dummyLevel.Lv = Data.level;
						_level = dummyLevel;
					}
				}
				return _level;
			}
		}

		public string MasterQuartzIcon
		{
			get
			{
				Quartz masterQuartz = Data.GetMasterQuartz();
				if (masterQuartz != null && masterQuartz.HasIcon())
				{
					return RTDesignUtil.SpriteForm.GetRow(masterQuartz.Icon).Sprite;
				}
				return "null";
			}
		}

		public string Name => (Data != null) ? Data.Name : string.Empty;

		public string Portrait
		{
			get
			{
				if (Data == null)
				{
					return string.Empty;
				}
				return (!RTDesignUtil.SpriteForm.HasRow(Data.BattlePortrait)) ? string.Empty : RTDesignUtil.SpriteForm.GetRow(Data.BattlePortrait).Atlas;
			}
		}

		public string Model => (Data != null) ? Data.BattleModel : string.Empty;

		public EnTeam UITeam { get; protected set; }

		public EnTeam GameTeam { get; protected set; }

		public EnDeploymentSize Size { get; protected set; }

		public float Hp => (Data != null) ? ((float)Data.Hp) : 0f;

		public float MaxHp => (Data != null) ? ((float)Data.MaxHp) : 0f;

		public float Ep => (Data != null) ? ((float)Data.Ep) : 0f;

		public float MaxEp => (Data != null) ? ((float)Data.MaxEp) : 0f;

		public float Cp => (Data != null) ? ((float)Data.Cp) : 0f;

		public float MaxCp => (Data != null) ? ((float)Data.MaxCp) : 0f;

		public float Str => (Data != null) ? ((float)Data.Str) : 0f;

		public float Def => (Data != null) ? ((float)Data.Def) : 0f;

		public float Ats => (Data != null) ? ((float)Data.Ats) : 0f;

		public float Adf => (Data != null) ? ((float)Data.Adf) : 0f;

		public int Spd => (Data != null) ? Data.Spd : 0;

		public float Mov => (Data != null) ? ((float)Data.Mov) : 0f;

		public float Dex => (Data != null) ? ((float)Data.Dex) : 0f;

		public float Agl => (Data != null) ? ((float)Data.Agl) : 0f;

		public float Rng => (Data != null) ? ((float)Data.Rng) : 0f;

		public SkillInfo NormalAttack { get; private set; }

		public SkillInfo DefaultScraft { get; private set; }

		public List<SkillInfo> Skills { get; private set; }

		public string DeathScript => (Data != null) ? Data.DeadAct : string.Empty;

		public bool IsAppear
		{
			get
			{
				return Data != null && Data.appear;
			}
			set
			{
				if (Data != null)
				{
					Data.appear = value;
				}
			}
		}

		public BattleRoleProperty()
		{
		}

		public BattleRoleProperty(string name, float spd)
		{
		}

		public BattleRoleProperty(RoleData data, int order)
		{
			Order = order;
			Initialize(data);
		}

		public void Dispose()
		{
			if (NormalAttack != null)
			{
				NormalAttack.Dispose();
			}
			NormalAttack = null;
			if (DefaultScraft != null)
			{
				DefaultScraft.Dispose();
			}
			DefaultScraft = null;
			if (Skills != null && Skills.Count > 0)
			{
				for (int i = 0; i < Skills.Count; i++)
				{
					Skills[i].Dispose();
				}
			}
			Skills.Clear();
			Skills = null;
			Data = null;
		}

		private void Initialize(RoleData data)
		{
			Data = data;
			UITeam = data.faction;
			GameTeam = UITeamToGameTeam(UITeam);
			Size = (EnDeploymentSize)data.Size;
			NormalAttack = GetSkillInfo(data.CommonAtk);
			DefaultScraft = ((data.defaultScraft == 0) ? null : GetSkillInfo(data.defaultScraft));
			Skills = new List<SkillInfo>();
			if (data.arts != null)
			{
				for (int i = 0; i < data.arts.Count; i++)
				{
					if (data.arts[i] > 0)
					{
						SkillInfo skillInfo = GetSkillInfo(data.arts[i]);
						skillInfo.SetSkillInfoEffect(data.GetSkillInfoEffect());
						Skills.Add(skillInfo);
					}
				}
			}
			if (data.crafts == null)
			{
				return;
			}
			for (int j = 0; j < data.crafts.Count; j++)
			{
				if (data.crafts[j] > 0)
				{
					SkillInfo skillInfo2 = GetSkillInfo(data.crafts[j]);
					skillInfo2.SetSkillInfoEffect(data.GetSkillInfoEffect());
					Skills.Add(skillInfo2);
				}
			}
		}

		public void ChangeOrder(int id)
		{
			Order = id;
		}

		private EnTeam UITeamToGameTeam(EnTeam uiTeam)
		{
			if (uiTeam == EnTeam.Enemy)
			{
				return EnTeam.Enemy;
			}
			return EnTeam.Player;
		}

		private SkillInfo GetSkillInfo(int id)
		{
			return RTDesignUtil.SkillForm.GetSkillInfo(id, bClone: true, "BattleRoleProperty.GtSkillInfo");
		}
	}
}

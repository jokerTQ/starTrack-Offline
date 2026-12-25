using System;
using System.Collections.Generic;
using Game.Common;
using Game.Design;
using Game.Player.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Battle.Skill
{
	public class SkillInfo : IDisposable
	{
		private static SkillInfo _move;

		private static SkillInfo _watch;

		private int m_iSTarId;

		private LevelSkillData _levelSkillData;

		private SkillTargetInfo _tarInfo;

		private Dictionary<int, int> _eleNeeMap;

		private EnExpend _expend;

		private EnCostType _costType;

		private int _cost;

		private int _costDungeon;

		private float _delay;

		private float _spellDelay;

		private float _rng;

		public static SkillInfo Move
		{
			get
			{
				if (_move == null)
				{
					_move = RTDesignUtil.SkillForm.GetSkillInfo(100095, bClone: true);
				}
				return _move;
			}
		}

		public static SkillInfo Watch
		{
			get
			{
				if (_watch == null)
				{
					_watch = RTDesignUtil.SkillForm.GetSkillInfo(100096, bClone: true);
				}
				return _watch;
			}
		}

		public bool IsCloned { get; private set; }

		public int ID { get; private set; }

		public string Name { get; private set; }

		public bool NameVisible { get; private set; }

		public string Icon { get; private set; }

		public string ScriptName { get; private set; }

		public EnType Type { get; private set; }

		public EnSubType SubType { get; private set; }

		public bool IsInjured { get; private set; }

		public EnExpend Expend
		{
			get
			{
				if (_levelSkillData != null)
				{
					return (EnExpend)_levelSkillData.GetNewSwitchValue("expend", (int)_expend);
				}
				return _expend;
			}
			private set
			{
				_expend = value;
			}
		}

		public EnCostType CostType
		{
			get
			{
				if (_levelSkillData != null)
				{
					return (EnCostType)_levelSkillData.GetNewSwitchValue("cost_type", (int)_costType);
				}
				return _costType;
			}
			private set
			{
				_costType = value;
			}
		}

		public int Cost
		{
			get
			{
				if (_levelSkillData != null)
				{
					return ComputeCost(_levelSkillData.GetNewSwitchValue("cost_battle", _cost));
				}
				return ComputeCost(_cost);
			}
			private set
			{
				_cost = value;
			}
		}

		public SkillTargetInfo TargetInfo
		{
			get
			{
				if (_tarInfo == null && m_iSTarId > 0)
				{
					_tarInfo = RTDesignUtil.SkillTargetForm.GetSkillTarget(m_iSTarId);
				}
				return _tarInfo;
			}
			private set
			{
				if (_tarInfo != value)
				{
					_tarInfo = value;
				}
			}
		}

		public SkillKnockbackInfo KnockbackInfo { get; private set; }

		public float Rng
		{
			get
			{
				if (IsItem && SkillInfoEffect != null)
				{
					return Mathf.Floor((float)SkillInfoEffect.ItemRange + _rng);
				}
				return _rng;
			}
			private set
			{
				_rng = value;
			}
		}

		public float Hit { get; private set; }

		public float Power { get; private set; }

		public float SpellDelay
		{
			get
			{
				return ComputeSpellingTarry(_spellDelay);
			}
			private set
			{
				_spellDelay = value;
			}
		}

		public float Delay
		{
			get
			{
				return ComputeTarry(_delay);
			}
			private set
			{
				_delay = value;
			}
		}

		public string Note1 { get; private set; }

		public string Note2 { get; private set; }

		public int CostDungeon
		{
			get
			{
				return ComputeCost(_costDungeon);
			}
			private set
			{
				_costDungeon = value;
			}
		}

		public ElementType Element { get; private set; }

		public int[] ElementsNeed { get; private set; }

		public Dictionary<int, int> ElementsNeed2 { get; private set; }

		public int AffectedDelay { get; private set; }

		public SkillInfoEffect SkillInfoEffect { get; private set; }

		public bool PlusRoleRng { get; private set; }

		public bool IsItem { get; set; }

		public bool IsHideInBattle => Type == EnType.Passive || Type == EnType.Aura;

		public int SkillGroup { get; set; }

		public SkillInfo(R_DesignSkillRow data)
		{
			ID = data.Id;
			Name = data.Name;
			NameVisible = data.NameVisible;
			Icon = data.Icon;
			ScriptName = data.Script;
			IsInjured = data.IsInjured;
			Type = data.Type;
			SubType = data.SubType;
			Expend = data.Expend;
			CostType = data.CostType;
			Cost = data.CostBattle;
			m_iSTarId = data.STarget_ID;
			KnockbackInfo = new SkillKnockbackInfo
			{
				Order = data.KnockbackOrder,
				Direction = data.KnockbackDirection,
				Distance = data.KnockbackDistance
			};
			Rng = data.Rng;
			Hit = data.Hit;
			Power = data.Power;
			SpellDelay = data.SpellDelay;
			Delay = data.Delay;
			Note1 = RTDesignUtil.TextForm.GetText(data.Note1);
			Note2 = RTDesignUtil.TextForm.GetText(data.Note2);
			CostDungeon = data.CostDungeon;
			Element = (ElementType)data.Element;
			ElementsNeed = CommonUtil.SkillRowToElementsNeed(data);
			ElementsNeed2 = CommonUtil.SkillRowToElementsNeedMap(data);
			AffectedDelay = data.AffectedDelay;
			PlusRoleRng = data.PlusRoleRng;
		}

		private SkillInfo(SkillInfo info, bool bIsClone = false)
		{
			ID = info.ID;
			Name = info.Name;
			NameVisible = info.NameVisible;
			Icon = info.Icon;
			ScriptName = info.ScriptName;
			IsInjured = info.IsInjured;
			Type = info.Type;
			SubType = info.SubType;
			Expend = info.Expend;
			CostType = info.CostType;
			Cost = info._cost;
			TargetInfo = info.TargetInfo;
			KnockbackInfo = info.KnockbackInfo;
			Rng = info._rng;
			Hit = info.Hit;
			Power = info.Power;
			SpellDelay = info._spellDelay;
			Delay = info._delay;
			Note1 = info.Note1;
			Note2 = info.Note2;
			CostDungeon = info._costDungeon;
			Element = info.Element;
			ElementsNeed = info.ElementsNeed;
			if (bIsClone)
			{
				ElementsNeed2 = new Dictionary<int, int>(info.ElementsNeed2);
			}
			else
			{
				ElementsNeed2 = info.ElementsNeed2;
			}
			AffectedDelay = info.AffectedDelay;
			PlusRoleRng = info.PlusRoleRng;
			IsCloned = bIsClone;
		}

		public void SetStarPlateBuff(LevelSkillData levelSkillData)
		{
			_levelSkillData = levelSkillData;
		}

		public static void ClearStaticRef()
		{
			if (_move != null)
			{
				_move.Dispose();
			}
			if (_watch != null)
			{
				_watch.Dispose();
			}
			_move = null;
			_watch = null;
		}

		public void Dispose()
		{
			Name = null;
			Icon = null;
			ScriptName = null;
			TargetInfo = null;
			KnockbackInfo = null;
			Note1 = null;
			Note2 = null;
			ElementsNeed = null;
			if (ElementsNeed2 != null && ElementsNeed2.Count > 0)
			{
				ElementsNeed2.Clear();
			}
			ElementsNeed2 = null;
			SkillInfoEffect = null;
		}

		private int ComputeCost(int cost)
		{
			if (SkillInfoEffect != null && Expend == EnExpend.EP)
			{
				return Mathf.FloorToInt((float)cost * (float)SkillInfoEffect.EpCostRate[(int)Element] / 100f);
			}
			if (SkillInfoEffect != null && Expend == EnExpend.CP && SubType != EnSubType.SCraft)
			{
				int num = Mathf.FloorToInt((float)cost * SkillInfoEffect.CpCostRate / 100f + SkillInfoEffect.CpCostPoint);
				if (num < 0)
				{
					num = 0;
				}
				return num;
			}
			return cost;
		}

		private float ComputeTarry(float tarry)
		{
			int key = (int)((int)Type * 10 + Element);
			if (SkillInfoEffect != null && SkillInfoEffect.TarryRate.ContainsKey(key))
			{
				return Mathf.Floor(tarry * (float)SkillInfoEffect.TarryRate[key] / 100f);
			}
			return tarry;
		}

		private float ComputeSpellingTarry(float spellingTarry)
		{
			if (SkillInfoEffect != null)
			{
				int value = 0;
				if (SkillInfoEffect.SpellingTarry.TryGetValue((int)Element, out value))
				{
					return Mathf.Floor(spellingTarry * (float)value / 100f);
				}
			}
			return spellingTarry;
		}

		public SkillInfo DoClone()
		{
			return new SkillInfo(this, bIsClone: true);
		}

		public void SetSkillInfoEffect(SkillInfoEffect skillInfoEffect)
		{
			SkillInfoEffect = skillInfoEffect;
		}
	}
}

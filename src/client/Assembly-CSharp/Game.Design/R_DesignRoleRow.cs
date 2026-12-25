using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Design;
using Game.Player.Role;
using Game.Player.Status;
using UnityEngine;

namespace Game.Design
{
	public struct R_DesignRoleRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ADDSKILLS = 5;

		private int _roleGroup;

		private int _orbment;

		private int _next;

		private int _upgradeRequest;

		private int _specialNext;

		private int _specialUpgradeRequest;

		private BytesString _specialUpgradeRoles;

		private int _specialUpgradeMaterialRank;

		private int _upgradeBonusChance;

		private int _trainingGroup;

		private int _consumeContext;

		private bool _nonRegular;

		private int _rank;

		private int _rarity;

		private int _initialRarity;

		private int _weapon;

		private int _armor;

		private int _masterWeapon;

		private int _masterArmor;

		private int _craftGroup;

		private int _catalyst;

		private int _attrBonusGroup;

		private int _element;

		private int _class;

		private int _faction;

		private int _levelGroup;

		private int _levelRelationGroup;

		private float _hp;

		private float _hpr;

		private int _ep;

		private float _str;

		private float _strr;

		private float _def;

		private float _defr;

		private float _ats;

		private float _atsr;

		private float _adf;

		private float _adfr;

		private float _spd;

		private float _spdr;

		private int _mov;

		private float _dex;

		private float _dexr;

		private float _agl;

		private float _aglr;

		private int _rng;

		private int _exp;

		private int _elementEffect;

		private int _commonAtk;

		private int _statusResistOnView;

		private int _type;

		private int _size;

		private int _levelManual;

		private int[] _addSkills;

		private int _skill1;

		private int _skill2;

		private int _skill3;

		private int _skill4;

		private int _skill5;

		private int _skill6;

		private int _none;

		private int _counter;

		private int _disband;

		private BytesString _aiPolicy;

		private int _avatarId;

		private int _avatarBonus;

		private int _avatarLvMax;

		private int _avatarSwitchGroup;

		private int _dropGroup;

		private int _giftGroup;

		private int _modelInfo;

		private int _returnType;

		private int _id;

		private HashSet<int> _specialUpgradeRoleSet;

		private int[] _aiPolicies;

		public List<int> skills;

		private bool _mbIsAvailable;

		public int RoleGroup => _roleGroup;

		public int Orbment => _orbment;

		public int Next => _next;

		public int UpgradeRequest => _upgradeRequest;

		public int SpecialNext => _specialNext;

		public int SpecialUpgradeRequest => _specialUpgradeRequest;

		public int SpecialUpgradeMaterialRank => _specialUpgradeMaterialRank;

		public int UpgradeBonusChance => _upgradeBonusChance;

		public int TrainingGroup => _trainingGroup;

		public bool NonRegular => _nonRegular;

		public int Rank => _rank;

		public int Rarity => _rarity;

		public int InitialRarity => _initialRarity;

		public int Weapon => _weapon;

		public int Armor => _armor;

		public int MasterWeapon => _masterWeapon;

		public int MasterArmor => _masterArmor;

		public int CraftGroup => _craftGroup;

		public int Catalyst => _catalyst;

		public int AttrBonusGroup => _attrBonusGroup;

		public int Element => _element;

		public int Class => _class;

		public int Faction => _faction;

		public int LevelGroup => _levelGroup;

		public int LevelRelationGroup => _levelRelationGroup;

		public float Hp => _hp;

		public float Hpr => _hpr;

		public int Ep => _ep;

		public float Str => _str;

		public float Strr => _strr;

		public float Def => _def;

		public float Defr => _defr;

		public float Ats => _ats;

		public float Atsr => _atsr;

		public float Adf => _adf;

		public float Adfr => _adfr;

		public float Spd => _spd;

		public float Spdr => _spdr;

		public int Mov => _mov;

		public float Dex => _dex;

		public float Dexr => _dexr;

		public float Agl => _agl;

		public float Aglr => _aglr;

		public int Rng => _rng;

		public int Exp => _exp;

		public int CommonAtk => _commonAtk;

		public int StatusResistOnView => _statusResistOnView;

		public int Type => _type;

		public int Size => _size;

		public int LevelManual => _levelManual;

		public int[] AddSkills => _addSkills;

		public int Skill1 => _skill1;

		public int Skill2 => _skill2;

		public int Skill3 => _skill3;

		public int Skill4 => _skill4;

		public int Skill5 => _skill5;

		public int Skill6 => _skill6;

		public int None => _none;

		public int Counter => _counter;

		public int Disband => _disband;

		public int AvatarId => _avatarId;

		public int AvatarBonus => _avatarBonus;

		public int AvatarLvMax => _avatarLvMax;

		public int AvatarSwitchGroup => _avatarSwitchGroup;

		public int DropGroup => _dropGroup;

		public int GiftGroup => _giftGroup;

		public int ModelInfo => _modelInfo;

		public int ReturnType => _returnType;

		public int Id => _id;

		public string Name
		{
			get
			{
				if (!RTDesignUtil.RoleModelInfoForm.HasRow(ModelInfo))
				{
					return string.Empty;
				}
				return RTDesignUtil.RoleModelInfoForm.GetRow(ModelInfo).Name;
			}
		}

		public HashSet<int> SpecialUpgradeRoles
		{
			get
			{
				if (_specialUpgradeRoleSet == null)
				{
					HashSet<int> hashSet = new HashSet<int>();
					if (!_specialUpgradeRoles.IsNullOrEmpty())
					{
						string[] array = _specialUpgradeRoles.ToString().Split(',');
						for (int i = 0; i < array.Length; i++)
						{
							hashSet.Add(int.Parse(array[i].Trim()));
						}
					}
					_specialUpgradeRoleSet = hashSet;
				}
				return _specialUpgradeRoleSet;
			}
		}

		public RoleConsumeContextFlag ConsumeContextFlag => RTDesignUtil.RoleConsumeContextForm.GetRow(_consumeContext).ContextFlags;

		public int[] AiPolicies => _aiPolicies;

		public int EarthAdd => RTDesignUtil.ElementEffectForm.GetRow(_elementEffect).EarthAdd;

		public int WaterAdd => RTDesignUtil.ElementEffectForm.GetRow(_elementEffect).WaterAdd;

		public int FireAdd => RTDesignUtil.ElementEffectForm.GetRow(_elementEffect).FireAdd;

		public int WindAdd => RTDesignUtil.ElementEffectForm.GetRow(_elementEffect).WindAdd;

		public int TimeAdd => RTDesignUtil.ElementEffectForm.GetRow(_elementEffect).TimeAdd;

		public int SpaceAdd => RTDesignUtil.ElementEffectForm.GetRow(_elementEffect).SpaceAdd;

		public int MirageAdd => RTDesignUtil.ElementEffectForm.GetRow(_elementEffect).MirageAdd;

		public int Portrait256 => RTDesignUtil.RoleModelInfoForm.GetRow(ModelInfo).Portrait256;

		public int Portrait110 => RTDesignUtil.RoleModelInfoForm.GetRow(ModelInfo).Portrait110;

		public R_DesignRoleRow(byte[] aryBys, ref int iPos)
		{
			_roleGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_orbment = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_next = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgradeRequest = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_specialNext = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_specialUpgradeRequest = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_specialUpgradeRoles = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_specialUpgradeMaterialRank = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgradeBonusChance = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_trainingGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_consumeContext = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nonRegular = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_rank = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rarity = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_initialRarity = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_weapon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_armor = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_masterWeapon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_masterArmor = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_craftGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_catalyst = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrBonusGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_class = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_faction = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_levelGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_levelRelationGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_hp = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_hpr = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_ep = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_str = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_strr = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_def = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_defr = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_ats = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_atsr = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_adf = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_adfr = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_spd = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_spdr = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_mov = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dex = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_dexr = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_agl = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_aglr = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_rng = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_exp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_elementEffect = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_commonAtk = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_statusResistOnView = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_size = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_levelManual = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_addSkills = new int[5];
			for (int i = 0; i < _addSkills.Length; i++)
			{
				_addSkills[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_skill1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_none = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_counter = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_disband = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aiPolicy = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_avatarId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avatarBonus = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avatarLvMax = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avatarSwitchGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dropGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_giftGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_modelInfo = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_returnType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_specialUpgradeRoleSet = null;
			_aiPolicies = null;
			skills = new List<int>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 5; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (skills == null)
			{
				skills = new List<int>();
			}
			if (_skill1 != 0)
			{
				skills.Add(_skill1);
			}
			if (_skill2 != 0)
			{
				skills.Add(_skill2);
			}
			if (_skill3 != 0)
			{
				skills.Add(_skill3);
			}
			if (_skill4 != 0)
			{
				skills.Add(_skill4);
			}
			if (_skill5 != 0)
			{
				skills.Add(_skill5);
			}
			if (_skill6 != 0)
			{
				skills.Add(_skill6);
			}
			_spd = (float)Math.Round(_spd, 2);
			_spdr = (float)Math.Round(_spdr, 2);
			string[] array = _aiPolicy.ToString().Split(',');
			_aiPolicies = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (!(array[i] == string.Empty) && !int.TryParse(array[i], out _aiPolicies[i]))
				{
					Debug.LogError(string.Format("id {0} '{1}' format error.", Id, "aiPolicies"));
				}
			}
			CheckStatusResisOnView();
		}

		public void Dispose()
		{
			if (skills != null && skills.Count > 0)
			{
				skills.Clear();
			}
			skills = null;
			if (_specialUpgradeRoleSet != null && _specialUpgradeRoleSet.Count > 0)
			{
				_specialUpgradeRoleSet.Clear();
			}
			_specialUpgradeRoleSet = null;
			_aiPolicies = null;
			_addSkills = null;
			_aiPolicy.Dispose();
			_specialUpgradeRoles.Dispose();
		}

		private bool IsStatusInSkills(int[] skills, int statusId)
		{
			for (int i = 0; i < skills.Length; i++)
			{
				if (skills[i] == 0)
				{
					continue;
				}
				int[] adds = RTDesignUtil.SkillForm.GetRow(skills[i]).Adds;
				for (int j = 0; j < adds.Length; j++)
				{
					if (adds[j] != 0)
					{
						R_DesignStatusRow row = RTDesignUtil.StatusForm.GetRow(adds[j]);
						if (row.HasExcludingGroup() && StatusUtil.IsInGroup(row.ExcludingGroup.Group, statusId))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private void CheckStatusResisOnView()
		{
			if (StatusResistOnView == 0 || RTDesignUtil.StatusGroupForm == null)
			{
				return;
			}
			if (!RTDesignUtil.StatusGroupForm.HasGroup(StatusResistOnView))
			{
				Debug.LogError($"role'{Id}' - resist status on view group id '{StatusResistOnView}' is error.");
			}
			foreach (StatusGroupCriterion item in RTDesignUtil.StatusGroupForm.GetGroup(StatusResistOnView).IterateCriterion())
			{
				if (item.HasId() && !IsStatusInSkills(AddSkills, item.Id))
				{
					Debug.LogError($"role'{Id}' - status id '{item.Id}' in group '{StatusResistOnView}' is not in skill adds ");
				}
			}
		}
	}
}

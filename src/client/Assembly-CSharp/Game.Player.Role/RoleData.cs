#define LOG_DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using Game.Battle;
using Game.Battle.Skill;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Util;
using Game.Design;
using Game.Item;
using Game.Player.Common;
using Game.Player.Conquering;
using Game.Player.Orbment;
using Game.Player.StarPlate;
using Game.Player.StarStone;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RoleData : CloneableBase
	{
		private List<ResistStatusData> _resistStatusDatas;

		private Dictionary<RoleAttribute, float> _baseAttribute = new Dictionary<RoleAttribute, float>(RoleDefine.ATTRIBUTE_DEFAULT, RoleAttributeComparer.CommInst);

		[JsonProperty("id")]
		public int id;

		[JsonProperty("level")]
		public int level;

		[JsonProperty("luck")]
		public int luck;

		[JsonProperty("locked")]
		public bool locked;

		[JsonProperty("uid")]
		public string uid;

		[JsonProperty("role_type")]
		public RoleType roleType;

		[JsonProperty("behavior")]
		public BehaviorInfo behavior = new BehaviorInfo();

		[JsonProperty("default_scraft")]
		public int defaultScraft;

		[JsonProperty("time")]
		public int time;

		[JsonProperty("equipment")]
		public int[] equipment;

		[JsonProperty("equipment_lv")]
		public int[] equipmentLv;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("equipment_item")]
		public Dictionary<EquipmentItemType, EquipmentItem> equipmentItem = new Dictionary<EquipmentItemType, EquipmentItem>(4, EquipmentItemTypeComparer.CommInst);

		[JsonProperty("orbment")]
		public int[] orbment;

		[JsonProperty("quartz")]
		public int[] quartz;

		[JsonProperty("quartz_lv")]
		public int[] quartzLv = new int[7];

		[JsonProperty("eskill")]
		public int[][] sskill;

		[JsonProperty("is_supporter")]
		public bool isSupporter;

		[JsonProperty("faction")]
		public EnTeam faction;

		[JsonProperty("appear")]
		public bool appear = true;

		[JsonProperty("resume")]
		public bool resume;

		[JsonProperty("spelling_info")]
		public SpellingInfo spellingInfo;

		[JsonProperty("retreat_rate")]
		public int retreatRate;

		[JsonProperty("craft")]
		public Craft craft;

		[JsonProperty("star_plate")]
		public StarPlateData starPlate;

		[JsonProperty("crafts")]
		public List<int> crafts;

		[JsonProperty("owner")]
		public string owner;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("status_flag")]
		public Dictionary<RoleStatusFlag, int> StatusFlag;

		[JsonProperty("skill_tarry_change")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> SkillTarryChange = new Dictionary<int, int>();

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("spelling_tarry_change")]
		public Dictionary<int, int> SpellingTarryChange = new Dictionary<int, int>();

		[JsonProperty("attribute")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<RoleAttribute, float> _attribute = new Dictionary<RoleAttribute, float>(RoleDefine.ATTRIBUTE_DEFAULT, RoleAttributeComparer.CommInst);

		[JsonProperty("kizuna_members")]
		public List<string> KizunaMembers = new List<string>();

		[JsonProperty("kizuna_members_score")]
		public List<int> KizunaMembersScore = new List<int>();

		[JsonProperty("kizuna_members_group_id")]
		public List<int> KizunaMembersGroupID = new List<int>();

		[JsonProperty("kizuna_assist")]
		public string KizunaAssist;

		[JsonProperty("avatar")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> Avatar = new Dictionary<int, int>();

		[JsonProperty("attr_bonus")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> AttrBonus = new Dictionary<int, int>();

		public string previewStarStoneUID = string.Empty;

		public int previewChangeSocketNum = -1;

		public RoleConsumeContextFlag consumeContextFlag;

		public int[] aiPolicies;

		private int maxCp = 200;

		private float _fCurrCp;

		private DropSepithData _dropSepith;

		private DropItemData _dropItems;

		public int[][] elements;

		public List<int> arts;

		private float _kizunaAdditionPercent;

		private int _dummySupAddHp;

		private int _dummySupAddEp;

		private int _dummySupAddStr;

		private int _dummySupAddDef;

		private int _dummySupAddAts;

		private int _dummySupAddAdf;

		private bool _isUnactionable;

		private bool _isBanCrafts;

		[JsonProperty("item_range")]
		public int ItemRange { get; set; }

		[JsonProperty("sup_add_hp")]
		public int SupAddHp { get; set; }

		[JsonProperty("sup_add_ep")]
		public int SupAddEp { get; set; }

		[JsonProperty("sup_add_str")]
		public int SupAddStr { get; set; }

		[JsonProperty("sup_add_def")]
		public int SupAddDef { get; set; }

		[JsonProperty("sup_add_ats")]
		public int SupAddAts { get; set; }

		[JsonProperty("sup_add_adf")]
		public int SupAddAdf { get; set; }

		private R_DesignRoleRow FRoleRow => RTDesignUtil.RoleForm.GetRow(id);

		public R_DesignRoleModelInfoRow RoleModelRow => RTDesignUtil.RoleModelInfoForm.GetRow(FRoleRow.ModelInfo);

		public bool ShowHalf => RoleModelRow.ShowHalf;

		public string Name => RoleModelRow.Name;

		public RoleRank Rank => (RoleRank)FRoleRow.Rank;

		public int Rarity => FRoleRow.Rarity;

		public int InitialRarity => FRoleRow.InitialRarity;

		public int CraftGroup => FRoleRow.CraftGroup;

		public RoleCatalyst Catalyst => (RoleCatalyst)FRoleRow.Catalyst;

		public int AttrBonusGroup => FRoleRow.AttrBonusGroup;

		public bool NonRegular => FRoleRow.NonRegular;

		public string Portrait => RoleModelRow.Portrait;

		public string PortraitHalf => $"{RoleModelRow.Portrait}_half";

		public string BattleModel => RoleModelRow.BattleModel;

		public string BattleAct => RoleModelRow.BattleAct;

		public string DeadAct => RoleModelRow.DeadAct;

		public int SbreakSprite => RoleModelRow.SbreakSprite;

		public int CutinSprite => RoleModelRow.CutinSprite;

		public int Portrait256 => RoleModelRow.Portrait256;

		public int Portrait110 => RoleModelRow.Portrait110;

		public int CharAvgHalf => RoleModelRow.CharAvgHalf;

		public int CharAvgHead => RoleModelRow.CharAvgHead;

		public int CharGachaCard => RoleModelRow.CharGachaCard;

		public int CommonAtk => FRoleRow.CommonAtk;

		public int Comment => RoleModelRow.Comment;

		public int Size => FRoleRow.Size;

		public int Disband => FRoleRow.Disband;

		public int Speak1 => RoleModelRow.Speak1;

		public int Speak2 => RoleModelRow.Speak2;

		public int Speak3 => RoleModelRow.Speak3;

		public int Counter => FRoleRow.Counter;

		public string DeathSound => RoleModelRow.DeathSound;

		public int LevelGroup => FRoleRow.LevelGroup;

		public int AvatarId => FRoleRow.AvatarId;

		public int AvatarBonus => FRoleRow.AvatarBonus;

		public int AvatarLvMax => FRoleRow.AvatarLvMax;

		public int AvatarSwitchGroup => FRoleRow.AvatarSwitchGroup;

		public int AvatarBonusRank { get; private set; }

		public bool IsRoleCanAddExp => Rank != RoleRank.LE;

		public bool IsAvatarAdvancingMaterial => true;

		public int LevelMin => RTDesignUtil.LevelForm.GetRow(LevelGroup).LvMin;

		public int LevelMax => RTDesignUtil.LevelForm.GetRow(LevelGroup).LvMax;

		public int OrbmentId => RTDesignUtil.RoleForm.GetRow(id).Orbment;

		public ElementType Element => (ElementType)FRoleRow.Element;

		public ClassType Class => (ClassType)FRoleRow.Class;

		public int RoleGroup => FRoleRow.RoleGroup;

		public int MasterWeapon => FRoleRow.MasterWeapon;

		public int MasterArmor => FRoleRow.MasterArmor;

		public int EarthAdd
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.EarthAdd]);
			}
			set
			{
				_attribute[RoleAttribute.EarthAdd] = value;
			}
		}

		public int WaterAdd
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.WaterAdd]);
			}
			set
			{
				_attribute[RoleAttribute.WaterAdd] = value;
			}
		}

		public int FireAdd
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.FireAdd]);
			}
			set
			{
				_attribute[RoleAttribute.FireAdd] = value;
			}
		}

		public int WindAdd
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.WindAdd]);
			}
			set
			{
				_attribute[RoleAttribute.WindAdd] = value;
			}
		}

		public int TimeAdd
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.TimeAdd]);
			}
			set
			{
				_attribute[RoleAttribute.TimeAdd] = value;
			}
		}

		public int SpaceAdd
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.SpaceAdd]);
			}
			set
			{
				_attribute[RoleAttribute.SpaceAdd] = value;
			}
		}

		public int MirageAdd
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.MirageAdd]);
			}
			set
			{
				_attribute[RoleAttribute.MirageAdd] = value;
			}
		}

		public bool HasNext => RTDesignUtil.RoleForm.HasRow(FRoleRow.Next);

		public int KizunUnlockCount
		{
			get
			{
				if (RTDesignUtil.KizunaUnlockForm.RarityLookUP.ContainsKey(Rarity))
				{
					return RTDesignUtil.KizunaUnlockForm.RarityLookUP[Rarity];
				}
				return 0;
			}
		}

		public int MobType => FRoleRow.Type;

		public int StatusResistOnView => FRoleRow.StatusResistOnView;

		public string VoiAwait => RoleModelRow.VoiAwait;

		public string VoiSpell => RoleModelRow.VoiSpell;

		public string VoiCast => RoleModelRow.VoiCast;

		public string VoiItem => RoleModelRow.VoiItem;

		public string VoiWound1 => RoleModelRow.VoiWound1;

		public string VoiWound2 => RoleModelRow.VoiWound2;

		public string VoiDown => RoleModelRow.VoiDown;

		public string VoiVictory1 => RoleModelRow.VoiVictory1;

		public string VoiVictory2 => RoleModelRow.VoiVictory2;

		public int BattlePortrait => RoleModelRow.CharBattlePortrait;

		public int BattleFacePortrait => RoleModelRow.CharBattleFacePortrait;

		public int ReturnType => RTDesignUtil.RoleForm.GetRow(id).ReturnType;

		public string WeaponModel
		{
			get
			{
				if (!equipmentItem.ContainsKey(EquipmentItemType.Weapon) || equipmentItem[EquipmentItemType.Weapon] == null)
				{
					return string.Empty;
				}
				return equipmentItem[EquipmentItemType.Weapon].EquipmentRow.Model;
			}
		}

		public int MaxHp
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.MaxHp]);
			}
			set
			{
				_attribute[RoleAttribute.MaxHp] = value;
			}
		}

		public int Hp
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Hp]);
			}
			set
			{
				_attribute[RoleAttribute.Hp] = value;
			}
		}

		public int BaseMaxHp
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.MaxHp]);
			}
			set
			{
				_baseAttribute[RoleAttribute.MaxHp] = value;
			}
		}

		public int PotentailMaxEp { get; set; }

		public int MaxEp
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.MaxEp]);
			}
			set
			{
				_attribute[RoleAttribute.MaxEp] = value;
			}
		}

		public int Ep
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Ep]);
			}
			set
			{
				_attribute[RoleAttribute.Ep] = value;
			}
		}

		public int BaseMaxEp
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.MaxEp]);
			}
			set
			{
				_baseAttribute[RoleAttribute.MaxEp] = value;
			}
		}

		public int MaxCp => maxCp;

		public int Cp
		{
			get
			{
				_attribute.TryGetValue(RoleAttribute.Cp, out _fCurrCp);
				return Mathf.FloorToInt(_fCurrCp);
			}
			set
			{
				if (value > maxCp)
				{
					value = maxCp;
				}
				_attribute[RoleAttribute.Cp] = value;
			}
		}

		public int Str
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Str]);
			}
			set
			{
				_attribute[RoleAttribute.Str] = value;
			}
		}

		public int BaseStr
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Str]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Str] = value;
			}
		}

		public int Def
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Def]);
			}
			set
			{
				_attribute[RoleAttribute.Def] = value;
			}
		}

		public int BaseDef
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Def]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Def] = value;
			}
		}

		public int Ats
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Ats]);
			}
			set
			{
				_attribute[RoleAttribute.Ats] = value;
			}
		}

		public int BaseAts
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Ats]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Ats] = value;
			}
		}

		public int Adf
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Adf]);
			}
			set
			{
				_attribute[RoleAttribute.Adf] = value;
			}
		}

		public int BaseAdf
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Adf]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Adf] = value;
			}
		}

		public int Spd
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Spd]);
			}
			set
			{
				_attribute[RoleAttribute.Spd] = value;
			}
		}

		public int BaseSpd
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Spd]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Spd] = value;
			}
		}

		public int Mov
		{
			get
			{
				return (int)MathUtil.SafeFloor(_attribute[RoleAttribute.Mov], 4);
			}
			set
			{
				_attribute[RoleAttribute.Mov] = value;
			}
		}

		public int BaseMov
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Mov]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Mov] = value;
			}
		}

		public int Dex
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Dex]);
			}
			set
			{
				_attribute[RoleAttribute.Dex] = value;
			}
		}

		public int BaseDex
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Dex]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Dex] = value;
			}
		}

		public int Agl
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Agl]);
			}
			set
			{
				_attribute[RoleAttribute.Agl] = value;
			}
		}

		public int BaseAgl
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Agl]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Agl] = value;
			}
		}

		public int Rng
		{
			get
			{
				return Mathf.FloorToInt(_attribute[RoleAttribute.Rng]);
			}
			set
			{
				_attribute[RoleAttribute.Rng] = value;
			}
		}

		public int BaseRng
		{
			get
			{
				return Mathf.FloorToInt(_baseAttribute[RoleAttribute.Rng]);
			}
			set
			{
				_baseAttribute[RoleAttribute.Rng] = value;
			}
		}

		public DropSepithData DropSepith
		{
			get
			{
				if (_dropSepith == null)
				{
					_dropSepith = DropSepithData.Create(FRoleRow);
				}
				return _dropSepith;
			}
		}

		public DropItemData DropItems
		{
			get
			{
				if (_dropItems == null)
				{
					_dropItems = DropItemData.Create(FRoleRow);
				}
				return _dropItems;
			}
		}

		public int ProvideExp { get; private set; }

		public double kizunaAdditionPercent => Math.Round(_kizunaAdditionPercent, 2);

		public bool IsKizunaMember => !string.IsNullOrEmpty(KizunaAssist);

		public bool HasKizunaMember => KizunaMembers.Count > 0;

		public int DummySupAddHp
		{
			get
			{
				return _dummySupAddHp;
			}
			set
			{
				_dummySupAddHp = value;
			}
		}

		public int DummySupAddEp
		{
			get
			{
				return _dummySupAddEp;
			}
			set
			{
				_dummySupAddEp = value;
			}
		}

		public int DummySupAddStr
		{
			get
			{
				return _dummySupAddStr;
			}
			set
			{
				_dummySupAddStr = value;
			}
		}

		public int DummySupAddDef
		{
			get
			{
				return _dummySupAddDef;
			}
			set
			{
				_dummySupAddDef = value;
			}
		}

		public int DummySupAddAts
		{
			get
			{
				return _dummySupAddAts;
			}
			set
			{
				_dummySupAddAts = value;
			}
		}

		public int DummySupAddAdf
		{
			get
			{
				return _dummySupAddAdf;
			}
			set
			{
				_dummySupAddAdf = value;
			}
		}

		public bool IsHelper => SingletonBase<PlayerConquering>.Instance.IsHelperRole(uid);

		public void Dispose()
		{
			roleType = RoleType.None;
			if (_resistStatusDatas != null)
			{
				_resistStatusDatas.Clear();
			}
			if (_baseAttribute != null)
			{
				_baseAttribute.Clear();
			}
			equipment = null;
			equipmentLv = null;
			if (equipmentItem != null)
			{
				equipmentItem.Clear();
			}
			orbment = null;
			quartz = null;
			quartzLv = null;
			sskill = null;
			if (craft != null)
			{
				craft.Dispose();
			}
			if (crafts != null)
			{
				crafts.Clear();
			}
			if (StatusFlag != null)
			{
				StatusFlag.Clear();
			}
			SkillTarryChange.Clear();
			SpellingTarryChange.Clear();
			_attribute.Clear();
			KizunaMembers.Clear();
			KizunaMembersScore.Clear();
			KizunaMembersGroupID.Clear();
			KizunaAssist = null;
			Avatar.Clear();
			AttrBonus.Clear();
		}

		[OnDeserialized]
		internal void OnDeserializedMethod(StreamingContext context)
		{
			if (resume)
			{
				Dictionary<RoleAttribute, float> dictionary = new Dictionary<RoleAttribute, float>(_attribute, RoleAttributeComparer.CommInst);
				EnTeam enTeam = faction;
				if (FRoleRow.Faction == 0)
				{
					OnConstructRole();
				}
				else
				{
					SetMobRole(id, level, uid);
				}
				using (Dictionary<RoleAttribute, float>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						_attribute[enumerator.Current.Key] = enumerator.Current.Value;
					}
				}
				faction = enTeam;
				resume = false;
			}
			else
			{
				OnConstructRole();
			}
		}

		public void OnConstructRole()
		{
			SetBaseRole();
			SetRoleGrow();
			SetRoleFormula();
		}

		public void SetCraft(Craft craft)
		{
			if (craft == null)
			{
				crafts = new List<int>();
			}
			else
			{
				crafts = craft.GetCrafts(Rarity, AvatarId, GetEquipmentItemGroups());
			}
			crafts.Sort(SkillComparison);
			SetDefaultScraft();
		}

		public void SetMobRole(int id, int lv, string uid = null)
		{
			this.id = id;
			SetBaseRole();
			SetMobGrow(lv, uid);
		}

		public void AddAttribute(RoleAttribute attributeId, Game.Player.Common.ValueType valueType, float value)
		{
			float num;
			if (_baseAttribute.ContainsKey(attributeId))
			{
				num = _baseAttribute[attributeId];
			}
			else
			{
				if (!_attribute.ContainsKey(attributeId))
				{
					return;
				}
				num = _attribute[attributeId];
			}
			float num2 = _attribute[attributeId];
			float f = ((valueType != Game.Player.Common.ValueType.Percent) ? (_attribute[attributeId] + value) : (_attribute[attributeId] + num * value / 100f));
			f = ((!(value > 0f)) ? Mathf.Floor(f) : Mathf.Ceil(f));
			int num3 = 0;
			if (RoleDefine.ATTRIBUTE_MIN.ContainsKey(attributeId))
			{
				num3 = RoleDefine.ATTRIBUTE_MIN[attributeId];
			}
			if (f < (float)num3)
			{
				f = num3;
			}
			_attribute[attributeId] = f;
			if (attributeId == RoleAttribute.Hp && _attribute[attributeId] > (float)MaxHp)
			{
				_attribute[attributeId] = MaxHp;
			}
			else if (attributeId == RoleAttribute.Ep && _attribute[attributeId] > (float)MaxEp)
			{
				_attribute[attributeId] = MaxEp;
			}
			else if (attributeId == RoleAttribute.Cp && _attribute[attributeId] > (float)MaxCp)
			{
				_attribute[attributeId] = MaxCp;
				_fCurrCp = MaxCp;
			}
			if (attributeId == RoleAttribute.MaxHp || attributeId == RoleAttribute.MaxEp)
			{
				Dictionary<RoleAttribute, float> attribute;
				Dictionary<RoleAttribute, float> dictionary = (attribute = _attribute);
				RoleAttribute key;
				RoleAttribute key2 = (key = attributeId - 1);
				float num4 = attribute[key];
				dictionary[key2] = num4 + (_attribute[attributeId] - num2);
			}
		}

		public float GetAttribute(RoleAttribute attribute)
		{
			return _attribute[attribute];
		}

		public void SetAttibute(RoleAttribute attribute, float value)
		{
			_attribute[attribute] = value;
		}

		public RoleData CloneRole()
		{
			return Clone() as RoleData;
		}

		public void CloneToRole(ref RoleData cTarget)
		{
			if (cTarget != null)
			{
				cTarget.Dispose();
			}
			Utility.CloneToObject(this, ref cTarget);
		}

		public int GetRoleScore()
		{
			return Mathf.FloorToInt((MaxHp * 4 + Str * 10 + Ats * 10 + Def * 5 + Adf * 5) * Spd / 200);
		}

		public int GetDummyRoleScroe()
		{
			int teamStarterIndex = SingletonBase<PlayerRole>.FInstanced.GetTeamStarterIndex(this);
			int num = teamStarterIndex;
			string[] teamSubstitues = SingletonBase<PlayerRole>.FInstanced.GetTeamSubstitues();
			if (num > teamSubstitues.Length - 1)
			{
				return GetRoleScore();
			}
			string text = teamSubstitues[num];
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			float num7 = 0.2f;
			if (text != null)
			{
				RoleData role = SingletonBase<PlayerRole>.FInstanced.GetRole(text);
				num2 = Mathf.FloorToInt((float)role.MaxHp * num7);
				num3 = Mathf.FloorToInt((float)role.Str * num7);
				num4 = Mathf.FloorToInt((float)role.Ats * num7);
				num5 = Mathf.FloorToInt((float)role.Def * num7);
				num6 = Mathf.FloorToInt((float)role.Adf * num7);
			}
			return Mathf.FloorToInt(((MaxHp + num2) * 4 + (Str + num3) * 10 + (Ats + num4) * 10 + (Def + num5) * 5 + (Adf + num6) * 5) * Spd / 200);
		}

		public int GetRoleOriginScore()
		{
			return Mathf.FloorToInt((Hp * 4 + Str * 10 + Ats * 10 + Def * 5 + Adf * 5) * Spd / 200);
		}

		public void SetBehavior(RoleBehavior roleBehavior, bool isReal)
		{
			behavior.SetBehavior(roleBehavior, isReal);
		}

		public bool IsNone(bool isReal = false)
		{
			return behavior.IsNone(isReal);
		}

		public bool IsInCabin(bool isReal = false)
		{
			return behavior.IsInCabin(isReal);
		}

		public bool IsInTeam(bool isReal = false)
		{
			return behavior.IsInTeam(isReal);
		}

		public bool IsTeamStarter(bool isReal = false)
		{
			return behavior.IsTeamStarter(isReal);
		}

		public bool IsTeamSubstitute(bool isReal = false)
		{
			return behavior.IsTeamSubstitute(isReal);
		}

		public bool IsIdleCabin(bool isReal = false)
		{
			return behavior.IsIdleCabin(isReal);
		}

		public bool IsOnProduction(bool isReal = false)
		{
			return behavior.IsOnProduction(isReal);
		}

		public bool IsOnExpedition(bool isReal = false)
		{
			return behavior.IsOnExpedition(isReal);
		}

		public bool IsConsumable(RoleConsumeContextFlag flag)
		{
			return BitwiseFlagHelper.HasFlag((int)consumeContextFlag, (int)flag);
		}

		public void PrintRoleInfo()
		{
			if (!BR.GDeveLog)
			{
				return;
			}
			string text = "== Role data ==";
			FieldInfo[] fields = GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (typeof(IEnumerable).IsAssignableFrom(fieldInfo.FieldType) && fieldInfo.FieldType != typeof(string))
				{
					text = $"{text}\n{fieldInfo.Name}:";
					if (fieldInfo.GetValue(this) == null)
					{
						continue;
					}
					foreach (object item in (IEnumerable)fieldInfo.GetValue(this))
					{
						if (typeof(IEnumerable).IsAssignableFrom(item.GetType()) && item.GetType() != typeof(string))
						{
							text = $"{text} [";
							int[] array = (int[])item;
							foreach (int num in array)
							{
								text = $"{text} {num} ";
							}
							text = $"{text}] ";
						}
						else
						{
							text = $"{text} {item}";
						}
					}
				}
				else
				{
					text = $"{text}\n{fieldInfo.Name}: {fieldInfo.GetValue(this)}";
				}
			}
			PropertyInfo[] properties = GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (typeof(IEnumerable).IsAssignableFrom(propertyInfo.PropertyType) && propertyInfo.PropertyType != typeof(string))
				{
					text = $"{text}\n{propertyInfo.Name}:";
					if (propertyInfo.GetGetMethod().Invoke(this, null) == null)
					{
						continue;
					}
					foreach (object item2 in (IEnumerable)propertyInfo.GetGetMethod().Invoke(this, null))
					{
						text = $"{text} {item2}";
					}
				}
				else
				{
					text = $"{text}\n{propertyInfo.Name}: {propertyInfo.GetGetMethod().Invoke(this, null)}";
				}
			}
			Log.Debug(text);
		}

		public bool HasAnyQuartz()
		{
			for (int i = 0; i < quartz.Length; i++)
			{
				if (quartz[i] != 0)
				{
					return true;
				}
			}
			return false;
		}

		public bool HasMasterQuartz()
		{
			return (quartz[0] != 0) ? true : false;
		}

		public Quartz GetMasterQuartz()
		{
			Quartz result = null;
			if (HasMasterQuartz())
			{
				if (SingletonBase<PlayerOrbment>.Instance.HasOrbment(uid))
				{
					Game.Player.Orbment.Orbment orbment = SingletonBase<PlayerOrbment>.Instance.GetOrbment(uid);
					result = orbment.GetMasterQuartz();
				}
				else
				{
					ItemStruct itemStruct = new ItemStruct();
					itemStruct.Id = quartz[0];
					result = new Quartz(itemStruct);
				}
			}
			return result;
		}

		public List<R_DesignCraftLearningRow> GetAllPossibleCrafts()
		{
			List<R_DesignCraftLearningRow> list = new List<R_DesignCraftLearningRow>();
			if (CraftGroup == 0)
			{
				return list;
			}
			List<R_DesignCraftLearningRow> craftGroup = RTDesignUtil.CraftLearningForm.GetCraftGroup(CraftGroup);
			for (int i = 0; i < craftGroup.Count; i++)
			{
				R_DesignCraftLearningRow item = craftGroup[i];
				bool flag = true;
				for (int j = 0; j < item.Condition.Length; j++)
				{
					if (item.Condition[j] == CraftLearningCond.Avatar && item.Param[j, 0] != AvatarId)
					{
						flag = false;
					}
				}
				if (flag)
				{
					list.Add(item);
				}
			}
			list.Sort(SkillComparison);
			return list;
		}

		public void RoleUpdate(RoleData updateRole)
		{
			using (Dictionary<RoleAttribute, float>.Enumerator enumerator = updateRole._attribute.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					_attribute[enumerator.Current.Key] = enumerator.Current.Value;
				}
			}
		}

		public void OnStatusFlagChanged()
		{
			if (StatusFlag != null)
			{
				int value = 0;
				_isUnactionable = (StatusFlag.TryGetValue(RoleStatusFlag.Unactionable, out value) && value > 0) || (StatusFlag.TryGetValue(RoleStatusFlag.Chaos, out value) && value > 0) || (StatusFlag.TryGetValue(RoleStatusFlag.SingleTaunt, out value) && value > 0);
				_isBanCrafts = StatusFlag.TryGetValue(RoleStatusFlag.BanCrafts, out value) && value > 0;
			}
		}

		public bool HasStatusFlag(RoleStatusFlag statusFlag)
		{
			if (StatusFlag == null)
			{
				return false;
			}
			switch (statusFlag)
			{
			case RoleStatusFlag.BanCrafts:
				return _isBanCrafts;
			case RoleStatusFlag.Unactionable:
				return _isUnactionable;
			default:
			{
				int value = 0;
				if (!StatusFlag.TryGetValue(statusFlag, out value))
				{
					return false;
				}
				return value > 0;
			}
			}
		}

		public SkillInfoEffect GetSkillInfoEffect()
		{
			SkillInfoEffect skillInfoEffect = new SkillInfoEffect();
			skillInfoEffect.EpCostRate = new Dictionary<int, uint>(8)
			{
				{ 0, 100u },
				{
					1,
					(uint)_attribute[RoleAttribute.EarthEpCostRate]
				},
				{
					2,
					(uint)_attribute[RoleAttribute.WaterEpCostRate]
				},
				{
					3,
					(uint)_attribute[RoleAttribute.FireEpCostRate]
				},
				{
					4,
					(uint)_attribute[RoleAttribute.WindEpCostRate]
				},
				{
					5,
					(uint)_attribute[RoleAttribute.TimeEpCostRate]
				},
				{
					6,
					(uint)_attribute[RoleAttribute.SpaceEpCostRate]
				},
				{
					7,
					(uint)_attribute[RoleAttribute.MirageEpCostRate]
				}
			};
			skillInfoEffect.CpCostRate = _attribute[RoleAttribute.CpCostRate];
			skillInfoEffect.CpCostPoint = _attribute[RoleAttribute.CpCostPoint];
			skillInfoEffect.TarryRate = new Dictionary<int, int>();
			using (Dictionary<int, int>.Enumerator enumerator = SkillTarryChange.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					skillInfoEffect.TarryRate.Add(enumerator.Current.Key, Convert.ToInt32(enumerator.Current.Value));
				}
			}
			skillInfoEffect.SpellingTarry = new Dictionary<int, int>(SpellingTarryChange);
			skillInfoEffect.ItemRange = ItemRange;
			return skillInfoEffect;
		}

		public bool IsUnlockRelation()
		{
			return false;
		}

		public List<ResistStatusData> GetResistStatuses()
		{
			SetResistStatus();
			return new List<ResistStatusData>(_resistStatusDatas);
		}

		public RoleData GetVirtualRoleByLv(int lv, int newRoleId = 0)
		{
			RoleData roleData = CloneRole();
			if (newRoleId > 0)
			{
				roleData.id = newRoleId;
			}
			roleData.level = lv;
			roleData.OnConstructRole();
			return roleData;
		}

		public RoleData GetVirtualRoleByEquipment(EquipmentType equipmentType, int itemId, int lv = 0)
		{
			RoleData roleData = CloneRole();
			if (itemId > 0)
			{
				roleData.equipment[(int)equipmentType] = itemId;
				roleData.equipmentLv[(int)equipmentType] = lv;
			}
			roleData.OnConstructRole();
			return roleData;
		}

		public RoleData GetVirtualRoleByEquipmentItem(EquipmentItemType equipmentItemType, EquipmentItem equipmentItem)
		{
			RoleData roleData = CloneRole();
			if (roleData.GetEquipmentItem(equipmentItemType) == equipmentItem)
			{
				return roleData;
			}
			roleData.equipmentItem[equipmentItemType] = equipmentItem;
			roleData.OnConstructRole();
			return roleData;
		}

		public bool HasEquipment(EquipmentType type)
		{
			return (equipment[(int)type] != 0) ? true : false;
		}

		public bool HasEquipmentItem(EquipmentItemType type)
		{
			if (equipmentItem == null)
			{
				return false;
			}
			return GetEquipmentItem(type) != null;
		}

		public bool HasEquipmentItem()
		{
			foreach (EquipmentItem value in equipmentItem.Values)
			{
				if (value != null)
				{
					return true;
				}
			}
			return false;
		}

		public List<int> GetEquipmentItemGroups()
		{
			List<int> list = new List<int>();
			Array values = Enum.GetValues(typeof(EquipmentItemType));
			for (int i = 0; i < values.Length; i++)
			{
				EquipmentItemType type = (EquipmentItemType)(int)values.GetValue(i);
				EquipmentItem equipmentItem = GetEquipmentItem(type);
				if (equipmentItem != null)
				{
					int iRowId = equipmentItem.Id;
					R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(iRowId);
					if (!list.Contains(row.Param2))
					{
						list.Add(row.Param2);
					}
				}
			}
			return list;
		}

		public int GetEquipment(EquipmentType type)
		{
			if (equipment == null)
			{
				Log.Error("not a player role, id = %d", id);
				return 0;
			}
			return equipment[(int)type];
		}

		public EquipmentItem GetEquipmentItem(EquipmentItemType type)
		{
			if (equipmentItem == null)
			{
				return null;
			}
			if (!equipmentItem.ContainsKey(type))
			{
				equipmentItem.Add(type, null);
			}
			return equipmentItem[type];
		}

		public int GetEquipmentLv(EquipmentType type)
		{
			if (equipment == null)
			{
				Log.Error("not a player role, id = %d", id);
				return 0;
			}
			return equipmentLv[(int)type];
		}

		public int GetEquipUpgrade(EquipmentType equipmentType)
		{
			if (equipment == null)
			{
				Log.Error("not a player role, id = %d", id);
				return 0;
			}
			if (!RTDesignUtil.EquipmentForm.HasRow(equipment[(int)equipmentType]))
			{
				Log.Error("equipment id doesn't exist, id = {0}", equipment[(int)equipmentType]);
				return 0;
			}
			int num = RTDesignUtil.EquipmentForm.GetRow(equipment[(int)equipmentType]).EquipUpgrade + equipmentLv[(int)equipmentType];
			if (!RTDesignUtil.UpgradeForm.HasRow(num))
			{
				return 0;
			}
			return num;
		}

		public int GetEquipUpgradeCount(EquipmentType equipmentType)
		{
			if (equipment == null)
			{
				Log.Error("not a player role, id = %d", id);
				return 0;
			}
			if (!RTDesignUtil.EquipmentForm.HasRow(equipment[(int)equipmentType]))
			{
				Log.Error("equipment id doesn't exist, id = {0}", equipment[(int)equipmentType]);
				return 0;
			}
			int num = equipment[(int)equipmentType] % 100;
			int num2 = 0;
			if (num > 0)
			{
				num2 += (num - 1) * 10;
			}
			return num2 + equipmentLv[(int)equipmentType];
		}

		public bool IsEquipmentLvMax(EquipmentType equipmentType)
		{
			return equipmentLv[(int)equipmentType] >= 9;
		}

		public bool IsMasterWeapon(int itemId)
		{
			R_DesignEquipmentRow masterEquipment = GetMasterEquipment(EquipmentItemType.Weapon, itemId);
			if (!masterEquipment.IsAvailable())
			{
				return true;
			}
			if (FRoleRow.MasterWeapon == 0)
			{
				return true;
			}
			if (masterEquipment.SubType == 0)
			{
				return true;
			}
			return FRoleRow.MasterWeapon == masterEquipment.SubType;
		}

		public bool IsMasterArmor(int itemId)
		{
			R_DesignEquipmentRow masterEquipment = GetMasterEquipment(EquipmentItemType.Armor, itemId);
			if (!masterEquipment.IsAvailable())
			{
				return true;
			}
			if (FRoleRow.MasterArmor == 0)
			{
				return true;
			}
			if (masterEquipment.SubType == 0)
			{
				return true;
			}
			return FRoleRow.MasterArmor == masterEquipment.SubType;
		}

		public bool IsDedicated(EquipmentItem equipmentItem)
		{
			R_DesignEquipmentRow row = RTDesignUtil.EquipmentForm.GetRow(equipmentItem.EquipmentId);
			if (row.Master == 0)
			{
				return true;
			}
			return RoleGroup == row.Master;
		}

		public void InitAvatar()
		{
			Avatar = new Dictionary<int, int>();
			Avatar.Add(AvatarId, 0);
		}

		public int GetAvatarLevel(int avatarID)
		{
			return (!Avatar.ContainsKey(avatarID)) ? (-1) : Avatar[avatarID];
		}

		public int GetAvatarMaxLevel(int avatarID)
		{
			if (avatarID == 0)
			{
				return 0;
			}
			Dictionary<int, Dictionary<int, int>> dictionary = ((!RTDesignUtil.RoleForm.AvatarLookUp.ContainsKey(RoleGroup)) ? new Dictionary<int, Dictionary<int, int>>() : RTDesignUtil.RoleForm.AvatarLookUp[RoleGroup]);
			Dictionary<int, int> dictionary2 = ((!dictionary.ContainsKey(AvatarSwitchGroup)) ? new Dictionary<int, int>() : dictionary[AvatarSwitchGroup]);
			if (!dictionary2.ContainsKey(avatarID))
			{
				Log.Warn("invalid avatar ID {0} in role ID {1}", avatarID, id);
				return 0;
			}
			int iRowId = dictionary2[avatarID];
			return RTDesignUtil.RoleForm.GetRow(iRowId).AvatarLvMax;
		}

		public int GetAttrBonusPoint(RoleAttribute attr)
		{
			return GetAttrBonusPoint((int)attr);
		}

		public int GetAttrBonusPoint(int attrID)
		{
			return AttrBonus.ContainsKey(attrID) ? AttrBonus[attrID] : 0;
		}

		public int GetAttrBonusTotalPoint()
		{
			int num = 0;
			foreach (KeyValuePair<int, int> attrBonu in AttrBonus)
			{
				num += attrBonu.Value;
			}
			return num;
		}

		public string GetAttrBonusText()
		{
			int attrBonusTotalPoint = GetAttrBonusTotalPoint();
			return (attrBonusTotalPoint == 0) ? string.Empty : $"+{attrBonusTotalPoint}";
		}

		public void ResetSupAddValue()
		{
			DummySupAddHp = 0;
			DummySupAddEp = 0;
			DummySupAddStr = 0;
			DummySupAddAdf = 0;
			DummySupAddAts = 0;
			DummySupAddDef = 0;
		}

		private void SetBaseRole()
		{
			R_DesignRoleRow fRoleRow = FRoleRow;
			consumeContextFlag = fRoleRow.ConsumeContextFlag;
			aiPolicies = new int[fRoleRow.AiPolicies.Length];
			for (int i = 0; i < aiPolicies.Length; i++)
			{
				aiPolicies[i] = fRoleRow.AiPolicies[i];
			}
			faction = (EnTeam)fRoleRow.Faction;
			EarthAdd = fRoleRow.EarthAdd;
			WaterAdd = fRoleRow.WaterAdd;
			FireAdd = fRoleRow.FireAdd;
			WindAdd = fRoleRow.WindAdd;
			TimeAdd = fRoleRow.TimeAdd;
			SpaceAdd = fRoleRow.SpaceAdd;
			MirageAdd = fRoleRow.MirageAdd;
			BaseMov = fRoleRow.Mov;
			BaseRng = fRoleRow.Rng;
		}

		private void SetMobGrow(int lv, string uid)
		{
			R_DesignRoleRow fRoleRow = FRoleRow;
			level = lv;
			this.uid = uid;
			BaseMaxHp = Mathf.FloorToInt(fRoleRow.Hp + fRoleRow.Hpr * MobHpLv(lv));
			BaseMaxEp = fRoleRow.Ep;
			BaseStr = Mathf.FloorToInt(fRoleRow.Str + fRoleRow.Strr * (float)lv * 9.15f);
			BaseDef = Mathf.FloorToInt(fRoleRow.Def + fRoleRow.Defr * (Mathf.Pow(lv, 1.1f) + (float)lv * 3.75f + 15f));
			BaseAts = Mathf.FloorToInt(fRoleRow.Ats + fRoleRow.Atsr * (Mathf.Pow(lv, 1.1f) + (float)lv * 10f + 30f));
			BaseAdf = Mathf.FloorToInt(fRoleRow.Adf + (float)(level - 1) * fRoleRow.Adfr);
			BaseSpd = (int)MathUtil.SafeFloor(fRoleRow.Spd + (float)(level - 1) * fRoleRow.Spdr, 4);
			BaseDex = Mathf.FloorToInt(fRoleRow.Dex + (float)(level - 1) * fRoleRow.Dexr);
			BaseAgl = Mathf.FloorToInt(fRoleRow.Agl + (float)(level - 1) * fRoleRow.Aglr);
			ProvideExp = fRoleRow.Exp;
			MaxHp = BaseMaxHp;
			MaxEp = BaseMaxEp;
			Hp = MaxHp;
			Ep = MaxEp;
			Str = BaseStr;
			Def = BaseDef;
			Ats = BaseAts;
			Adf = BaseAdf;
			Spd = BaseSpd;
			Dex = BaseDex;
			Agl = BaseAgl;
			Mov = BaseMov;
			Rng = BaseRng;
			arts = new List<int>(fRoleRow.skills);
		}

		private static int SkillComparison(int x, int y)
		{
			R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(x);
			R_DesignSkillRow row2 = RTDesignUtil.SkillForm.GetRow(y);
			if (!row2.IsAvailable())
			{
				return 1;
			}
			if (!row.IsAvailable())
			{
				return -1;
			}
			if (row.Order > row2.Order)
			{
				return 1;
			}
			if (row.Order < row2.Order)
			{
				return -1;
			}
			return row.Id.CompareTo(row2.Id);
		}

		private int SkillComparison(R_DesignCraftLearningRow rowX, R_DesignCraftLearningRow rowY)
		{
			int skill = rowX.Skill;
			int skill2 = rowY.Skill;
			return SkillComparison(skill, skill2);
		}

		private void SetRoleGrow()
		{
			R_DesignRoleRow fRoleRow = FRoleRow;
			int lvMin = RTDesignUtil.LevelForm.GetRow(fRoleRow.LevelGroup).LvMin;
			int[][] quartzElements = GetQuartzElements(quartz);
			BaseMaxHp = Mathf.FloorToInt(fRoleRow.Hp + (float)(level - lvMin) * fRoleRow.Hpr * RoleGrowDefine.RARITY_GROW[fRoleRow.Rarity] * 25f);
			BaseMaxEp = fRoleRow.Ep;
			BaseStr = Mathf.FloorToInt(fRoleRow.Str + (float)(level - lvMin) * fRoleRow.Strr * RoleGrowDefine.RARITY_GROW[fRoleRow.Rarity]);
			BaseDef = Mathf.FloorToInt(fRoleRow.Def + (float)(level - lvMin) * fRoleRow.Defr * RoleGrowDefine.RARITY_GROW[fRoleRow.Rarity]);
			BaseAts = Mathf.FloorToInt(fRoleRow.Ats + (float)(level - lvMin) * fRoleRow.Atsr * RoleGrowDefine.RARITY_GROW[fRoleRow.Rarity]);
			BaseAdf = Mathf.FloorToInt(fRoleRow.Adf + (float)(level - lvMin) * fRoleRow.Adfr * RoleGrowDefine.RARITY_GROW[fRoleRow.Rarity]);
			BaseSpd = (int)MathUtil.SafeFloor(fRoleRow.Spd + (float)(level - lvMin) * fRoleRow.Spdr * RoleGrowDefine.RARITY_GROW[fRoleRow.Rarity], 4);
			BaseDex = Mathf.FloorToInt(fRoleRow.Dex + (float)(level - lvMin) * fRoleRow.Dexr * RoleGrowDefine.RARITY_GROW[fRoleRow.Rarity]);
			BaseAgl = Mathf.FloorToInt(fRoleRow.Agl + (float)(level - lvMin) * fRoleRow.Aglr * RoleGrowDefine.RARITY_GROW[fRoleRow.Rarity]);
			PotentailMaxEp = OrbmentUtil.GetOrbmentMaxEp(fRoleRow.Orbment);
			List<int[]> list = new List<int[]>();
			R_DesignOrbmentRow row = RTDesignUtil.OrbmentForm.GetRow(fRoleRow.Orbment);
			for (int i = 0; i < 4; i++)
			{
				if (row.HasLink(i))
				{
					list.Add(row.GetLink(i));
				}
			}
			elements = FetchOrbalElements(quartzElements, list.ToArray());
			arts = FetchOrbalArts(elements);
			arts.Sort(SkillComparison);
			if (this.craft != null)
			{
				SetCraft(this.craft);
			}
			else if (crafts != null)
			{
				Craft craft = new Craft(CraftGroup, crafts);
				crafts = craft.GetCrafts(Rarity, AvatarId, GetEquipmentItemGroups());
				SetDefaultScraft();
				crafts.Sort(SkillComparison);
			}
		}

		private void AttrPlus(Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> attrs, float rate = 1f)
		{
			using (Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>>.Enumerator enumerator = attrs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					using (Dictionary<Game.Player.Common.ValueType, int>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							AddAttribute(enumerator.Current.Key, enumerator2.Current.Key, (float)enumerator2.Current.Value * rate);
						}
					}
				}
			}
		}

		private void SetRoleFormula()
		{
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(id);
			_attribute = new Dictionary<RoleAttribute, float>(_baseAttribute, RoleAttributeComparer.CommInst);
			int num = 0;
			for (int i = 1; i <= 6; i++)
			{
				if (i < orbment.Length)
				{
					num += OrbmentUtil.GetSlotEp(row.Orbment, i, orbment[i]);
				}
			}
			MaxEp += num;
			int lv = (Avatar.ContainsKey(AvatarId) ? Avatar[AvatarId] : 0);
			AttrPlus(RTDesignUtil.AttributeUpForm.GetRow(AvatarBonus).GetAttrs(lv));
			AttrPlus(RTDesignUtil.RoleAttributeBonusRuleForm.GetAttrs(AttrBonus));
			if (equipmentLv == null)
			{
				equipmentLv = new int[3];
			}
			if (!RTDesignUtil.EquipmentForm.HasRow(equipment[0]))
			{
				equipment[0] = row.Weapon;
			}
			if (!RTDesignUtil.EquipmentForm.HasRow(equipment[1]))
			{
				equipment[1] = row.Armor;
			}
			if (equipment.Length >= 3 && !RTDesignUtil.ItemForm.HasRow(equipment[2]))
			{
				equipment[2] = 0;
			}
			AttrPlus(RTDesignUtil.EquipmentForm.GetRow(equipment[0]).GetEquipmentAttrs(equipmentLv[0]));
			AttrPlus(RTDesignUtil.EquipmentForm.GetRow(equipment[1]).GetEquipmentAttrs(equipmentLv[1]));
			if (equipment.Length >= 3 && RTDesignUtil.ItemForm.HasRow(equipment[2]))
			{
				R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(equipment[2]);
				AttrPlus(RTDesignUtil.EquipmentForm.GetRow(row2.Param1).GetEquipmentAttrs(equipmentLv[2]));
			}
			using (Dictionary<EquipmentItemType, EquipmentItem>.Enumerator enumerator = equipmentItem.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value == null)
					{
						continue;
					}
					if (enumerator.Current.Key == EquipmentItemType.Weapon && !IsMasterWeapon(enumerator.Current.Value.Id))
					{
						AttrPlus(enumerator.Current.Value.GetAttrs(), 0.7f);
					}
					else if (enumerator.Current.Key == EquipmentItemType.Armor && !IsMasterArmor(enumerator.Current.Value.Id))
					{
						AttrPlus(enumerator.Current.Value.GetAttrs(), 0.7f);
					}
					else
					{
						AttrPlus(enumerator.Current.Value.GetAttrs());
					}
					ItemStruct item = enumerator.Current.Value.GetItem();
					if (item == null)
					{
						continue;
					}
					if (R_DesignEquipmentForm.USE_EXTRA_ATTRS)
					{
						Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> eqExtraAttrs = item.GetEqExtraAttrs();
						if (eqExtraAttrs != null)
						{
							AttrPlus(eqExtraAttrs);
						}
					}
					if (R_DesignEquipmentForm.USE_ENCHANT_ATTRS)
					{
						Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> enchantAttrs = item.GetEnchantAttrs();
						if (enchantAttrs != null)
						{
							AttrPlus(enchantAttrs);
						}
					}
				}
			}
			for (int j = 0; j < quartz.Length; j++)
			{
				if (quartz[j] != 0 && RTDesignUtil.ItemForm.HasRow(quartz[j]))
				{
					R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(quartz[j]);
					R_DesignQuartzRow row3 = RTDesignUtil.QuartzForm.GetRow(row2.Param1);
					int minLv = OrbmentUtil.GetMinLv(quartz[j]);
					AttrPlus(row3.GetAttrs(quartzLv[j] - minLv));
				}
			}
			Dictionary<RoleAttribute, float> dictionary = CalculateKizunaAdditionPercent();
			AttrPlus(SingletonBase<PlayerStarPlate>.Instance.GetAttrs(uid, previewChangeSocketNum, starPlate));
			AttrPlus(SingletonBase<PlayerStarStone>.Instance.GetAttrs(previewStarStoneUID));
			foreach (RoleAttribute key in dictionary.Keys)
			{
				AddAttribute(key, Game.Player.Common.ValueType.Percent, dictionary[key]);
				_kizunaAdditionPercent = dictionary[key];
			}
			Hp = MaxHp;
			Ep = MaxEp;
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("avatarbonus") && RTDesignUtil.AvatarBonusGroupForm.AvatarBonusGroupLookUp.ContainsKey(RoleGroup))
			{
				AvatarBonusRank = 0;
				bool flag = true;
				R_DesignAvatarBonusGroupRow r_DesignAvatarBonusGroupRow = RTDesignUtil.AvatarBonusGroupForm.AvatarBonusGroupLookUp[RoleGroup];
				for (int k = 0; k < r_DesignAvatarBonusGroupRow.AvatarBonusIDs.Count; k++)
				{
					R_DesignAvatarBonusRow row4 = RTDesignUtil.AvatarBonusForm.GetRow(r_DesignAvatarBonusGroupRow.AvatarBonusIDs[k]);
					flag = row4.AvatarIDs != null && row4.AvatarIDs.Count > 0;
					for (int l = 0; l < row4.AvatarIDs.Count; l++)
					{
						if (!Avatar.ContainsKey(row4.AvatarIDs[l]))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						AvatarBonusRank++;
					}
				}
			}
			else
			{
				AvatarBonusRank = 0;
			}
		}

		private float MobHpLv(int lv)
		{
			if (lv <= 25)
			{
				return Mathf.Pow(lv, 1.8f) + (float)lv * 20f + 100f;
			}
			if (lv > 25)
			{
				return Mathf.Pow(lv, 1.6f) + (float)lv * 40f + 100f;
			}
			return 1f;
		}

		private int[][] GetQuartzElements(int[] quartz)
		{
			int[][] array = new int[quartz.Length][];
			for (int i = 0; i < quartz.Length; i++)
			{
				if (quartz[i] == 0 || !RTDesignUtil.ItemForm.HasRow(quartz[i]))
				{
					array[i] = null;
					continue;
				}
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(quartz[i]);
				Dictionary<int, int> dictionary = RTDesignUtil.QuartzForm.GetRow(row.Param1).GetElements();
				array[i] = new int[7]
				{
					dictionary.ContainsKey(1) ? dictionary[1] : 0,
					dictionary.ContainsKey(2) ? dictionary[2] : 0,
					dictionary.ContainsKey(3) ? dictionary[3] : 0,
					dictionary.ContainsKey(4) ? dictionary[4] : 0,
					dictionary.ContainsKey(5) ? dictionary[5] : 0,
					dictionary.ContainsKey(6) ? dictionary[6] : 0,
					dictionary.ContainsKey(7) ? dictionary[7] : 0
				};
			}
			return array;
		}

		private int[][] FetchOrbalElements(int[][] quartz, int[][] links)
		{
			int[][] array = new int[links.Length][];
			for (int i = 0; i < links.Length; i++)
			{
				int[] array2 = new int[7];
				for (int j = 0; j < links[i].Length; j++)
				{
					if (quartz[links[i][j]] != null)
					{
						array2 = IntArrayPlus(array2, quartz[links[i][j]]);
					}
				}
				array[i] = array2;
			}
			return array;
		}

		private List<int> FetchOrbalArts(int[][] elements)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < RTDesignUtil.SkillForm.Arts.Count; i++)
			{
				int num = RTDesignUtil.SkillForm.Arts[i];
				int[] skillElementsNeed = RTDesignUtil.SkillForm.GetSkillElementsNeed(num);
				if (skillElementsNeed == null || skillElementsNeed.Length <= 0)
				{
					continue;
				}
				for (int j = 0; j < elements.Length; j++)
				{
					bool flag = true;
					for (int k = 0; k < elements[j].Length; k++)
					{
						if (elements[j][k] < skillElementsNeed[k])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list.Add(num);
						break;
					}
				}
			}
			return list;
		}

		private void SetDefaultScraft()
		{
			if (defaultScraft != 0 || crafts == null)
			{
				return;
			}
			for (int i = 0; i < crafts.Count; i++)
			{
				if (RTDesignUtil.SkillForm.GetRow(crafts[i]).SubType == EnSubType.SCraft)
				{
					defaultScraft = crafts[i];
					break;
				}
			}
		}

		private int[] IntArrayPlus(int[] array1, int[] array2)
		{
			int[] array3 = new int[array1.Length];
			for (int i = 0; i < array1.Length; i++)
			{
				array3[i] = array1[i] + array2[i];
			}
			return array3;
		}

		private void SetResistStatus()
		{
			if (_resistStatusDatas != null)
			{
				return;
			}
			_resistStatusDatas = new List<ResistStatusData>();
			if (!RTDesignUtil.StatusGroupForm.HasGroup(StatusResistOnView))
			{
				return;
			}
			StatusGroup group = RTDesignUtil.StatusGroupForm.GetGroup(StatusResistOnView);
			foreach (StatusGroupCriterion item in group.IterateCriterion())
			{
				if (item.HasId())
				{
					R_DesignStatusRow row = RTDesignUtil.StatusForm.GetRow(item.Id);
					if (row.HasIcon())
					{
						_resistStatusDatas.Add(new ResistStatusData(row.Name, row.Icon, item.GetParam(0)));
					}
				}
			}
			_resistStatusDatas.Sort(StatusDataComparer);
		}

		private static int StatusDataComparer(ResistStatusData x, ResistStatusData y)
		{
			if (x.Id > y.Id)
			{
				return 1;
			}
			if (x.Id < y.Id)
			{
				return -1;
			}
			return 0;
		}

		private Dictionary<RoleAttribute, float> CalculateKizunaAdditionPercent()
		{
			Dictionary<RoleAttribute, float> dictionary = new Dictionary<RoleAttribute, float>(RoleAttributeComparer.CommInst);
			for (int i = 0; i < KizunaAdditionType.ADDITION_TYPE.Length; i++)
			{
				dictionary.Add(KizunaAdditionType.ADDITION_TYPE[i], 0f);
			}
			for (int j = 0; j < KizunaMembersScore.Count; j++)
			{
				int roleScore = KizunaMembersScore[j];
				float additionPercent = RTDesignUtil.KizunaBaseAdditionForm.GetAdditionPercent(roleScore);
				Dictionary<RoleAttribute, float> dictionary2;
				Dictionary<RoleAttribute, float> dictionary3 = (dictionary2 = dictionary);
				RoleAttribute key;
				RoleAttribute key2 = (key = RoleAttribute.Adf);
				float num = dictionary2[key];
				dictionary3[key2] = num + additionPercent;
				Dictionary<RoleAttribute, float> dictionary4;
				Dictionary<RoleAttribute, float> dictionary5 = (dictionary4 = dictionary);
				RoleAttribute key3 = (key = RoleAttribute.Ats);
				num = dictionary4[key];
				dictionary5[key3] = num + additionPercent;
				Dictionary<RoleAttribute, float> dictionary6;
				Dictionary<RoleAttribute, float> dictionary7 = (dictionary6 = dictionary);
				RoleAttribute key4 = (key = RoleAttribute.Str);
				num = dictionary6[key];
				dictionary7[key4] = num + additionPercent;
				Dictionary<RoleAttribute, float> dictionary8;
				Dictionary<RoleAttribute, float> dictionary9 = (dictionary8 = dictionary);
				RoleAttribute key5 = (key = RoleAttribute.Def);
				num = dictionary8[key];
				dictionary9[key5] = num + additionPercent;
			}
			return dictionary;
		}

		private R_DesignEquipmentRow GetMasterEquipment(EquipmentItemType equipmentItemType, int itemId)
		{
			if (!RTDesignUtil.ItemForm.HasRow(itemId))
			{
				Log.Error("item id is not exist {0}", itemId);
				return default(R_DesignEquipmentRow);
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!RTDesignUtil.EquipmentForm.HasRow(row.Param1))
			{
				Log.Error("item id is not an equipment {0}", itemId);
				return default(R_DesignEquipmentRow);
			}
			R_DesignEquipmentRow row2 = RTDesignUtil.EquipmentForm.GetRow(row.Param1);
			if (row2.MainType != (int)equipmentItemType)
			{
				Log.Error("item id {0} type and equipment type {1} are not matched", itemId, equipmentItemType);
				return default(R_DesignEquipmentRow);
			}
			return row2;
		}
	}
}

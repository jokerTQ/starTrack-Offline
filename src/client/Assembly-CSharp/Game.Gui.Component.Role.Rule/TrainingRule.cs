using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Util;
using Game.Design;
using Game.Player.EndlessTower;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class TrainingRule : UIRoleRule
	{
		public enum OperationStatus
		{
			Pass = 0,
			LeadingRole = 1,
			SupportingRole = 2,
			Locked = 3,
			InTeam = 4,
			InExpedition = 5,
			InProduction = 6,
			InCabin = 7,
			InconsumableByFlag = 8,
			NonRegular = 9,
			IsKizunaMember = 10,
			HasKizunaMember = 11,
			IsBaseRole = 12,
			IsConsumeRole = 13,
			SelectableCountMax = 14,
			BaseRoleLevelMax = 15,
			InConquering = 18,
			NonLegendCatalyst = 19,
			NotCraftUp = 20,
			CantEatLegendRole = 21,
			InEndlessTower = 22
		}

		private readonly int _MAX_NUMBER_TO_CONSUME = 5;

		public UIRoleData BaseRole { get; set; }

		public List<UIRoleData> ConsumeRoles { get; set; }

		public bool SelectingBase { get; set; }

		public bool LevelMax { get; set; }

		public int RedundantExp { get; set; }

		public bool FilterCraft { get; set; }

		public bool HasAnyCraftUpgrade => GetCraftUpgradableCount(BaseRole) > 0 && GetCraftUpgradableCountViaConsumeRoles(BaseRole, ConsumeRoles) > 0;

		public bool HasCraftMaterial()
		{
			for (int i = 0; i < ConsumeRoles.Count; i++)
			{
				if (BitwiseFlagHelper.HasFlag((int)ConsumeRoles[i].Role.Catalyst, 2))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasAttrBonusMaterial()
		{
			for (int i = 0; i < ConsumeRoles.Count; i++)
			{
				if (BitwiseFlagHelper.HasFlag((int)ConsumeRoles[i].Role.Catalyst, 8))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasLegendMaterial()
		{
			for (int i = 0; i < ConsumeRoles.Count; i++)
			{
				if (BitwiseFlagHelper.HasFlag((int)ConsumeRoles[i].Role.Catalyst, 16))
				{
					return true;
				}
			}
			return false;
		}

		public bool NeedShowAura()
		{
			List<R_DesignCraftLearningRow> craftGroup = RTDesignUtil.CraftLearningForm.GetCraftGroup(BaseRole.Role.CraftGroup);
			R_DesignCraftLearningRow r_DesignCraftLearningRow = default(R_DesignCraftLearningRow);
			bool flag = false;
			bool flag2 = SingletonBase<PlayerRole>.Instance.GetCraft(BaseRole.Role.CraftGroup).IsLearnedAura();
			for (int i = 0; i < craftGroup.Count; i++)
			{
				for (int j = 0; j < craftGroup[i].Condition.Length; j++)
				{
					if (craftGroup[i].Condition[j] != CraftLearningCond.Aura)
					{
						continue;
					}
					r_DesignCraftLearningRow = craftGroup[i];
					for (int k = 0; k < r_DesignCraftLearningRow.Condition.Length; k++)
					{
						if (r_DesignCraftLearningRow.Condition[k] == CraftLearningCond.Rarity)
						{
							flag = BaseRole.Role.Rarity >= r_DesignCraftLearningRow.Param[k, 0];
							break;
						}
					}
					break;
				}
				if (r_DesignCraftLearningRow.IsAvailable())
				{
					break;
				}
			}
			return !flag2 && !flag;
		}

		public bool IsUsingAuraMatirial()
		{
			int auraActivatableCountViaConsumeRoles = GetAuraActivatableCountViaConsumeRoles(ConsumeRoles);
			return auraActivatableCountViaConsumeRoles > 0;
		}

		public OperationStatus GetBaseOperationStatus(RoleData role)
		{
			return GetBaseFilterStatus(role);
		}

		public OperationStatus GetConsumeOperationStatus(RoleData role)
		{
			if (IsSelectedBaseRole(role))
			{
				return OperationStatus.IsBaseRole;
			}
			if (IsSelectedConsumeRole(role))
			{
				return OperationStatus.IsConsumeRole;
			}
			OperationStatus consumeFilterStatus = GetConsumeFilterStatus(role);
			if (consumeFilterStatus != 0)
			{
				return consumeFilterStatus;
			}
			if (ConsumeRoles.Count >= _MAX_NUMBER_TO_CONSUME)
			{
				return OperationStatus.SelectableCountMax;
			}
			return OperationStatus.Pass;
		}

		public void Reset()
		{
			if (ConsumeRoles != null)
			{
				ConsumeRoles.Clear();
			}
			BaseRole = null;
			ConsumeRoles = new List<UIRoleData>();
			SelectingBase = true;
			LevelMax = false;
			RedundantExp = 0;
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = ((!SelectingBase) ? (GetConsumeFilterStatus(data.Role) != OperationStatus.Pass) : (GetBaseFilterStatus(data.Role) != OperationStatus.Pass));
			if (IsSelectedBaseRole(data.Role))
			{
				return Define.Normal | Define.MainSelect;
			}
			if (IsSelectedConsumeRole(data.Role))
			{
				return Define.Normal | Define.Select;
			}
			if (data.IsFiltered)
			{
				return Define.Normal | UIRoleType.Mask;
			}
			if (!SelectingBase && ConsumeRoles.Count >= _MAX_NUMBER_TO_CONSUME)
			{
				return Define.Normal | UIRoleType.Mask;
			}
			return Define.Normal;
		}

		private OperationStatus GetBaseFilterStatus(RoleData role)
		{
			if (role.IsOnExpedition(isReal: true))
			{
				return OperationStatus.InExpedition;
			}
			return OperationStatus.Pass;
		}

		private OperationStatus GetConsumeFilterStatus(RoleData role)
		{
			if (BaseRole.Role.Rank == RoleRank.LE && !BitwiseFlagHelper.HasFlag((int)role.Catalyst, 16) && role.Rank != RoleRank.LE)
			{
				return OperationStatus.NonLegendCatalyst;
			}
			if (BaseRole.Role.Rank != RoleRank.LE && !BitwiseFlagHelper.HasFlag((int)BaseRole.Role.Catalyst, 16) && (BitwiseFlagHelper.HasFlag((int)role.Catalyst, 16) || role.Rank == RoleRank.LE))
			{
				return OperationStatus.CantEatLegendRole;
			}
			if ((BaseRole.Role.id == 21 || BaseRole.Role.id == 31) && (role.id == 85001 || role.id == 85002))
			{
				return OperationStatus.CantEatLegendRole;
			}
			if ((BaseRole.Role.id == 85001 || BaseRole.Role.id == 85002) && (role.id == 21 || role.id == 31))
			{
				return OperationStatus.NonLegendCatalyst;
			}
			if (role.roleType == RoleType.LeadingRole)
			{
				return OperationStatus.LeadingRole;
			}
			if (role.roleType == RoleType.SupportingRole)
			{
				return OperationStatus.SupportingRole;
			}
			if (role.locked)
			{
				return OperationStatus.Locked;
			}
			if (role.IsInTeam(isReal: true))
			{
				return OperationStatus.InTeam;
			}
			if (role.IsOnExpedition(isReal: true))
			{
				return OperationStatus.InExpedition;
			}
			if (role.IsOnProduction(isReal: true))
			{
				return OperationStatus.InProduction;
			}
			if (role.IsInCabin(isReal: true))
			{
				return OperationStatus.InCabin;
			}
			if (!role.IsConsumable(RoleConsumeContextFlag.ConsumeOnTrain))
			{
				return OperationStatus.InconsumableByFlag;
			}
			if (role.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (role.HasKizunaMember)
			{
				return OperationStatus.HasKizunaMember;
			}
			if (SingletonBase<PlayerRole>.Instance.IsRoleAttendingConquering(role.uid))
			{
				return OperationStatus.InConquering;
			}
			if (FilterCraft && !IsMaterialToUpgradeCraft(BaseRole.Role, role))
			{
				return OperationStatus.NotCraftUp;
			}
			if (SingletonBase<PlayerEndlessTower>.Instance.IsInTeamMembers(role.uid))
			{
				return OperationStatus.InEndlessTower;
			}
			if (LevelMax)
			{
				int auraActivatableCount = GetAuraActivatableCount(BaseRole);
				int auraActivatableCountViaConsumeRoles = GetAuraActivatableCountViaConsumeRoles(ConsumeRoles);
				bool flag = auraActivatableCount - auraActivatableCountViaConsumeRoles > 0;
				bool flag2 = IsMaterialToActivateAura(role);
				bool flag3 = flag && flag2;
				int num = ((!flag) ? (auraActivatableCountViaConsumeRoles - auraActivatableCount) : 0);
				int craftUpgradableCount = GetCraftUpgradableCount(BaseRole);
				int craftUpgradableCountViaConsumeRoles = GetCraftUpgradableCountViaConsumeRoles(BaseRole, ConsumeRoles);
				bool flag4 = craftUpgradableCount - num - craftUpgradableCountViaConsumeRoles > 0;
				bool flag5 = IsMaterialToUpgradeCraft(BaseRole.Role, role);
				bool flag6 = flag4 && (flag5 || flag2);
				bool flag7 = CanProvideAttrBonus(role);
				if (!flag6 && !flag3 && !flag7)
				{
					return OperationStatus.BaseRoleLevelMax;
				}
			}
			return OperationStatus.Pass;
		}

		private bool IsSelectedBaseRole(RoleData role)
		{
			if (BaseRole == null)
			{
				return false;
			}
			return BaseRole.Role == role;
		}

		private bool IsSelectedConsumeRole(RoleData role)
		{
			for (int i = 0; i < ConsumeRoles.Count; i++)
			{
				if (ConsumeRoles[i].Role == role)
				{
					return true;
				}
			}
			return false;
		}

		private int GetCraftUpgradableCountViaConsumeRoles(UIRoleData baseRole, List<UIRoleData> consumeRoles)
		{
			if (baseRole == null || baseRole.Role == null)
			{
				return 0;
			}
			if (consumeRoles == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < consumeRoles.Count; i++)
			{
				if (IsMaterialToUpgradeCraft(baseRole.Role, consumeRoles[i].Role))
				{
					num++;
				}
			}
			return num;
		}

		private int GetCraftUpgradableCount(UIRoleData role)
		{
			if (role == null || role.Role == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < role.Role.crafts.Count; i++)
			{
				int num2 = role.Role.crafts[i];
				if (RTDesignUtil.SkillForm.HasRow(num2))
				{
					int skillLV = RTDesignUtil.SkillForm.GetRow(num2).SkillLV;
					int maximumLevelInGroupBySkillID = RTDesignUtil.SkillForm.GetMaximumLevelInGroupBySkillID(num2);
					num += maximumLevelInGroupBySkillID - skillLV;
				}
			}
			return num;
		}

		private bool IsMaterialToUpgradeCraft(RoleData baseRole, RoleData consumeRole)
		{
			if (baseRole == null)
			{
				return false;
			}
			if (consumeRole == null)
			{
				return false;
			}
			return consumeRole.RoleGroup == baseRole.RoleGroup || BitwiseFlagHelper.HasFlag((int)consumeRole.Catalyst, 2);
		}

		private int GetAuraActivatableCountViaConsumeRoles(List<UIRoleData> consumeRoles)
		{
			if (consumeRoles == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < consumeRoles.Count; i++)
			{
				if (IsMaterialToActivateAura(consumeRoles[i].Role))
				{
					num++;
				}
			}
			return num;
		}

		private int GetAuraActivatableCount(UIRoleData role)
		{
			if (role == null || role.Role == null)
			{
				return 0;
			}
			return SingletonBase<PlayerRole>.Instance.GetCraft(role.Role.CraftGroup)?.GetActivatableAuras(role.Role.Rarity, role.Role.AvatarId, role.Role.GetEquipmentItemGroups()).Count ?? 0;
		}

		private bool IsMaterialToActivateAura(RoleData consumeRole)
		{
			if (consumeRole == null)
			{
				return false;
			}
			return BitwiseFlagHelper.HasFlag((int)consumeRole.Catalyst, 4);
		}

		private bool CanProvideAttrBonus(RoleData consumeRole)
		{
			if (BitwiseFlagHelper.HasFlag((int)consumeRole.Catalyst, 8))
			{
				return true;
			}
			return false;
		}
	}
}

using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Util;
using Game.Design;
using Game.Player.EndlessTower;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class AdvancingRule : UIRoleRule
	{
		public enum OperationStatus
		{
			Pass,
			LeadingRole,
			SupportingRole,
			Locked,
			InTeam,
			InExpedition,
			InProduction,
			InCabin,
			InconsumableByFlag,
			NonRegular,
			IsKizunaMember,
			HasKizunaMember,
			BaseIsNotLevelMax,
			SelectableCountMax,
			IsBaseRole,
			IsConsumeRole,
			BaseInadvancable,
			IncorrectConsumable,
			InConquering,
			NonLegendCatalyst,
			CantEatLegendRole,
			elementNotTheSame,
			InEndlessTower
		}

		public UIRoleData BaseRole { get; set; }

		public List<UIRoleData> ConsumeRoles { get; set; }

		public bool SelectingBase { get; set; }

		public bool IsNormalType { get; set; }

		public int ConsumableCount { get; set; }

		public RoleData NextRole { get; set; }

		public void Reset()
		{
			if (ConsumeRoles != null)
			{
				ConsumeRoles.Clear();
			}
			ConsumeRoles = new List<UIRoleData>();
			BaseRole = null;
			SelectingBase = true;
			ConsumableCount = 0;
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
			consumeFilterStatus = GetConsumeSelectStatus(role);
			if (consumeFilterStatus != 0)
			{
				return consumeFilterStatus;
			}
			return OperationStatus.Pass;
		}

		public bool HasBonusChanceMaterial()
		{
			for (int i = 0; i < ConsumeRoles.Count; i++)
			{
				if (BitwiseFlagHelper.HasFlag((int)ConsumeRoles[i].Role.Catalyst, 1))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasSpecialBonusChanceMaterial()
		{
			for (int i = 0; i < ConsumeRoles.Count; i++)
			{
				R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(BaseRole.Role.id);
				if (row.RoleGroup != ConsumeRoles[i].Role.RoleGroup && row.SpecialUpgradeRoles.Contains(ConsumeRoles[i].Role.id))
				{
					return true;
				}
			}
			return false;
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = ((!SelectingBase) ? (GetConsumeFilterStatus(data.Role) != OperationStatus.Pass) : (GetBaseFilterStatus(data.Role) != OperationStatus.Pass));
			UIRoleType uIRoleType;
			if (IsSelectedBaseRole(data.Role))
			{
				uIRoleType = Define.Normal | Define.MainSelect;
			}
			else if (IsSelectedConsumeRole(data.Role))
			{
				uIRoleType = Define.Normal | Define.Select;
			}
			else if (data.IsFiltered)
			{
				uIRoleType = Define.Normal | UIRoleType.Mask;
			}
			else if (!SelectingBase && GetConsumeSelectStatus(data.Role) != 0)
			{
				uIRoleType = Define.Normal | UIRoleType.Mask;
			}
			else
			{
				uIRoleType = Define.Normal;
				if (BaseRole != null && IsNormalType && BaseRole.Role.Rarity >= 6 && BaseRole.Role.Element != data.Role.Element)
				{
					uIRoleType = Define.Normal | UIRoleType.Mask;
				}
			}
			if ((!IsNormalType) ? SingletonBase<PlayerRole>.Instance.IsRoleSpecialAdvancable(data.Role) : SingletonBase<PlayerRole>.Instance.IsRoleNormalAdvancable(data.Role))
			{
				uIRoleType |= UIRoleType.Notify;
			}
			return uIRoleType;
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
			if (!IsBaseRoleAdvancable())
			{
				return OperationStatus.BaseInadvancable;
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
			if (!role.IsConsumable(RoleConsumeContextFlag.ConsumeOnAdvance))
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
			if (SingletonBase<PlayerEndlessTower>.Instance.IsInTeamMembers(role.uid))
			{
				return OperationStatus.InEndlessTower;
			}
			if (IsNormalType)
			{
				if (!IsNormalConsumable(role) || IsSpecialConsumable(role))
				{
					return OperationStatus.IncorrectConsumable;
				}
			}
			else if (!IsSpecialConsumable(role))
			{
				return OperationStatus.IncorrectConsumable;
			}
			if (BaseRole != null && IsNormalType && BaseRole.Role.Rarity >= 6 && BaseRole.Role.Element != role.Element)
			{
				return OperationStatus.elementNotTheSame;
			}
			return OperationStatus.Pass;
		}

		private OperationStatus GetConsumeSelectStatus(RoleData role)
		{
			if (BaseRole.Role.level != BaseRole.Role.LevelMax)
			{
				return OperationStatus.BaseIsNotLevelMax;
			}
			if (ConsumeRoles.Count >= ConsumableCount)
			{
				return OperationStatus.SelectableCountMax;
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
			if (ConsumeRoles != null)
			{
				for (int i = 0; i < ConsumeRoles.Count; i++)
				{
					if (ConsumeRoles[i].Role == role)
					{
						return true;
					}
				}
			}
			return false;
		}

		private bool IsBaseRoleAdvancable()
		{
			if (BaseRole == null)
			{
				return false;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(BaseRole.Role.id);
			return (!IsNormalType) ? (row.SpecialNext != 0) : (row.Next != 0);
		}

		private bool IsNormalConsumable(RoleData role)
		{
			if (BaseRole == null)
			{
				return false;
			}
			return BaseRole.Role.Rarity == role.Rarity;
		}

		private bool IsSpecialConsumable(RoleData role)
		{
			if (BaseRole == null)
			{
				return false;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(BaseRole.Role.id);
			if (row.SpecialUpgradeRoles.Contains(role.id))
			{
				return true;
			}
			R_DesignRoleRow row2 = RTDesignUtil.RoleForm.GetRow(role.id);
			return row.RoleGroup == row2.RoleGroup && row.SpecialUpgradeMaterialRank != 0 && row2.SpecialUpgradeMaterialRank != 0 && row.SpecialUpgradeMaterialRank >= row2.SpecialUpgradeMaterialRank;
		}
	}
}

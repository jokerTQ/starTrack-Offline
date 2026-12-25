using Game.Design;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class RoleReturnRule : UIRoleRule
	{
		public enum OperationStatus
		{
			Pass,
			Locked,
			InTeam,
			InExpedition,
			InProduction,
			InCabin,
			NonRegular,
			IsKizunaMember,
			HasKizunaMember,
			IsBaseRole,
			InConquering,
			NotUpperSSR,
			IsLegend
		}

		public UIRoleData BaseRole { get; set; }

		public bool SelectingBase { get; set; }

		public RoleData NextRole { get; set; }

		public void Reset()
		{
			BaseRole = null;
			SelectingBase = true;
			NextRole = null;
		}

		public OperationStatus GetBaseOperationStatus(RoleData role)
		{
			return GetBaseFilterStatus(role);
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = GetBaseFilterStatus(data.Role) != OperationStatus.Pass;
			if (IsSelectedBaseRole(data.Role))
			{
				return Define.Normal | Define.MainSelect;
			}
			if (data.IsFiltered)
			{
				return Define.Normal | UIRoleType.Mask;
			}
			if (!SelectingBase)
			{
				return Define.Normal | UIRoleType.Mask;
			}
			return Define.Normal;
		}

		private OperationStatus GetBaseFilterStatus(RoleData role)
		{
			if (IsSelectedBaseRole(role))
			{
				return OperationStatus.IsBaseRole;
			}
			if (role.NonRegular)
			{
				return OperationStatus.NonRegular;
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
			if (role.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (role.HasKizunaMember)
			{
				return OperationStatus.HasKizunaMember;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(role.id);
			if (row.Rarity < 5)
			{
				return OperationStatus.NotUpperSSR;
			}
			if (row.ReturnType < 0)
			{
				return OperationStatus.IsLegend;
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

		private bool IsRoleReturnable(RoleData role)
		{
			if (role == null)
			{
				return false;
			}
			return RTDesignUtil.RoleForm.GetRow(role.id).Rarity >= 5;
		}
	}
}

using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class EquipmentUpgradeTeamMenuRole : TeamMenuRule
	{
		protected override UIRoleType OnParse(UIRoleData data)
		{
			UIRoleType uIRoleType = base.OnParse(data);
			if (data.Role.NonRegular)
			{
				uIRoleType |= UIRoleType.Mask;
			}
			return uIRoleType;
		}

		protected override void OnRoleSelect(RoleData role)
		{
			if (role.NonRegular)
			{
				BR.GSceneMgr.ShowConfirmMsg(1208, null);
			}
			else
			{
				base.OnRoleSelect(role);
			}
		}

		protected override bool CheckIsFiltered(RoleData role)
		{
			return base.CheckIsFiltered(role) || role.NonRegular;
		}
	}
}

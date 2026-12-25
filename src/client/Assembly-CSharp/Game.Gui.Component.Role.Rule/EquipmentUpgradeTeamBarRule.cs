using Game.Core.Common;
using Game.Player.Backpack;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class EquipmentUpgradeTeamBarRule : TeamBarRule
	{
		protected override bool CheckHasNotify(UIRoleData role)
		{
			if (role == null)
			{
				return false;
			}
			if (role.Role == null)
			{
				return false;
			}
			if (SingletonBase<PlayerBackpack>.Instance.CheckCanUpgrade(role.Role.uid, EquipmentType.Weapon))
			{
				return true;
			}
			if (SingletonBase<PlayerBackpack>.Instance.CheckCanUpgrade(role.Role.uid, EquipmentType.Armor))
			{
				return true;
			}
			return false;
		}
	}
}

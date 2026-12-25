using Game.Core.Common;
using Game.Core.Scene;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class StarPlateTeamMenuRule : TeamMenuRule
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
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(1215, null);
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

namespace Game.Gui.Component.Role.Rule
{
	public class GivingTeamBarRule : TeamBarRule
	{
		private readonly int _SYU_JIN_KOU_ROLE_GROUP = 201;

		protected override UIRoleType OnParse(UIRoleData data)
		{
			UIRoleType uIRoleType = base.OnParse(data);
			if (data == null || data.Role == null)
			{
				uIRoleType |= UIRoleType.HideButton;
			}
			else if (data.Role.RoleGroup == _SYU_JIN_KOU_ROLE_GROUP)
			{
				uIRoleType |= UIRoleType.Mask;
				uIRoleType |= UIRoleType.HideButton;
			}
			return uIRoleType;
		}
	}
}

namespace Game.Gui.Component.Role.Rule
{
	public class TeamBarRule : UIRoleRule
	{
		protected override UIRoleType OnParse(UIRoleData data)
		{
			return (!CheckHasNotify(data)) ? Define.Normal : (Define.Normal | UIRoleType.Notify);
		}

		protected virtual bool CheckHasNotify(UIRoleData data)
		{
			return false;
		}
	}
}

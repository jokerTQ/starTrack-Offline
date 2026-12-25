using Game.Core.Common;
using Game.Player.Role;

namespace Game.Common.Checker
{
	public class RoleChecker : CheckerHandler
	{
		public override int Type => 8;

		protected override bool OnExecute(CheckerArgs args)
		{
			if (SingletonBase<PlayerRole>.Instance.IsRoleOverflow(args.ShowMsg))
			{
				return false;
			}
			return true;
		}
	}
}

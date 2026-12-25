using Game.Core.Common;
using Game.Player.Mail;

namespace Game.Common.Checker
{
	public class MailChecker : CheckerHandler
	{
		public override int Type => 16;

		protected override bool OnExecute(CheckerArgs args)
		{
			if (SingletonBase<PlayerMail>.Instance.IsMailFull)
			{
				if (args.ShowMsg)
				{
					BR.GSceneMgr.ShowConfirmMsg(8513, null);
				}
				return false;
			}
			return true;
		}
	}
}

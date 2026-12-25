using Game.Core.Common;
using Game.Player.Battle;
using Game.Tool.Pattern.Command;

namespace Game.Common.Notifier
{
	public class CheckNotInBattle : ICommandChecker
	{
		public bool CheckExecutable()
		{
			return SingletonBase<PlayerBattle>.Instance.EndOfReward;
		}
	}
}

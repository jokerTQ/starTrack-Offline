using System.Collections.Generic;
using Game.Core.Common;

namespace Game.Player.Dungeon.Handler
{
	public class RewardHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			PlayerDungeon.RpcLog(cmd, intargs, strargs);
			SingletonBase<PlayerDungeon>.Instance.RewardHolder.SetData(cmd, intargs, strargs);
		}
	}
}

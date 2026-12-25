using System.Collections.Generic;
using Game.Core.Common;

namespace Game.Player.Dungeon.Handler
{
	public class ReplyInstanceListHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			PlayerDungeon.RpcLog(cmd, intargs, strargs);
			SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.AccessList(intargs[0], strargs[0]);
			PlayerDungeon.Dispatch(8);
		}
	}
}

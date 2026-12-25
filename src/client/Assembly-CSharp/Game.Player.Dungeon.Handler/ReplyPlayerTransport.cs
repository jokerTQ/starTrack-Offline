using System.Collections.Generic;
using Game.Core.Common;

namespace Game.Player.Dungeon.Handler
{
	public class ReplyPlayerTransport : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			int targetUid = intargs[0];
			int transportSourceUid = intargs[1];
			SingletonBase<PlayerDungeon>.Instance.TransportSourceUid = transportSourceUid;
			PlayerDungeon.Dispatch(40, new PlayerDungeonEvent(new PlayerTransportEvent(targetUid)));
		}
	}
}

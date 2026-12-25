using System.Collections.Generic;
using Game.Core.Common.Json;

namespace Game.Player.Dungeon.Handler
{
	public class PlayerBehaviorStatusHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			List<int> obj = null;
			JsonSerializationUtil.DeserializeObject(strargs[0], ref obj);
			bool isAdd = cmd == 519;
			PlayerDungeon.Dispatch(24, new PlayerDungeonEvent(new PlayerUpdateStatusEvent(obj, isAdd)));
		}
	}
}

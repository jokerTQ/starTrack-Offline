using System.Collections.Generic;

namespace Game.Player.Dungeon.Handler
{
	public class ReplyGameStart : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			PlayerDungeon.Dispatch(32);
		}
	}
}

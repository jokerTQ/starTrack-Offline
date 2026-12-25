using System.Collections.Generic;

namespace Game.Player.Dungeon.Handler
{
	public interface IRpcHandler
	{
		void Handle(int cmd, List<int> intargs, List<string> strargs);
	}
}

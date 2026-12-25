using System.Collections.Generic;
using Game.Core.Common;

namespace Game.Player.Dungeon.Handler
{
	public class InteractTriggerCached : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			SingletonBase<PlayerDungeon>.Instance.InteractTriggerCached = true;
		}
	}
}

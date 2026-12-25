using System.Collections.Generic;

namespace Game.Player.Dungeon.Handler
{
	public class BattleEndTriggerHandler : BaseInteractHandler
	{
		protected override int GetEventType()
		{
			return 20;
		}

		protected override ReplyInteractEvent OnHandle(int cmd, List<int> intargs, List<string> strargs, ReplyInteractEvent evt)
		{
			PlayerDungeon.Dispatch(20);
			return evt;
		}
	}
}

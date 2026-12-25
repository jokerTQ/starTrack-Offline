using System.Collections.Generic;

namespace Game.Player.Dungeon.Handler
{
	public class LeavePressureHandler : BaseInteractHandler
	{
		protected override int GetEventType()
		{
			return 37;
		}

		protected override ReplyInteractEvent OnHandle(int cmd, List<int> intargs, List<string> strargs, ReplyInteractEvent evt)
		{
			if (intargs != null && intargs.Count > 0)
			{
				evt.InteractArgsList.Add(new InteractArgument(intargs));
			}
			return evt;
		}
	}
}

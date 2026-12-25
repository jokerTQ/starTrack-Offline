using System.Collections.Generic;

namespace Game.Player.Dungeon
{
	public class ReplyInteractEvent
	{
		public List<InteractArgument> InteractArgsList { get; private set; }

		public ReplyInteractEvent()
		{
			InteractArgsList = new List<InteractArgument>();
		}
	}
}

using System.Collections.Generic;

namespace Game.Player.Dungeon
{
	public class StringArgContent
	{
		public List<string> Args { get; set; }

		public StringArgContent(List<string> args = null)
		{
			Args = args;
		}
	}
}

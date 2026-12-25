using System.Collections.Generic;
using TitanUtil;

namespace Game.Player.Dungeon.Handler
{
	public class DefaultHandler : IRpcHandler
	{
		public static readonly IRpcHandler Handler = new DefaultHandler();

		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			Log.Warn($"empty rpc handler cmd {cmd}");
		}
	}
}

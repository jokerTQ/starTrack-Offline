using System.Collections.Generic;
using Game.Common;
using Game.Core.Common.Json;

namespace Game.Player.Dungeon.Handler
{
	public class ReplyWipeOutHandler : IRpcHandler
	{
		private PlayerDungeonEvent _evt = new PlayerDungeonEvent();

		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			GiftBoxResultInfo obj = GiftBoxResultInfo.Empty;
			if (strargs.Count > 0 && strargs[0] != null)
			{
				JsonSerializationUtil.DeserializeObject(strargs[0], ref obj);
			}
			_evt.SetContent(new ReplyWipeOutEvent(obj));
			PlayerDungeon.Dispatch(41, _evt);
		}
	}
}

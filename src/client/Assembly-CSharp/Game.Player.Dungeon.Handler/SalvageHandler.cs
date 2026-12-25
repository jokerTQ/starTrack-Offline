using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;

namespace Game.Player.Dungeon.Handler
{
	public class SalvageHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			PlayerDungeon.RpcLog(cmd, intargs, strargs);
			string uid = intargs[0].ToString();
			int result = 0;
			int.TryParse(strargs[0], out result);
			GiftBoxResultInfo obj = null;
			if (!string.IsNullOrEmpty(strargs[1]))
			{
				JsonSerializationUtil.DeserializeObject(strargs[1], ref obj);
			}
			List<int> obj2 = null;
			if (!string.IsNullOrEmpty(strargs[2]))
			{
				JsonSerializationUtil.DeserializeObject(strargs[2], ref obj2);
			}
			SingletonBase<PlayerDungeon>.Instance.SalvageHolder.AddInfo(uid, result, obj, obj2);
		}
	}
}

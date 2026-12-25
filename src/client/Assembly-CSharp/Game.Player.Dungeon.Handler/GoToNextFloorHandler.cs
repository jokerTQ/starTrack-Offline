using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Player.Dungeon.Converter;

namespace Game.Player.Dungeon.Handler
{
	public class GoToNextFloorHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			PlayerDungeon.RpcLog(cmd, intargs, strargs);
			SingletonBase<PlayerDungeon>.Instance.NewSectionFloorInfo = BuildStageFloorInfo(strargs[0]);
			SingletonBase<PlayerDungeon>.Instance.IsReconnect = false;
			SingletonBase<PlayerDungeon>.Instance.SalvageHolder.Clear();
			SingletonBase<PlayerDungeon>.Instance.CurInstance = intargs[1];
			if (SingletonBase<PlayerDungeon>.Instance.NewSectionFloorInfo != null)
			{
				SingletonBase<PlayerDungeon>.Instance.NewSectionFloorInfo.InvokeByInteract = intargs[0] == 1;
			}
			PlayerDungeon.Dispatch(49);
		}

		private SectionFloorInfo BuildStageFloorInfo(string jsonStr)
		{
			SectionFloorInfo obj = null;
			if (!JsonSerializationUtil.DeserializeObject(jsonStr, ref obj, new SectionFloorInfoConverter()))
			{
				obj = SectionFloorInfo.Empty;
			}
			return obj;
		}
	}
}

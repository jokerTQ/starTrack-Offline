using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.General;
using TitanUtil;

namespace Game.Player.Dungeon.Handler
{
	public class InfoDumpHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			if (!SingletonBase<PlayerDungeon>.Instance.IsInGame)
			{
				return;
			}
			try
			{
				SectionFloorInfo sectionFloorInfo = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo;
				List<string> list = new List<string>();
				list.Add(SingletonBase<PlayerGeneral>.Instance.Uid);
				list.Add(SingletonBase<PlayerDungeon>.Instance.CurInstance.ToString());
				list.Add(sectionFloorInfo.SectionId.ToString());
				list.Add(sectionFloorInfo.FloorName);
				list.Add(sectionFloorInfo.FloorId.ToString());
				Log.Info("Dump dungeon info server info:{0}, client info:{1}", IListExtension.ToString(strargs), IListExtension.ToString(list));
			}
			catch (Exception ex)
			{
				Log.Warn("InfoDumpHandler fail:{0}", ex.Message);
			}
		}
	}
}

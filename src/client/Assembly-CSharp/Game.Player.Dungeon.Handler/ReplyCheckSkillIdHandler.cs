using System.Collections.Generic;
using Dungeon2;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Gui.Panel;

namespace Game.Player.Dungeon.Handler
{
	public class ReplyCheckSkillIdHandler : IRpcHandler
	{
		private const string _emptyArray = "[]";

		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			SingletonBase<PlayerDungeon>.Instance.WaitCheckSkillIdRPC = false;
			if (string.IsNullOrEmpty(strargs[0]) || strargs[0] == "[]")
			{
				BR.GCorePanelMgr.LaunchPanel("panel_dungeon_buff", PanelAnchor.Center, delegate
				{
					PanelDungeonBuff panel2 = BR.GCorePanelMgr.GetPanel<PanelDungeonBuff>();
					panel2.OpenBuffStatus(null);
				}, PanelControlOption.ActivePanel);
				return;
			}
			Dictionary<int, int> skillIdGroup = new Dictionary<int, int>();
			JsonSerializationUtil.DeserializeObject(strargs[0], ref skillIdGroup);
			BR.GCorePanelMgr.LaunchPanel("panel_dungeon_buff", PanelAnchor.Center, delegate
			{
				PanelDungeonBuff panel = BR.GCorePanelMgr.GetPanel<PanelDungeonBuff>();
				panel.OpenBuffStatus(skillIdGroup);
			}, PanelControlOption.ActivePanel);
		}
	}
}

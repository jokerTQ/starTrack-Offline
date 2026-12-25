using System.Collections.Generic;

namespace Game.Common
{
	public static class PanelResDefine
	{
		private static List<string> _panels = new List<string>
		{
			"panel_orbment", "panel_role", "panel_role_training", "panel_role_advancing", "panel_role_formation", "panel_role_return", "panel_dungeon_prepare", "panel_campaign", "panel_notifier", "panel_dungeon_select",
			"panel_challenge", "panel_eqptupgrade", "panel_market", "panel_shop", "panel_identify", "panel_mailbox", "panel_charexchange", "panel_inventory", "panel_world_event_info", "panel_craftupgrade",
			"panel_reward_report", "panel_show_npc_info", "panel_iapmenu", "panel_mall", "panel_aprecharge", "panel_tool_tip"
		};

		public static List<string> GetPanelNames()
		{
			return new List<string>(_panels);
		}
	}
}

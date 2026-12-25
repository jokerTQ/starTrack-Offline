using System;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Panel
{
	public static class PanelUtil
	{
		public static void LaunchPanel(string panelName, PanelAnchor anchor = PanelAnchor.Center, ResCbAcquire<PanelRes> cb = null, PanelControlOption option = PanelControlOption.ActivePanel, int layer = -1, PanelGroup group = PanelGroup.GameUI, params object[] args)
		{
			if (!BR.GCorePanelMgr.HasPanel(panelName))
			{
				BR.GPanelMgr.RegPureNeedShow("Open" + panelName);
				BR.GCorePanelMgr.LaunchPanel(panelName, anchor, cb, option, layer, group, args);
			}
			else
			{
				BR.GCorePanelMgr.LaunchPanel(panelName, anchor, cb, option, layer, group, args);
			}
		}

		private static void ResCallNothing(PanelRes resObj, ExceptionBase resException, object[] args)
		{
		}

		public static void CheckToLaunchPanel(string panelName, PanelAnchor panelAnchor, Action callback, PanelControlOption option = PanelControlOption.ActivePanel, int iLayer = -1, params object[] args)
		{
			ResCbAcquire<PanelRes> cb = ResCallNothing;
			if (callback != null)
			{
				cb = delegate
				{
					try
					{
						if (callback != null)
						{
							callback();
						}
					}
					catch (Exception ex)
					{
						Debug.LogError(panelName + " CheckToLaunchPanel callback error : " + ex.Message + ex.StackTrace);
					}
				};
			}
			if (BR.GCorePanelMgr.GetPanel(panelName) == null)
			{
				BR.GCorePanelMgr.LaunchPanel(panelName, panelAnchor, cb, option, iLayer, PanelGroup.GameUI, args);
				return;
			}
			BR.GCorePanelMgr.OpenPanel(panelName, panelAnchor, option, iLayer);
			callback();
		}

		public static void CheckLaunchPanelBeforeDo(string strPanelName, PanelAnchor anchor, PanelControlOption option, Action actBeforeDo, Action actAfterDo = null)
		{
			if (!BR.GCorePanelMgr.GetPanel(strPanelName))
			{
				BR.GCorePanelMgr.AddBeforeEnableDo(strPanelName, actBeforeDo);
			}
			else
			{
				actBeforeDo?.Invoke();
			}
			if (actAfterDo != null)
			{
				BR.GCorePanelMgr.AddAfterEnableDo(strPanelName, actAfterDo);
			}
			BR.GCorePanelMgr.LaunchPanel(strPanelName, anchor, option);
		}

		public static void CheckPanelToDo(string strPanelName, Action actDo)
		{
			if (BR.GCorePanelMgr.GetPanel(strPanelName) != null)
			{
				actDo?.Invoke();
			}
			else
			{
				BR.GCorePanelMgr.AddAfterEnableDo(strPanelName, actDo);
			}
		}

		public static string GetModuleByPanel(string strPanelName)
		{
			switch (strPanelName)
			{
			case "panel_beginner_carnival":
				return "PlayerBeginnerCarnival";
			case "panel_bridge":
				return "PlayerAirship";
			case "panel_challenge":
				return "PlayerChallenge";
			case "panel_main_chat":
				return "PlayerChatRoom";
			case "panel_charexchange":
				return "PlayerRoleShop";
			case "panel_colosseum":
				return "PlayerArena";
			case "panel_conquering":
				return "PlayerConquering";
			case "panel_tower":
				return "PlayerEndlessTower";
			case "panel_gacha":
				return "PlayerGacha";
			case "panel_mailbox":
				return "PlayerMail";
			case "panel_mall":
				return "PlayerMall";
			case "panel_market":
				return "PlayerMarket";
			case "panel_orbment":
				return "PlayerOrbment";
			case "panel_quickbattle":
				return "PlayerTrainingEvent";
			case "panel_raid":
				return "PlayerRaid";
			case "panel_shop":
				return "PlayerShop";
			default:
				return string.Empty;
			}
		}

		public static bool CanPanelOpen(string strPanelName)
		{
			string moduleByPanel = GetModuleByPanel(strPanelName);
			if (string.IsNullOrEmpty(moduleByPanel) || RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey(moduleByPanel))
			{
				return true;
			}
			return false;
		}
	}
}

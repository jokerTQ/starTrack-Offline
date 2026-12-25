using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Util;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public class PanelTool
	{
		private static bool _IS_LOADING_PANEL_OPEN;

		public static void ForcedClosePanel(string panelName)
		{
			PanelBase panel = SingletonBase<PanelManager>.Instance.GetPanel(panelName);
			if (panel != null && panel.IsActive)
			{
				SingletonBase<PanelManager>.Instance.ClosePanel(panelName);
			}
		}

		public static bool isOpenPanel(string panelName)
		{
			PanelBase panel = SingletonBase<PanelManager>.Instance.GetPanel(panelName);
			if (panel != null && panel.IsActive)
			{
				return true;
			}
			return false;
		}

		public static void SetPanelToTheParent(GameObject panelGo, GameObject parent)
		{
			if (!(parent == null))
			{
				panelGo.transform.SetParent(parent.transform, worldPositionStays: false);
				if (!IsLayerIncludeDefineList(panelGo.layer))
				{
					NGUITools.SetLayer(panelGo, parent.gameObject.layer);
				}
			}
		}

		public static int GetPanelMaxDepth(PanelBase topPanel)
		{
			int num = 0;
			if (topPanel == null)
			{
				return num;
			}
			UIPanel[] componentsInChildren = topPanel.gameObject.GetComponentsInChildren<UIPanel>(includeInactive: true);
			foreach (UIPanel uIPanel in componentsInChildren)
			{
				if (uIPanel.depth > num)
				{
					num = uIPanel.depth;
				}
			}
			return num;
		}

		public static int GetPanelMinDepth(PanelBase topPanel)
		{
			int num = 0;
			if (topPanel == null)
			{
				return num;
			}
			UIPanel[] componentsInChildren = topPanel.gameObject.GetComponentsInChildren<UIPanel>(includeInactive: true);
			foreach (UIPanel uIPanel in componentsInChildren)
			{
				if (uIPanel.depth < num)
				{
					num = uIPanel.depth;
				}
			}
			return num;
		}

		public static int AdjustLayerIndex(int layer, int maxLayer)
		{
			int num = layer;
			if (num < 0)
			{
				return maxLayer;
			}
			if (num > maxLayer)
			{
				num = maxLayer;
			}
			return num;
		}

		public static void OpenSystemMsgPanel()
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_sysmsg", PanelAnchor.Center, PanelControlOption.ActivePanel, 1100, PanelGroup.GameTopUI);
		}

		public static void OpenLoadingPanel(string loadingName = "panel_loading", PanelAnchor anchor = PanelAnchor.Center)
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel(loadingName, anchor, PanelControlOption.ActivePanel, 999, PanelGroup.GameTopUI);
			_IS_LOADING_PANEL_OPEN = true;
		}

		public static void OpenLoadingPanel(bool showLoading, string loadingName = "panel_loading", PanelAnchor anchor = PanelAnchor.Center)
		{
			object[] args = new object[1] { showLoading };
			BR.GCorePanelMgr.LaunchPanel(loadingName, PanelAnchor.Center, null, PanelControlOption.ActivePanel, 999, PanelGroup.GameTopUI, args);
			_IS_LOADING_PANEL_OPEN = true;
		}

		public static void CloseLoadingPanel(string panelName)
		{
			SingletonBase<PanelManager>.Instance.ClosePanel(panelName);
			_IS_LOADING_PANEL_OPEN = false;
		}

		public static bool IsLoadingPanelOpen()
		{
			return _IS_LOADING_PANEL_OPEN;
		}

		public static string GetDefaultPanelName(bool showLoading)
		{
			return (!showLoading) ? string.Empty : "panel_loading";
		}

		private static bool IsLayerIncludeDefineList(int layer)
		{
			List<int> mainCameraCullingMask = SingletonBase<PanelManager>.Instance.GetMainCameraCullingMask();
			bool result = false;
			int flag = 2 << layer - 1;
			for (int i = 0; i < mainCameraCullingMask.Count; i++)
			{
				int values = mainCameraCullingMask[i];
				if (BitwiseFlagHelper.HasFlag(values, flag))
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}
}

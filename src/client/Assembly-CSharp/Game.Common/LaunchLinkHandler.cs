using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Scene;
using Game.Player.Quest;
using Game.Player.Trigger;
using Game.Scene;

namespace Game.Common
{
	public class LaunchLinkHandler : SingletonBase<LaunchLinkHandler>
	{
		public const int TRIGGER_NONE = 0;

		private static bool _isFirstLaunch = true;

		private SceneExploration _sceneExploration;

		private SubSceneDistrict _sceneDistrict;

		private List<string> _keepNameList;

		private int _triggerID;

		private void Awake()
		{
			RegisterLaunchLinkCallback(LaunchLinkHandle);
		}

		public void ExecuteLaunchLink()
		{
			if (_isFirstLaunch)
			{
				_isFirstLaunch = false;
				HandleLaunchLink(GetLinkValue(), isFirstLaunch: true);
			}
		}

		private void LaunchLinkHandle(int link)
		{
			HandleLaunchLink(link);
		}

		private void HandleLaunchLink(int link, bool isFirstLaunch = false)
		{
			if (QuestUtil.GetStatus(101) != QuestStatus.Completed || BR.GSceneMgr.GetCurSceneName() != "exploration" || BR.GSceneMgr.GetCurSubSceneName() == "battle")
			{
				return;
			}
			if (_sceneExploration == null)
			{
				_sceneExploration = SceneExploration.Instance;
			}
			if (_sceneExploration.IsSubSceneSwitching() && !isFirstLaunch)
			{
				return;
			}
			if (_sceneDistrict == null)
			{
				_sceneDistrict = _sceneExploration.GetSubScene<SubSceneDistrict>();
				if (_sceneDistrict == null)
				{
					return;
				}
			}
			if (link != 0)
			{
				_triggerID = link;
				LinkToDistrict(TriggerAction, isFirstLaunch);
			}
		}

		private void LinkToDistrict(Action<SceneEvent> action, bool isFirstLaunch)
		{
			if (!isFirstLaunch)
			{
				RemoveActivePanels();
				_sceneDistrict.Dispatcher.AddNotExistListener(4, action);
				_sceneExploration.ChangeToDistrict();
			}
			else
			{
				action(new SceneEvent());
			}
		}

		private void RemoveActivePanels()
		{
			BR.GPanelMgr.RemoveAllReturnEvent();
			if (_keepNameList == null)
			{
				_keepNameList = new List<string> { "panel_marquee", "panel_main_menubtn", "panel_main_background", "panel_main_chardemo", "panel_district", "panel_main_areaname", "panel_main_option", "panel_main_chat" };
			}
			List<string> allActivePanelNames = BR.GCorePanelMgr.GetAllActivePanelNames();
			if (allActivePanelNames == null)
			{
				return;
			}
			for (int i = 0; i < allActivePanelNames.Count; i++)
			{
				string text = allActivePanelNames[i];
				if (!_keepNameList.Contains(text))
				{
					BR.GCorePanelMgr.RemovePanel(text);
				}
			}
		}

		private void TriggerAction(SceneEvent e)
		{
			if (TriggerUtil.IsTriggerable(_triggerID))
			{
				SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(_triggerID);
			}
			_sceneDistrict.Dispatcher.RemoveExistListener(4, TriggerAction);
		}

		private static void RegisterLaunchLinkCallback(Action<int> func)
		{
		}

		private static int GetLinkValue()
		{
			return 0;
		}
	}
}

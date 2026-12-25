using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Scene.Module;
using Game.Profile;
using MovementEffects;
using TitanUtil;

namespace Game.Core.Scene
{
	public class SceneManager : SingletonBase<SceneManager>
	{
		private MainSceneSwitcher _sceneSwitcher;

		private SysMsgHandler _msgHandler;

		private MemoryChecker _memoryChecker;

		public MemoryChecker MemoryChecker => _memoryChecker;

		private void Awake()
		{
			_sceneSwitcher = base.gameObject.GetOrAddComponent<MainSceneSwitcher>();
			_msgHandler = new SysMsgHandler();
		}

		private void OnDestroy()
		{
			_sceneSwitcher.Clear();
			Timing.KillCoroutines(GetInstanceID());
			if (_memoryChecker != null)
			{
				_memoryChecker.Report();
			}
		}

		public void SwitchScene(string sceneName, float sceneProgressProportion = 0.5f, bool useUnloadOnUsed = true)
		{
			SwitchScene(sceneName, showLoading: true, sceneProgressProportion, useUnloadOnUsed);
		}

		public void SwitchScene(string sceneName, bool showLoading, float sceneProgressProportion = 0.5f, bool useUnloadOnUsed = true)
		{
			string loadingPanel = "panel_loading";
			if (showLoading)
			{
				SwitchScene(sceneName, loadingPanel, sceneProgressProportion, useUnloadOnUsed);
			}
			else
			{
				SwitchScene(sceneName, showLoading, loadingPanel, sceneProgressProportion, useUnloadOnUsed);
			}
		}

		public void SwitchScene(string sceneName, string loadingPanel, float sceneProgressProportion = 0.5f, bool useUnloadOnUsed = true)
		{
			try
			{
				SwitcherSetting setting = new SwitcherSetting(sceneName, loadingPanel, sceneProgressProportion, useUnloadOnUsed);
				_sceneSwitcher.StartSwitch(setting);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "*Scene Manager exception :=> Source: {0}", ex.Source);
			}
		}

		public void SwitchScene(string sceneName, bool showLoading, string loadingPanel, float sceneProgressProportion = 0.5f, bool useUnloadOnUsed = true)
		{
			try
			{
				SwitcherSetting setting = new SwitcherSetting(sceneName, loadingPanel, sceneProgressProportion, useUnloadOnUsed);
				_sceneSwitcher.StartSwitch(setting, showLoading);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "*Scene Manager exception :=> Source: {0}", ex.Source);
			}
		}

		public bool SceneIsSwitching()
		{
			return _sceneSwitcher.IsLoading || _sceneSwitcher.PanelLoading != null;
		}

		public void SetCurScene(SceneBase sceneScript)
		{
			_sceneSwitcher.SetCurScene(sceneScript);
		}

		public string GetCurSceneName()
		{
			return (!(_sceneSwitcher.CurScene == null)) ? _sceneSwitcher.CurScene.SceneName : string.Empty;
		}

		public string GetCurSubSceneName()
		{
			if (_sceneSwitcher == null)
			{
				return string.Empty;
			}
			MainSceneBase mainSceneBase = _sceneSwitcher.CurScene as MainSceneBase;
			if (!mainSceneBase)
			{
				return string.Empty;
			}
			if (!mainSceneBase.CurSubScene)
			{
				return string.Empty;
			}
			return mainSceneBase.CurSubScene.SceneName;
		}

		public T GetCurScene<T>() where T : SceneBase
		{
			if (_sceneSwitcher == null)
			{
				return (T)null;
			}
			if (_sceneSwitcher.CurScene.GetType() != typeof(T))
			{
				return (T)(_sceneSwitcher.CurScene as MainSceneBase).CurSubScene;
			}
			return (T)_sceneSwitcher.CurScene;
		}

		public void EnableScene()
		{
			_sceneSwitcher.EndSwitchScene();
		}

		public bool IsNextSubSceneName(string strSceneName)
		{
			if (!_sceneSwitcher || !_sceneSwitcher.CurScene || !(_sceneSwitcher.CurScene is MainSceneBase))
			{
				return false;
			}
			SceneBase handlingNextSubScene = (_sceneSwitcher.CurScene as MainSceneBase).HandlingNextSubScene;
			return handlingNextSubScene != null && handlingNextSubScene.SceneName.Equals(strSceneName);
		}

		public void ShowConfirmMsg(int contentID, Action<UnitSettingOption[]> confirmCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmMsg(contentID, confirmCb, contentArgs);
		}

		public void ShowConfirmMsg(string strMsg, Action<UnitSettingOption[]> confirmCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmMsg(strMsg, confirmCb, contentArgs);
		}

		public void ShowConfirmMsg(string strMsg, string confirmMsg, Action<UnitSettingOption[]> confirmCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmMsg(strMsg, confirmMsg, confirmCb, contentArgs);
		}

		public void ShowConfirmCacelMsg(int contentID, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmAndCancelMsg(contentID, confirmCb, cancelCb, contentArgs);
		}

		public void ShowConfirmCacelMsg(string strMsg, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmAndCancelMsg(strMsg, confirmCb, cancelCb, contentArgs);
		}

		public void ShowConfirmCacelMsg(int contentID, bool isDimmerBg, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmAndCancelMsg(contentID, isDimmerBg, confirmCb, cancelCb, contentArgs);
		}

		public void ShowConfirmCacelMsg(int contentID, int confirmId, int cancelId, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmAndCancelMsg(contentID, confirmId, cancelId, confirmCb, cancelCb, contentArgs);
		}

		public void ShowConfirmCacelMsg(string strMsg, string confirmMsg, string cancelMsg, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmAndCancelMsg(strMsg, confirmMsg, cancelMsg, confirmCb, cancelCb, contentArgs);
		}

		public void ShowAutoCloseMsg(int contentID, float time, Action<UnitSettingOption[]> cb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowAutoCloseMsg(contentID, time, cb, contentArgs);
		}

		public void ShowConfirmMsgDailyNotify(int contentID, string key, Action<UnitSettingOption[]> confirmCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmMsg(contentID, confirmCb, contentArgs);
		}

		public void ShowConfirmCacelMsgDailyNotify(int contentID, string key, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			_msgHandler.ShowConfirmAndCancelMsgDailyNotify(contentID, key, confirmCb, cancelCb, contentArgs);
		}

		public void ShowMaintainMsg(string strMsg, Action<UnitSettingOption[]> cancelCb, Action<UnitSettingOption[]> confirmCb, string url)
		{
			_msgHandler.ShowMaintainMsg(strMsg, cancelCb, confirmCb, url);
		}

		public void CloseSysMsg()
		{
			_msgHandler.CloseMsg();
		}
	}
}

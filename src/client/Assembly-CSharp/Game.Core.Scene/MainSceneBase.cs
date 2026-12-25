using System;
using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Core.Scene.Module;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Scene
{
	public abstract class MainSceneBase : SceneBase
	{
		private SubSceneSwitcher _sceneSwitcher;

		private ScenesHolder _scenesHolder;

		private SceneBase _mTmpNextSubScene;

		public float PanelLoadingProgress { get; set; }

		public Action OnPanelProgressChanged { get; set; }

		public override string SceneName => Application.loadedLevelName;

		public SceneBase CurSubScene => _sceneSwitcher.CurScene;

		public SceneBase HandlingNextSubScene => _mTmpNextSubScene;

		protected override ISceneHandler CreateHandler()
		{
			return new MainSceneHandler();
		}

		protected override SceneProgressRecorder CreateLoader()
		{
			return new MainSceneProgressRecorder(_scenesHolder);
		}

		protected override void OnHandlerInit()
		{
			_sceneSwitcher = ((MainSceneHandler)sceneHandler).SceneSwitcher;
			_scenesHolder = ((MainSceneHandler)sceneHandler).ScenesHolder;
			base.Dispatcher.AddNotExistListener(3, OnMainSceneDestroyed);
			OnSceneCreate();
			((MainSceneHandler)sceneHandler).MainScenePanelCtrl.CreateScenePanels();
			Timing.RunCoroutine(CoroutinePanelLoading());
		}

		private void OnMainSceneDestroyed(SceneEvent evt)
		{
			base.Dispatcher.RemoveExistListener(3, OnMainSceneDestroyed);
			OnSceneDestroy();
			_scenesHolder.Clear();
			_sceneSwitcher.Clear();
			_sceneSwitcher = null;
			_scenesHolder = null;
		}

		private IEnumerator<float> CoroutinePanelLoading()
		{
			PanelLoadingProgress = 0f;
			int loadingPanelCount = 1;
			int totalPanelCount = GetTotalPanelCount();
			while (loadingPanelCount > 0)
			{
				loadingPanelCount = ((MainSceneHandler)sceneHandler).MainScenePanelCtrl.GetLoadingPanelCount();
				for (int i = 0; i < GetSubSceneCount(); i++)
				{
					ScenePanelCtrl subScenePanelCtrl = ((SubSceneBase)GetSubScene(i)).GetSubScenePanelCtrl();
					loadingPanelCount += subScenePanelCtrl.GetLoadingPanelCount();
				}
				if (totalPanelCount == 0)
				{
					PanelLoadingProgress = 1f;
				}
				else
				{
					PanelLoadingProgress = (float)(totalPanelCount - loadingPanelCount) / (float)totalPanelCount;
				}
				if (OnPanelProgressChanged != null)
				{
					OnPanelProgressChanged();
				}
				yield return Timing.WaitForSeconds(0.5f);
			}
			OnPanelLoaded();
		}

		private int GetTotalPanelCount()
		{
			int num = ((MainSceneHandler)sceneHandler).MainScenePanelCtrl.GetPanelCount();
			for (int i = 0; i < GetSubSceneCount(); i++)
			{
				ScenePanelCtrl subScenePanelCtrl = ((SubSceneBase)GetSubScene(i)).GetSubScenePanelCtrl();
				num += subScenePanelCtrl.GetPanelCount();
			}
			return num;
		}

		public bool IsSubSceneSwitching()
		{
			return (bool)_sceneSwitcher && _sceneSwitcher.IsRunning();
		}

		protected void AddToScenePanel(string panelName, PanelAnchor anchor, bool activeWhenStart, bool reservePrototype = false, int layer = -1, PanelGroup group = PanelGroup.GameUI)
		{
			((MainSceneHandler)sceneHandler).MainScenePanelCtrl.AddPanel(panelName, anchor, activeWhenStart, reservePrototype, layer, group);
		}

		protected void AddSwitchSubSceneEvent(string sourceSubScene, Action<SceneEvent> cb)
		{
			SubSceneBase subSceneBase = (SubSceneBase)GetSubScene(sourceSubScene);
			if (subSceneBase != null)
			{
				subSceneBase.Dispatcher.AddNotExistListener(1, cb);
			}
		}

		protected void RemoveSwitchSubSceneEvent(string sourceSubScene, Action<SceneEvent> cb)
		{
			SubSceneBase subSceneBase = (SubSceneBase)GetSubScene(sourceSubScene);
			if (subSceneBase != null)
			{
				subSceneBase.Dispatcher.RemoveExistListener(1, cb);
			}
		}

		public SceneBase GetSubScene(string name)
		{
			if (_scenesHolder == null)
			{
				return null;
			}
			return _scenesHolder.GetSubScene(name);
		}

		public T GetSubScene<T>() where T : SceneBase
		{
			if (_scenesHolder == null)
			{
				return (T)null;
			}
			return _scenesHolder.GetSubScene<T>();
		}

		public SceneBase GetSubScene(int idx)
		{
			if (_scenesHolder == null)
			{
				return null;
			}
			return _scenesHolder.GetSubScene(idx);
		}

		public int GetSubSceneCount()
		{
			if (_scenesHolder == null)
			{
				return 0;
			}
			return _scenesHolder.GetScenesAmount();
		}

		protected void PreloadAndSwitchSubScene(string subSceneName, string loadingPanel = "panel_loading")
		{
			SwitchSubScene(subSceneName, loadingPanel, preload: true);
		}

		protected void SwitchSubScene(string subSceneName, bool showLoading)
		{
			SwitchSubScene(subSceneName, PanelTool.GetDefaultPanelName(showLoading));
		}

		protected void SwitchSubScene(string subSceneName, string loadingPanel = "panel_loading", bool preload = false)
		{
			SceneBase subScene = GetSubScene(subSceneName);
			if (CurSubScene != null && CurSubScene.SceneName == subSceneName)
			{
				Log.Warn("current subscene is \"{0}\", and user switch it again", subSceneName);
			}
			_mTmpNextSubScene = subScene;
			if (subScene == null)
			{
				Log.Warn("This main scene({0}) doesn't has sub scene({1}).", SceneName, subSceneName);
			}
			else
			{
				ExcuteSwitchSubScene(subSceneName, loadingPanel, preload);
			}
		}

		private void ExcuteSwitchSubScene(string subSceneName, string loadingPanel, bool preload = false)
		{
			try
			{
				string loadingPanelName = loadingPanel;
				if (loadingPanel != string.Empty && BR.GSceneMgr.SceneIsSwitching())
				{
					Log.Warn("main scene is still switching, please wait main scene switch done & {0}, {1}", " after, you can switch scene with loading panel", "system will AUTO cancel loading panel when switch sub scene");
					loadingPanelName = string.Empty;
				}
				SwitcherSetting setting = new SwitcherSetting(subSceneName, loadingPanelName, PanelAnchor.Center, preload);
				_sceneSwitcher.StartSwitch(setting);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "*Main SceneBase exception :=> Source: {0}", ex.Source);
			}
		}

		protected void CloseSubScene(string subSceneName)
		{
			SceneBase subScene = GetSubScene(subSceneName);
			CloseSubScene(subScene);
		}

		protected void CloseSubScene(SceneBase subScene)
		{
			if (!(subScene == null))
			{
				subScene.SetActive(active: false);
				if (CurSubScene != null && CurSubScene.SceneName == subScene.SceneName)
				{
					_sceneSwitcher.SetCurScene(null);
				}
			}
		}

		public void SubSceneEnabled(string subSceneName)
		{
			OnSubSceneEnabled(subSceneName);
		}

		public void SubSceneDisabled(string subSceneName)
		{
			OnSubSceneDisabled(subSceneName);
		}

		public void SubSceneSwitched(string subSceneName)
		{
			OnSubSceneSwitched(subSceneName);
		}

		public void SubSceneIsDone(string subSceneName)
		{
			OnSubSceneIsDone(subSceneName);
		}

		protected virtual void OnSubSceneEnabled(string subSceneName)
		{
		}

		protected virtual void OnSubSceneDisabled(string subSceneName)
		{
		}

		protected virtual void OnSubSceneIsDone(string subSceneName)
		{
		}

		protected virtual void OnSubSceneSwitched(string subSceneName)
		{
		}

		protected virtual void OnPanelLoaded()
		{
		}

		public override void SceneSwitched()
		{
			base.SceneSwitched();
			_mTmpNextSubScene = null;
		}
	}
}

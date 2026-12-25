using System;
using System.Collections.Generic;
using Game.Core.Common;
using MovementEffects;
using UnityEngine;

namespace Game.Core.Scene.Module
{
	internal class MainSceneSwitcher : BaseSceneSwitcher
	{
		private string _nowSwitchSceneName = string.Empty;

		private float _progress;

		protected AsyncOperation _asyncOperation;

		private bool _isLoading;

		public bool IsLoading => _isLoading;

		private float LoadSceneProgress => _progress;

		protected override void OnStart(SwitcherSetting setting)
		{
			_progress = 0f;
			_nowSwitchSceneName = setting.SceneName;
			_isLoading = true;
			curScene = null;
		}

		protected override void OnStop()
		{
		}

		protected override void OnClear()
		{
		}

		public void EndSwitchScene()
		{
			_isLoading = false;
			if (base.CurScene != null)
			{
				base.CurScene.LaunchScene();
			}
		}

		protected override IEnumerator<float> WaitLoading(SwitcherSetting setting)
		{
			string sceneName = setting.SceneName;
			LoadLevel(sceneName);
			if (_asyncOperation == null)
			{
				Debug.LogError("MainSceneSwitcher:WaitLoading: " + sceneName);
				yield break;
			}
			do
			{
				UpdateProcess(setting.LoadSceneProgressProportion);
				if (setting.ShowLoading() && (bool)base.PanelLoading)
				{
					base.PanelLoading.UpdateProgressBar(_progress);
				}
				CheckLoadingComplete();
				yield return Timing.WaitForOneFrame;
			}
			while (_progress < 1f || IsLoading || !CheckCurSceneIsDone());
		}

		protected override IEnumerator<float> WaitUnloading(SwitcherSetting setting)
		{
			BR.GResMgr.UnloadUnusedResources();
			while (BR.GResMgr.IsUnloading)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (base.CurScene != null && BR.GSceneMgr.MemoryChecker != null)
			{
				BR.GSceneMgr.MemoryChecker.SelfTakeSnapShot("Unloading: " + base.CurScene.SceneName, showLog: true);
			}
		}

		private void LoadLevel(string sceneName)
		{
			_asyncOperation = Application.LoadLevelAsync(sceneName);
			GameRuntime.LastLoadedSceneUid = Guid.NewGuid();
			GameRuntime.LastLoadedSceneName = sceneName;
		}

		private void UpdateProcess(float loadSceneprogressProportion)
		{
			if (!(_progress >= 1f))
			{
				if (!_isLoading)
				{
					_progress = 1f;
					return;
				}
				float value = GetAsyncOperationProgress(1f - loadSceneprogressProportion) + GetNowSceneProgress(loadSceneprogressProportion);
				value = Mathf.Clamp(value, _progress, 1f);
				_progress = value;
			}
		}

		private float GetAsyncOperationProgress(float loadLevelProgressProportion)
		{
			return _asyncOperation.progress * loadLevelProgressProportion;
		}

		private float GetNowSceneProgress(float sceneProgressProportion)
		{
			if (base.CurScene == null || base.CurScene.SceneName != _nowSwitchSceneName)
			{
				return 0f;
			}
			return base.CurScene.ProgressRecoder.Progress * sceneProgressProportion;
		}

		private void CheckLoadingComplete()
		{
			if (_asyncOperation != null && _asyncOperation.isDone && _progress >= 1f)
			{
				_isLoading = false;
			}
		}

		private bool CheckCurSceneIsDone()
		{
			if (base.CurScene == null)
			{
				return true;
			}
			return base.CurScene.ProgressRecoder.IsDone;
		}

		protected override IEnumerator<float> SwitchComplete(SwitcherSetting setting)
		{
			string curSceneName = ((!(base.CurScene == null)) ? base.CurScene.SceneName : "(null)");
			Debug.Log("MainSceneSwitcher:SwitchComplete: " + curSceneName);
			_asyncOperation = null;
			base.PanelLoading = null;
			sceneCoroutine = null;
			if (base.CurScene != null)
			{
				base.CurScene.SceneSwitched();
				if (BR.GSceneMgr.MemoryChecker != null)
				{
					BR.GSceneMgr.MemoryChecker.SelfTakeSnapShot("Switch Complete:" + base.CurScene.SceneName, showLog: true);
				}
				BaseSceneSwitcher.SwitchedCheckGC();
			}
			yield break;
		}
	}
}

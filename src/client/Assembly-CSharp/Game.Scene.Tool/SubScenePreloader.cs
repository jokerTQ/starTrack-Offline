using System;
using System.Collections.Generic;
using Game.Core.Scene;
using MovementEffects;
using TitanUtil;

namespace Game.Scene.Tool
{
	public class SubScenePreloader
	{
		private MainSceneBase _mainScene;

		private Action _cbPreloadFinish;

		private bool _isExcuting;

		private float _sceneProportion;

		private List<SceneBase> _preloadList = new List<SceneBase>();

		public SubScenePreloader(MainSceneBase mainScene, Action CbPreloadFinish)
		{
			_mainScene = mainScene;
			_cbPreloadFinish = CbPreloadFinish;
		}

		public void AddScene(int idx)
		{
			if (!CheckExcuting())
			{
				SceneBase subScene = _mainScene.GetSubScene(idx);
				_preloadList.Add(subScene);
			}
		}

		public void AddScene(string subSceneName)
		{
			if (!CheckExcuting())
			{
				SceneBase subScene = _mainScene.GetSubScene(subSceneName);
				_preloadList.Add(subScene);
			}
		}

		public void AddAllSubScenes()
		{
			int subSceneCount = _mainScene.GetSubSceneCount();
			for (int i = 0; i < subSceneCount; i++)
			{
				AddScene(i);
			}
		}

		public IEnumerator<float> PreloadAll()
		{
			Log.Info("preloader start");
			_sceneProportion = ((_preloadList.Count <= 0) ? 1 : (1 / _preloadList.Count));
			_isExcuting = true;
			int count = _preloadList.Count;
			for (int i = 0; i < count; i++)
			{
				SceneBase sceneBase = _preloadList[i];
				Log.Info("preload {0}", sceneBase.SceneName);
				sceneBase.Preload();
			}
			return WaitPreloadFinish();
		}

		public void Clear()
		{
			_preloadList.Clear();
			_isExcuting = false;
		}

		private bool CheckExcuting()
		{
			if (_isExcuting)
			{
				Log.Warn("Preloader is excuting, you can't add a scene in this sitiuation");
				return true;
			}
			return false;
		}

		private IEnumerator<float> WaitPreloadFinish()
		{
			if (_preloadList.Count > 0)
			{
				while (_mainScene.ProgressRecoder.IsLoading)
				{
					_mainScene.ProgressRecoder.Progress = CaculateProgress();
					yield return Timing.WaitForOneFrame;
				}
			}
			Log.Info("preloader load complete invoke call back");
			_isExcuting = false;
			if (_cbPreloadFinish != null)
			{
				_cbPreloadFinish();
			}
		}

		private float CaculateProgress()
		{
			float num = 0f;
			int num2 = 0;
			for (int i = 0; i < _preloadList.Count; i++)
			{
				SceneBase sceneBase = _preloadList[i];
				num += sceneBase.ProgressRecoder.Progress * _sceneProportion;
				if (sceneBase.ProgressRecoder.Progress >= 1f || !sceneBase.ProgressRecoder.IsLoading)
				{
					num2++;
				}
			}
			if (num2 == _preloadList.Count)
			{
				num = 1f;
			}
			return num;
		}
	}
}

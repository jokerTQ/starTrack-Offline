using System.Collections.Generic;
using Game.Core.Common;
using MovementEffects;
using UnityEngine;

namespace Game.Core.Scene.Module
{
	internal class SubSceneSwitcher : BaseSceneSwitcher
	{
		private MainSceneBase _mainScene;

		private float _progress;

		private void Awake()
		{
			_mainScene = base.gameObject.GetComponent<MainSceneBase>();
		}

		protected override void OnStart(SwitcherSetting setting)
		{
			_progress = 0f;
			SceneBase subScene = _mainScene.GetSubScene(setting.SceneName);
			subScene.ProgressRecoder.Reset();
		}

		protected override void OnStop()
		{
		}

		public override void SetCurScene(SceneBase scene)
		{
			if (curScene != null)
			{
				curScene.SetActive(active: false);
			}
			if (curScene != scene)
			{
				curScene = scene;
			}
		}

		protected override void OnClear()
		{
			_mainScene = null;
		}

		protected override IEnumerator<float> WaitLoading(SwitcherSetting setting)
		{
			SceneBase subScene = _mainScene.GetSubScene(setting.SceneName);
			CoroutineAggregator aggretator = CoroutineAggregator.Create("SubSceneSwitcher:" + setting.SceneName);
			if (setting.Preload)
			{
				aggretator.AddCoroutine(SubScenePreload(subScene));
				aggretator.AddCoroutine(UpdateLoadingProgress(subScene, setting, onlyCheckProgress: true, 0.5f), 1);
				aggretator.AddCoroutine(ResetProgress(setting, subScene), 2);
			}
			aggretator.AddCoroutine(InitLoadingPanel(setting, subScene), 3);
			aggretator.AddCoroutine(EnableSubScene(subScene), 4);
			aggretator.AddCoroutine(UpdateLoadingProgress(subScene, setting, onlyCheckProgress: false), 5);
			IEnumerator<float> enumerator = aggretator.ExecuteAll();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			Object.DestroyImmediate(aggretator);
		}

		private IEnumerator<float> InitLoadingPanel(SwitcherSetting setting, SceneBase subScene)
		{
			if (setting.ShowLoading())
			{
				base.PanelLoading.OnPreOpen();
			}
			yield break;
		}

		protected override IEnumerator<float> SwitchComplete(SwitcherSetting setting)
		{
			Debug.Log("SubSceneSwitcher::SwitchComplete: " + setting.SceneName);
			base.PanelLoading = null;
			sceneCoroutine = null;
			if (curScene != null)
			{
				curScene.SceneSwitched();
				BaseSceneSwitcher.SwitchedCheckGC();
			}
			yield break;
		}

		private IEnumerator<float> SubScenePreload(SceneBase subScene)
		{
			subScene.ProgressRecoder.Reset();
			subScene.Preload();
			yield break;
		}

		private IEnumerator<float> UpdateLoadingProgress(SceneBase subScene, SwitcherSetting setting, bool onlyCheckProgress, float proportion = 1f)
		{
			do
			{
				UpdateProcess(subScene);
				if (setting.ShowLoading())
				{
					base.PanelLoading.UpdateProgressBar(_progress * proportion);
				}
				yield return Timing.WaitForOneFrame;
			}
			while (!(_progress >= 1f) || (!onlyCheckProgress && !subScene.ProgressRecoder.IsDone));
		}

		private IEnumerator<float> ResetProgress(SwitcherSetting setting, SceneBase subScene)
		{
			subScene.ProgressRecoder.Reset();
			subScene.ProgressRecoder.IsPreload = false;
			subScene.ProgressRecoder.IsPreloadDone = true;
			_progress = 0f;
			if (setting.ShowLoading())
			{
				base.PanelLoading.Reset();
				while (!base.PanelLoading.ResetDone())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		private IEnumerator<float> EnableSubScene(SceneBase subScene)
		{
			SetCurScene(subScene);
			subScene.SetActive(active: true);
			yield break;
		}

		private void UpdateProcess(SceneBase subScene)
		{
			if (!(_progress >= 1f))
			{
				float progress = subScene.ProgressRecoder.Progress;
				progress = Mathf.Clamp(progress, _progress, 1f);
				_progress = progress;
			}
		}
	}
}

using Game.Core.Scene.Module;
using UnityEngine;

namespace Game.Core.Scene
{
	internal class MainSceneProgressRecorder : SceneProgressRecorder
	{
		private ScenesHolder _scenesHolder;

		public MainSceneProgressRecorder(ScenesHolder scenesHolder)
		{
			_scenesHolder = scenesHolder;
		}

		protected override float GetProgress()
		{
			return GetMainSceneProgress();
		}

		private float GetMainSceneProgress()
		{
			if (base.IsDone || loadedProgress >= 1f)
			{
				return loadedProgress;
			}
			float num = loadedProgress;
			int num2 = 0;
			int scenesAmount = _scenesHolder.GetScenesAmount();
			for (int i = 0; i < scenesAmount; i++)
			{
				SceneBase subScene = _scenesHolder.GetSubScene(i);
				if (subScene.ProgressRecoder.IsPreload || subScene.IsActive)
				{
					num += subScene.ProgressRecoder.Progress;
					num2++;
				}
			}
			return Mathf.Clamp(num / (float)(num2 + 1), 0f, 1f);
		}
	}
}

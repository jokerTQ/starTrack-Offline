using Game.Core.Common;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Core.Scene.Module
{
	internal class MainSceneHandler : ISceneHandler
	{
		private MainSceneBase _mainScene;

		private ScenePanelCtrl _mainScenePanelCtrl;

		public ScenePanelCtrl MainScenePanelCtrl => _mainScenePanelCtrl;

		public SubSceneSwitcher SceneSwitcher { get; private set; }

		public ScenesHolder ScenesHolder { get; private set; }

		public void Initial(SceneBase scene, params object[] args)
		{
			_mainScenePanelCtrl = ScenePanelCtrl.Create(scene);
			_mainScene = (MainSceneBase)scene;
			SceneSwitcher = _mainScene.gameObject.GetOrAddComponent<SubSceneSwitcher>();
			ScenesHolder = _mainScene.gameObject.GetOrAddComponent<ScenesHolder>();
			ScenesHolder.Map(CallSceneInit);
		}

		private void CallSceneInit(SceneBase s)
		{
			s.InitScene();
		}

		public void OnBaseAwake()
		{
			SingletonBase<SceneManager>.Instance.SetCurScene(_mainScene);
		}

		public void OnBaseStart()
		{
			_mainScene.Dispatcher.Dispatch(2);
		}

		public void OnBaseUpdate()
		{
		}

		public void OnBaseSwitched()
		{
		}

		public void OnBaseEnabled()
		{
		}

		public void OnBaseDisabled()
		{
		}

		public void OnBaseDestroy()
		{
			_mainScenePanelCtrl.CleanScenePanel();
			_mainScene.Dispatcher.Dispatch(3);
			_mainScene = null;
			Object.Destroy(_mainScenePanelCtrl);
			_mainScenePanelCtrl = null;
			SceneSwitcher = null;
			ScenesHolder = null;
		}

		public void OnBasePreload()
		{
		}

		public void OnBaseUnload()
		{
		}
	}
}

using TitanUtil;
using UnityEngine;

namespace Game.Core.Scene.Module
{
	internal class SubSceneHandler : ISceneHandler
	{
		private MainSceneBase _sceneParent;

		private SubSceneBase _scene;

		private ScenePanelCtrl _subScenePanelCtrl;

		public ScenePanelCtrl SubScenePanelCtrl => _subScenePanelCtrl;

		public MainSceneBase ParentScene => _sceneParent;

		public void Initial(SceneBase scene, params object[] args)
		{
			_subScenePanelCtrl = ScenePanelCtrl.Create(scene);
			_scene = (SubSceneBase)scene;
			if (_sceneParent == null)
			{
				_sceneParent = _scene.transform.parent.GetComponentInParent<MainSceneBase>();
			}
			if (_scene.SceneName.Equals(string.Empty))
			{
				Log.Error("This sub scene need name.");
			}
			_scene.SetActive(active: false);
		}

		public void OnBaseAwake()
		{
		}

		public void OnBaseStart()
		{
		}

		public void OnBaseUpdate()
		{
		}

		public void OnBaseSwitched()
		{
			_sceneParent.SubSceneSwitched(_scene.SceneName);
		}

		public void OnBaseEnabled()
		{
			_subScenePanelCtrl.OpenScenePanels();
			_sceneParent.SubSceneIsDone(_scene.SceneName);
		}

		public void OnBaseDisabled()
		{
			_subScenePanelCtrl.CloseScenePanels();
		}

		public void OnBaseDestroy()
		{
			_subScenePanelCtrl.CleanScenePanel();
			_sceneParent = null;
			_scene = null;
			Object.Destroy(_subScenePanelCtrl);
			_subScenePanelCtrl = null;
		}

		public void OnBasePreload()
		{
		}

		public void OnBaseUnload()
		{
		}
	}
}

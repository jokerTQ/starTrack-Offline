using Game.Core.Gui.Panel;
using Game.Core.Scene.Module;

namespace Game.Core.Scene
{
	public abstract class SubSceneBase : SceneBase
	{
		public MainSceneBase Parent => ((SubSceneHandler)sceneHandler).ParentScene;

		protected override ISceneHandler CreateHandler()
		{
			return new SubSceneHandler();
		}

		protected void SwitchSubScene()
		{
			base.Dispatcher.Dispatch(1, new SwitchSubSceneEvent(SceneName));
		}

		protected override void OnHandlerInit()
		{
			Parent.Dispatcher.AddNotExistListener(3, OnMainSceneDestroyed);
			OnSceneCreate();
			((SubSceneHandler)sceneHandler).SubScenePanelCtrl.CreateScenePanels();
		}

		public ScenePanelCtrl GetSubScenePanelCtrl()
		{
			return ((SubSceneHandler)sceneHandler).SubScenePanelCtrl;
		}

		protected void AddToScenePanel(string panelName, PanelAnchor anchor, bool activeWhenStart, int layer = -1, bool reservePrototype = false, PanelGroup group = PanelGroup.GameUI)
		{
			((SubSceneHandler)sceneHandler).SubScenePanelCtrl.AddPanel(panelName, anchor, activeWhenStart, reservePrototype, layer, group);
		}

		protected void AddPanelToScene(string panelName, bool bactiveWhenStart = false, bool reservePrototype = false)
		{
			((SubSceneHandler)sceneHandler).SubScenePanelCtrl.AddPanel(panelName, bactiveWhenStart, reservePrototype);
		}

		private void OnMainSceneDestroyed(SceneEvent evt)
		{
			Parent.Dispatcher.RemoveExistListener(3, OnMainSceneDestroyed);
			OnSceneDestroy();
		}
	}
}

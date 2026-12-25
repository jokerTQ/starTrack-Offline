using Game.Core.Gui.Panel;

namespace Game.Core.Scene.Module
{
	public struct SwitcherSetting
	{
		public string SceneName;

		public string LoadingPanelName;

		public PanelAnchor PanelAnchor;

		public bool Preload;

		public float LoadSceneProgressProportion;

		public bool UseUnloadOnUsed;

		public SwitcherSetting(string sceneName, string loadingPanelName = "", PanelAnchor panelAnchor = PanelAnchor.Center, bool preload = false, float loadSceneProgressProportion = 0.5f, bool useUnloadOnUsed = true)
		{
			SceneName = sceneName;
			LoadingPanelName = loadingPanelName;
			PanelAnchor = panelAnchor;
			Preload = preload;
			LoadSceneProgressProportion = loadSceneProgressProportion;
			UseUnloadOnUsed = useUnloadOnUsed;
		}

		public SwitcherSetting(string sceneName, string loadingPanelName, float loadSceneProgressProportion, bool useUnloadOnUsed)
		{
			SceneName = sceneName;
			LoadingPanelName = loadingPanelName;
			PanelAnchor = PanelAnchor.Center;
			Preload = false;
			LoadSceneProgressProportion = loadSceneProgressProportion;
			UseUnloadOnUsed = useUnloadOnUsed;
		}

		public bool ShowLoading()
		{
			return LoadingPanelName != string.Empty;
		}
	}
}

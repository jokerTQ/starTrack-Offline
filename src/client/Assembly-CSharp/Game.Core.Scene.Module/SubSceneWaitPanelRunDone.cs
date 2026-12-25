using Game.Gui.Panel.Interface;

namespace Game.Core.Scene.Module
{
	public class SubSceneWaitPanelRunDone : WaitPanelRunDone
	{
		private SceneBase _subScene;

		public SubSceneWaitPanelRunDone(ILoadingBehavior panel, SceneBase subScene)
			: base(panel)
		{
			_subScene = subScene;
		}

		public override void OnWaitRunDone(SwitcherSetting setting)
		{
			base.LoadingPanel.UpdateProgressBar(_subScene.ProgressRecoder.Progress);
		}
	}
}

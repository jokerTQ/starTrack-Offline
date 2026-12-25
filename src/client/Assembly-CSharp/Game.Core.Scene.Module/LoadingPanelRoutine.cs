using System.Collections.Generic;
using Game.Gui.Panel.Interface;

namespace Game.Core.Scene.Module
{
	public abstract class LoadingPanelRoutine : ISwitchRoutine
	{
		private ILoadingBehavior _loadingPanel;

		public ILoadingBehavior LoadingPanel => _loadingPanel;

		public LoadingPanelRoutine(ILoadingBehavior loadingPanel)
		{
			_loadingPanel = loadingPanel;
		}

		public abstract IEnumerator<float> Excute(SwitcherSetting setting);
	}
}

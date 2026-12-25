using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Gui.Panel.Interface;
using MovementEffects;

namespace Game.Core.Scene.Module
{
	public class WaitPanelFlyOut : LoadingPanelRoutine
	{
		public WaitPanelFlyOut(ILoadingBehavior panel)
			: base(panel)
		{
		}

		public override IEnumerator<float> Excute(SwitcherSetting setting)
		{
			if (base.LoadingPanel != null)
			{
				base.LoadingPanel.DoFlyOut();
				while (!base.LoadingPanel.IsFlyedOut())
				{
					yield return Timing.WaitForOneFrame;
				}
				PanelTool.CloseLoadingPanel(setting.LoadingPanelName);
			}
		}
	}
}

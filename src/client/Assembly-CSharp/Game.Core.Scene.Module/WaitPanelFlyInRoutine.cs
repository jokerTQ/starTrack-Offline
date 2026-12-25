using System.Collections.Generic;
using Game.Gui.Panel.Interface;
using MovementEffects;

namespace Game.Core.Scene.Module
{
	public class WaitPanelFlyInRoutine : LoadingPanelRoutine
	{
		public WaitPanelFlyInRoutine(ILoadingBehavior panel)
			: base(panel)
		{
		}

		public override IEnumerator<float> Excute(SwitcherSetting setting)
		{
			if (base.LoadingPanel != null)
			{
				while (!base.LoadingPanel.IsFlyedIn())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}
	}
}

using System.Collections.Generic;
using Game.Gui.Panel.Interface;
using MovementEffects;

namespace Game.Core.Scene.Module
{
	public class WaitPanelRunDone : LoadingPanelRoutine
	{
		public WaitPanelRunDone(ILoadingBehavior panel)
			: base(panel)
		{
		}

		public override IEnumerator<float> Excute(SwitcherSetting setting)
		{
			if (base.LoadingPanel != null)
			{
				while (!base.LoadingPanel.RunDone())
				{
					OnWaitRunDone(setting);
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		public virtual void OnWaitRunDone(SwitcherSetting setting)
		{
		}
	}
}

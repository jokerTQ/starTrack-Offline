using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelQuickBattleManual : PanelBase
	{
		[SerializeField]
		private UIPlayTween _manualEnter;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_manualEnter.Play(forward: true);
			BR.GPanelMgr.PushReturnEvent(ManualLeavePlayTweenOnFinished);
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ManualLeavePlayTweenOnFinished()
		{
			BR.GCorePanelMgr.RemovePanel("panel_quickbattle_manual");
		}
	}
}

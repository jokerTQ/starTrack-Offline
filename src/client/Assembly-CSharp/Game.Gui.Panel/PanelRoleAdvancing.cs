using Game.Core.Gui.Panel;
using Game.Gui.Component.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelRoleAdvancing : PanelBase, IPanelRoleTutorialTween
	{
		public UIAdvancing uiAdvancing;

		[SerializeField]
		private UIPlayTween _advancingTween;

		private object[] _customParameters;

		public UIPlayTween[] tutorialPlayTween;

		public UIPlayTween[] GetTutorialTween()
		{
			return tutorialPlayTween;
		}

		private void OnLaunchedPanelRole()
		{
			PanelRole panel = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
			uiAdvancing.uiRoleMenu = panel.UIRoleMenu;
		}

		protected override void OnPanelAwake()
		{
			if (uiAdvancing.uiRoleMenu == null)
			{
				PanelRole panel = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
				if (!panel)
				{
					PanelUtil.CheckToLaunchPanel("panel_role", PanelAnchor.Center, OnLaunchedPanelRole, PanelControlOption.ActivePanel, -1);
				}
				else
				{
					uiAdvancing.uiRoleMenu = panel.UIRoleMenu;
				}
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_advancingTween.Play(forward: true);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}
	}
}

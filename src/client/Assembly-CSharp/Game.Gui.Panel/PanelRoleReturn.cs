using Game.Core.Gui.Panel;
using Game.Gui.Component.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelRoleReturn : PanelBase, IPanelRoleTutorialTween
	{
		[SerializeField]
		private UIRoleReturn _uiRoleReturn;

		[SerializeField]
		private UIPlayTween _roleReturningTween;

		private object[] _customParameters;

		public UIPlayTween[] tutorialPlayTween;

		public UIPlayTween[] GetTutorialTween()
		{
			return tutorialPlayTween;
		}

		private void OnLaunchedPanelRole()
		{
			PanelRole panel = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
			_uiRoleReturn.uiRoleMenu = panel.UIRoleMenu;
		}

		protected override void OnPanelAwake()
		{
			if (_uiRoleReturn.uiRoleMenu == null)
			{
				PanelRole panel = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
				if (!panel)
				{
					PanelUtil.CheckToLaunchPanel("panel_role", PanelAnchor.Center, OnLaunchedPanelRole, PanelControlOption.ActivePanel, -1);
				}
				else
				{
					_uiRoleReturn.uiRoleMenu = panel.UIRoleMenu;
				}
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_roleReturningTween.Play(forward: true);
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

using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using Game.Gui.Component.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelRoleFormation : PanelBase, IPanelRoleTutorialTween
	{
		public UIFormation uiFormation;

		public EditDeployment editDeployment;

		[SerializeField]
		private UIPlayTween _formationTween;

		[SerializeField]
		private UIPlayTween _deploymentTween;

		private PanelRole _panelRole;

		private object[] _customParameters;

		public UIPlayTween[] tutorialPlayTween;

		public UIPlayTween[] GetTutorialTween()
		{
			return tutorialPlayTween;
		}

		private void OnLaunchedPanelRole()
		{
			_panelRole = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
			uiFormation.uiRoleMenu = _panelRole.UIRoleMenu;
		}

		protected override void OnPanelAwake()
		{
			if (uiFormation.uiRoleMenu == null)
			{
				_panelRole = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
				if (!_panelRole)
				{
					PanelUtil.CheckToLaunchPanel("panel_role", PanelAnchor.Center, OnLaunchedPanelRole, PanelControlOption.ActivePanel, -1);
				}
				else
				{
					uiFormation.uiRoleMenu = _panelRole.UIRoleMenu;
				}
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			SwitchPage();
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

		public void SwitchPage()
		{
			if (_panelRole.RolePageType == UIRolePageType.Formation)
			{
				editDeployment.gameObject.SetGoActive(bActive: false);
				uiFormation.gameObject.SetGoActive(bActive: true);
				_formationTween.Play(forward: true);
			}
			else if (_panelRole.RolePageType == UIRolePageType.EditDeployment)
			{
				uiFormation.gameObject.SetGoActive(bActive: false);
				editDeployment.gameObject.SetGoActive(bActive: true);
				_deploymentTween.Play(forward: true);
			}
			CheckSet();
		}

		private void CheckSet()
		{
			editDeployment.IsInDungeon = false;
			editDeployment.IsEndlessTower = false;
			uiFormation.IsEndlessTower = false;
			if (_panelRole.RoleShowType == UIRoleShowType.Dungeon)
			{
				editDeployment.IsInDungeon = true;
			}
			else if (_panelRole.RoleShowType == UIRoleShowType.EndlessTower)
			{
				uiFormation.IsEndlessTower = true;
				editDeployment.IsEndlessTower = true;
			}
		}
	}
}

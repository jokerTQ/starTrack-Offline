using Game.Core.Gui.Panel;
using Game.Gui.Component.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelRoleInherit : PanelBase
	{
		public UIInherit uiInherit;

		[SerializeField]
		private UIPlayTween _inheritTween;

		private object[] _customParameters;

		public UIPlayTween[] tutorialPlayTween;

		protected override void OnPanelAwake()
		{
			if (uiInherit.uiRoleMenu == null)
			{
				if (!BR.GCorePanelMgr.GetPanel("panel_role"))
				{
					PanelUtil.LaunchPanel("panel_role", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
				}
				PanelRole panel = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
				uiInherit.uiRoleMenu = panel.UIRoleMenu;
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_inheritTween.Play(forward: true);
			_customParameters = customParameters;
			if (_customParameters != null && _customParameters.Length == 3)
			{
				Object context = (Object)_customParameters[0];
				int num = (int)_customParameters[1];
				bool forward = (bool)_customParameters[2];
				if (tutorialPlayTween != null && tutorialPlayTween.Length <= num)
				{
					Debug.LogWarning("跨界面教學Tween編號異常(),請確認.tutorialPlayTween對應的PlayTween", context);
				}
				else if (tutorialPlayTween[num] == null)
				{
					Debug.LogWarning("跨界面教學Tween編號內容為空,請加入tutorialPlayTween對應的PlayTween物件", context);
				}
				else
				{
					tutorialPlayTween[num].Play(forward);
				}
			}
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

using System.Collections.Generic;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel.Orbment.State;
using Game.Player.Role;
using MovementEffects;
using TitanUtil;

namespace Game.Gui.Panel.Orbment
{
	public static class PanelOrbmentUtil
	{
		public static void OpenOrbmentPanel(OrbmentHomeMenuType menuType = OrbmentHomeMenuType.Default)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_orbment", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, menuType);
		}

		public static bool IsRoleActualChanged(RoleData r1, RoleData r2)
		{
			if (r1 == r2)
			{
				return false;
			}
			if (r1 != null && r2 == null)
			{
				return true;
			}
			if (r1 == null && r2 != null)
			{
				return true;
			}
			return r1.uid != r2.uid;
		}

		public static IEnumerator<float> WaitForReply(AsyncOpBase op, PanelStateBase state)
		{
			BR.GPanelMgr.RegPureNeedShow("Orbment");
			state.IsWaitingForReply = true;
			while (!op.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			state.IsWaitingForReply = false;
			BR.GPanelMgr.UnRegPureNeedShow("Orbment");
			if (op.Error != null)
			{
				ShowErrorMsg(op.Error);
			}
		}

		private static void ShowErrorMsg(ExceptionBase e)
		{
			Log.Error("{0}", e.ToString());
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(e.No.ToString());
			BR.GSceneMgr.ShowConfirmMsg(4, null, unitSettingOption);
		}
	}
}

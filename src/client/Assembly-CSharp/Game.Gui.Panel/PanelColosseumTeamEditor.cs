using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Colosseum;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelColosseumTeamEditor : PanelBase
	{
		[SerializeField]
		private UIColosseumTeamEditor _uiTeamEditor;

		[SerializeField]
		private GameObject _btnSave;

		protected override void OnPanelAwake()
		{
			_btnSave.GetOrAddComponent<UIEventListener>().onClick = OnClickSave;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(Exit);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			_uiTeamEditor.Init();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void OnClickSave(GameObject go)
		{
			int num = 0;
			List<string> list = new List<string>();
			for (num = 0; num < _uiTeamEditor.nowTeam.Count; num++)
			{
				list.Add(_uiTeamEditor.nowTeam[num].uid);
			}
			int forceWrite = ((SingletonBase<PlayerArena>.Instance.MyArenaTeam == null || SingletonBase<PlayerArena>.Instance.MyArenaTeam.teams.Count < 4) ? 1 : 0);
			SingletonBase<PlayerArena>.Instance.RequestServerSetArenaTeam(list, forceWrite);
			if (_uiTeamEditor.nowTeam.Count < 4)
			{
				BR.GSceneMgr.ShowConfirmMsg(2652, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			ClosePanel();
			PanelUtil.CheckToLaunchPanel("panel_colosseum", PanelAnchor.Center, OnLaunchedPanelColosseumDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnLaunchedPanelColosseumDo()
		{
			PanelColosseum panel = BR.GCorePanelMgr.GetPanel<PanelColosseum>();
			panel.OnActiveMain();
		}

		private void Exit()
		{
			ClosePanel();
			PanelUtil.CheckToLaunchPanel("panel_colosseum", PanelAnchor.Center, OnLaunchedPanelColosseumDo, PanelControlOption.ActivePanel, -1);
		}

		private void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_colosseum_team_editor");
		}
	}
}

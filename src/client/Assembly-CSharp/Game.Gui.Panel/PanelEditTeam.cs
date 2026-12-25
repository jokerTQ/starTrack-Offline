using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using Game.Gui.Component.QuickBattle;
using Game.Player.Energy;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelEditTeam : PanelBase
	{
		[SerializeField]
		private UIQuickBattleInfo _battleInfo;

		[SerializeField]
		private EditTeam _editTeam;

		[SerializeField]
		private UIButton _btnEditTeam;

		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIPlayTween _ptToInfoPage;

		[SerializeField]
		private UIPlayTween _ptEditTeamEnter;

		[SerializeField]
		private UIPlayTween _ptEditTeamLeave;

		[SerializeField]
		private UIPlayTween _ptRoleListLeave;

		public static void Open(QuickBattleData info, Action<QuickBattleData> onStartClick)
		{
			BR.GPanelMgr.RegPureNeedShow("WaitOpenEditTeamPanel");
			BR.GCorePanelMgr.LaunchPanel("panel_edit_team", PanelAnchor.Center, delegate
			{
				PanelEditTeam panel = BR.GCorePanelMgr.GetPanel<PanelEditTeam>("panel_edit_team");
				if (panel != null)
				{
					panel.BattleButtonOnClickAction(onStartClick);
					panel.Show(info);
				}
				BR.GPanelMgr.UnRegPureNeedShow("WaitOpenEditTeamPanel");
			}, PanelControlOption.ActivePanel);
		}

		public static void Close()
		{
			PanelTool.ForcedClosePanel("panel_edit_team");
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(OnBackBtnClick, this);
			AddEvents();
			_ptEnter.Play(forward: true);
			_editTeam.CreateAllBtn();
			_editTeam.gameObject.SetGoActive(bActive: false);
		}

		protected override void OnPanelDisable()
		{
			RemoveEvents();
		}

		protected override void OnPanelDestroy()
		{
		}

		public void EditTeamLeavePlayTweenOnFinished()
		{
			_editTeam.gameObject.SetGoActive(bActive: false);
		}

		public void BattleButtonOnClickAction(Action<QuickBattleData> onStartClick)
		{
			_battleInfo.SetBattleButtonOnClickAction(onStartClick);
		}

		public void Show(QuickBattleData info)
		{
			_editTeam.SetTeamScoreThreshold(info.BattleScore);
			_battleInfo.SetInfo(info);
			_ptToInfoPage.Play(forward: true);
		}

		private void AddEvents()
		{
			SingletonBase<PlayerEnergy>.Instance.Event.AddNotExistListener(2, EnergyUpdated);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, EditTeamReceived);
			EventDelegate.Add(_btnEditTeam.onClick, OnEditTeamClick);
		}

		private void RemoveEvents()
		{
			SingletonBase<PlayerEnergy>.Instance.Event.RemoveExistListener(2, EnergyUpdated);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, EditTeamReceived);
			EventDelegate.Remove(_btnEditTeam.onClick, OnEditTeamClick);
		}

		private void EditTeamReceived(RoleEvent evt)
		{
			_battleInfo.TeamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			_battleInfo.Refresh();
		}

		private void EnergyUpdated(EnergyEvent evt)
		{
			_battleInfo.Refresh();
		}

		private void OnBackBtnClick()
		{
			Close();
		}

		private void OnEditTeamClick()
		{
			if (_battleInfo.GetShowType() == 2)
			{
				object[] args = new object[2]
				{
					UIRolePageType.Formation,
					UIRoleShowType.EndlessTower
				};
				BR.GCorePanelMgr.LaunchPanel("panel_role", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args);
			}
			else
			{
				CommonUtil.LaunchRole(UIRolePageType.Formation);
			}
		}

		private void EditTeamCloseOnClick()
		{
			if (_editTeam.CheckIsChanged())
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendTeamCompileRpcAndLeave, (Action<UnitSettingOption[]>)LeaveEditTeam, (UnitSettingOption[])null);
				return;
			}
			SingletonBase<PlayerRole>.Instance.SelectTeam(_editTeam.TeamSelect);
			if (_editTeam.TeamSelect != _battleInfo.TeamSelect)
			{
				_battleInfo.TeamSelect = _editTeam.TeamSelect;
				_battleInfo.Refresh();
			}
			LeaveEditTeam(null);
		}

		private void OnEditTeamLeaveFinishDo()
		{
			_ptEditTeamLeave.Play(forward: true);
		}

		private void SendTeamCompileRpcAndLeave(UnitSettingOption[] param)
		{
			_editTeam.SendTeamCompileRpc(OnEditTeamLeaveFinishDo);
		}

		private void LeaveEditTeam(UnitSettingOption[] param)
		{
			_ptEditTeamLeave.Play(forward: true);
			_ptRoleListLeave.Play(forward: true);
		}
	}
}

using System;
using Game.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelFormation : PanelBase
	{
		private enum TabType
		{
			EditTeam,
			EditDeployment,
			EditDisband,
			Cancel
		}

		private const int _CHECK_LOCK_TIME = 5;

		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIPlayTween _ptEditTeam;

		[SerializeField]
		private UIPlayTween _ptEditDeployment;

		[SerializeField]
		private UIPlayTween _ptDisband;

		[SerializeField]
		private UIButton _btnEditTeam;

		[SerializeField]
		private UIButton _btnEditDeployment;

		[SerializeField]
		private UIButton _btnDisband;

		[SerializeField]
		private UIToggle _tgLock;

		[SerializeField]
		private UIToggle _tgEditTeam;

		[SerializeField]
		private UIToggle _tgEditDeployment;

		[SerializeField]
		private UIToggle _tgDisband;

		[SerializeField]
		private EditTeam _editTeam;

		[SerializeField]
		private EditDeployment _editDeployment;

		[SerializeField]
		private GameObject _btnTraining;

		[SerializeField]
		private GameObject _btnAdvancing;

		private TabType _nowTab;

		private Action<UnitSettingOption[]> _switchAction;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => false;

		protected override void OnPanelAwake()
		{
			_tgLock.onChange.Add(new EventDelegate(UpdateClickStatus));
			if ((bool)_btnAdvancing)
			{
				TriggerTogglable component = _btnAdvancing.gameObject.GetComponent<TriggerTogglable>();
				if ((bool)component)
				{
					component.SetOnEnableCheck(bVal: true);
				}
			}
			UIEventListener.Get(_btnTraining).onClick = OnBtnTrainingClick;
			UIEventListener.Get(_btnAdvancing).onClick = OnBtnAdvancingClick;
			UIEventListener.Get(_btnEditTeam.gameObject).onClick = EditTeamOnClick;
			UIEventListener.Get(_btnEditDeployment.gameObject).onClick = EditDeploymentOnClick;
			UIEventListener.Get(_btnDisband.gameObject).onClick = DisbandOnClick;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Reset();
			_ptEnter.Play(forward: true);
			SwitchToEditTeam(null);
			InvokeRepeating("CheckAndSetLocked", 5f, 5f);
		}

		protected override void OnPanelDisable()
		{
			CancelInvoke("CheckAndSetLocked");
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_formation");
		}

		private void EditTeamOnClick(GameObject go)
		{
			Switcher(TabType.EditTeam);
		}

		private void EditDeploymentOnClick(GameObject go)
		{
			Switcher(TabType.EditDeployment);
		}

		private void DisbandOnClick(GameObject go)
		{
			Switcher(TabType.EditDisband);
		}

		private void CancelOnClick()
		{
			if (_nowTab == TabType.EditDeployment || _nowTab == TabType.EditDisband)
			{
				Switcher(TabType.EditTeam);
				BR.GPanelMgr.PushReturnEvent(CancelOnClick);
			}
			else
			{
				DoDisableCommBackground();
				Switcher(TabType.Cancel);
			}
		}

		private void SwitchToEditTeam(UnitSettingOption[] param)
		{
			_editTeam.TeamSelect = _editDeployment.TeamSelect;
			_nowTab = TabType.EditTeam;
			_editTeam.ResetUI();
			_ptEditTeam.Play(forward: true);
			_ptEditDeployment.Play(forward: false);
			_ptDisband.Play(forward: false);
			_tgEditTeam.Set(state: true);
			_tgDisband.Set(state: false);
		}

		private void SwitchToEditDeployment(UnitSettingOption[] param)
		{
			_editDeployment.TeamSelect = _editTeam.TeamSelect;
			_nowTab = TabType.EditDeployment;
			_editDeployment.ResetUI();
			_ptEditTeam.Play(forward: false);
			_ptEditDeployment.Play(forward: true);
			_ptDisband.Play(forward: false);
			_tgEditDeployment.Set(state: true);
		}

		private void SwitchToDisband(UnitSettingOption[] param)
		{
			_nowTab = TabType.EditDisband;
			PanelUtil.CheckToLaunchPanel("panel_disband", PanelAnchor.Center, cbLaunchPanel, PanelControlOption.ActivePanel, -1);
		}

		private void cbLaunchPanel()
		{
			PanelDisband panelDisband = BR.GCorePanelMgr.GetPanel("panel_disband") as PanelDisband;
			panelDisband.ShowPanel(CancelOnClick);
			_ptEditTeam.Play(forward: false);
			_ptEditDeployment.Play(forward: false);
			_ptDisband.Play(forward: true);
			_tgDisband.Set(state: true);
		}

		private void ClosePanelFormation(UnitSettingOption[] param)
		{
			EventDelegate.Add(_ptEnter.onFinished, ClosePanel, oneShot: true);
			_ptEnter.Play(forward: false);
			_ptEditTeam.Play(forward: false);
			_ptEditDeployment.Play(forward: false);
			_ptDisband.Play(forward: false);
		}

		private void OnBtnTrainingClick(GameObject go)
		{
			_editTeam.CheckAndSetLocked();
			BR.GCorePanelMgr.ClosePanel("panel_formation");
			PanelUtil.LaunchPanel("panel_training", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnBtnAdvancingClick(GameObject go)
		{
			_editTeam.CheckAndSetLocked();
			BR.GCorePanelMgr.ClosePanel("panel_formation");
			PanelUtil.LaunchPanel("panel_advancing", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnSendCompileRpcDo()
		{
			_switchAction(null);
		}

		private void SendTeamCompiledRpc(UnitSettingOption[] param)
		{
			_editTeam.SendTeamCompileRpc(OnSendCompileRpcDo);
		}

		private void SendDeploymentCompiledRpc(UnitSettingOption[] param)
		{
			_editDeployment.SendDeploymentCompileRpc(OnSendCompileRpcDo);
		}

		private void Switcher(TabType tab)
		{
			if (tab == _nowTab)
			{
				return;
			}
			_switchAction = null;
			switch (tab)
			{
			case TabType.EditTeam:
				_switchAction = SwitchToEditTeam;
				break;
			case TabType.EditDeployment:
				_switchAction = SwitchToEditDeployment;
				break;
			case TabType.EditDisband:
				_switchAction = SwitchToDisband;
				break;
			case TabType.Cancel:
				_switchAction = ClosePanelFormation;
				break;
			}
			if (_nowTab == TabType.EditTeam)
			{
				_editTeam.CheckAndSetLocked();
				if (_editTeam.CheckIsChanged())
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendTeamCompiledRpc, _switchAction, (UnitSettingOption[])null);
				}
				else
				{
					_switchAction(null);
				}
			}
			else if (_nowTab == TabType.EditDeployment)
			{
				if (_editDeployment.CheckIsChanged())
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendDeploymentCompiledRpc, _switchAction, (UnitSettingOption[])null);
				}
				else
				{
					_switchAction(null);
				}
			}
			else if (_nowTab == TabType.EditDisband)
			{
				_switchAction(null);
			}
			else if (_nowTab == TabType.Cancel)
			{
				_switchAction(null);
			}
			else
			{
				Log.Warn("Unexpected tab status {0} to execute", _nowTab);
			}
		}

		private void UpdateClickStatus()
		{
			if (_tgLock.value)
			{
				_editTeam.SetClickStatus(ClickStatus.LockChar);
			}
			else
			{
				_editTeam.SetClickStatus(ClickStatus.CharInfo);
			}
		}

		private void CheckAndSetLocked()
		{
			if (_nowTab == TabType.EditTeam)
			{
				_editTeam.CheckAndSetLocked();
			}
		}

		private void Reset()
		{
			DoDisableCommBackground();
			BR.GPanelMgr.PushReturnEvent(CancelOnClick);
			PanelTitleList panel = BR.GCorePanelMgr.GetPanel<PanelTitleList>();
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, panel);
			if (_tgEditTeam != null)
			{
				_tgEditTeam.Set(state: true);
			}
			if (_tgEditDeployment != null)
			{
				_tgEditDeployment.Set(state: false);
			}
			if (_tgDisband != null)
			{
				_tgDisband.Set(state: false);
			}
		}
	}
}

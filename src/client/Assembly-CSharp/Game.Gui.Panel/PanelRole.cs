using System;
using System.Collections.Generic;
using Dungeon2;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Role;
using Game.Player.Role;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelRole : PanelBase, IPanelRoleTutorialTween
	{
		private const string _ROLE_INHERIT_SYSTEM_SWITCHER = "role_inherit";

		private const string _ROLE_RETURN_SYSTEM_SWITCHER = "role_return";

		[Header("Tab UI")]
		[SerializeField]
		private UIToggle _lock;

		[SerializeField]
		private UIToggle _formation;

		[SerializeField]
		private UIToggle _training;

		[SerializeField]
		private UIToggle _advancing;

		[SerializeField]
		private UIToggle _deployment;

		[SerializeField]
		private UIToggle _disband;

		[SerializeField]
		private UIToggle _return;

		[SerializeField]
		private UIToggle _inherit;

		[Header("Tab Notifier UI")]
		[SerializeField]
		private GameObject _advancingNotifer;

		[Header("RoleMenu UI")]
		[SerializeField]
		private UIRoleMenu _uiRoleMenu;

		[SerializeField]
		private UIDisband _uiDisband;

		[Header("UIPlayTween")]
		[SerializeField]
		private UIPlayTween _tabTween;

		[SerializeField]
		private UIPlayTween _roleMenuCenterTween;

		[SerializeField]
		private UIPlayTween _roleMenuSideTween;

		[SerializeField]
		private UIPlayTween _roleMenuHideTween;

		[SerializeField]
		[Header("UITweener")]
		private TweenPosition _roleMenuTweenOut;

		[SerializeField]
		[Header("Tutorial")]
		private UIPlayTween[] _tutorialPlayTween;

		private int _menuGroupID;

		private int _formationGroupID;

		private int _deploymentGroupID;

		private int _disbandGroupID;

		private int _trainingGroupID;

		private int _advancingGroupID;

		private bool _returnMenu;

		private object[] _customParameters;

		private UIRolePageType _rolePageType = UIRolePageType.None;

		private UIRolePageType _tempPageType;

		private UIRoleMenuType _roleMenuType;

		private PanelRoleTraining _panelRoleTraining;

		private PanelRoleAdvancing _panelRoleAdvancing;

		private PanelRoleFormation _panelRoleFormation;

		private UIFormation _uiFormation;

		private EditDeployment _editDeployment;

		public UIRoleShowType RoleShowType;

		private bool _isCommBgClipping = true;

		public PanelRoleFormation PanelRoleFormation
		{
			get
			{
				if (_panelRoleFormation == null)
				{
					_panelRoleFormation = BR.GCorePanelMgr.GetPanel<PanelRoleFormation>("panel_role_formation");
				}
				return _panelRoleFormation;
			}
		}

		public UIRoleMenu UIRoleMenu => _uiRoleMenu;

		private UIFormation UIFormation
		{
			get
			{
				if (_uiFormation == null)
				{
					_uiFormation = PanelRoleFormation.uiFormation;
				}
				return _uiFormation;
			}
		}

		private EditDeployment EditDeployment
		{
			get
			{
				if (_editDeployment == null)
				{
					_editDeployment = PanelRoleFormation.editDeployment;
				}
				return _editDeployment;
			}
		}

		public UIRolePageType RolePageType
		{
			get
			{
				if (_rolePageType == UIRolePageType.None)
				{
					RolePageType = UIRolePageType.Menu;
				}
				return _rolePageType;
			}
			set
			{
				if (value == _rolePageType)
				{
					return;
				}
				_tempPageType = value;
				if (_rolePageType == UIRolePageType.Formation)
				{
					if (UIFormation.CheckIsChanged())
					{
						BR.GSceneMgr.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendTeamCompiledRpc, (Action<UnitSettingOption[]>)SwitchPageType, (UnitSettingOption[])null);
						return;
					}
				}
				else if (_rolePageType == UIRolePageType.EditDeployment && EditDeployment.CheckIsChanged())
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendDeploymentCompiledRpc, (Action<UnitSettingOption[]>)SwitchPageType, (UnitSettingOption[])null);
					return;
				}
				_rolePageType = value;
				_uiRoleMenu.CheckAndSetLocked();
				ReFreshPage();
			}
		}

		public UIRoleMenuType RoleMenuType
		{
			get
			{
				return _roleMenuType;
			}
			set
			{
				if (value != _roleMenuType)
				{
					_roleMenuType = value;
					ReFreshMenu();
				}
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => _isCommBgClipping;

		public UIPlayTween[] GetTutorialTween()
		{
			return _tutorialPlayTween;
		}

		protected override void OnPanelAwake()
		{
			UIEventListener.Get(_formation.gameObject).onClick = OnEditTeamClick;
			UIEventListener.Get(_deployment.gameObject).onClick = OnEditDeploymentClick;
			UIEventListener.Get(_disband.gameObject).onClick = OnDisbandClick;
			UIEventListener.Get(_advancing.gameObject).onClick = OnAdvancingClick;
			UIEventListener.Get(_training.gameObject).onClick = OnTrainingClick;
			UIEventListener.Get(_inherit.gameObject).onClick = OnInheritClick;
			UIEventListener.Get(_return.gameObject).onClick = OnReturnRoleClick;
			Init();
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			RoleShowType = UIRoleShowType.None;
			bool flag = false;
			if (customParameters != null && customParameters.Length >= 2)
			{
				RoleShowType = (UIRoleShowType)(int)customParameters[1];
				UIRoleShowType roleShowType = RoleShowType;
				if (roleShowType == UIRoleShowType.Dungeon)
				{
					flag = true;
				}
			}
			RightSideToggleEnable(!flag);
			_isCommBgClipping = !flag;
			BR.GPanelMgr.PushReturnEvent(OnReturnClick, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, !flag, (!flag) ? this : null);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, OnRoleDataUpdate);
			_customParameters = customParameters;
			if (_customParameters == null || _customParameters.Length == 0)
			{
				RolePageType = UIRolePageType.Menu;
				_returnMenu = false;
			}
			else
			{
				UIRolePageType rolePageType = (UIRolePageType)(int)_customParameters[0];
				RolePageType = rolePageType;
				_returnMenu = RolePageType == UIRolePageType.Menu;
			}
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, _isCommBgClipping);
				UIRoleShowType roleShowType = RoleShowType;
				if (roleShowType == UIRoleShowType.Dungeon)
				{
					SingletonBase<DungeonManager>.Instance.ShowSettingPanel(show: true);
				}
				RoleShowType = UIRoleShowType.None;
				_rolePageType = UIRolePageType.None;
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, OnRoleDataUpdate);
			}
		}

		protected override void OnPanelDestroy()
		{
			_customParameters = null;
			Timing.KillCoroutines(GetInstanceID());
		}

		public void ClosePanel(UnitSettingOption[] settingOption = null)
		{
			BR.GCorePanelMgr.ClosePanel("panel_role");
			RemoveAllSubPanel();
		}

		public void SetTrainingBase(RoleData role)
		{
			if ((bool)_panelRoleTraining)
			{
				if ((bool)_panelRoleTraining.uiTraining)
				{
					_panelRoleTraining.uiTraining.SetBaseRole(role);
					BR.GCorePanelMgr.OpenPanel("panel_role_training");
				}
			}
			else
			{
				PanelUtil.LaunchPanel("panel_role_training", PanelAnchor.Center, OnLaunchedPanelTrainingSetBaseRole, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, role);
			}
		}

		public void SetCraftRule(bool isFilterCraft)
		{
			if ((bool)_panelRoleTraining && (bool)_panelRoleTraining.uiTraining)
			{
				_panelRoleTraining.uiTraining.SetCraftRule(isFilterCraft);
				return;
			}
			PanelUtil.LaunchPanel("panel_role_training", PanelAnchor.Center, OnLaunchedPanelTrainingSetCraftRule, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, isFilterCraft);
		}

		public void SetAdvancingBase(RoleData role)
		{
			if ((bool)_panelRoleAdvancing && (bool)_panelRoleAdvancing.uiAdvancing)
			{
				_panelRoleAdvancing.uiAdvancing.SetBaseRole(role);
				return;
			}
			PanelUtil.LaunchPanel("panel_role_advancing", PanelAnchor.Center, OnLaunchedPanelAdvancingSetBase, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, role);
		}

		private string RolePanelTypeToPanelName(RolePanelType panelType)
		{
			switch (panelType)
			{
			case RolePanelType.PanelRole:
				return "panel_role";
			case RolePanelType.PanelRoleFormation:
				return "panel_role_formation";
			case RolePanelType.PanelRoleTraining:
				return "panel_role_training";
			case RolePanelType.PanelRoleAdvancing:
				return "panel_role_advancing";
			case RolePanelType.PanelRoleInherit:
				return "panel_role_inherit";
			default:
				Debug.LogWarning("跨界面教學Tween頁籤類型錯誤:" + panelType);
				return null;
			}
		}

		public void PlayTutorialTween(RolePanelType panelType, int index, UnityEngine.Object playObj, bool playDirection = true)
		{
			Timing.RunCoroutine(DoCorPlayTutorialTween(panelType, index, playObj, playDirection), GetInstanceID());
		}

		private void Init()
		{
			if (RolePageType == UIRolePageType.None)
			{
				RolePageType = UIRolePageType.Menu;
			}
		}

		private bool OnLaunchedPanelTraining(PanelRes res, ExceptionBase resException, object[] args, bool bCheckArgs = true)
		{
			if (!res)
			{
				Debug.LogError("PanelRole launch RoleTraining failed : Empty res!");
				return false;
			}
			_panelRoleTraining = res.GetComponent<PanelRoleTraining>();
			if (!_panelRoleTraining)
			{
				Debug.LogError("PanelRole launch PanelRoleTraining failed ! " + ((resException == null) ? string.Empty : resException.ToString()));
				return false;
			}
			if (!_panelRoleTraining.uiTraining)
			{
				Debug.LogError("PanelRoleTraining has NO uiTraining!" + ((resException == null) ? string.Empty : resException.ToString()));
				return false;
			}
			if (bCheckArgs && (args == null || args.Length <= 0))
			{
				Debug.LogError("PanelRole launched PanelRoleTraining but no args!");
				return false;
			}
			return true;
		}

		private void OnLaunchedPanelTrainingSetBaseRole(PanelRes res, ExceptionBase resException, object[] args)
		{
			if (OnLaunchedPanelTraining(res, resException, args))
			{
				RoleData roleData = (RoleData)args[0];
				if (roleData == null)
				{
					Debug.LogError("PanelRole launched PanelRoleTraining, but Role is Gone!?");
				}
				else
				{
					_panelRoleTraining.uiTraining.SetBaseRole(roleData);
				}
			}
		}

		private void OnLaunchedPanelTrainingSetCraftRule(PanelRes res, ExceptionBase resException, object[] args)
		{
			if (OnLaunchedPanelTraining(res, resException, args))
			{
				bool craftRule = (bool)args[0];
				_panelRoleTraining.uiTraining.SetCraftRule(craftRule);
			}
		}

		private void OnLaunchedPanelAdvancingSetBase(PanelRes res, ExceptionBase resException, object[] args)
		{
			if (!res)
			{
				Debug.LogError("PanelRole launch PanelRoleAdvaning failed : EmptyRes");
				return;
			}
			_panelRoleAdvancing = res.GetComponent<PanelRoleAdvancing>();
			if (!_panelRoleAdvancing)
			{
				Debug.LogError("PanelRole launch PanelRoleAdvaning failed ! " + ((resException == null) ? string.Empty : resException.ToString()));
				return;
			}
			if (!_panelRoleAdvancing.uiAdvancing)
			{
				Debug.LogError("PanelRoleAdvancing has NO uiAdvancing!" + ((resException == null) ? string.Empty : resException.ToString()));
				return;
			}
			if (args == null || args.Length <= 0)
			{
				Debug.LogError("PanelRole launched but no args!");
				return;
			}
			RoleData roleData = (RoleData)args[0];
			if (roleData == null)
			{
				Debug.LogError("PanelRole launched PanelRoleAdvancing, but Role is Gone!?");
			}
			else
			{
				_panelRoleAdvancing.uiAdvancing.SetBaseRole(roleData);
			}
		}

		private IEnumerator<float> DoCorPlayTutorialTween(RolePanelType panelType, int index, UnityEngine.Object playObj, bool playDirection = true)
		{
			string strPanelName = RolePanelTypeToPanelName(panelType);
			PanelBase pnl = BR.GCorePanelMgr.GetPanel(strPanelName);
			if (!pnl)
			{
				ResOp<PanelRes> pnlOp = BR.GCorePanelMgr.LaunchPanelOp(strPanelName, PanelAnchor.Center, PanelControlOption.DontDo);
				while (pnlOp.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				yield return Timing.WaitForOneFrame;
				pnl = BR.GCorePanelMgr.GetPanel(strPanelName);
			}
			if (!pnl || !(pnl is IPanelRoleTutorialTween))
			{
				Debug.LogError(strPanelName + " get IPanelRoleTutorialTween failed!");
				yield break;
			}
			IPanelRoleTutorialTween IPnl = (IPanelRoleTutorialTween)pnl;
			UIPlayTween[] tutorialPlayTween = IPnl.GetTutorialTween();
			if (tutorialPlayTween != null && tutorialPlayTween.Length <= index)
			{
				Debug.LogWarning("跨界面教學Tween編號異常(),請確認.tutorialPlayTween對應的PlayTween", playObj);
			}
			else if (tutorialPlayTween[index] == null)
			{
				Debug.LogWarning("跨界面教學Tween編號內容為空,請加入tutorialPlayTween對應的PlayTween物件", playObj);
			}
			else
			{
				tutorialPlayTween[index].Play(playDirection);
			}
		}

		private unsafe void SendTeamCompiledRpc(UnitSettingOption[] settingOption)
		{
			UIFormation.SendTeamCompileRpc(new Action(() => SwitchPageType()));
			ReFreshPage();
		}

		private unsafe void SendDeploymentCompiledRpc(UnitSettingOption[] settingOption)
		{
			EditDeployment.SendDeploymentCompileRpc(new Action(() => SwitchPageType()));
			ReFreshPage();
		}

		private unsafe void SendTeamCompiledRpcAndClose(UnitSettingOption[] settingOption)
		{
			UIFormation.SendTeamCompileRpc(new Action(() => ClosePanel()));
		}

		private unsafe void SendDeploymentCompiledRpcAndClose(UnitSettingOption[] settingOption)
		{
			EditDeployment.SendDeploymentCompileRpc(new Action(() => ClosePanel()));
		}

		private void SwitchPageType(UnitSettingOption[] settingOption = null)
		{
			_rolePageType = _tempPageType;
			ReFreshPage();
		}

		private void ReFreshPage()
		{
			switch (_rolePageType)
			{
			case UIRolePageType.Menu:
				_uiRoleMenu.RefreshMenu();
				RoleMenuType = UIRoleMenuType.Center;
				CloseSubPanel("panel_role_training");
				CloseSubPanel("panel_role_advancing");
				CloseSubPanel("panel_role_formation");
				CloseSubPanel("panel_role_inherit");
				CloseSubPanel("panel_role_return");
				LeftSideToggleEnable(act: true);
				_uiDisband.gameObject.SetGoActive(bActive: false);
				break;
			case UIRolePageType.Formation:
				RoleMenuType = UIRoleMenuType.Side;
				CloseSubPanel("panel_role_training");
				CloseSubPanel("panel_role_advancing");
				CloseSubPanel("panel_role_inherit");
				CloseSubPanel("panel_role_return");
				OpenSubPanel("panel_role_formation", SwitchFormationPage);
				LeftSideToggleEnable(act: false);
				_uiDisband.gameObject.SetGoActive(bActive: false);
				break;
			case UIRolePageType.EditDeployment:
				RoleMenuType = UIRoleMenuType.Hide;
				CloseSubPanel("panel_role_training");
				CloseSubPanel("panel_role_advancing");
				CloseSubPanel("panel_role_inherit");
				CloseSubPanel("panel_role_return");
				OpenSubPanel("panel_role_formation", SwitchFormationPage);
				LeftSideToggleEnable(act: false);
				_uiDisband.gameObject.SetGoActive(bActive: false);
				break;
			case UIRolePageType.EditDisband:
				RoleMenuType = UIRoleMenuType.Center;
				CloseSubPanel("panel_role_training");
				CloseSubPanel("panel_role_advancing");
				CloseSubPanel("panel_role_formation");
				CloseSubPanel("panel_role_inherit");
				CloseSubPanel("panel_role_return");
				LeftSideToggleEnable(act: false);
				_uiDisband.gameObject.SetGoActive(bActive: true);
				break;
			case UIRolePageType.Training:
				RoleMenuType = UIRoleMenuType.Side;
				OpenSubPanel("panel_role_training");
				CloseSubPanel("panel_role_advancing");
				CloseSubPanel("panel_role_formation");
				CloseSubPanel("panel_role_inherit");
				CloseSubPanel("panel_role_return");
				LeftSideToggleEnable(act: false);
				_uiDisband.gameObject.SetGoActive(bActive: false);
				break;
			case UIRolePageType.Advancing:
				RoleMenuType = UIRoleMenuType.Side;
				CloseSubPanel("panel_role_training");
				OpenSubPanel("panel_role_advancing");
				CloseSubPanel("panel_role_formation");
				CloseSubPanel("panel_role_inherit");
				CloseSubPanel("panel_role_return");
				LeftSideToggleEnable(act: false);
				_uiDisband.gameObject.SetGoActive(bActive: false);
				break;
			case UIRolePageType.Inherit:
				RoleMenuType = UIRoleMenuType.Side;
				CloseSubPanel("panel_role_training");
				CloseSubPanel("panel_role_advancing");
				CloseSubPanel("panel_role_formation");
				CloseSubPanel("panel_role_return");
				OpenSubPanel("panel_role_inherit");
				LeftSideToggleEnable(act: false);
				_uiDisband.gameObject.SetGoActive(bActive: false);
				break;
			case UIRolePageType.ReturnRole:
				RoleMenuType = UIRoleMenuType.Side;
				CloseSubPanel("panel_role_training");
				CloseSubPanel("panel_role_advancing");
				CloseSubPanel("panel_role_formation");
				CloseSubPanel("panel_role_inherit");
				OpenSubPanel("panel_role_return");
				LeftSideToggleEnable(act: false);
				_uiDisband.gameObject.SetGoActive(bActive: false);
				break;
			}
			_uiRoleMenu.LockStatus = false;
		}

		private void ReFreshMenu()
		{
			switch (_roleMenuType)
			{
			case UIRoleMenuType.Center:
				_uiRoleMenu.WidthNum = 8;
				_uiRoleMenu.RefreshMenu(_uiRoleMenu.MenuRoleRule);
				_roleMenuCenterTween.Play(forward: true);
				break;
			case UIRoleMenuType.Side:
				_uiRoleMenu.WidthNum = 5;
				_uiRoleMenu.RefreshMenu(_uiRoleMenu.MenuRoleRule);
				_roleMenuSideTween.Play(forward: true);
				break;
			case UIRoleMenuType.Hide:
				_roleMenuTweenOut.from = _roleMenuTweenOut.transform.position;
				_roleMenuHideTween.Play(forward: true);
				break;
			}
		}

		private void OpenSubPanel(string subPanelName, Action action = null)
		{
			PanelUtil.CheckToLaunchPanel(subPanelName, PanelAnchor.Center, (action == null) ? new Action(DoNothing) : action, PanelControlOption.ActivePanel, -1);
		}

		private void CloseSubPanel(string subPanelName)
		{
			if ((bool)BR.GCorePanelMgr.GetPanel(subPanelName))
			{
				BR.GCorePanelMgr.ClosePanel(subPanelName);
			}
		}

		private void LeftSideToggleEnable(bool act)
		{
			R_DesignSystemSwitcherForm systemSwitcherForm = RTDesignUtil.SystemSwitcherForm;
			_return.gameObject.SetActive(act && systemSwitcherForm.LookUp.ContainsKey("role_return"));
			_inherit.gameObject.SetActive(act && systemSwitcherForm.LookUp.ContainsKey("role_inherit"));
		}

		private void RightSideToggleEnable(bool act)
		{
			_formation.gameObject.transform.parent.gameObject.SetActive(act);
		}

		private void SwitchFormationPage()
		{
			PanelRoleFormation.SwitchPage();
		}

		private void RemoveAllSubPanel()
		{
			if (!BR.IsShuttingdown && (bool)BR.GCorePanelMgr)
			{
				if ((bool)BR.GCorePanelMgr.GetPanel("panel_role_training"))
				{
					BR.GCorePanelMgr.RemovePanel("panel_role_training");
				}
				if ((bool)BR.GCorePanelMgr.GetPanel("panel_role_advancing"))
				{
					BR.GCorePanelMgr.RemovePanel("panel_role_advancing");
				}
				if ((bool)BR.GCorePanelMgr.GetPanel("panel_role_formation"))
				{
					BR.GCorePanelMgr.RemovePanel("panel_role_formation");
				}
				if ((bool)BR.GCorePanelMgr.GetPanel("panel_role_inherit"))
				{
					BR.GCorePanelMgr.RemovePanel("panel_role_inherit");
				}
				if ((bool)BR.GCorePanelMgr.GetPanel("panel_role_return"))
				{
					BR.GCorePanelMgr.RemovePanel("panel_role_return");
				}
			}
		}

		private void OnRoleDataUpdate(RoleEvent evt)
		{
			_advancingNotifer.SetGoActive(SingletonBase<PlayerRole>.Instance.HasAnyRoleNormalAdvancable() || SingletonBase<PlayerRole>.Instance.HasAnyRoleSpecialAdvancable());
		}

		private void OnEditTeamClick(GameObject go)
		{
			RolePageType = UIRolePageType.Formation;
		}

		private void OnEditDeploymentClick(GameObject go)
		{
			RolePageType = UIRolePageType.EditDeployment;
		}

		private void OnDisbandClick(GameObject go)
		{
			RolePageType = UIRolePageType.EditDisband;
		}

		private void OnAdvancingClick(GameObject go)
		{
			RolePageType = UIRolePageType.Advancing;
		}

		private void OnTrainingClick(GameObject go)
		{
			RolePageType = UIRolePageType.Training;
		}

		private void OnInheritClick(GameObject go)
		{
			RolePageType = UIRolePageType.Inherit;
		}

		private void OnReturnRoleClick(GameObject go)
		{
			RolePageType = UIRolePageType.ReturnRole;
		}

		private void OnReturnClick()
		{
			if (_returnMenu)
			{
				if (RolePageType != 0)
				{
					BR.GPanelMgr.PushReturnEvent(OnReturnClick, this);
					RolePageType = UIRolePageType.Menu;
					return;
				}
			}
			else if (_rolePageType == UIRolePageType.Formation)
			{
				if (UIFormation.CheckIsChanged() && RoleShowType != UIRoleShowType.EndlessTower)
				{
					BR.GPanelMgr.PushReturnEvent(OnReturnClick, this);
					BR.GSceneMgr.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendTeamCompiledRpcAndClose, (Action<UnitSettingOption[]>)ClosePanel, (UnitSettingOption[])null);
					return;
				}
			}
			else if (_rolePageType == UIRolePageType.EditDeployment && EditDeployment.CheckIsChanged())
			{
				BR.GPanelMgr.PushReturnEvent(OnReturnClick, this);
				BR.GSceneMgr.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendDeploymentCompiledRpcAndClose, (Action<UnitSettingOption[]>)ClosePanel, (UnitSettingOption[])null);
				return;
			}
			ClosePanel();
		}

		private void DoNothing()
		{
		}
	}
}

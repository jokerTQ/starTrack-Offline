using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.BracerGuild;
using Game.Gui.Component.Common;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Role;
using Game.Player.Session;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelTraining : PanelBase
	{
		private enum TrainingStep
		{
			BasedRole = 1,
			ConsumedRole
		}

		[SerializeField]
		private UITrainingCharInfo _charInfo;

		[SerializeField]
		private UITrainingTutorSelection _tutorSelection;

		[SerializeField]
		private UIRoleIconMenu _uiRoleIconMenu;

		[SerializeField]
		private UITrainingFx _trainingFx;

		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIPlayTween _disbandTween;

		[SerializeField]
		private UIToggle _tgDisband;

		[SerializeField]
		private UIToggle _tgLock;

		[SerializeField]
		private UIToggle _tgCharInfo;

		[SerializeField]
		private EditTeam _editTeam;

		[SerializeField]
		private GameObject _btnFormation;

		[SerializeField]
		private GameObject _btnAdvancing;

		private bool _sendingRpc;

		private TrainingStep _step;

		private TrainingRule _rule = new TrainingRule();

		private RoleData _oldBaseRole;

		private List<int> _oriBaseRoleCraftData;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			_tgLock.onChange.Add(new EventDelegate(UpdateLockClickStatus));
			_tgCharInfo.onChange.Add(new EventDelegate(UpdateCharInfoClickStatus));
			_tgDisband.onChange.Add(new EventDelegate(DisBandClick));
			UIEventListener.Get(_btnFormation).onClick = OnBtnFormationClick;
			UIEventListener.Get(_btnAdvancing).onClick = OnBtnAdvancingClick;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(Back);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			BandBackToTraining();
			SetUIActions();
			AddEvents();
			_ptEnter.Play(forward: true);
			_tgLock.value = false;
			_tgCharInfo.value = false;
			_editTeam.SetClickStatus(ClickStatus.Training);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, EventUpdateTrainingResult);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(11, SetLockedReceived);
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvents();
				SingletonBase<PlayerSession>.Instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, EventUpdateTrainingResult);
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(11, SetLockedReceived);
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		public void PanelClose()
		{
			BR.GCorePanelMgr.ClosePanel("panel_training");
		}

		private void ConfirmButtonOnClick()
		{
			if (_step == TrainingStep.ConsumedRole)
			{
				CheckRolesAreLegal();
			}
		}

		private void CheckRolesAreLegal()
		{
			if (_rule.BaseRole == null || _rule.BaseRole.Role == null || !SingletonBase<PlayerRole>.Instance.HasRole(_rule.BaseRole.Role.uid))
			{
				return;
			}
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			if (selectedRoles.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				if (!SingletonBase<PlayerRole>.Instance.HasRole(selectedRoles[i].uid))
				{
					return;
				}
			}
			CheckBackpack();
		}

		private void CheckBackpack()
		{
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				if (selectedRoles[i].HasAnyQuartz() || selectedRoles[i].HasEquipmentItem())
				{
					if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull(2))
					{
						BR.GSceneMgr.ShowConfirmMsg(7624, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
						return;
					}
					break;
				}
			}
			CheckRoleRarity();
		}

		private void UpdateLockClickStatus()
		{
			if (_tgLock.value)
			{
				RemoveAllConsumedRole();
				_editTeam.SetClickStatus(ClickStatus.LockChar);
			}
			else
			{
				_editTeam.CheckAndSetLocked();
				UpdateTrainingResult();
				_editTeam.SetClickStatus(ClickStatus.Training);
			}
		}

		private void UpdateCharInfoClickStatus()
		{
			if (_tgCharInfo.value)
			{
				RemoveAllConsumedRole();
				_editTeam.SetClickStatus(ClickStatus.CharInfo);
			}
			else
			{
				_editTeam.SetClickStatus(ClickStatus.Training);
			}
		}

		private void DisBandClick()
		{
			if (_tgDisband.value)
			{
				PanelUtil.CheckToLaunchPanel("panel_disband", PanelAnchor.Center, cbLaunchPanel, PanelControlOption.ActivePanel, -1);
			}
		}

		private void cbLaunchPanel()
		{
			PanelDisband panelDisband = BR.GCorePanelMgr.GetPanel("panel_disband") as PanelDisband;
			panelDisband.ShowPanel(BandBackToTraining);
			ShowBandTween();
		}

		private void OnBtnFormationClick(GameObject go)
		{
			_editTeam.CheckAndSetLocked();
			PanelClose();
			BR.GPanelMgr.RemoveReturnEvent(Back);
			PanelUtil.LaunchPanel("panel_formation", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnBtnAdvancingClick(GameObject go)
		{
			_editTeam.CheckAndSetLocked();
			PanelClose();
			BR.GPanelMgr.RemoveReturnEvent(Back);
			PanelUtil.LaunchPanel("panel_advancing", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void BandBackToTraining()
		{
			_tgDisband.value = false;
			ShowBandTween();
		}

		private void ShowBandTween()
		{
			_disbandTween.Play(_tgDisband.value);
			ResetUI();
		}

		private void CheckRoleRarity()
		{
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			bool flag = false;
			bool flag2 = _rule.HasCraftMaterial();
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				if (!selectedRoles[i].NonRegular && selectedRoles[i].Rarity >= 4)
				{
					flag = true;
					break;
				}
			}
			if (flag || flag2)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(200003251, HasAttrBonusMaterial, null, UnitSettingOption.TextFormatParam((!flag) ? string.Empty : ("\n" + CommonUtil.GetText(200003252)), (!flag2) ? string.Empty : ("\n" + CommonUtil.GetText(200003254))));
			}
			else
			{
				HasAttrBonusMaterial(null);
			}
		}

		private void HasAttrBonusMaterial(UnitSettingOption[] settingOption)
		{
			if (_rule.HasAttrBonusMaterial())
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(200003339, (Action<UnitSettingOption[]>)CheckHasRedundantExp, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				CheckHasRedundantExp(null);
			}
		}

		private void CheckHasRedundantExp(UnitSettingOption[] settingOption)
		{
			int redundantExp = _rule.RedundantExp;
			if (redundantExp > 0)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(1061, CheckHasAnyCraftUpgradeOnly, null, UnitSettingOption.TextFormatParam(redundantExp.ToString()));
			}
			else
			{
				CheckHasAnyCraftUpgradeOnly(null);
			}
		}

		private void CheckHasAnyCraftUpgradeOnly(UnitSettingOption[] settingOption)
		{
			bool flag = _rule.BaseRole.Role.level == _rule.BaseRole.Role.LevelMax;
			bool hasAnyCraftUpgrade = _rule.HasAnyCraftUpgrade;
			if (flag && hasAnyCraftUpgrade)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(1062, (Action<UnitSettingOption[]>)CheckHasAvatar, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				CheckHasAvatar(null);
			}
		}

		private void CheckHasAvatar(UnitSettingOption[] settingOption)
		{
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			List<string> list = new List<string>();
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				if (selectedRoles[i].AvatarId != 0)
				{
					list.Add(selectedRoles[i].Name);
				}
			}
			if (list.Count > 0)
			{
				string text = list[0];
				string text2 = ((list.Count <= 1) ? string.Empty : string.Format(CommonUtil.GetText(7623), list.Count - 1));
				BR.GSceneMgr.ShowConfirmCacelMsg(2001341, CheckConsumeHasAttrBonus, null, UnitSettingOption.TextFormatParam(text, text2));
			}
			else
			{
				CheckConsumeHasAttrBonus(null);
			}
		}

		private void CheckConsumeHasAttrBonus(UnitSettingOption[] settingOption)
		{
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				using (Dictionary<int, int>.Enumerator enumerator = selectedRoles[i].AttrBonus.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!dictionary.ContainsKey(enumerator.Current.Key))
						{
							dictionary.Add(enumerator.Current.Key, 0);
						}
						Dictionary<int, int> dictionary2;
						Dictionary<int, int> dictionary3 = (dictionary2 = dictionary);
						int key;
						int key2 = (key = enumerator.Current.Key);
						key = dictionary2[key];
						dictionary3[key2] = key + enumerator.Current.Value;
					}
				}
			}
			if (dictionary.Count > 0)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(2000845, CheckResultAttrBonusOverflow, null);
			}
			else
			{
				CheckResultAttrBonusOverflow(null);
			}
		}

		private void CheckResultAttrBonusOverflow(UnitSettingOption[] settingOption)
		{
			RoleData role = _rule.BaseRole.Role;
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			List<int> list = new List<int>();
			RoleUtil.AttrBonusUpgradeSimulation(role, selectedRoles, list);
			if (list.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < list.Count; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(((RoleAttribute)list[i]).ToString());
				}
				BR.GSceneMgr.ShowConfirmCacelMsg(2000846, SendTraining, null, UnitSettingOption.TextFormatParam(stringBuilder.ToString()));
			}
			else
			{
				SendTraining(null);
			}
		}

		private void SendTraining(UnitSettingOption[] settingOption)
		{
			OpenLoadingMinor();
			_oldBaseRole = _rule.BaseRole.Role.CloneRole();
			_oriBaseRoleCraftData = GetRoleCraftData(_oldBaseRole);
			SingletonBase<PlayerRole>.Instance.TrainRole(_rule.BaseRole.Role, _tutorSelection.GetSelectedRoles().ToArray());
		}

		private void TrainingRoleReceived(RoleEvent evt)
		{
			CloseLoadingMinor();
			ServerTrainRoleEventArgs serverTrainRoleEventArgs = (ServerTrainRoleEventArgs)evt.EventArgs;
			ShowFx(serverTrainRoleEventArgs.Success);
			_tutorSelection.ActivateConfirmButton(active: false);
		}

		private void ShowFx(bool success)
		{
			_trainingFx.PlayFX(success, _tutorSelection.GetValidSlotIndex(), OnFxPlayingFinished);
		}

		private void OnFxPlayingFinished()
		{
			ShowCraftUpgrade();
			ResetUI();
			SetUpgradedBaseRole();
		}

		private void ShowCraftUpgrade()
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_oldBaseRole.uid);
			BR.GCorePanelMgr.LaunchPanel("panel_craftupgrade", PanelAnchor.Center, OnPanelCraftUpgradeLaunched, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, role);
		}

		private void OnPanelCraftUpgradeLaunched(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			RoleData newRole = (RoleData)args[0];
			PanelCraftUpgrade panel = BR.GCorePanelMgr.GetPanel<PanelCraftUpgrade>();
			panel.ShowUpgradedCrafts(_oldBaseRole, newRole, null, _oriBaseRoleCraftData);
		}

		private void CharInfoOnClickAction()
		{
			if (_step != TrainingStep.BasedRole)
			{
				_charInfo.SetUISelecting(selecting: true);
				_tutorSelection.Reset();
				_tutorSelection.SetUISelecting(selecting: false);
				_rule.SelectingBase = true;
				int page = _uiRoleIconMenu.Page;
				_uiRoleIconMenu.UpdateRoleData(_rule);
				_uiRoleIconMenu.SetPage(page);
				_step = TrainingStep.BasedRole;
			}
		}

		private void SetBaseRole(RoleData role)
		{
			if (_step != TrainingStep.ConsumedRole)
			{
				_charInfo.SetRole(role);
				_charInfo.SetUISelecting(selecting: false);
				_tutorSelection.Reset();
				_tutorSelection.SetUISelecting(selecting: true);
				_tutorSelection.SetSelectableCount(5);
				_rule.SelectingBase = false;
				UpdateTrainingResult();
				_step = TrainingStep.ConsumedRole;
			}
		}

		private void SetUpgradedBaseRole()
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_oldBaseRole.uid);
			SetBaseRole(role);
		}

		private void UIRoleIconOnClick(UIRoleIconEvent evt)
		{
			if (_editTeam.clickStatus != ClickStatus.Training)
			{
				return;
			}
			RoleData role = evt.Icon.UIRole.Role;
			if (_step == TrainingStep.BasedRole)
			{
				TrainingRule.OperationStatus baseOperationStatus = _rule.GetBaseOperationStatus(role);
				if (CheckStatusAndShowMessage(baseOperationStatus, role))
				{
					SetBaseRole(role);
				}
			}
			else if (_step == TrainingStep.ConsumedRole)
			{
				TrainingRule.OperationStatus consumeOperationStatus = _rule.GetConsumeOperationStatus(role);
				switch (consumeOperationStatus)
				{
				case TrainingRule.OperationStatus.IsBaseRole:
					CharInfoOnClickAction();
					return;
				case TrainingRule.OperationStatus.IsConsumeRole:
					RemoveConsumedRole(role);
					return;
				}
				if (CheckStatusAndShowMessage(consumeOperationStatus, role))
				{
					AddConsumedRole(role);
				}
			}
			else
			{
				Log.Warn("Unexpected training step {0}", _step);
			}
		}

		private bool CheckStatusAndShowMessage(TrainingRule.OperationStatus status, RoleData role)
		{
			switch (status)
			{
			case TrainingRule.OperationStatus.NonLegendCatalyst:
				BR.GSceneMgr.ShowConfirmMsg(1066, null);
				break;
			case TrainingRule.OperationStatus.LeadingRole:
			case TrainingRule.OperationStatus.SupportingRole:
				BR.GSceneMgr.ShowConfirmMsg(1212, null);
				break;
			case TrainingRule.OperationStatus.Locked:
				BR.GSceneMgr.ShowConfirmMsg(1222, null);
				break;
			case TrainingRule.OperationStatus.InTeam:
			case TrainingRule.OperationStatus.InEndlessTower:
				BR.GSceneMgr.ShowConfirmMsg(1221, null);
				break;
			case TrainingRule.OperationStatus.InExpedition:
				BR.GSceneMgr.ShowConfirmMsg(1223, null);
				break;
			case TrainingRule.OperationStatus.InProduction:
			case TrainingRule.OperationStatus.InCabin:
				BR.GSceneMgr.ShowConfirmMsg(1225, null);
				break;
			case TrainingRule.OperationStatus.InconsumableByFlag:
				BR.GSceneMgr.ShowConfirmMsg(1202, null);
				break;
			case TrainingRule.OperationStatus.NonRegular:
				BR.GSceneMgr.ShowConfirmMsg(1210, null);
				break;
			case TrainingRule.OperationStatus.IsKizunaMember:
			case TrainingRule.OperationStatus.HasKizunaMember:
				BR.GSceneMgr.ShowConfirmMsg(1224, null);
				break;
			}
			return status == TrainingRule.OperationStatus.Pass;
		}

		private void AddConsumedRole(RoleData role)
		{
			if (_step == TrainingStep.ConsumedRole && _tutorSelection.AddRole(role))
			{
				UpdateTrainingResult();
			}
		}

		private void RemoveConsumedRole(RoleData role)
		{
			if (_step == TrainingStep.ConsumedRole && _tutorSelection.RemoveRole(role))
			{
				UpdateTrainingResult();
			}
		}

		private void RemoveAllConsumedRole()
		{
			_tutorSelection.RemoveAllSelectRole();
			UpdateTrainingResult();
		}

		private void TutorSelectionRoleOnClickAction(UITrainingSelectionRole roleData)
		{
			if (_step == TrainingStep.ConsumedRole && roleData.Role != null)
			{
				RemoveConsumedRole(roleData.Role);
			}
		}

		private void Back()
		{
			BR.GCorePanelMgr.ClosePanel("panel_training");
		}

		private void ResetUI()
		{
			_step = TrainingStep.BasedRole;
			_charInfo.Reset();
			_charInfo.SetUISelecting(selecting: true);
			_rule.Reset();
			_uiRoleIconMenu.UpdateRoleData(_rule);
			_tutorSelection.Reset();
		}

		private void EventUpdateTrainingResult(CurrencyEvent evt)
		{
			UpdateTrainingResult();
		}

		private void UpdateTrainingResult()
		{
			RoleData role = _charInfo.Role;
			if (role != null)
			{
				List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
				RoleTrainingResult roleTrainingResult = SingletonBase<PlayerRole>.Instance.CalcTrainingResult(role, selectedRoles.ToArray());
				_charInfo.UpdateTrainingResult(roleTrainingResult);
				int num = (roleTrainingResult.currencies.ContainsKey(CurrencyType.Mira) ? roleTrainingResult.currencies[CurrencyType.Mira] : 0);
				bool flag = ((num <= (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira)) ? true : false);
				Color color = ((!flag) ? Color.red : Color.white);
				_tutorSelection.SetCostMira(num, color);
				_tutorSelection.ActivateConfirmButton(flag && selectedRoles.Count > 0);
				UIRoleData uIRoleData = _uiRoleIconMenu.GetUIRoleData(_charInfo.Role);
				_rule.BaseRole = uIRoleData;
				List<UIRoleData> list = new List<UIRoleData>();
				for (int i = 0; i < selectedRoles.Count; i++)
				{
					UIRoleData uIRoleData2 = _uiRoleIconMenu.GetUIRoleData(selectedRoles[i]);
					list.Add(uIRoleData2);
				}
				_rule.ConsumeRoles = list;
				_rule.LevelMax = roleTrainingResult.lv == role.LevelMax;
				_rule.RedundantExp = roleTrainingResult.redundantXp;
				int page = _uiRoleIconMenu.Page;
				_uiRoleIconMenu.UpdateRoleData(_rule);
				_uiRoleIconMenu.SetPage(page);
			}
		}

		private void SetLockedReceived(RoleEvent evt)
		{
			UpdateTrainingResult();
		}

		private List<int> GetRoleCraftData(RoleData role)
		{
			if (role == null)
			{
				return new List<int>();
			}
			Craft craft = SingletonBase<PlayerRole>.Instance.GetCraft(role.CraftGroup);
			if (craft == null)
			{
				return new List<int>();
			}
			return craft.GetCrafts(role.Rarity, role.AvatarId, role.GetEquipmentItemGroups());
		}

		private void SetUIActions()
		{
			_charInfo.SetRoleOnClickAction(CharInfoOnClickAction);
			_tutorSelection.SetRolesOnClickAction(TutorSelectionRoleOnClickAction);
			_tutorSelection.SetConfirmButtonOnClickAction(ConfirmButtonOnClick);
		}

		private void AddEvents()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(8, TrainingRoleReceived);
			_uiRoleIconMenu.Event.AddNotExistListener(3, UIRoleIconOnClick);
		}

		private void RemoveEvents()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(8, TrainingRoleReceived);
			_uiRoleIconMenu.Event.RemoveExistListener(3, UIRoleIconOnClick);
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("Training");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("Training");
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			CloseLoadingMinor();
		}
	}
}

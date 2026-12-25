using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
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
	public class PanelAdvancing : PanelBase
	{
		private enum AdvancingType
		{
			Normal,
			Special
		}

		private enum AdvancingStep
		{
			BasedRole = 1,
			ConsumedRole
		}

		private const int _MANUAL_ADVANCING_ID = 44;

		[SerializeField]
		private UIButton _btnNormal;

		[SerializeField]
		private UIButton _btnSpecial;

		[SerializeField]
		private UIAdvancingCharInfo _charInfo;

		[SerializeField]
		private UIAdvancingTutorSelection _tutorSelection;

		[SerializeField]
		private UIRoleIconMenu _uiRoleIconMenu;

		[SerializeField]
		private UITrainingFx _trainingFx;

		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private GameObject _goNormalNotifier;

		[SerializeField]
		private GameObject _goSpecialNotifier;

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
		private GameObject _btnTraining;

		[SerializeField]
		private GameObject _btnFormation;

		[SerializeField]
		private GameObject _btnTutorial;

		private AdvancingType _type;

		private AdvancingStep _step;

		private AdvancingRule _rule = new AdvancingRule();

		private RoleData _oldBaseRole;

		private List<int> _oriBaseRoleCraftData;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			UIEventListener.Get(_btnFormation).onClick = OnBtnFormationClick;
			UIEventListener.Get(_btnTraining).onClick = OnBtnTrainingClick;
			UIEventListener.Get(_btnTutorial).onClick = OnBtnTutorialClick;
			_tgDisband.onChange.Add(new EventDelegate(DisBandClick));
			_tgLock.onChange.Add(new EventDelegate(UpdateLockClickStatus));
			_tgCharInfo.onChange.Add(new EventDelegate(UpdateCharInfoClickStatus));
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			_type = AdvancingType.Normal;
			ResetUI();
			SetUIActions();
			AddEvents();
			BandBackToAdvancing();
			_ptEnter.Play(forward: true);
			_tgLock.value = false;
			_tgCharInfo.value = false;
			_editTeam.SetClickStatus(ClickStatus.Advancing);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(11, SetLockedReceived);
			BR.GPanelMgr.PushReturnEvent(Back);
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvents();
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(11, SetLockedReceived);
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		public void PanelClose()
		{
			BR.GCorePanelMgr.ClosePanel("panel_advancing");
		}

		private void ConfirmButtonOnClick()
		{
			if (_step == AdvancingStep.ConsumedRole)
			{
				CheckRolesAreLegal();
			}
		}

		private void OnBtnTrainingClick(GameObject go)
		{
			_editTeam.CheckAndSetLocked();
			Back();
			BR.GPanelMgr.RemoveReturnEvent(Back);
			PanelUtil.LaunchPanel("panel_training", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnBtnFormationClick(GameObject go)
		{
			_editTeam.CheckAndSetLocked();
			Back();
			BR.GPanelMgr.RemoveReturnEvent(Back);
			PanelUtil.LaunchPanel("panel_formation", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void DisBandClick()
		{
			if (_tgDisband.value)
			{
				PanelUtil.CheckToLaunchPanel("panel_disband", PanelAnchor.Center, cbLaunchPanel, PanelControlOption.ActivePanel, -1);
			}
		}

		private void OnBtnTutorialClick(GameObject go)
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_bracer_journal", PanelAnchor.Center, OnLaunchedPanelJournal, PanelControlOption.ActivePanel);
		}

		private void OnLaunchedPanelJournal(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelJournal panelJournal = resObj as PanelJournal;
			panelJournal.SetTab(5);
			PanelUtil.CheckToLaunchPanel("panel_bracer_journal_manual", PanelAnchor.Center, ManualPanelOpenAdvancing, PanelControlOption.ActivePanel, -1);
		}

		private void ManualPanelOpenAdvancing()
		{
			PanelJournalManual panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelJournalManual>();
			panel.AchievementTabItemOnClick(44);
		}

		private void cbLaunchPanel()
		{
			PanelDisband panelDisband = BR.GCorePanelMgr.GetPanel("panel_disband") as PanelDisband;
			panelDisband.ShowPanel(BandBackToAdvancing);
			ShowBandTween();
		}

		private void BandBackToAdvancing()
		{
			_tgDisband.value = false;
			ShowBandTween();
		}

		private void ShowBandTween()
		{
			_disbandTween.Play(_tgDisband.value);
			ResetUI();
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
				UpdateAdvancingResult();
				_editTeam.SetClickStatus(ClickStatus.Advancing);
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
				_editTeam.SetClickStatus(ClickStatus.Advancing);
			}
		}

		private void CheckRolesAreLegal()
		{
			RoleData role = _charInfo.Role;
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			RoleAdvancingResult roleAdvancingResult = ((_type != 0) ? SingletonBase<PlayerRole>.Instance.CalcSpecialAdvancingResult(role, selectedRoles.ToArray()) : SingletonBase<PlayerRole>.Instance.CalcNormalAdvancingResult(role, selectedRoles.ToArray()));
			_charInfo.UpdateAdvancingResult(roleAdvancingResult, _type == AdvancingType.Normal && selectedRoles.Count > 0);
			int num = roleAdvancingResult?.mira ?? 0;
			if (roleAdvancingResult == null)
			{
				_tutorSelection.ActiveConfirmButton(active: false);
			}
			else if (_type == AdvancingType.Normal && role.Rarity == 6)
			{
				BR.GSceneMgr.ShowConfirmMsg(200003259, null);
			}
			else if (!roleAdvancingResult.lvMax)
			{
				BR.GSceneMgr.ShowConfirmMsg(200003258, null);
			}
			else if (selectedRoles.Count != roleAdvancingResult.requiredCount)
			{
				BR.GSceneMgr.ShowConfirmMsg(200003256, null, UnitSettingOption.TextFormatParam(role.Rarity.ToString()));
			}
			else if (num > (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira))
			{
				BR.GSceneMgr.ShowConfirmMsg(200003257, null);
			}
			else
			{
				if (_rule.BaseRole == null || _rule.BaseRole.Role == null || !SingletonBase<PlayerRole>.Instance.HasRole(_rule.BaseRole.Role.uid))
				{
					return;
				}
				List<RoleData> selectedRoles2 = _tutorSelection.GetSelectedRoles();
				if (selectedRoles2.Count <= 0)
				{
					return;
				}
				for (int i = 0; i < selectedRoles2.Count; i++)
				{
					if (!SingletonBase<PlayerRole>.Instance.HasRole(selectedRoles2[i].uid))
					{
						return;
					}
				}
				CheckBackpack();
			}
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
						BR.GSceneMgr.ShowConfirmMsg(7624, (Action<UnitSettingOption[]>)AdvancingCancel, (UnitSettingOption[])null);
						return;
					}
					break;
				}
			}
			CheckRoleRarity();
		}

		private void CheckRoleRarity()
		{
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			if (selectedRoles.Count <= 0)
			{
				return;
			}
			bool flag = false;
			bool flag2 = _rule.HasBonusChanceMaterial();
			bool flag3 = _rule.HasSpecialBonusChanceMaterial();
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				if (!selectedRoles[i].NonRegular && selectedRoles[i].Rarity >= 4)
				{
					flag = true;
					break;
				}
			}
			if (flag || flag2 || flag3)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(200003251, CheckHasAvatar, null, (_type != 0) ? UnitSettingOption.TextFormatParam((!flag) ? string.Empty : ("\n" + CommonUtil.GetText(200003252)), (!flag3) ? string.Empty : ("\n" + CommonUtil.GetText(200003255))) : UnitSettingOption.TextFormatParam((!flag) ? string.Empty : ("\n" + CommonUtil.GetText(200003252)), (!flag2) ? string.Empty : ("\n" + CommonUtil.GetText(200003253))));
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
				BR.GSceneMgr.ShowConfirmCacelMsg(2001341, CheckIsLevelLimitOrAvatarLimit, AdvancingCancel, UnitSettingOption.TextFormatParam(text, text2));
			}
			else
			{
				CheckIsLevelLimitOrAvatarLimit(null);
			}
		}

		private void CheckIsLevelLimitOrAvatarLimit(UnitSettingOption[] settingOption)
		{
			if (!_rule.IsNormalType)
			{
				RoleData role = _rule.BaseRole.Role;
				List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
				bool flag = role.level != 40;
				for (int i = 0; i < selectedRoles.Count; i++)
				{
					bool flag2 = false;
					bool flag3 = false;
					bool flag4 = false;
					if (selectedRoles[i].RoleGroup == role.RoleGroup && role.AvatarId != 0)
					{
						int avatarLevel = role.GetAvatarLevel(selectedRoles[i].AvatarId);
						int avatarMaxLevel = role.GetAvatarMaxLevel(selectedRoles[i].AvatarId);
						flag4 = true;
						flag2 = avatarLevel < avatarMaxLevel;
						flag3 = avatarLevel == -1;
					}
					if (!flag && !flag2)
					{
						BR.GSceneMgr.ShowConfirmMsg(2001345, AdvancingCancel);
						if (flag4 && role.GetAvatarMaxLevel(selectedRoles[i].AvatarId) == 5)
						{
							BR.GSceneMgr.ShowConfirmMsg(2001346, AdvancingCancel);
						}
						return;
					}
					string text = (flag ? 2 : 0).ToString();
					string text2 = selectedRoles[i].Name;
					if (flag2)
					{
						if (flag3)
						{
							BR.GSceneMgr.ShowConfirmCacelMsg(2001343, CheckConsumeHasAttrBonus, AdvancingCancel, UnitSettingOption.TextFormatParam(text, text2));
						}
						else
						{
							BR.GSceneMgr.ShowConfirmCacelMsg(2001344, CheckConsumeHasAttrBonus, AdvancingCancel, UnitSettingOption.TextFormatParam(text, text2, "1"));
						}
					}
					else
					{
						BR.GSceneMgr.ShowConfirmCacelMsg(2001342, CheckConsumeHasAttrBonus, AdvancingCancel, UnitSettingOption.TextFormatParam(text));
					}
					if (i == 0)
					{
						return;
					}
				}
			}
			CheckConsumeHasAttrBonus(null);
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
				BR.GSceneMgr.ShowConfirmCacelMsg(2000845, CheckResultAttrBonusOverflow, AdvancingCancel);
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
				BR.GSceneMgr.ShowConfirmCacelMsg(2000846, SendAdvancing, null, UnitSettingOption.TextFormatParam(stringBuilder.ToString()));
			}
			else
			{
				SendAdvancing(null);
			}
		}

		private void SendAdvancing(UnitSettingOption[] settingOption)
		{
			OpenLoadingMinor();
			_oldBaseRole = _rule.BaseRole.Role.CloneRole();
			_oriBaseRoleCraftData = GetRoleCraftData(_rule.NextRole);
			_tutorSelection.ActiveConfirmButton(active: false);
			SingletonBase<PlayerRole>.Instance.AdvanceRole(_rule.BaseRole.Role, _tutorSelection.GetSelectedRoles().ToArray(), consumeChanceItem: false);
		}

		private void AdvancingCancel(UnitSettingOption[] settingOption)
		{
		}

		private void AdvanceRoleReceived(RoleEvent evt)
		{
			CloseLoadingMinor();
			ServerAdvanceRoleEventArgs serverAdvanceRoleEventArgs = (ServerAdvanceRoleEventArgs)evt.EventArgs;
			ShowFx(serverAdvanceRoleEventArgs.Success);
			CheckMenuButtonNofity();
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
			if (_step != AdvancingStep.BasedRole)
			{
				_charInfo.SetUISelecting(selecting: true);
				_tutorSelection.Reset();
				_tutorSelection.SetUISelecting(selecting: false);
				_tutorSelection.ActiveConfirmButton(active: false);
				_rule.SelectingBase = true;
				int page = _uiRoleIconMenu.Page;
				_uiRoleIconMenu.UpdateRoleData(_rule);
				_uiRoleIconMenu.SetPage(page);
				_step = AdvancingStep.BasedRole;
			}
		}

		private void SetBaseRole(RoleData role)
		{
			if (_step != AdvancingStep.ConsumedRole)
			{
				_charInfo.SetRole(role);
				_charInfo.SetUISelecting(selecting: false);
				_tutorSelection.Reset();
				_tutorSelection.SetUISelecting(selecting: true);
				_rule.SelectingBase = false;
				UpdateAdvancingResult();
				_step = AdvancingStep.ConsumedRole;
			}
		}

		private void SetUpgradedBaseRole()
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_oldBaseRole.uid);
			SetBaseRole(role);
		}

		private void UIRoleIconOnClick(UIRoleIconEvent evt)
		{
			if (_editTeam.clickStatus != ClickStatus.Advancing)
			{
				return;
			}
			RoleData role = evt.Icon.UIRole.Role;
			if (_step == AdvancingStep.BasedRole)
			{
				AdvancingRule.OperationStatus baseOperationStatus = _rule.GetBaseOperationStatus(role);
				if (CheckStatusAndShowMessage(baseOperationStatus, role))
				{
					SetBaseRole(role);
				}
			}
			else if (_step == AdvancingStep.ConsumedRole)
			{
				AdvancingRule.OperationStatus consumeOperationStatus = _rule.GetConsumeOperationStatus(role);
				switch (consumeOperationStatus)
				{
				case AdvancingRule.OperationStatus.IsBaseRole:
					CharInfoOnClickAction();
					return;
				case AdvancingRule.OperationStatus.IsConsumeRole:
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
				Log.Warn("Unexpected advancing step {0}", _step);
			}
		}

		private bool CheckStatusAndShowMessage(AdvancingRule.OperationStatus status, RoleData role)
		{
			switch (status)
			{
			case AdvancingRule.OperationStatus.NonLegendCatalyst:
				BR.GSceneMgr.ShowConfirmMsg(1065, null);
				break;
			case AdvancingRule.OperationStatus.LeadingRole:
			case AdvancingRule.OperationStatus.SupportingRole:
				BR.GSceneMgr.ShowConfirmMsg(1213, null);
				break;
			case AdvancingRule.OperationStatus.Locked:
				BR.GSceneMgr.ShowConfirmMsg(1222, null);
				break;
			case AdvancingRule.OperationStatus.InTeam:
			case AdvancingRule.OperationStatus.InEndlessTower:
				BR.GSceneMgr.ShowConfirmMsg(1221, null);
				break;
			case AdvancingRule.OperationStatus.InExpedition:
				BR.GSceneMgr.ShowConfirmMsg(1223, null);
				break;
			case AdvancingRule.OperationStatus.InProduction:
			case AdvancingRule.OperationStatus.InCabin:
				BR.GSceneMgr.ShowConfirmMsg(1225, null);
				break;
			case AdvancingRule.OperationStatus.InconsumableByFlag:
				BR.GSceneMgr.ShowConfirmMsg(1203, null);
				break;
			case AdvancingRule.OperationStatus.NonRegular:
				BR.GSceneMgr.ShowConfirmMsg(1231, null);
				break;
			case AdvancingRule.OperationStatus.IsKizunaMember:
			case AdvancingRule.OperationStatus.HasKizunaMember:
				BR.GSceneMgr.ShowConfirmMsg(1224, null);
				break;
			}
			return status == AdvancingRule.OperationStatus.Pass;
		}

		private void AddConsumedRole(RoleData role)
		{
			if (_step == AdvancingStep.ConsumedRole && _tutorSelection.AddRole(role))
			{
				UpdateAdvancingResult();
			}
		}

		private void RemoveConsumedRole(RoleData role)
		{
			if (_step == AdvancingStep.ConsumedRole && _tutorSelection.RemoveRole(role))
			{
				UpdateAdvancingResult();
			}
		}

		private void RemoveAllConsumedRole()
		{
			_tutorSelection.RemoveAllSelectRole();
			UpdateAdvancingResult();
		}

		private void TutorSelectionRoleOnClickAction(UIAdvancingSelectionRole roleData)
		{
			if (_step == AdvancingStep.ConsumedRole && roleData.Role != null)
			{
				RemoveConsumedRole(roleData.Role);
			}
		}

		private void Back()
		{
			BR.GCorePanelMgr.ClosePanel("panel_advancing");
		}

		private void ResetUI()
		{
			_charInfo.UpdateChance(showChance: false);
			_step = AdvancingStep.BasedRole;
			_btnNormal.gameObject.GetOrAddComponent<UIToggle>().Set(_type == AdvancingType.Normal);
			_btnSpecial.gameObject.GetOrAddComponent<UIToggle>().Set(_type == AdvancingType.Special);
			_charInfo.Reset(_type == AdvancingType.Normal);
			_charInfo.SetUISelecting(selecting: true);
			_tutorSelection.Reset();
			_goNormalNotifier.SetGoActive(SingletonBase<PlayerRole>.Instance.HasAnyRoleNormalAdvancable());
			_goSpecialNotifier.SetGoActive(SingletonBase<PlayerRole>.Instance.HasAnyRoleSpecialAdvancable());
			_rule.Reset();
			_rule.IsNormalType = _type == AdvancingType.Normal;
			_uiRoleIconMenu.UpdateRoleData(_rule);
		}

		private void SetUIActions()
		{
			_btnNormal.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonNormalTypeOnClick;
			_btnSpecial.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonSpecialTypeOnClick;
			_charInfo.SetRoleOnClickAction(CharInfoOnClickAction);
			_tutorSelection.SetConfirmButtonOnClickAction(ConfirmButtonOnClick);
			_tutorSelection.SetRolesOnClickAction(TutorSelectionRoleOnClickAction);
		}

		private void ButtonNormalTypeOnClick(GameObject go)
		{
			if (_type != 0)
			{
				_type = AdvancingType.Normal;
				ResetUI();
			}
		}

		private void ButtonSpecialTypeOnClick(GameObject go)
		{
			if (_type != AdvancingType.Special)
			{
				_type = AdvancingType.Special;
				ResetUI();
			}
		}

		private void EventUpdateAdvancingResult(CurrencyEvent evt)
		{
			UpdateAdvancingResult();
		}

		private void UpdateAdvancingResult()
		{
			RoleData role = _charInfo.Role;
			if (role != null)
			{
				List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
				RoleAdvancingResult roleAdvancingResult = ((_type != 0) ? SingletonBase<PlayerRole>.Instance.CalcSpecialAdvancingResult(role, selectedRoles.ToArray()) : SingletonBase<PlayerRole>.Instance.CalcNormalAdvancingResult(role, selectedRoles.ToArray()));
				_charInfo.UpdateAdvancingResult(roleAdvancingResult, _type == AdvancingType.Normal && selectedRoles.Count > 0);
				int num = roleAdvancingResult?.requiredCount ?? 0;
				_tutorSelection.SetSelectableCount(num);
				int num2 = roleAdvancingResult?.mira ?? 0;
				Color color = ((num2 > (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira) || 1 == 0) ? Color.red : Color.white);
				_tutorSelection.SetCostMira(num2, color);
				bool flag = roleAdvancingResult != null;
				_tutorSelection.ActiveConfirmButton(flag);
				UIRoleData uIRoleData = _uiRoleIconMenu.GetUIRoleData(_charInfo.Role);
				_rule.BaseRole = uIRoleData;
				List<UIRoleData> list = new List<UIRoleData>();
				for (int i = 0; i < selectedRoles.Count; i++)
				{
					UIRoleData uIRoleData2 = _uiRoleIconMenu.GetUIRoleData(selectedRoles[i]);
					list.Add(uIRoleData2);
				}
				_rule.ConsumeRoles = list;
				_rule.ConsumableCount = num;
				int page = _uiRoleIconMenu.Page;
				_uiRoleIconMenu.UpdateRoleData(_rule);
				_uiRoleIconMenu.SetPage(page);
				_rule.NextRole = ((roleAdvancingResult == null || roleAdvancingResult.role == null) ? null : roleAdvancingResult.role);
			}
		}

		private void SetLockedReceived(RoleEvent evt)
		{
			UpdateAdvancingResult();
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

		private void CheckMenuButtonNofity()
		{
			PanelMenuBtn panel = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
			if (SingletonBase<PlayerRole>.Instance.HasAnyRoleAdvancable())
			{
				panel.Event.Dispatch(3, new PanelMenuBtnEvent(5));
			}
			else
			{
				panel.Event.Dispatch(4, new PanelMenuBtnEvent(5));
			}
		}

		private void AddEvents()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(9, AdvanceRoleReceived);
			_uiRoleIconMenu.Event.AddNotExistListener(3, UIRoleIconOnClick);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, EventUpdateAdvancingResult);
		}

		private void RemoveEvents()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(9, AdvanceRoleReceived);
			_uiRoleIconMenu.Event.RemoveExistListener(3, UIRoleIconOnClick);
			SingletonBase<PlayerSession>.Instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
			SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, EventUpdateAdvancingResult);
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("Advancing");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("Advancing");
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			if (_charInfo.Role != null)
			{
				UpdateAdvancingResult();
			}
			CloseLoadingMinor();
		}
	}
}

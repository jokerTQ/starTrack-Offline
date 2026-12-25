using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerGuild;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Panel;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Role;
using Game.Player.Session;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UITraining : MonoBehaviour
	{
		private const int MIXI_BLUE_41 = 41;

		private const int MIXI_RED_91 = 91;

		private const int MIXI_CHERRY_31 = 31;

		private const int MIXI_PURPLE_21 = 21;

		private const int MIXI_CU_67 = 67;

		private const int MIXI_CU_68 = 68;

		private const int MIXI_CU_69 = 69;

		private const int MIXI_AG_64 = 64;

		private const int MIXI_AG_65 = 65;

		private const int MIXI_AG_66 = 66;

		private const int MIXI_AU_61 = 61;

		private const int MIXI_AU_62 = 62;

		private const int MIXI_AU_63 = 63;

		private const int AUTO_ADD_RARITY_MAX = 5;

		[HideInInspector]
		public UIRoleMenu uiRoleMenu;

		[SerializeField]
		[Header("UI")]
		private UITrainingCharInfo _charInfo;

		[SerializeField]
		private UITrainingTutorSelection _tutorSelection;

		[SerializeField]
		private UITrainingFx _trainingFx;

		[SerializeField]
		private UIAutoTrainingList _uiAutoTrainingList;

		private UITrainingStep _step;

		private TrainingRule _rule = new TrainingRule();

		private RoleData _oldBaseRole;

		private List<int> _oriBaseRoleCraftData;

		private bool _autoSelectMiraEnough = true;

		private bool _autoSelectIsLvMax;

		private int[] AUTO_ADD_ROLE_FILTER_ID = new int[13]
		{
			41, 91, 31, 21, 61, 62, 63, 64, 65, 66,
			67, 68, 69
		};

		private void Awake()
		{
			_charInfo.SetRoleOnClickAction(CharInfoOnClickAction);
			_tutorSelection.SetRolesOnClickAction(TutorSelectionRoleOnClickAction);
			_tutorSelection.SetConfirmButtonOnClickAction(ConfirmButtonOnClick);
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(8, TrainingRoleReceived);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, EventUpdateTrainingResult);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			uiRoleMenu.RoleSlotHandler.AddEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)UIRoleIconOnPress);
			ResetUI();
			_uiAutoTrainingList.Close(null);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(11, SetLockedReceived);
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(8, TrainingRoleReceived);
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, EventUpdateTrainingResult);
				SingletonBase<PlayerSession>.Instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
				uiRoleMenu.RoleSlotHandler.RemoveEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)UIRoleIconOnPress);
			}
		}

		public bool CanLearnAura()
		{
			bool result = true;
			if (_rule.NeedShowAura())
			{
				result = false;
			}
			return result;
		}

		public TrainingRule GetTrainingRule()
		{
			return _rule;
		}

		public RoleData GetBaseRole()
		{
			return _rule.BaseRole.Role;
		}

		public void SetCraftRule(bool isFilterCraft)
		{
			_rule.FilterCraft = isFilterCraft;
			_rule.Reset();
			uiRoleMenu.RefreshMenu(_rule);
			_tutorSelection.Reset();
		}

		public RoleTrainingResult CalcTrainingResult()
		{
			RoleData role = _charInfo.Role;
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			return SingletonBase<PlayerRole>.Instance.CalcTrainingResult(role, selectedRoles.ToArray());
		}

		public UITrainingTutorSelection GetUITrainingTutorSelection()
		{
			return _tutorSelection;
		}

		public void SetBaseRole(RoleData role)
		{
			if (_step != UITrainingStep.ConsumedRole)
			{
				_charInfo.SetRole(role);
				_charInfo.SetUISelecting(selecting: false);
				_tutorSelection.Reset();
				_tutorSelection.SetUISelecting(selecting: true);
				_tutorSelection.SetSelectableCount(5);
				_rule.SelectingBase = false;
				UpdateTrainingResult(refresh: true);
				_step = UITrainingStep.ConsumedRole;
			}
		}

		private void SetUpgradedBaseRole()
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_oldBaseRole.uid);
			SetBaseRole(role);
		}

		private void AddConsumedRole(RoleData role)
		{
			if (_step == UITrainingStep.ConsumedRole && _tutorSelection.AddRole(role))
			{
				UpdateTrainingResult();
			}
		}

		private void RemoveConsumedRole(RoleData role)
		{
			if (_step == UITrainingStep.ConsumedRole && _tutorSelection.RemoveRole(role))
			{
				UpdateTrainingResult();
			}
		}

		private void RemoveAllConsumedRole()
		{
			_tutorSelection.RemoveAllSelectRole();
			UpdateTrainingResult();
		}

		private void UIRoleIconOnPress(UIRoleSlot uiRoleSlot, bool pressed)
		{
			if (pressed)
			{
				return;
			}
			if (uiRoleMenu.LockStatus)
			{
				uiRoleMenu.ChangeRoleLockStatus(uiRoleSlot);
				return;
			}
			RoleData role = uiRoleSlot.UIRole.Role;
			if (_step == UITrainingStep.BasedRole)
			{
				TrainingRule.OperationStatus baseOperationStatus = _rule.GetBaseOperationStatus(role);
				if (CheckStatusAndShowMessage(baseOperationStatus))
				{
					SetBaseRole(role);
				}
			}
			else if (_step == UITrainingStep.ConsumedRole)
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
				if (CheckStatusAndShowMessage(consumeOperationStatus))
				{
					AddConsumedRole(role);
				}
			}
			else
			{
				Log.Warn("Unexpected training step {0}", _step);
			}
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

		public void CheckRolesAreLegal()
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
				if (selectedRoles[i].locked)
				{
					BR.GSceneMgr.ShowConfirmMsg(200003340, null);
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
				BR.GSceneMgr.ShowConfirmCacelMsg(200003339, (Action<UnitSettingOption[]>)CheckHasAura, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				CheckHasAura(null);
			}
		}

		private void CheckHasAura(UnitSettingOption[] settingOption)
		{
			if (_rule.IsUsingAuraMatirial() && _rule.NeedShowAura())
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(100020034, CheckHasRedundantExp, null);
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

		private bool CheckStatusAndShowMessage(TrainingRule.OperationStatus status)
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

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("Training");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("Training");
		}

		private void ResetUI()
		{
			_step = UITrainingStep.BasedRole;
			_charInfo.Reset();
			_charInfo.SetUISelecting(selecting: true);
			SetCraftRule(isFilterCraft: false);
			_rule.Reset();
			uiRoleMenu.RoleSlotHandler.isSlotDraggable = false;
			uiRoleMenu.SetFilterChecker(isShowAllRole: true);
			uiRoleMenu.RefreshMenu(_rule);
			_tutorSelection.Reset();
		}

		private void UpdateTrainingResult(bool refresh = false)
		{
			RoleData role = _charInfo.Role;
			if (role != null)
			{
				List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
				RoleTrainingResult roleTrainingResult = CalcTrainingResult();
				_charInfo.UpdateTrainingResult(roleTrainingResult);
				int num = (roleTrainingResult.currencies.ContainsKey(CurrencyType.Mira) ? roleTrainingResult.currencies[CurrencyType.Mira] : 0);
				bool flag = ((num <= (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira)) ? true : false);
				Color color = ((!flag) ? Color.red : Color.white);
				_tutorSelection.SetCostMira(num, color);
				_tutorSelection.ActivateConfirmButton(flag);
				UIRoleData uIRoleData = uiRoleMenu.GetUIRoleData(_charInfo.Role.uid);
				_rule.BaseRole = uIRoleData;
				List<UIRoleData> list = new List<UIRoleData>();
				for (int i = 0; i < selectedRoles.Count; i++)
				{
					UIRoleData uIRoleData2 = uiRoleMenu.GetUIRoleData(selectedRoles[i].uid);
					list.Add(uIRoleData2);
				}
				_rule.ConsumeRoles = list;
				_rule.LevelMax = roleTrainingResult.lv == role.LevelMax;
				_rule.RedundantExp = roleTrainingResult.redundantXp;
				uiRoleMenu.RefreshMenu(_rule, null, refresh);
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
			_tutorSelection.ActivateConfirmButton(active: true);
			GetUITrainingTutorSelection().ClearAutoSelectionRole();
		}

		private void SetLockedReceived(RoleEvent evt)
		{
			UpdateTrainingResult();
		}

		private void EventUpdateTrainingResult(CurrencyEvent evt)
		{
			UpdateTrainingResult();
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			if (_charInfo.Role != null)
			{
				UpdateTrainingResult();
			}
			CloseLoadingMinor();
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

		private void ConfirmButtonOnClick()
		{
			if (_step == UITrainingStep.ConsumedRole)
			{
				GetUITrainingTutorSelection().ClearAutoSelectionRole();
				List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
				if (selectedRoles.Count == 0 && RTDesignUtil.SystemSwitcherForm.IsAutoUpgradeOn())
				{
					AutoSelectRole();
				}
				else
				{
					CheckRolesAreLegal();
				}
			}
		}

		private void CharInfoOnClickAction()
		{
			if (_step != UITrainingStep.BasedRole)
			{
				_charInfo.SetUISelecting(selecting: true);
				_tutorSelection.Reset();
				_tutorSelection.SetUISelecting(selecting: false);
				_rule.SelectingBase = true;
				uiRoleMenu.RefreshMenu(_rule);
				_step = UITrainingStep.BasedRole;
			}
		}

		private void TutorSelectionRoleOnClickAction(UITrainingSelectionRole roleData)
		{
			if (_step == UITrainingStep.ConsumedRole && roleData.Role != null)
			{
				RemoveConsumedRole(roleData.Role);
			}
		}

		private void AutoSelectRole()
		{
			List<RoleData> list = new List<RoleData>();
			_autoSelectMiraEnough = true;
			_autoSelectIsLvMax = false;
			for (int i = 0; i < uiRoleMenu.RoleDataShowList.Count; i++)
			{
				RoleData role = uiRoleMenu.RoleDataShowList[i].Role;
				if (_rule.GetConsumeOperationStatus(role) == TrainingRule.OperationStatus.Pass)
				{
					list.Add(role);
				}
			}
			if (GetBaseRole().level == GetBaseRole().LevelMax)
			{
				_autoSelectIsLvMax = true;
			}
			CheckIDAddRole(list, true, 999, 67, 68, 69);
			CheckIDAddRole(list, true, 999, 64, 65, 66);
			CheckIDAddRole(list, true, 999, 61, 62, 63);
			for (int j = 1; j <= 5; j++)
			{
				CheckRarityAddRole(list, checkLv: true, j);
			}
			bool flag = _uiAutoTrainingList.NeedLearnAuraSkill(this);
			if (_autoSelectIsLvMax && _tutorSelection.GetSelectedRoles().Count == 0)
			{
				if (flag)
				{
					CheckIDAddRole(list, false, 1, 41);
				}
				int skillUpMixiCount = _uiAutoTrainingList.GetSkillUpMixiCount();
				int num = CheckIDAddRole(list, false, skillUpMixiCount, 91);
				skillUpMixiCount -= num;
				CheckIDAddRole(list, false, skillUpMixiCount, 41);
				CheckIDAddRole(list, false, 999, 31);
				CheckIDAddRole(list, false, 999, 21);
			}
			_uiAutoTrainingList.OpenPanel(this);
		}

		private bool AddAutoSelectionRole(RoleData role, bool checkLv)
		{
			if (!_autoSelectMiraEnough)
			{
				return false;
			}
			if (checkLv && _autoSelectIsLvMax)
			{
				return false;
			}
			if (!_tutorSelection.AddAutoSelectionRole(role))
			{
				return false;
			}
			RoleTrainingResult roleTrainingResult = CalcTrainingResult();
			int num = (roleTrainingResult.currencies.ContainsKey(CurrencyType.Mira) ? roleTrainingResult.currencies[CurrencyType.Mira] : 0);
			_autoSelectMiraEnough = ((num <= (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira)) ? true : false);
			if (!_autoSelectMiraEnough)
			{
				_tutorSelection.RemoveAutoSelectionRole(role);
				if (roleTrainingResult.lv == GetBaseRole().LevelMax)
				{
					_autoSelectIsLvMax = true;
				}
				return false;
			}
			List<RoleData> selectedRoles = _tutorSelection.GetSelectedRoles();
			List<int> list = new List<int>();
			RoleUtil.AttrBonusUpgradeSimulation(GetBaseRole(), selectedRoles, list);
			for (int i = 0; i < list.Count; i++)
			{
				int num2 = list[i];
			}
			if (list.Count != 0)
			{
				_tutorSelection.RemoveAutoSelectionRole(role);
				return false;
			}
			if (roleTrainingResult.lv == GetBaseRole().LevelMax)
			{
				_autoSelectIsLvMax = true;
			}
			return true;
		}

		private int CheckIDAddRole(List<RoleData> readyAddRoleList, bool checkLv, int needCount, params int[] ids)
		{
			int num = 0;
			for (int i = 0; i < readyAddRoleList.Count; i++)
			{
				RoleData roleData = readyAddRoleList[i];
				for (int j = 0; j < ids.Length; j++)
				{
					if (roleData.id == ids[j])
					{
						if (needCount <= 0)
						{
							return num;
						}
						if (AddAutoSelectionRole(roleData, checkLv))
						{
							num++;
							needCount--;
						}
					}
				}
			}
			return num;
		}

		private void CheckRarityAddRole(List<RoleData> readyAddRoleList, bool checkLv, int rarity)
		{
			for (int i = 0; i < readyAddRoleList.Count; i++)
			{
				RoleData roleData = readyAddRoleList[i];
				bool flag = true;
				if (roleData.Rarity != rarity)
				{
					continue;
				}
				for (int j = 0; j < AUTO_ADD_ROLE_FILTER_ID.Length; j++)
				{
					if (roleData.id == AUTO_ADD_ROLE_FILTER_ID[j])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					AddAutoSelectionRole(roleData, checkLv);
				}
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Role.Rule;
using Game.Player.Backpack;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIDisband : MonoBehaviour
	{
		[SerializeField]
		private UILabel _lbDisbandMira;

		[SerializeField]
		private UIButton _btnDisband;

		[SerializeField]
		private UIButton _btnAllDisband;

		[SerializeField]
		private UIRoleMenu _uiRoleMenu;

		[SerializeField]
		private GameObject _btnLock;

		private bool _sendingRpc;

		private DisbandRule _rule = new DisbandRule();

		private void Start()
		{
			_btnDisband.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonDisbandOnClick;
			_btnAllDisband.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonAllDisbandOnClick;
			if (_btnLock != null)
			{
				_btnLock.GetOrAddComponent<UIEventListener>().onClick = OnLockClick;
			}
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(13, DisbandRpcReceived);
			_uiRoleMenu.RoleSlotHandler.AddEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)UIRoleSlotOnPress);
			Reset();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(13, DisbandRpcReceived);
				_uiRoleMenu.RoleSlotHandler.RemoveEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)UIRoleSlotOnPress);
			}
		}

		private void CheckRolesAreLegal()
		{
			if (_sendingRpc)
			{
				return;
			}
			_sendingRpc = true;
			List<UIRoleData> selectedRoles = _rule.SelectedRoles;
			if (selectedRoles.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				if (selectedRoles[i] == null || selectedRoles[i].Role == null || !SingletonBase<PlayerRole>.Instance.HasRole(selectedRoles[i].Role.uid))
				{
					return;
				}
			}
			if (CheckBackpack())
			{
				CheckRarity(null);
			}
		}

		private bool CheckBackpack()
		{
			for (int i = 0; i < _rule.SelectedRoles.Count; i++)
			{
				if (_rule.SelectedRoles[i].Role.HasAnyQuartz() || _rule.SelectedRoles[i].Role.HasEquipmentItem())
				{
					if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull(2))
					{
						BR.GSceneMgr.ShowConfirmMsg(7624, (Action<UnitSettingOption[]>)DisbandCancel, (UnitSettingOption[])null);
						return false;
					}
					break;
				}
			}
			return true;
		}

		private void CheckRarity(UnitSettingOption[] settingOption)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < _rule.SelectedRoles.Count; i++)
			{
				if (_rule.SelectedRoles[i].Role.Rarity >= 3 || _rule.SelectedRoles[i].Role.NonRegular)
				{
					list.Add(_rule.SelectedRoles[i].Role.Name);
				}
			}
			if (list.Count > 0)
			{
				string text = list[0];
				string text2 = ((list.Count <= 1) ? string.Empty : string.Format(CommonUtil.GetText(7623), list.Count - 1));
				BR.GSceneMgr.ShowConfirmCacelMsg(7621, CheckHasAvatar, DisbandCancel, UnitSettingOption.TextFormatParam(text, text2));
			}
			else
			{
				CheckHasAvatar(null);
			}
		}

		private void CheckHasAvatar(UnitSettingOption[] settingOption)
		{
			List<UIRoleData> selectedRoles = _rule.SelectedRoles;
			List<string> list = new List<string>();
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				if (selectedRoles[i].Role.AvatarId != 0)
				{
					list.Add(selectedRoles[i].Role.Name);
				}
			}
			if (list.Count > 0)
			{
				string text = list[0];
				string text2 = ((list.Count <= 1) ? string.Empty : string.Format(CommonUtil.GetText(7623), list.Count - 1));
				BR.GSceneMgr.ShowConfirmCacelMsg(2001341, SendDisbandRpc, DisbandCancel, UnitSettingOption.TextFormatParam(text, text2));
			}
			else
			{
				SendDisbandRpc(null);
			}
		}

		private void SendDisbandRpc(UnitSettingOption[] settingOption)
		{
			OpenLoadingMinor();
			_btnDisband.isEnabled = false;
			List<string> list = new List<string>();
			for (int i = 0; i < _rule.SelectedRoles.Count; i++)
			{
				list.Add(_rule.SelectedRoles[i].Role.uid);
			}
			SingletonBase<PlayerRole>.Instance.Disband(list);
		}

		private void SendAllDisbandRpc(UnitSettingOption[] settingOption)
		{
			OpenLoadingMinor();
			_btnDisband.isEnabled = false;
			StringBuilder stringBuilder = new StringBuilder(_rule.SelectedRoles[0].Role.uid);
			for (int i = 1; i < _rule.SelectedRoles.Count; i++)
			{
				stringBuilder.Append(",");
				stringBuilder.Append(_rule.SelectedRoles[i].Role.uid);
			}
			SingletonBase<PlayerRole>.Instance.AllDisband(stringBuilder.ToString());
		}

		private void DisbandCancel(UnitSettingOption[] settingOption)
		{
			_sendingRpc = false;
		}

		private void AllDisbandCancel(UnitSettingOption[] settingOption)
		{
			_sendingRpc = false;
			_rule.Reset();
		}

		private void DisbandRpcReceived(RoleEvent evt)
		{
			if (_sendingRpc)
			{
				_sendingRpc = false;
				CloseLoadingMinor();
				ServerDisbandEventArgs eventArgs = (ServerDisbandEventArgs)evt.EventArgs;
				ShowDisbandSuccessInfo(eventArgs);
				Reset();
			}
		}

		public void ButtonDisbandOnClick(GameObject go)
		{
			if (!_sendingRpc)
			{
				CheckRolesAreLegal();
			}
		}

		public void ButtonAllDisbandOnClick(GameObject go)
		{
			if (_sendingRpc)
			{
				return;
			}
			_sendingRpc = true;
			_rule.Reset();
			for (int i = 0; i < _uiRoleMenu.UIRoleDataList.Count; i++)
			{
				_rule.Parse(_uiRoleMenu.UIRoleDataList[i]);
			}
			_uiRoleMenu.RefreshMenu(_rule);
			UpdateDisbandButton();
			UpdateDisbandMira();
			for (int j = 0; j < _uiRoleMenu.UIRoleDataList.Count; j++)
			{
				if (!_uiRoleMenu.UIRoleDataList[j].Role.locked && !_uiRoleMenu.UIRoleDataList[j].Role.NonRegular && _uiRoleMenu.UIRoleDataList[j].Role.Rarity <= 3 && _uiRoleMenu.UIRoleDataList[j].Role.IsNone(isReal: true) && !_uiRoleMenu.UIRoleDataList[j].Role.HasKizunaMember && !_uiRoleMenu.UIRoleDataList[j].Role.IsKizunaMember && _uiRoleMenu.UIRoleDataList[j].Role.IsConsumable(RoleConsumeContextFlag.ConsumeOnDisband))
				{
					_rule.SelectedRoles.Add(_uiRoleMenu.UIRoleDataList[j]);
				}
			}
			if (_rule.SelectedRoles.Count == 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(200003464, AllDisbandCancel);
			}
			else if (CheckBackpack())
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(200003454, SendAllDisbandRpc, AllDisbandCancel, UnitSettingOption.TextFormatParam());
			}
		}

		public void OnLockClick(GameObject go)
		{
			Reset();
		}

		private void Reset()
		{
			_sendingRpc = false;
			_rule.Reset();
			_uiRoleMenu.RoleSlotHandler.isSlotDraggable = false;
			_uiRoleMenu.SetFilterChecker(isShowAllRole: true);
			_uiRoleMenu.RefreshMenu(_rule);
			UpdateDisbandButton();
			UpdateDisbandMira();
		}

		private void UIRoleSlotOnPress(UIRoleSlot uiRoleSlot, bool pressed)
		{
			if (pressed)
			{
				return;
			}
			if (_uiRoleMenu.LockStatus)
			{
				_uiRoleMenu.ChangeRoleLockStatus(uiRoleSlot);
				return;
			}
			DisbandRule.OperationStatus operationStatus = _rule.GetOperationStatus(uiRoleSlot.UIRole.Role);
			if (CheckStatusAndShowMessage(operationStatus))
			{
				_rule.RoleSelected(uiRoleSlot.UIRole);
				uiRoleSlot.Refresh();
				UpdateDisbandButton();
				UpdateDisbandMira();
			}
		}

		private bool CheckStatusAndShowMessage(DisbandRule.OperationStatus status)
		{
			switch (status)
			{
			case DisbandRule.OperationStatus.LeadingType:
			case DisbandRule.OperationStatus.SupportingType:
				BR.GSceneMgr.ShowConfirmMsg(1211, null);
				break;
			case DisbandRule.OperationStatus.IsLocked:
				BR.GSceneMgr.ShowConfirmMsg(1222, null);
				break;
			case DisbandRule.OperationStatus.InTeam:
			case DisbandRule.OperationStatus.InEndlessTower:
				BR.GSceneMgr.ShowConfirmMsg(1221, null);
				break;
			case DisbandRule.OperationStatus.InExpedition:
				BR.GSceneMgr.ShowConfirmMsg(1223, null);
				break;
			case DisbandRule.OperationStatus.InProduction:
			case DisbandRule.OperationStatus.InCabin:
				BR.GSceneMgr.ShowConfirmMsg(1225, null);
				break;
			case DisbandRule.OperationStatus.InconsumableByFlag:
				BR.GSceneMgr.ShowConfirmMsg(1201, null);
				break;
			case DisbandRule.OperationStatus.IsKizunaMember:
			case DisbandRule.OperationStatus.HasKizunaMember:
				BR.GSceneMgr.ShowConfirmMsg(1224, null);
				break;
			}
			return status == DisbandRule.OperationStatus.Pass;
		}

		private void UpdateDisbandButton()
		{
			_btnDisband.isEnabled = _rule.SelectedRoles.Count > 0;
		}

		private void UpdateDisbandMira()
		{
			_lbDisbandMira.text = $"{GetDisbandMira()}";
		}

		private int GetDisbandMira()
		{
			List<UIRoleData> selectedRoles = _rule.SelectedRoles;
			int num = 0;
			for (int i = 0; i < selectedRoles.Count; i++)
			{
				num += selectedRoles[i].Role.Disband;
			}
			return num;
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("EditDisband");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("EditDisband");
		}

		private void ShowDisbandSuccessInfo(ServerDisbandEventArgs eventArgs)
		{
			List<string> list = new List<string>();
			list.Add(eventArgs.Count.ToString());
			list.Add(eventArgs.Mira.ToString());
			BR.GSceneMgr.ShowConfirmMsg(7622, null, UnitSettingOption.TextFormatParam(list.ToArray()));
		}
	}
}

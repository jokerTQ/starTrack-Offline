using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Avatar
{
	public class UIAvatarMenu : MonoBehaviour
	{
		private class AvatarSwitchInfo
		{
			public int AvatarID;

			public int RoleID;
		}

		private const int _BTN_CHANGE_X_POS_NON_BONUS = 170;

		private const int _BTN_CHANGE_X_POS_HAVE_BONUS = 70;

		private const int _MAX_COUNT_TO_DISPLAY = 3;

		[SerializeField]
		private UIPanel _uiPanelMenu;

		[SerializeField]
		private UIButton _btnMenu;

		[SerializeField]
		private UIButton _btnChange;

		[SerializeField]
		private UIButton _btnBonus;

		[SerializeField]
		private UIButton _btnNext;

		[SerializeField]
		private UIButton _btnPrevious;

		[SerializeField]
		private UIButton _btnBonusClose;

		[SerializeField]
		private UIAvatarItem _avatarItem;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private GameObject _uiAvatarBonusList;

		[SerializeField]
		private UIGrid _avatarBonusListGrid;

		[SerializeField]
		private UIAvatarBonusSkillListItem _avatarBonusListItem;

		private RoleData _baseRole;

		private bool _lockBaseRole;

		private List<UIAvatarItem> _itemList = new List<UIAvatarItem>();

		private List<AvatarSwitchInfo> _avatarSwitchInfoList = new List<AvatarSwitchInfo>();

		private List<UIAvatarBonusSkillListItem> _bonusSkillist = new List<UIAvatarBonusSkillListItem>();

		private int _startDisplayIndex;

		private int _oriRoleID;

		private int _oriAvatarID;

		private int _previewingAvatarID;

		private int _avatarCount;

		private void Awake()
		{
			if ((bool)_btnMenu)
			{
				_btnMenu.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonMenuOnClick;
			}
			if ((bool)_btnChange)
			{
				_btnChange.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonChangeOnClick;
			}
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("avatarbonus"))
			{
				if ((bool)_btnBonus)
				{
					_btnBonus.gameObject.SetActive(value: true);
					_btnChange.transform.localPosition = new Vector3(70f, _btnChange.transform.localPosition.y, _btnChange.transform.localPosition.z);
					_btnBonus.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonBonusOnClick;
				}
				if ((bool)_btnBonusClose)
				{
					_btnBonusClose.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonBonusOnClick;
				}
			}
			else if ((bool)_btnBonus)
			{
				_btnBonus.gameObject.SetActive(value: false);
				_btnChange.transform.localPosition = new Vector3(170f, _btnChange.transform.localPosition.y, _btnChange.transform.localPosition.z);
			}
			if ((bool)_btnNext)
			{
				_btnNext.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonNextOnClick;
			}
			if ((bool)_btnPrevious)
			{
				_btnPrevious.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonPreviousOnClick;
			}
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(19, OnRoleAvatarChangingReceived);
			BR.GSwipeMgr.RegisterSwipeObject(_uiPanelMenu.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(_uiPanelMenu.gameObject, DragGuesture.Right, PreviousAvatar);
			BR.GSwipeMgr.SetSwipeEvent(_uiPanelMenu.gameObject, DragGuesture.Left, NextAvatar);
			_lockBaseRole = false;
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(19, OnRoleAvatarChangingReceived);
				BR.GSwipeMgr.UnRegisterSwipeObject(_uiPanelMenu.gameObject);
				UIClosed();
				_uiPanelMenu.alpha = 0f;
			}
		}

		private void SetAvatarBonusList()
		{
			_avatarBonusListItem.SetShow(show: false);
			if (RTDesignUtil.AvatarBonusGroupForm.AvatarBonusGroupLookUp.ContainsKey(_baseRole.RoleGroup))
			{
				_btnBonus.isEnabled = true;
				R_DesignAvatarBonusGroupRow r_DesignAvatarBonusGroupRow = RTDesignUtil.AvatarBonusGroupForm.AvatarBonusGroupLookUp[_baseRole.RoleGroup];
				if (r_DesignAvatarBonusGroupRow.AvatarBonusIDs.Count <= 0)
				{
					_btnBonus.isEnabled = false;
					return;
				}
				for (int i = 0; i < R_DesignAvatarBonusGroupRow.MaxAvatarBonusCount; i++)
				{
					if (_bonusSkillist.Count <= i)
					{
						GameObject gameObject = _avatarBonusListGrid.gameObject.AddChild(_avatarBonusListItem.gameObject);
						_bonusSkillist.Add(gameObject.GetComponent<UIAvatarBonusSkillListItem>());
					}
					if (r_DesignAvatarBonusGroupRow.AvatarBonusIDs.Count > i)
					{
						_bonusSkillist[i].SetRole(_baseRole, RTDesignUtil.AvatarBonusForm.GetRow(r_DesignAvatarBonusGroupRow.AvatarBonusIDs[i]));
						_bonusSkillist[i].SetShow(show: true);
					}
					else
					{
						_bonusSkillist[i].SetShow(show: false);
					}
				}
				_avatarBonusListGrid.enabled = true;
			}
			else
			{
				_btnBonus.isEnabled = false;
			}
		}

		public void SetRole(RoleData role)
		{
			if (!_lockBaseRole)
			{
				_startDisplayIndex = 0;
				UpdateRole(role, updateSwitchInfo: true);
				UpdateChangeButton();
				SetAvatarBonusList();
			}
		}

		public bool IsMenuActivated()
		{
			return _lockBaseRole;
		}

		private void OnRoleAvatarChangingReceived(RoleEvent evt)
		{
			ServerAvatarChangingEventArgs serverAvatarChangingEventArgs = (ServerAvatarChangingEventArgs)evt.EventArgs;
			string roleUID = serverAvatarChangingEventArgs.RoleUID;
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(roleUID);
			UpdateRole(role, updateSwitchInfo: false);
			UpdateChangeButton();
			BR.GPanelMgr.UnRegPureNeedShow("AvatarChanging");
		}

		private void ButtonMenuOnClick(GameObject go)
		{
			BR.GPanelMgr.PushReturnEvent(UIClosed);
			ClosePreviewMenuInPanelCharInfo();
			_uiPanelMenu.alpha = 1f;
			_lockBaseRole = true;
		}

		private void ButtonChangeOnClick(GameObject go)
		{
			ClosePreviewMenuInPanelCharInfo();
			if (_oriAvatarID == _previewingAvatarID)
			{
				Log.Warn("Same avatar has been selected already, return");
				return;
			}
			int roleAvatarLevel = GetRoleAvatarLevel(_baseRole, _previewingAvatarID);
			if (roleAvatarLevel < 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(1046, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			BR.GPanelMgr.RegPureNeedShow("AvatarChanging");
			SingletonBase<PlayerRole>.Instance.ChangeRoleAvatar(_previewingAvatarID, _baseRole.uid);
		}

		private void ButtonBonusOnClick(GameObject go)
		{
			_uiAvatarBonusList.SetGoActive(!_uiAvatarBonusList.activeSelf);
		}

		private void ButtonNextOnClick(GameObject go)
		{
			_startDisplayIndex++;
			_startDisplayIndex %= _avatarSwitchInfoList.Count;
			Refresh();
		}

		private void ButtonPreviousOnClick(GameObject go)
		{
			if (_startDisplayIndex <= 0)
			{
				_startDisplayIndex += _avatarSwitchInfoList.Count;
			}
			_startDisplayIndex--;
			_startDisplayIndex %= _avatarSwitchInfoList.Count;
			Refresh();
		}

		private void AvatarItemOnClick(int avatarID)
		{
			ClosePreviewMenuInPanelCharInfo();
			_previewingAvatarID = avatarID;
			int roleID = RTDesignUtil.RoleForm.AvatarLookUp[_baseRole.RoleGroup][_baseRole.AvatarSwitchGroup][avatarID];
			ReplaceCharInfoRole(roleID);
			UpdateChangeButton();
		}

		private void UpdateRole(RoleData role, bool updateSwitchInfo)
		{
			_baseRole = role;
			_oriRoleID = _baseRole.id;
			_oriAvatarID = _baseRole.AvatarId;
			_previewingAvatarID = _baseRole.AvatarId;
			if (updateSwitchInfo)
			{
				SetAvatarSwitchInfo();
			}
			Refresh();
		}

		private void Refresh()
		{
			Dictionary<int, int> avatarSwitchInfo = GetAvatarSwitchInfo();
			_btnMenu.gameObject.SetGoActive(avatarSwitchInfo.Count > 0);
			if (avatarSwitchInfo.Count <= 0)
			{
				return;
			}
			_avatarCount = 0;
			_btnNext.gameObject.SetGoActive(_avatarSwitchInfoList.Count > 3);
			_btnPrevious.gameObject.SetGoActive(_avatarSwitchInfoList.Count > 3);
			for (int i = 0; i < 3; i++)
			{
				if (i >= _itemList.Count)
				{
					GameObject gameObject = _grid.gameObject.AddChild(_avatarItem.gameObject);
					UIAvatarItem component = gameObject.GetComponent<UIAvatarItem>();
					_itemList.Add(component);
				}
				if (i >= _avatarSwitchInfoList.Count)
				{
					_itemList[i].gameObject.SetActive(value: false);
					continue;
				}
				int index = (i + _startDisplayIndex) % _avatarSwitchInfoList.Count;
				int roleID = _avatarSwitchInfoList[index].RoleID;
				int avatarID = _avatarSwitchInfoList[index].AvatarID;
				int roleAvatarLevel = GetRoleAvatarLevel(_baseRole, avatarID);
				_itemList[i].gameObject.SetActive(value: true);
				_itemList[i].SetOnClickAction(AvatarItemOnClick);
				_itemList[i].SetAvatarInfo(roleID, roleAvatarLevel, _oriAvatarID);
			}
			_grid.Reposition();
		}

		private Dictionary<int, int> GetAvatarSwitchInfo()
		{
			Dictionary<int, Dictionary<int, int>> dictionary = ((!RTDesignUtil.RoleForm.AvatarLookUp.ContainsKey(_baseRole.RoleGroup)) ? new Dictionary<int, Dictionary<int, int>>() : RTDesignUtil.RoleForm.AvatarLookUp[_baseRole.RoleGroup]);
			return (!dictionary.ContainsKey(_baseRole.AvatarSwitchGroup)) ? new Dictionary<int, int>() : dictionary[_baseRole.AvatarSwitchGroup];
		}

		private void SetAvatarSwitchInfo()
		{
			Dictionary<int, Dictionary<int, int>> dictionary = ((!RTDesignUtil.RoleForm.AvatarLookUp.ContainsKey(_baseRole.RoleGroup)) ? new Dictionary<int, Dictionary<int, int>>() : RTDesignUtil.RoleForm.AvatarLookUp[_baseRole.RoleGroup]);
			Dictionary<int, int> dictionary2 = ((!dictionary.ContainsKey(_baseRole.AvatarSwitchGroup)) ? new Dictionary<int, int>() : dictionary[_baseRole.AvatarSwitchGroup]);
			_avatarSwitchInfoList = new List<AvatarSwitchInfo>();
			IEnumerator<KeyValuePair<int, int>> enumerator = dictionary2.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				AvatarSwitchInfo avatarSwitchInfo = new AvatarSwitchInfo();
				avatarSwitchInfo.AvatarID = enumerator.Current.Key;
				avatarSwitchInfo.RoleID = enumerator.Current.Value;
				AvatarSwitchInfo avatarSwitchInfo2 = avatarSwitchInfo;
				_avatarSwitchInfoList.Add(avatarSwitchInfo2);
				if (_baseRole.AvatarId == avatarSwitchInfo2.AvatarID)
				{
					_startDisplayIndex = num;
				}
				num++;
			}
		}

		private int GetRoleAvatarLevel(RoleData role, int avatarID)
		{
			Dictionary<int, int> avatar = role.Avatar;
			return (!avatar.ContainsKey(avatarID)) ? (-1) : avatar[avatarID];
		}

		private void UpdateChangeButton()
		{
			int roleAvatarLevel = GetRoleAvatarLevel(_baseRole, _previewingAvatarID);
			_btnChange.isEnabled = roleAvatarLevel >= 0 && _oriAvatarID != _previewingAvatarID;
		}

		private void UIClosed()
		{
			ClosePreviewMenuInPanelCharInfo();
			_uiPanelMenu.alpha = 0f;
			_lockBaseRole = false;
			if (_oriAvatarID != _previewingAvatarID)
			{
				ReplaceCharInfoRole(_oriRoleID);
			}
		}

		private void ReplaceCharInfoRole(int roleID)
		{
			_baseRole.id = roleID;
			_baseRole.OnConstructRole();
			Craft craft = SingletonBase<PlayerRole>.Instance.GetCraft(_baseRole.CraftGroup);
			_baseRole.SetCraft(craft);
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			if (panel != null)
			{
				panel.ReplaceCurrentRole(_baseRole);
			}
		}

		private void ClosePreviewMenuInPanelCharInfo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			if (panel != null)
			{
				panel.ClosePreviewMenu();
			}
		}

		private void PreviousAvatar()
		{
			for (int i = 0; i < _avatarCount; i++)
			{
				if (_itemList[i].GetAvatarID() == _previewingAvatarID)
				{
					_itemList[(i - 1 >= 0) ? (i - 1) : (_avatarCount - 1)].DoClick();
					break;
				}
			}
		}

		private void NextAvatar()
		{
			for (int i = 0; i < _avatarCount; i++)
			{
				if (_itemList[i].GetAvatarID() == _previewingAvatarID)
				{
					_itemList[(i + 1 < _avatarCount) ? (i + 1) : 0].DoClick();
					break;
				}
			}
		}
	}
}

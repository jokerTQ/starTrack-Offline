using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component;
using Game.Gui.Component.Common;
using Game.Gui.Component.Kizuna;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Event;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelKizuna : PanelBase
	{
		[SerializeField]
		private UIPlayTween _enableTween;

		[SerializeField]
		private UIPlayTween _disableTween;

		[SerializeField]
		private UIRoleTeamMenu _teamMenu;

		[SerializeField]
		private UIRoleAttributeInfo _attributeInfo;

		[SerializeField]
		private UIKizunaMenu _kizunaMenu;

		[SerializeField]
		private UIRoleIconMenu _iconMenu;

		[SerializeField]
		private UILabel _iconMenuTitleLabel;

		[SerializeField]
		private UIButton _iconMenuCancelBtn;

		[SerializeField]
		private UIButton _iconMenuSaveBtn;

		[SerializeField]
		private UIButton _iconMenuAutoBtn;

		[SerializeField]
		private UIButton _kizunaRemoveAllBtn;

		private KizunaTeamMenuRule _teamMenuRule = new KizunaTeamMenuRule();

		private KizunaRule _kizunaRule = new KizunaRule();

		private bool _isKizunaEdit;

		private bool IsModify
		{
			get
			{
				return _iconMenuSaveBtn.isEnabled;
			}
			set
			{
				_iconMenuSaveBtn.isEnabled = value;
				_teamMenuRule.IsModify = value;
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			_enableTween.Play(forward: true);
			_teamMenuRule.SaveModify = SaveChange;
			_teamMenuRule.SaveCancel = TeamMenuSelectRole;
			_teamMenu.SetRule(_teamMenuRule);
			_teamMenu.Event.AddNotExistListener(3, OnTeamMenuSelectRole);
			_teamMenu.Event.AddNotExistListener(4, OnTeamMenuHoverIn);
			_teamMenu.Event.AddNotExistListener(5, OnTeamMenuHoverOut);
			_teamMenu.Event.AddNotExistListener(1, OnTeamMenuShowIconMenu);
			_teamMenu.Event.AddNotExistListener(2, OnTeamMenuHideIconMenu);
			TeamMenuSelectRole();
			ShowIconMenu();
			IsModify = false;
			_kizunaMenu.Event.AddNotExistListener(3, RemoveKizuna);
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			if (!GameRuntime.IsShuttingDown)
			{
				_disableTween.Play(forward: true);
				_teamMenu.Event.ClearListeners();
				_kizunaMenu.Event.ClearListeners();
				HideIconMenu();
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		private void OnTeamMenuSelectRole(UIRoleTeamMenuEvent e)
		{
			TeamMenuSelectRole();
		}

		private void TeamMenuSelectRole()
		{
			_kizunaMenu.SetRole(_teamMenu.CurrentRole);
			_kizunaRule.CurrentRole = _teamMenu.CurrentRole;
			_kizunaRule.Menu = _iconMenu;
			_attributeInfo.SetRole(_kizunaRule.CurrentRoleOri);
			_attributeInfo.SetModify(_kizunaRule.DiffAttributes, _kizunaRule.CurrentRole.GetRoleOriginScore());
			if (_isKizunaEdit)
			{
				_iconMenu.UpdateRoleData(_kizunaRule);
			}
			IsModify = false;
		}

		public void TeamMenuSelectRole(RoleData roleData)
		{
			_teamMenu.CurrentRole = roleData;
			_kizunaMenu.SetRole(_teamMenu.CurrentRole);
			_kizunaRule.CurrentRole = _teamMenu.CurrentRole;
			_kizunaRule.Menu = _iconMenu;
			_attributeInfo.SetRole(_kizunaRule.CurrentRoleOri);
			_attributeInfo.SetModify(_kizunaRule.DiffAttributes, _kizunaRule.CurrentRole.GetRoleOriginScore());
			if (_isKizunaEdit)
			{
				_iconMenu.UpdateRoleData(_kizunaRule);
			}
			IsModify = false;
		}

		private void OnTeamMenuHoverIn(UIRoleTeamMenuEvent e)
		{
			if (_teamMenu.CurrentRole != e.HoverRole)
			{
				_attributeInfo.SetRole(e.HoverRole);
				_kizunaMenu.SetRole(e.HoverRole);
			}
		}

		private void OnTeamMenuHoverOut(UIRoleTeamMenuEvent e)
		{
			if (_teamMenu.CurrentRole != e.HoverRole)
			{
				_attributeInfo.SetRole(_kizunaRule.CurrentRoleOri);
				_attributeInfo.SetModify(_kizunaRule.DiffAttributes, _kizunaRule.CurrentRole.GetRoleOriginScore());
				_kizunaMenu.SetRole(_kizunaRule.CurrentRole);
			}
		}

		private void OnTeamMenuShowIconMenu(UIRoleTeamMenuEvent e)
		{
			HideIconMenu();
		}

		private void OnTeamMenuHideIconMenu(UIRoleTeamMenuEvent e)
		{
			ShowIconMenu();
		}

		private void ShowIconMenu()
		{
			_iconMenu.Event.AddNotExistListener(3, OnMenuIconClick);
			_iconMenu.Event.AddNotExistListener(1, OnMenuIconHoverIn);
			_iconMenu.Event.AddNotExistListener(2, OnMenuIconHoverOut);
			_isKizunaEdit = true;
			_iconMenu.UpdateRoleData(_kizunaRule);
			_iconMenuTitleLabel.text = CommonUtil.GetText(171);
			_iconMenuCancelBtn.gameObject.SetGoActive(bActive: false);
			_iconMenuSaveBtn.gameObject.SetGoActive(bActive: true);
			_iconMenuAutoBtn.gameObject.SetGoActive(bActive: true);
			EventDelegate.Add(_iconMenuSaveBtn.onClick, SaveChange);
			EventDelegate.Add(_iconMenuAutoBtn.onClick, AutoSelectKizuna);
			EventDelegate.Add(_kizunaRemoveAllBtn.onClick, RemoveAllKizuna);
			for (int i = 0; i < _iconMenu.UIRoleIcons.Count; i++)
			{
				UIMoveItem component = _iconMenu.UIRoleIcons[i].GetComponent<UIMoveItem>();
				component.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, ItemDropped);
			}
		}

		private void HideIconMenu()
		{
			_iconMenu.Event.ClearListeners();
			_isKizunaEdit = false;
			_iconMenuTitleLabel.text = CommonUtil.GetText(170);
			_iconMenuCancelBtn.gameObject.SetGoActive(bActive: true);
			_iconMenuSaveBtn.gameObject.SetGoActive(bActive: false);
			_iconMenuAutoBtn.gameObject.SetGoActive(bActive: false);
			EventDelegate.Remove(_iconMenuSaveBtn.onClick, SaveChange);
			EventDelegate.Remove(_iconMenuAutoBtn.onClick, AutoSelectKizuna);
			EventDelegate.Remove(_kizunaRemoveAllBtn.onClick, RemoveAllKizuna);
			for (int i = 0; i < _iconMenu.UIRoleIcons.Count; i++)
			{
				UIMoveItem component = _iconMenu.UIRoleIcons[i].GetComponent<UIMoveItem>();
				component.Event.RemoveListener(MoveItemEvent.ITEM_ON_DROP, ItemDropped);
			}
		}

		private void OnMenuIconClick(UIRoleIconEvent e)
		{
			if (_kizunaRule.CurrentRole.RoleGroup == e.Icon.UIRole.Role.RoleGroup)
			{
				BR.GSceneMgr.ShowConfirmMsg(163, null);
			}
			else if (e.Icon.UIRole.Role.IsInTeam(isReal: true))
			{
				BR.GSceneMgr.ShowConfirmMsg(169, null);
			}
			else if (e.Icon.UIRole.Role.NonRegular)
			{
				BR.GSceneMgr.ShowConfirmMsg(1209, null);
			}
			else if (e.Icon.UIRole.Role.IsKizunaMember && !_kizunaRule.IsCurrentRole(e.Icon.UIRole.Role.KizunaAssist))
			{
				BR.GSceneMgr.ShowConfirmMsg(161, null);
			}
			else if (e.Icon.UIRole.Role.HasKizunaMember)
			{
				BR.GSceneMgr.ShowConfirmMsg(162, null);
			}
			else
			{
				MenuIconClick(e);
			}
		}

		private void OnMenuIconHoverIn(UIRoleIconEvent e)
		{
			HoverObject hoverObject = _kizunaRule.RoleHover(e.Icon.UIRole);
			if (!hoverObject.IsFiltered)
			{
				_attributeInfo.SetModify(hoverObject.Attributes, hoverObject.Score);
				if (hoverObject.Role != null)
				{
					_kizunaMenu.SetRole(hoverObject.Role, _kizunaRule.CurrentRole);
				}
			}
		}

		private void OnMenuIconHoverOut(UIRoleIconEvent e)
		{
			_attributeInfo.SetModify(_kizunaRule.DiffAttributes, _kizunaRule.CurrentRole.GetRoleOriginScore());
			_kizunaMenu.SetRole(_kizunaRule.CurrentRole);
		}

		private void MenuIconClick(UIRoleIconEvent e)
		{
			MenuIconClick(e.Icon.UIRole);
		}

		private void MenuIconClick(UIRoleData data)
		{
			if (_kizunaRule.RoleSelected(data))
			{
				_attributeInfo.SetModify(_kizunaRule.DiffAttributes, _kizunaRule.CurrentRole.GetRoleOriginScore());
				_kizunaMenu.SetRole(_kizunaRule.CurrentRole);
				_iconMenu.RefreshIcons();
				CheckModify();
				RemoveTeamMenuLastRole(data.Role);
			}
		}

		private void CheckModify()
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_kizunaRule.CurrentRole.uid);
			if (_kizunaRule.CurrentRole.KizunaMembers.Count != role.KizunaMembers.Count)
			{
				IsModify = true;
				return;
			}
			for (int i = 0; i < _kizunaRule.CurrentRole.KizunaMembers.Count; i++)
			{
				if (!role.KizunaMembers.Contains(_kizunaRule.CurrentRole.KizunaMembers[i]))
				{
					IsModify = true;
					return;
				}
			}
			IsModify = false;
		}

		private void RemoveTeamMenuLastRole(RoleData role)
		{
			if (!_teamMenu.IsBarLastRole && _teamMenu.LastRole != null && _teamMenu.LastRole.uid == role.uid)
			{
				_teamMenu.RemoveBarLastRole();
			}
		}

		private void SaveChange()
		{
			if (_kizunaRule.CurrentRole.IsKizunaMember)
			{
				BR.GSceneMgr.ShowConfirmMsg(1224, null);
				RemoveAllKizuna();
			}
			else
			{
				_teamMenuRule.SaveChange(_kizunaRule.CurrentRole);
				IsModify = false;
			}
		}

		private void RemoveKizuna(UIRoleIconEvent e)
		{
			if (e.Icon.UIRole.Role == null)
			{
				if (e.Icon.UIRole.UnLockText != string.Empty)
				{
					BR.GSceneMgr.ShowConfirmMsg(172, null);
				}
			}
			else
			{
				MenuIconClick(_iconMenu.GetUIRoleData(e.Icon.UIRole.Role));
			}
		}

		private void RemoveAllKizuna()
		{
			List<RoleData> list = new List<RoleData>(_kizunaRule.SelectedRoles);
			for (int i = 0; i < list.Count; i++)
			{
				MenuIconClick(_iconMenu.GetUIRoleData(list[i]));
			}
		}

		private void AutoSelectKizuna()
		{
			if (_kizunaRule.CurrentRole == null)
			{
				return;
			}
			RemoveAllKizuna();
			int kizunUnlockCount = _kizunaRule.CurrentRole.KizunUnlockCount;
			R_DesignKizunaGroupForm kizunaGroupForm = RTDesignUtil.KizunaGroupForm;
			List<KizunaInfo> kizunaInfoList = kizunaGroupForm.GetKizunaInfoList(_kizunaRule.CurrentRole.RoleGroup);
			int[][] array = new int[kizunaInfoList.Count][];
			List<UIRoleData> list = new List<UIRoleData>();
			for (int i = 0; i < kizunaInfoList.Count; i++)
			{
				kizunaInfoList[i].SortKizunzMemberToFrist(_kizunaRule.CurrentRole);
				array[i] = new int[kizunaInfoList[i].KizunaMembers.Count];
				array[i][0] = kizunaInfoList[i].KizunaMembers.Count - 1;
				for (int j = 1; j < array[i].Length; j++)
				{
					array[i][j] = -1;
				}
			}
			List<UIRoleData> uIRoleDataPool = _iconMenu.UIRoleDataPool;
			for (int i = 0; i < uIRoleDataPool.Count; i++)
			{
				if (_kizunaRule.CheckIsFiltered(uIRoleDataPool[i]))
				{
					continue;
				}
				RoleData role = uIRoleDataPool[i].Role;
				int j;
				for (j = 0; j < list.Count; j++)
				{
					RoleData role2 = list[j].Role;
					if (role.RoleGroup == role2.RoleGroup)
					{
						if (role.GetRoleOriginScore() > role2.GetRoleOriginScore())
						{
							list[j] = uIRoleDataPool[i];
						}
						break;
					}
				}
				if (j != list.Count)
				{
					continue;
				}
				for (j = 0; j < kizunaInfoList.Count; j++)
				{
					for (int k = 1; k < kizunaInfoList[j].KizunaMembers.Count; k++)
					{
						if (role.RoleGroup == kizunaInfoList[j].KizunaMembers[k].RoleGroup)
						{
							int num = list.IndexOf(uIRoleDataPool[i]);
							if (num == -1)
							{
								list.Add(uIRoleDataPool[i]);
								array[j][k] = list.Count - 1;
							}
							else
							{
								array[j][k] = num;
							}
							array[j][0]--;
						}
					}
				}
			}
			if (list.Count > kizunUnlockCount)
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					for (int j = 0; j < array.Length - 1 - i; j++)
					{
						if (array[j + 1][0] < array[j][0] || (array[j + 1][0] == array[j][0] && array[j + 1].Length < array[j].Length))
						{
							int[] array2 = array[j];
							array[j] = array[j + 1];
							array[j + 1] = array2;
						}
					}
				}
				int num2 = 0;
				for (int i = 0; i < array.Length; i++)
				{
					for (int j = 1; j < array[i].Length; j++)
					{
						if (array[i][j] != -1 && !_kizunaRule.SelectedRoles.Contains(list[array[i][j]].Role))
						{
							MenuIconClick(list[array[i][j]]);
							if (++num2 == kizunUnlockCount)
							{
								return;
							}
						}
					}
				}
			}
			else if (list.Count < kizunUnlockCount)
			{
				int count = list.Count;
				for (int i = 0; i < uIRoleDataPool.Count; i++)
				{
					if (_kizunaRule.CheckIsFiltered(uIRoleDataPool[i]))
					{
						continue;
					}
					RoleData role = uIRoleDataPool[i].Role;
					int j;
					for (j = 0; j < count && role.RoleGroup != list[j].Role.RoleGroup; j++)
					{
					}
					if (j != count)
					{
						continue;
					}
					for (j = count; j < list.Count; j++)
					{
						bool flag = role.RoleGroup == list[j].Role.RoleGroup;
						if (role.GetRoleOriginScore() > list[j].Role.GetRoleOriginScore())
						{
							if (flag)
							{
								list[j] = uIRoleDataPool[i];
								break;
							}
							for (int k = j + 1; k < list.Count; k++)
							{
								if (role.RoleGroup == list[k].Role.RoleGroup)
								{
									list.RemoveAt(k);
									break;
								}
							}
							list.Insert(j, uIRoleDataPool[i]);
							if (list.Count > kizunUnlockCount)
							{
								list.RemoveAt(list.Count - 1);
							}
							break;
						}
						if (flag)
						{
							break;
						}
					}
					if (j == list.Count && list.Count < kizunUnlockCount)
					{
						list.Add(uIRoleDataPool[i]);
					}
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				MenuIconClick(list[i]);
			}
		}

		private void ClosePanel()
		{
			if (!_teamMenuRule.CheckIsModify(DoCloseKizuna))
			{
				DoCloseKizuna();
			}
		}

		private void DoCloseKizuna()
		{
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_kizuna");
		}

		private void ItemDropped(MoveItemEvent evt)
		{
			if (evt.source == null || evt.dropSurface == null)
			{
				return;
			}
			UIRoleIcon component = evt.source.GetComponent<UIRoleIcon>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIRoleIcon' in source gameobject");
				return;
			}
			UIRoleIcon component2 = evt.dropSurface.GetComponent<UIRoleIcon>();
			if (component2 == null)
			{
				Log.Warn("Can not find component 'UIRoleIcon' in dropSurface gameobject");
			}
			else
			{
				MenuIconClick(component.UIRole);
			}
		}
	}
}

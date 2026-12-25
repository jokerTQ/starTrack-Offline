using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UITrainingTutorSelection : MonoBehaviour
	{
		[SerializeField]
		private List<UITrainingSelectionRole> _selectionRoles;

		[SerializeField]
		private TweenAlpha _onSelect;

		[SerializeField]
		private UIPlayTween _ptBtnConfirm;

		[SerializeField]
		private UILabel _lbMira;

		[SerializeField]
		private UILabel _lbConfirm;

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private GameObject _teachObj;

		private Action _confirmBtnOnClickAction;

		private List<RoleData> _autoSelectionRoleList = new List<RoleData>();

		private void Awake()
		{
			_btnConfirm.gameObject.GetOrAddComponent<UIEventListener>().onClick = ConfirmButtonOnClick;
		}

		private void ConfirmButtonOnClick(GameObject go)
		{
			if (_confirmBtnOnClickAction != null)
			{
				_confirmBtnOnClickAction();
			}
		}

		public void SetRolesOnClickAction(Action<UITrainingSelectionRole> action)
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				_selectionRoles[i].SetOnClickAction(action);
			}
		}

		public void SetRolesOnHoverAction(Action<UITrainingSelectionRole, bool> action)
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				_selectionRoles[i].SetOnHoverAction(action);
			}
		}

		public void SetConfirmButtonOnClickAction(Action action)
		{
			_confirmBtnOnClickAction = action;
		}

		public bool AddRole(RoleData role)
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				if (_selectionRoles[i].Role == null && _selectionRoles[i].SetRole(role))
				{
					return true;
				}
			}
			return false;
		}

		public bool RemoveRole(RoleData role)
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				if (_selectionRoles[i].Role == role)
				{
					_selectionRoles[i].RemoveRole();
					return true;
				}
			}
			return false;
		}

		public void RemoveAllSelectRole()
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				if (_selectionRoles[i] != null)
				{
					_selectionRoles[i].RemoveRole();
				}
			}
		}

		public bool AddAutoSelectionRole(RoleData role)
		{
			if (!_autoSelectionRoleList.Contains(role))
			{
				_autoSelectionRoleList.Add(role);
				return true;
			}
			return false;
		}

		public void RemoveAutoSelectionRole(RoleData role)
		{
			if (_autoSelectionRoleList.Contains(role))
			{
				_autoSelectionRoleList.Remove(role);
			}
		}

		public void ClearAutoSelectionRole()
		{
			_autoSelectionRoleList.Clear();
		}

		public List<RoleData> GetSelectedRoles()
		{
			if (_autoSelectionRoleList.Count != 0)
			{
				return _autoSelectionRoleList;
			}
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				if (_selectionRoles[i].Role != null)
				{
					list.Add(_selectionRoles[i].Role);
				}
			}
			return list;
		}

		public List<int> GetValidSlotIndex()
		{
			List<int> list = new List<int>();
			for (int i = 0; i < GetSelectedRoles().Count; i++)
			{
				if (GetSelectedRoles()[i] != null)
				{
					list.Add(i);
				}
			}
			return list;
		}

		public void SetUISelecting(bool selecting)
		{
			_onSelect.Play(selecting);
		}

		public void SetSelectableCount(int selectableCount)
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				if (i < selectableCount)
				{
					_selectionRoles[i].SetSelectable(selectable: true);
				}
				else
				{
					_selectionRoles[i].SetSelectable(selectable: false);
				}
			}
		}

		public void SetCostMira(int costMira, Color color)
		{
			_lbMira.text = $"{costMira}";
			_lbMira.color = color;
		}

		public void ActivateConfirmButton(bool active)
		{
			_ptBtnConfirm.Play(active);
			_btnConfirm.isEnabled = active;
			List<RoleData> selectedRoles = GetSelectedRoles();
			if (selectedRoles.Count == 0 && RTDesignUtil.SystemSwitcherForm.IsAutoUpgradeOn())
			{
				_lbConfirm.text = CommonUtil.GetText(200003341);
			}
			else
			{
				_lbConfirm.text = CommonUtil.GetText(200003324);
			}
			_teachObj.SetGoActive(selectedRoles.Count != 0);
		}

		public void Reset()
		{
			RemoveAllSelectedRoles();
			SetUISelecting(selecting: false);
			SetSelectableCount(0);
			SetCostMira(0, Color.white);
			ActivateConfirmButton(active: false);
		}

		private void RemoveAllSelectedRoles()
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				_selectionRoles[i].RemoveRole();
			}
		}
	}
}

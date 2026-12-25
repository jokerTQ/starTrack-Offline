using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Gui.Component.Role;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIAdvancingTutorSelection : MonoBehaviour
	{
		[SerializeField]
		private List<UIAdvancingSelectionRole> _selectionRoles;

		[SerializeField]
		private TweenAlpha _onSelect;

		[SerializeField]
		private UIPlayTween _ptButtonConfirm;

		[SerializeField]
		private UILabel _lbMira;

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private UITable _table;

		private Action _confirmBtnOnClickAction;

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

		public void SetRolesOnClickAction(Action<UIAdvancingSelectionRole> action)
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				_selectionRoles[i].SetOnClickAction(action);
			}
		}

		public void SetRolesOnHoverAction(Action<UIAdvancingSelectionRole, bool> action)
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

		public List<RoleData> GetSelectedRoles()
		{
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
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				if (_selectionRoles[i].Role != null)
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
			_table.Reposition();
		}

		public void SetCostMira(int costMira, Color color)
		{
			_lbMira.text = $"{costMira}";
			_lbMira.color = color;
		}

		public void ActiveConfirmButton(bool active)
		{
			_ptButtonConfirm.Play(active);
			_btnConfirm.isEnabled = active;
		}

		public void Reset(UIAdvancing uiAdvancing = null)
		{
			InitAllSelectedRoles(uiAdvancing);
			SetUISelecting(selecting: false);
			SetSelectableCount(0);
			SetCostMira(0, Color.white);
			ActiveConfirmButton(active: false);
		}

		private void InitAllSelectedRoles(UIAdvancing uiAdvancing)
		{
			for (int i = 0; i < _selectionRoles.Count; i++)
			{
				_selectionRoles[i].Init(uiAdvancing);
				_selectionRoles[i].RemoveRole();
			}
		}
	}
}

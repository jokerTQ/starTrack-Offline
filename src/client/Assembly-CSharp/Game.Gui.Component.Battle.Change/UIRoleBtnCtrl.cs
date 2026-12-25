using System;
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Battle.Change
{
	public class UIRoleBtnCtrl : MonoBehaviour
	{
		[SerializeField]
		private List<UIRoleBtn> _roleBtnList = new List<UIRoleBtn>();

		[SerializeField]
		private UIButton _confirmBtn;

		[SerializeField]
		private UIChangeRoleInfo _roleInfo;

		[SerializeField]
		private UIRoleCutIn _cutIn;

		private List<UIRoleBtn> _btns = new List<UIRoleBtn>();

		private int _current;

		private bool _inputEnable;

		private BattleUnit unit;

		private Vector3 _supportBtnPos;

		public Action<BattleUnit> OnClickCb;

		private UIRoleBtn CurrentBtn => _btns[_current];

		private bool InputEnable
		{
			get
			{
				return _inputEnable;
			}
			set
			{
				_inputEnable = value;
			}
		}

		public void Show(List<BattleUnit> units)
		{
			BattleUnit battleUnit = units[0];
			int count = units.Count;
			_supportBtnPos = _roleBtnList[_roleBtnList.Count - 1].transform.position;
			ResetBtnPosition();
			if (units[units.Count - 1].Property.Data.isSupporter)
			{
				SetRoleBtnHide(count - 1);
				SetSupportBtn(count, active: true);
				for (int i = 0; i < count - 1; i++)
				{
					_roleBtnList[i].SetRole(units[i], OnRoleBtnClick);
				}
				_roleBtnList[4].SetRole(units[count - 1], OnRoleBtnClick);
			}
			else
			{
				SetRoleBtnHide(count);
				SetSupportBtn(count, active: false);
				for (int j = 0; j < count; j++)
				{
					_roleBtnList[j].SetRole(units[j], OnRoleBtnClick);
				}
			}
			_roleInfo.SetData(battleUnit);
			_cutIn.Hide();
			_cutIn.Show(battleUnit);
			_confirmBtn.enabled = !battleUnit.IsDeath;
			unit = units[0];
			InputEnable = true;
		}

		public void Hide()
		{
			_cutIn.Hide();
			InputEnable = false;
		}

		private void Awake()
		{
			EventDelegate.Add(_confirmBtn.onClick, OnConfirmBtnClick);
		}

		private void OnDestroy()
		{
			EventDelegate.Remove(_confirmBtn.onClick, OnConfirmBtnClick);
		}

		private void ResetBtnPosition()
		{
			int index = _roleBtnList.Count - 1;
			_roleBtnList[index].transform.position = _supportBtnPos;
			for (int i = 0; i < _roleBtnList.Count; i++)
			{
				_roleBtnList[i].gameObject.SetGoActive(bActive: true);
			}
		}

		private void SetRoleBtnHide(int roleUnitCount)
		{
			int count = _roleBtnList.Count;
			if (roleUnitCount < count - 1)
			{
				for (int i = roleUnitCount; i < _roleBtnList.Count - 1; i++)
				{
					_roleBtnList[i].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void SetSupportBtn(int unitCount, bool active)
		{
			int index = _roleBtnList.Count - 1;
			if (active)
			{
				Vector3 position = _roleBtnList[unitCount - 1].transform.position;
				_roleBtnList[index].transform.position = position;
			}
			else
			{
				_roleBtnList[index].gameObject.SetGoActive(active);
			}
		}

		private void OnRoleBtnClick(BattleUnit unit)
		{
			this.unit = unit;
			_roleInfo.SetData(unit);
			_cutIn.Hide();
			_cutIn.Show(unit);
			_confirmBtn.enabled = !this.unit.IsDeath;
		}

		private void OnConfirmBtnClick()
		{
			if (!unit.IsDeath)
			{
				OnClickCb.SafeInvoke(unit);
			}
		}
	}
}

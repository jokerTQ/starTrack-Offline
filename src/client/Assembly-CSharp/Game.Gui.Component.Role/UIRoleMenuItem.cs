using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleMenuItem : UICustomScrollViewItem
	{
		[Header("UIRoleMenu")]
		[SerializeField]
		private UIRoleMenu _uiRoleMenu;

		[Header("Item")]
		[SerializeField]
		private GameObject _roleIconRes;

		[SerializeField]
		private List<UIRoleSlot> _uiRoleSlotList;

		[SerializeField]
		private UIGrid _grid;

		private int _slotNum;

		private void Awake()
		{
			_grid.sorting = UIGrid.Sorting.Alphabetic;
			if (_uiRoleSlotList == null)
			{
				_uiRoleSlotList = new List<UIRoleSlot>();
			}
		}

		public void SetSort()
		{
			if (_slotNum != _uiRoleMenu.WidthNum)
			{
				_slotNum = _uiRoleMenu.WidthNum;
				Init();
			}
		}

		public void SetItem(int index)
		{
			SetSort();
			base.Index = index;
			int num = base.Index * _slotNum;
			SetSelected();
			for (int i = 0; i < _uiRoleSlotList.Count; i++)
			{
				int num2 = num + i;
				if (_uiRoleMenu.RoleDataShowList.Count > num2)
				{
					_uiRoleSlotList[i].SetData(_uiRoleMenu.RoleDataShowList[num2], num2);
					continue;
				}
				UIRoleData.Empty.Type = (_uiRoleMenu.ShowEmptyField ? UIRoleType.BackGround : UIRoleType.None);
				_uiRoleSlotList[i].SetData(UIRoleData.Empty, num2);
			}
		}

		public void UpdateItem()
		{
			int num = base.Index * _slotNum;
			SetSelected();
			for (int i = 0; i < _uiRoleSlotList.Count; i++)
			{
				int num2 = num + i;
				if (num2 < _uiRoleMenu.RoleDataShowList.Count)
				{
					_uiRoleSlotList[i].SetData(_uiRoleMenu.RoleDataShowList[num2], num2);
					continue;
				}
				UIRoleData.Empty.Type = (_uiRoleMenu.ShowEmptyField ? UIRoleType.BackGround : UIRoleType.None);
				_uiRoleSlotList[i].SetData(UIRoleData.Empty, num2);
			}
		}

		public void SetSelected()
		{
		}

		private void Init()
		{
			_slotNum = _uiRoleMenu.WidthNum;
			for (int i = 0; i < 8; i++)
			{
				if (_uiRoleSlotList.Count < _slotNum)
				{
					GameObject gameObject = (GameObject)Object.Instantiate(_roleIconRes);
					gameObject.name = _uiRoleSlotList.Count.ToString();
					gameObject.transform.SetParent(_grid.transform, worldPositionStays: false);
					UIRoleSlot component = gameObject.GetComponent<UIRoleSlot>();
					component.onLongPress = new List<UIRoleSlot.VoidDelegate>();
					component.onLongPress.Add(SlotLongPress);
					_uiRoleMenu.RoleSlotHandler.RoleSlots.Add(component);
					_uiRoleSlotList.Add(component);
				}
			}
			for (int j = 0; j < _uiRoleSlotList.Count; j++)
			{
				_uiRoleSlotList[j].gameObject.SetGoActive(j < _slotNum);
			}
			_grid.maxPerLine = _slotNum;
			_grid.repositionNow = true;
			_grid.Reposition();
		}

		private void SlotLongPress(UIRoleSlot roleSlot)
		{
			if (_uiRoleMenu.LockStatus)
			{
				_uiRoleMenu.ChangeRoleLockStatus(roleSlot);
			}
			else
			{
				_uiRoleMenu.ShowCharInfo(roleSlot);
			}
		}
	}
}

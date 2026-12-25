using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Item;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Component.Giving
{
	public class UIGivingPresentList : MonoBehaviour
	{
		[SerializeField]
		private UIGivingPresentItem[] _itemArray;

		[SerializeField]
		private UILabel _lbEmpty;

		[SerializeField]
		private UILabel _lbPage;

		[SerializeField]
		private UILabel _lbItemDesc;

		[SerializeField]
		private UIButton _btnNext;

		[SerializeField]
		private UIButton _btnPrevious;

		private int _curPage = 1;

		private List<ItemStruct> _giftList = new List<ItemStruct>();

		private Action<ItemStruct> _presentItemOnClickAction;

		public ItemStruct SelectedItem { get; set; }

		private void Awake()
		{
			_btnNext.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonNextOnClick;
			_btnPrevious.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonPreviousOnClick;
		}

		private void OnEnable()
		{
			Init();
		}

		private void ButtonNextOnClick(GameObject go)
		{
			if (_curPage < GetMaxPage())
			{
				_curPage++;
				ShowContent();
			}
		}

		private void ButtonPreviousOnClick(GameObject go)
		{
			if (_curPage > 1)
			{
				_curPage--;
				ShowContent();
			}
		}

		public void UpdateContent()
		{
			ShowContent();
		}

		public void SetPresentItemOnClickAction(Action<ItemStruct> action)
		{
			_presentItemOnClickAction = action;
		}

		public void Reset()
		{
			SelectedItem = null;
			UpdateContent();
		}

		private void PresentItemOnClickAction(ItemStruct item)
		{
			SelectedItem = item;
			for (int i = 0; i < _itemArray.Length; i++)
			{
				_itemArray[i].SetSelectedItem(SelectedItem);
			}
			if (_presentItemOnClickAction != null)
			{
				_presentItemOnClickAction(SelectedItem);
			}
		}

		private void PresentItemOnHoverAction(ItemStruct item, bool hoverStatus)
		{
			_lbItemDesc.text = ((!hoverStatus) ? string.Empty : ((item == null) ? string.Empty : $"{item.Note1}\n{item.Note2}"));
		}

		private void Init()
		{
			SelectedItem = null;
			_curPage = 1;
			for (int i = 0; i < _itemArray.Length; i++)
			{
				_itemArray[i].SetOnClickAction(PresentItemOnClickAction);
				_itemArray[i].SetOnHoverAction(PresentItemOnHoverAction);
			}
		}

		private void ShowContent()
		{
			_giftList = SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.CampingGift);
			UpdateSelectedItem();
			for (int i = 0; i < _itemArray.Length; i++)
			{
				int num = i + (_curPage - 1) * _itemArray.Length;
				ItemStruct item = ((num >= _giftList.Count) ? null : _giftList[num]);
				_itemArray[i].SetItem(item);
				_itemArray[i].SetSelectedItem(SelectedItem);
			}
			_lbEmpty.gameObject.SetGoActive(_giftList.Count <= 0);
			_lbPage.gameObject.SetGoActive(bActive: true);
			_lbPage.text = $"{_curPage}/{GetMaxPage()}";
			_btnNext.gameObject.SetGoActive(_curPage < GetMaxPage());
			_btnPrevious.gameObject.SetGoActive(_curPage > 1);
		}

		private void UpdateSelectedItem()
		{
			if (_giftList == null || SelectedItem == null)
			{
				return;
			}
			for (int i = 0; i < _giftList.Count; i++)
			{
				if (_giftList[i].Id == SelectedItem.Id)
				{
					SelectedItem = _giftList[i];
					return;
				}
			}
			SelectedItem = null;
		}

		private int GetMaxPage()
		{
			if (_giftList == null || _giftList.Count == 0)
			{
				return 1;
			}
			return _giftList.Count / _itemArray.Length + ((_giftList.Count % _itemArray.Length != 0) ? 1 : 0);
		}
	}
}

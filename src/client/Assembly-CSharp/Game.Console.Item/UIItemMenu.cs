using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Component.AP;
using Game.Gui.Component.Battle.SelectMenu.Item;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.SelectMenu;
using Game.Item;
using Game.Player.Backpack;
using MovementEffects;
using UnityEngine;

namespace Game.Console.Item
{
	public class UIItemMenu : MonoBehaviour
	{
		[SerializeField]
		private UIGrid _tabGrid;

		[SerializeField]
		private UIGrid _itemGrid;

		[SerializeField]
		private UIPageLabel _pageLabel;

		[SerializeField]
		private UIIntInput _goToPage;

		private bool _isInit = true;

		private List<UIItemButton> _itemBtns;

		private List<int> _items;

		private ItemType _currentType;

		private UIItemButton _currentBtn;

		private int _lastPage = 1;

		private int IndexFrom => _itemBtns.Count * (_pageLabel.Page - 1);

		private int IndexTo => _itemBtns.Count * _pageLabel.Page;

		private RarityType Rarity { get; set; }

		public Action OnItemClickCb { get; set; }

		public ItemStruct CurrentItem => _currentBtn.ItemStruct;

		public Action OnTabClickCb { get; set; }

		public ItemType CurrentTab
		{
			get
			{
				return _currentType;
			}
			private set
			{
				if (_currentType != value)
				{
					_lastPage = 1;
				}
				_currentType = value;
			}
		}

		public Action<ItemStruct, bool> OnItemHoverCb { get; set; }

		public void UpdateMenu()
		{
			Init();
			OnTabClick(CurrentTab);
		}

		public void SetRarity(RarityType type)
		{
			Rarity = type;
			_lastPage = 1;
			OnTabClick(CurrentTab);
		}

		private void Init()
		{
			if (_isInit)
			{
				InitTabs();
				InitItems();
				_pageLabel.OnPageChange = RefreshItemBtns;
				_goToPage.OnSubmit = OnPageSubmit;
				_isInit = false;
				Rarity = RarityType.All;
			}
		}

		private void InitTabs()
		{
			UIItemTypeTab[] componentsInChildren = _tabGrid.GetComponentsInChildren<UIItemTypeTab>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Cb = OnTabClick;
			}
		}

		private void InitItems()
		{
			_itemBtns = new List<UIItemButton>(_itemGrid.GetComponentsInChildren<UIItemButton>());
			for (int i = 0; i < _itemBtns.Count; i++)
			{
				_itemBtns[i].OnClickCB = OnItemClick;
				_itemBtns[i].OnHoverCB = OnItemHover;
			}
			_currentBtn = _itemBtns[0];
		}

		private void OnTabClick(ItemType type)
		{
			CurrentTab = type;
			_items = GetItemsListByRarity();
			_pageLabel.Init(Mathf.CeilToInt((float)_items.Count / (float)_itemBtns.Count), _lastPage);
			RefreshItemBtns();
			OnTabClickCb.SafeInvoke();
		}

		private List<int> GetItemsListByRarity()
		{
			List<int> itemsListByGroupId = RTDesignUtil.ItemForm.GetItemsListByGroupId((int)CurrentTab);
			if (Rarity == RarityType.All)
			{
				return itemsListByGroupId;
			}
			List<int> list = new List<int>();
			int rarity = (int)Rarity;
			for (int i = 0; i < itemsListByGroupId.Count; i++)
			{
				if (RTDesignUtil.ItemForm.GetRow(itemsListByGroupId[i]).Rarity == rarity)
				{
					list.Add(itemsListByGroupId[i]);
				}
			}
			return list;
		}

		private void RefreshItemBtns()
		{
			_lastPage = _pageLabel.Page;
			_goToPage.Value = _pageLabel.Page;
			int num = 0;
			for (int i = IndexFrom; i < IndexTo; i++)
			{
				_itemBtns[num].gameObject.SendMessage("OnHover", false, SendMessageOptions.DontRequireReceiver);
				if (i < _items.Count)
				{
					_itemBtns[num].gameObject.SetGoActive(bActive: true);
					_itemBtns[num].SetItemInfo(RTDesignUtil.ItemForm.GetItemStruct(_items[i], bClone: false));
				}
				else
				{
					_itemBtns[num].gameObject.SetGoActive(bActive: false);
				}
				num++;
			}
			Timing.RunCoroutine(SelectItemBtn());
		}

		private IEnumerator<float> SelectItemBtn()
		{
			yield return Timing.WaitForOneFrame;
			if (_itemBtns[0].gameObject.activeInHierarchy)
			{
				_itemBtns[0].gameObject.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
				_itemBtns[0].gameObject.SendMessage("OnLeftClick", false, SendMessageOptions.DontRequireReceiver);
			}
		}

		private void OnItemClick(UISelectButton btn)
		{
			_currentBtn = (UIItemButton)btn;
			OnItemClickCb.SafeInvoke();
		}

		private void OnItemHover(UISelectButton btn, bool isOver)
		{
			UIItemButton uIItemButton = (UIItemButton)btn;
			OnItemHoverCb.SafeInvoke(uIItemButton.ItemStruct, isOver);
		}

		private void OnPageSubmit()
		{
			if (_goToPage.Value < 1)
			{
				_goToPage.Value = 1;
			}
			if (_goToPage.Value > _pageLabel.MaxPage)
			{
				_goToPage.Value = _pageLabel.MaxPage;
			}
			if (_pageLabel.Page != _goToPage.Value)
			{
				_pageLabel.ToPage(_goToPage.Value);
			}
		}
	}
}

using System.Collections.Generic;
using Dungeon2;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Component.Common.SelectMenu;
using Game.Gui.Component.Dungeon.Team;
using Game.Gui.Component.Orbment.Common;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Dungeon;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Backpack
{
	public class BackpackMenu : UISelectMenuBase
	{
		public const int TAB_ALL = 0;

		public const int TAB_CONSUMABLE = 1;

		public const int TAB_INGREDIENT = 2;

		[SerializeField]
		private UIRemoteCtrl _uiRemoteCtrl;

		private bool _isUsingItem;

		[SerializeField]
		private UIQuartzHint _uiQuartzHint;

		[SerializeField]
		private ItemOperatMenu _itemOperatMenu;

		[SerializeField]
		private BackpackQuantityPanel _quantityPanel;

		[SerializeField]
		private DungeonTeamTargetSelectMenu _targetSelectMenu;

		[SerializeField]
		private UIToggle[] _toggles;

		private ItemStruct _usingItem;

		private UIScrollView _scrollView;

		public void SetDatas()
		{
			Initial();
		}

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void OnEnable()
		{
			_msg.text = string.Empty;
			_uiQuartzHint.Reset();
		}

		private void OnDisable()
		{
			_isUsingItem = false;
		}

		private void Initial()
		{
			_scrollView = base.gameObject.GetComponentInChildren<UIScrollView>();
			_msg.text = string.Empty;
			_uiQuartzHint.Reset();
			for (int i = 0; i < _toggles.Length; i++)
			{
				EventDelegate.Add(_toggles[i].onChange, OnToggleChange);
			}
			SetTab(0);
		}

		protected override void OnHide()
		{
			base.gameObject.SetActive(value: false);
			SingletonBase<DungeonManager>.Instance.ShowSettingPanel(show: true);
		}

		protected override void OnShow(object obj)
		{
			SingletonBase<DungeonManager>.Instance.ShowSettingPanel(show: false);
			_targetSelectMenu.ItemAmount.gameObject.SetActive(value: true);
			UpdateMenu();
		}

		protected override void OnClick(UISelectButton btn)
		{
			BackpackItem backpackItem = btn as BackpackItem;
			if (backpackItem == null)
			{
				return;
			}
			if (backpackItem.Class == 2)
			{
				switch ((ConsumeType)backpackItem.ActionType)
				{
				case ConsumeType.LotteryBag:
				case ConsumeType.Giftbox:
				case ConsumeType.Skill:
				case ConsumeType.Trigger:
				case ConsumeType.Unidentified:
				case ConsumeType.AttrUp:
					OperatMenuAddUseButton(backpackItem.Item);
					_msg.text = $"{backpackItem.Info}";
					break;
				case ConsumeType.Camping:
					OperatMenuAddCampingUseButton(backpackItem.Item);
					break;
				}
			}
			OperatMenuAddDropButton(backpackItem.Item);
			SetItemOperatBtnPos(backpackItem);
			_itemOperatMenu.Show();
		}

		protected override void OnHover(UISelectButton btn, bool isOver)
		{
		}

		public void SetTab(int tabIndex)
		{
			for (int i = 0; i < _toggles.Length; i++)
			{
				_toggles[i].optionCanBeNone = true;
				_toggles[i].value = i == tabIndex;
				_toggles[i].optionCanBeNone = false;
			}
		}

		public int GetTab()
		{
			for (int i = 0; i < _toggles.Length; i++)
			{
				if (_toggles[i].value)
				{
					return i;
				}
			}
			return -1;
		}

		public void Show()
		{
			BR.GPanelMgr.PushReturnEvent(OnClickCancel, this);
			Show(null);
		}

		public BackpackItem AddButton(ItemStruct itemStruct = null)
		{
			UISelectButton uISelectButton = CreateBtn(base.StartPos - _selectBtns.Count * _space);
			BackpackItem backpackItem = uISelectButton as BackpackItem;
			backpackItem.InitItem(itemStruct);
			return backpackItem;
		}

		private void AddAllButton()
		{
			List<ItemStruct> list;
			switch (GetTab())
			{
			case 1:
				list = SingletonBase<PlayerBackpack>.Instance.GetDungeonBackpackItemList();
				break;
			case 2:
				list = SingletonBase<PlayerBackpack>.Instance.GetDungeonBackpackItemList(materials: true);
				break;
			default:
				list = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList;
				break;
			}
			for (int i = 0; i < list.Count; i++)
			{
				ItemStruct itemStruct = list[i];
				AddButton(itemStruct);
			}
		}

		private void OnToggleChange()
		{
			UpdateMenu();
			if (_scrollView != null)
			{
				_scrollView.ResetPosition();
			}
		}

		private void OnClickCancel()
		{
			Hide();
		}

		private void OperatMenuAddDropButton(ItemStruct item)
		{
			string text = CommonUtil.GetText(7692);
			ItemOperatButton itemOperatButton = _itemOperatMenu.AddButton(text);
			ResetUiRemoteCtrl(itemOperatButton);
			itemOperatButton.OnClickCB = delegate
			{
				_itemOperatMenu.Hide();
				List<int> slotIds = new List<int> { item.SlotId };
				SingletonBase<PlayerBackpack>.Instance.SendDropReq(BackpackType.Dungeon, slotIds);
			};
		}

		private void OperatMenuAddUseButton(ItemStruct item)
		{
			string text = CommonUtil.GetText(7691);
			ItemOperatButton itemOperatButton = _itemOperatMenu.AddButton(text);
			bool startingStage = true;
			ResetUiRemoteCtrl(itemOperatButton, startingStage);
			itemOperatButton.OnClickCB = delegate
			{
				_usingItem = new ItemStruct();
				_usingItem.Amount = item.Amount;
				_usingItem.Id = item.Id;
				_usingItem.SlotId = item.SlotId;
				_targetSelectMenu.ItemAmount.text = item.Amount.ToString();
				_itemOperatMenu.Hide();
				_targetSelectMenu.Show();
				_targetSelectMenu.OnClickTarget = delegate(DungeonTeamTargetSelectItem obj)
				{
					if (!_isUsingItem && _usingItem.Amount > 0)
					{
						_isUsingItem = true;
						SingletonBase<PlayerDungeon>.Instance.UseItem(obj.Data.uid, _usingItem.SlotId, _usingItem.Id, 1);
					}
				};
			};
		}

		private void OperatMenuAddCampingUseButton(ItemStruct item)
		{
		}

		public void AddAllListener()
		{
			if (!SingletonBase<PlayerBackpack>.Instance.Event.HasListener(1, OnUpdateBackpack))
			{
				SingletonBase<PlayerBackpack>.Instance.Event.AddListener(1, OnUpdateBackpack);
			}
			_quantityPanel.AddAllListener();
		}

		public void RemoveAllListener()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(1, OnUpdateBackpack);
			_quantityPanel.RemoveAllListener();
		}

		private void OnUpdateBackpack(BackpackEvent evt)
		{
			_isUsingItem = false;
			UpdateMenu();
			UpdateUsingItem();
			UpdateItemAfterUsing();
		}

		private void UpdateMenu()
		{
			_msg.text = string.Empty;
			ClearSelectBtn();
			AddAllButton();
		}

		private void UpdateUsingItem()
		{
			if (_usingItem == null)
			{
				return;
			}
			List<ItemStruct> dungeonBackpackList = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList;
			for (int i = 0; i < dungeonBackpackList.Count; i++)
			{
				if (dungeonBackpackList[i].Id == _usingItem.Id && dungeonBackpackList[i].SlotId == _usingItem.SlotId)
				{
					_usingItem.Amount = dungeonBackpackList[i].Amount;
					return;
				}
			}
			_usingItem.Amount = 0;
		}

		private void UpdateItemAfterUsing()
		{
			if (_usingItem == null)
			{
				return;
			}
			List<ItemStruct> dungeonBackpackList = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList;
			for (int i = 0; i < dungeonBackpackList.Count; i++)
			{
				if (dungeonBackpackList[i].Id == _usingItem.Id && dungeonBackpackList[i].SlotId == _usingItem.SlotId)
				{
					_usingItem.Amount = dungeonBackpackList[i].Amount;
					_targetSelectMenu.ItemAmount.text = dungeonBackpackList[i].Amount.ToString();
					return;
				}
			}
			_usingItem.Amount = 0;
			_targetSelectMenu.ItemAmount.text = "0";
		}

		public void UpdateBackpackQuantity()
		{
			_quantityPanel.UpdateQuantityPanel();
		}

		private void ResetUiRemoteCtrl(ItemOperatButton button, bool startingStage = false)
		{
		}

		private void SetItemOperatBtnPos(BackpackItem itembtn)
		{
			if ((bool)itembtn.Anchor)
			{
				Vector3 position = itembtn.Anchor.transform.position;
				_itemOperatMenu.SetPosition(position);
			}
		}
	}
}

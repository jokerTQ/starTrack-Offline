using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.AP;
using Game.Gui.Component.Common.Dropdown;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Gm;
using UnityEngine;

namespace Game.Console.Item
{
	public class UIItemCreate : MonoBehaviour
	{
		[SerializeField]
		private UIItemCapacity _itemCapacity;

		[SerializeField]
		private UILabel _itemName;

		[SerializeField]
		private UIDropdown _backpackTypeDropdown;

		[SerializeField]
		private UIBackpackTypeBtn _mainBtn;

		[SerializeField]
		private UIBackpackTypeBtn _remainsBtn;

		[SerializeField]
		private UIBackpackTypeBtn _soulBtn;

		[SerializeField]
		private UIIntInput _inputNum;

		[SerializeField]
		private UIPlayTween _successTween;

		[SerializeField]
		private UIDropdown _rarityTypeDropdown;

		private bool _auto;

		private ItemStruct Item { get; set; }

		private BackpackType Backpack { get; set; }

		private bool Auto
		{
			get
			{
				return _auto;
			}
			set
			{
				_auto = value;
			}
		}

		public Action<RarityType> OnRaritySelectCb { get; set; }

		public void SetItem(ItemStruct item)
		{
			if (item != null)
			{
				Item = item;
				_itemName.text = Item.ItemName;
			}
		}

		public void SetTab(ItemType type)
		{
			switch (type)
			{
			case ItemType.Remains:
				Backpack = BackpackType.Remains;
				Auto = true;
				break;
			case ItemType.Soul:
				Backpack = BackpackType.Soul;
				Auto = true;
				break;
			default:
				Backpack = (BackpackType)_backpackTypeDropdown.ID;
				_itemCapacity.Type = Backpack;
				Auto = false;
				break;
			}
			_mainBtn.gameObject.SetGoActive(!Auto);
			_remainsBtn.gameObject.SetGoActive(Backpack == BackpackType.Remains);
			_soulBtn.gameObject.SetGoActive(Backpack == BackpackType.Soul);
		}

		public void OnCreateClickCb()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnItemCreate);
			SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"item add {(int)Backpack} {Item.Id} {_inputNum.Value}");
		}

		private void Start()
		{
			_backpackTypeDropdown.OnSelectCb = OnBackpackTypeSelect;
			_rarityTypeDropdown.OnSelectCb = OnRarityTypeSelect;
		}

		private void OnDestroy()
		{
			Item = null;
		}

		private void OnItemCreate(BackpackEvent e)
		{
			_successTween.Play(forward: true);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnItemCreate);
		}

		private void OnBackpackTypeSelect(int type)
		{
			Backpack = (BackpackType)type;
			_itemCapacity.Type = Backpack;
		}

		private void OnRarityTypeSelect(int type)
		{
			OnRaritySelectCb.SafeInvoke((RarityType)type);
		}
	}
}

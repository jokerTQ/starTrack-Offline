using Game.Gui.UIBasse;
using Game.Item;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Transmute
{
	public class UIAutoTransmuteItem : UIAutoCreateItemBase
	{
		[SerializeField]
		private UISprite _itemIcon;

		[SerializeField]
		private UILabel _itemName;

		private UIAutoTransmuteList _uiAutoTransmuteList;

		private ItemStruct _itemStruct;

		private void Awake()
		{
			UIEventListener.Get(base.gameObject).onClick = RemoveItem;
		}

		protected override void ShowData(bool isUpdate)
		{
			_uiAutoTransmuteList = uIStableListBase.GetComponent<UIAutoTransmuteList>();
			_itemStruct = _uiAutoTransmuteList.consumeItemList[slotIndex];
			AtlasUtil.LoadAtlas(_itemStruct.Icon, _itemIcon);
			string text = _itemStruct.ItemName;
			EnhancedItem enhancedItem = new EnhancedItem(_itemStruct);
			if (enhancedItem.Lv > 0)
			{
				text = $"{text}+{enhancedItem.Lv}";
			}
			_itemName.text = text;
		}

		private void RemoveItem(GameObject go)
		{
			_uiAutoTransmuteList.RemoveComsumeItem(_itemStruct);
		}
	}
}

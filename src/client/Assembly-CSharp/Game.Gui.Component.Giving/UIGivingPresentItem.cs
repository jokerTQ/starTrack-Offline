using System;
using Game.Core.Extension;
using Game.Item;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Giving
{
	public class UIGivingPresentItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UILabel _lbItemName;

		[SerializeField]
		private UILabel _lbItemAmount;

		[SerializeField]
		private UISprite _spItemIcon;

		[SerializeField]
		private UISprite _spBottom;

		private ItemStruct _item;

		private ItemStruct _selectingItem;

		private Action<ItemStruct> _onClickAction;

		private Action<ItemStruct, bool> _onHoverAction;

		private void Awake()
		{
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonOnClickAction;
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onHover = ButtonOnHoverAction;
		}

		private void OnDestroy()
		{
			_onClickAction = null;
			_onHoverAction = null;
			_item = null;
			_selectingItem = null;
		}

		public void SetItem(ItemStruct item)
		{
			_item = item;
			SetInfo();
		}

		public void SetSelectedItem(ItemStruct selectingItem)
		{
			_selectingItem = selectingItem;
			SetInfo();
		}

		public void SetOnClickAction(Action<ItemStruct> action)
		{
			_onClickAction = action;
		}

		public void SetOnHoverAction(Action<ItemStruct, bool> action)
		{
			_onHoverAction = action;
		}

		private void ButtonOnClickAction(GameObject go)
		{
			if (_onClickAction != null)
			{
				_onClickAction(_item);
			}
		}

		private void ButtonOnHoverAction(GameObject go, bool hoverStatus)
		{
			if (_onHoverAction != null)
			{
				_onHoverAction(_item, hoverStatus);
			}
		}

		private void SetInfo()
		{
			base.gameObject.SetGoActive(_item != null);
			if (_item != null)
			{
				_lbItemName.gameObject.SetGoActive(_item != null);
				_lbItemName.text = ((_item == null) ? "-" : $"{_item.ItemName}");
				_lbItemAmount.gameObject.SetGoActive(_item != null);
				_lbItemAmount.text = ((_item == null) ? "-" : $"{_item.Amount}");
				_spItemIcon.gameObject.SetGoActive(_item != null);
				if (_item != null)
				{
					AtlasUtil.LoadAtlas(_item.Icon, _spItemIcon, LoadAtlasOptions.MakePixelPerfect, null, 24);
				}
				_spBottom.gameObject.SetGoActive(_item != null && _item == _selectingItem);
			}
		}
	}
}

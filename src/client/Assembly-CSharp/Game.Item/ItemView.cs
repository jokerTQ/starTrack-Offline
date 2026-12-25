using Game.Core.Common;
using Game.Design;
using Game.Gui.Panel.StarStone;
using Game.Player.Role;
using Game.Player.StarStone;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Item
{
	public class ItemView : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _value;

		[SerializeField]
		private UILabel _note1;

		[SerializeField]
		private UILabel _note2;

		[SerializeField]
		private bool _BBCode = true;

		[SerializeField]
		private UISprite _char;

		[SerializeField]
		private GameObject _used;

		public GameObject SellCheck;

		[SerializeField]
		private UIStarStoneDetail _uiStarStoneDetail;

		private ItemStruct _itemStruct;

		public ItemStruct ItemStruct => _itemStruct;

		public void SetItem(ItemStruct itemStruct, int lv = 0, bool sell = false, int sellAmount = 0)
		{
			if (itemStruct == null)
			{
				Log.Error("null item!");
			}
			else if (itemStruct.Id != 0)
			{
				if (_itemStruct == null)
				{
					_itemStruct = new ItemStruct(itemStruct);
				}
				else
				{
					_itemStruct.SetItemStruct(itemStruct);
				}
				_itemStruct.SetInfo(itemStruct.Id);
				if ((bool)_icon && _itemStruct.Icon != 0)
				{
					AtlasUtil.LoadAtlas(_itemStruct.Icon, _icon);
				}
				if ((bool)_name)
				{
					if (IsEnhancedItem(itemStruct))
					{
						EnhancedItem enhancedItem = new EnhancedItem(itemStruct);
						lv = enhancedItem.Lv;
					}
					string empty = string.Empty;
					empty = ((!_BBCode) ? _itemStruct.ItemName2 : _itemStruct.ItemName);
					string enchantTitle = _itemStruct.GetEnchantTitle();
					if (enchantTitle != string.Empty)
					{
						empty = $"{empty}{enchantTitle}";
					}
					if (lv > 0)
					{
						empty = $"{empty}+{lv}";
					}
					_name.text = empty;
					if (_itemStruct.Class == 16)
					{
						StarStoneData starStoneData = SingletonBase<PlayerStarStone>.Instance.GetStarStoneData(_itemStruct.UId);
						if (starStoneData == null)
						{
							Log.Error("[{0}] 找不到星石資料", _itemStruct.ItemName);
						}
						else
						{
							_name.text = starStoneData.GetStoneNameWithLV();
							UIEventListener.Get(base.gameObject).onHover = OnStarStoenHover;
						}
					}
					ItemViewGuide component = base.gameObject.GetComponent<ItemViewGuide>();
					if (component != null)
					{
						component.setButton(itemStruct.Id, _name);
					}
				}
				if ((bool)_value)
				{
					if (sell && sellAmount > 0)
					{
						_value.text = "x" + _itemStruct.Amount.ToString() + "[c][B40404](" + sellAmount + ")[-][/c]";
					}
					else
					{
						_value.text = "x" + _itemStruct.Amount;
					}
				}
				if ((bool)_note1)
				{
					_note1.text = _itemStruct.Note1;
				}
				if ((bool)_note2)
				{
					_note2.text = _itemStruct.Note2;
				}
			}
			else
			{
				_itemStruct = new ItemStruct(itemStruct);
				_itemStruct.SetInfo(itemStruct.Id);
				if ((bool)_icon)
				{
					_icon.spriteName = null;
				}
				if ((bool)_name)
				{
					_name.text = null;
				}
				if ((bool)_value)
				{
					_value.text = "x0";
				}
				if ((bool)_note1)
				{
					_note1.text = null;
				}
				if ((bool)_note2)
				{
					_note2.text = null;
				}
			}
		}

		public void EmptyItem()
		{
			if ((bool)_icon)
			{
				_icon.spriteName = null;
			}
			if ((bool)_name)
			{
				_name.text = RTDesignUtil.TextForm.GetText(9044);
			}
			if ((bool)_value)
			{
				_value.text = "x0";
			}
			if ((bool)_note1)
			{
				_note1.text = null;
			}
			if ((bool)_note2)
			{
				_note2.text = null;
			}
		}

		public void SetColor(Color color)
		{
			if ((bool)_value)
			{
				_value.color = color;
			}
		}

		public void SetCharUse(RoleData role)
		{
			if (role == null)
			{
				if ((bool)_char)
				{
					_char.gameObject.SetGoActive(bActive: false);
				}
				if ((bool)_used)
				{
					_used.SetGoActive(bActive: false);
				}
				return;
			}
			if ((bool)_char)
			{
				AtlasUtil.LoadAtlas(role.Portrait110, _char, LoadAtlasOptions.ClearSpriteAtlas);
				_char.gameObject.SetGoActive(bActive: true);
			}
			if ((bool)_used)
			{
				_used.SetGoActive(bActive: true);
			}
		}

		public bool IsEmpty()
		{
			return _itemStruct.Id == 0;
		}

		private bool IsEnhancedItem(ItemStruct item)
		{
			if (item == null)
			{
				return false;
			}
			if (item.Class == 4)
			{
				return true;
			}
			if (item.Class == 12)
			{
				return true;
			}
			if (item.Class == 13)
			{
				return true;
			}
			if (item.Class == 14)
			{
				return true;
			}
			if (item.Class == 15)
			{
				return true;
			}
			return false;
		}

		public void OnStarStoenHover(GameObject go, bool state)
		{
		}

		public void StarStoneMsg(bool state)
		{
			if (_uiStarStoneDetail == null)
			{
				return;
			}
			_uiStarStoneDetail.gameObject.SetGoActive(bActive: false);
			if (_itemStruct.Class == 16)
			{
				string uId = _itemStruct.UId;
				if (!string.IsNullOrEmpty(uId))
				{
					StarStoneData starStoneData = SingletonBase<PlayerStarStone>.Instance.GetStarStoneData(uId);
					_uiStarStoneDetail.ShowStoneDetail(starStoneData, state);
				}
			}
		}

		private string GetEnchantLv(ItemStruct item)
		{
			return string.Empty;
		}
	}
}

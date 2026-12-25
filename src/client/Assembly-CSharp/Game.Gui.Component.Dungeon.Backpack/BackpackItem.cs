using Game.Design;
using Game.Gui.Component.Common.SelectMenu;
using Game.Item;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Backpack
{
	public class BackpackItem : UISelectButton
	{
		[SerializeField]
		protected GameObject _anchor;

		private ItemStruct _item;

		private int _actionType;

		private int _class;

		public ItemStruct Item => _item;

		public int ActionType => _actionType;

		public int Class => _class;

		public UILabel NumLabel => _num;

		public UILabel NameLabel => _name;

		public UISprite Icon => _icon;

		public GameObject Anchor => _anchor;

		public string Info { get; set; }

		public void InitItem(ItemStruct itemStruct)
		{
			_item = itemStruct;
			if (RTDesignUtil.ItemForm.HasRow(_item.Id))
			{
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(_item.Id);
				NameLabel.text = row.ItemName;
				AtlasUtil.LoadAtlas(row.Icon, _icon);
				_actionType = row.Action;
				_class = row.Class;
				Info = $"{row.ItemStruct.Note1}\n{row.ItemStruct.Note2}";
			}
			if (_item != null)
			{
				NumLabel.text = _item.Amount.ToString();
			}
		}

		public void UpdatePanel()
		{
		}
	}
}

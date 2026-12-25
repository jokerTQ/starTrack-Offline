using Game.Gui.Component.Common.SelectMenu;
using Game.Item;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Battle.SelectMenu.Item
{
	public class UIItemButton : UISelectButton
	{
		[SerializeField]
		private UISprite _hightLight;

		public ItemStruct ItemStruct { get; private set; }

		public void SetItemInfo(ItemStruct item)
		{
			ItemStruct = item;
			AtlasUtil.LoadAtlas(item.Icon, _icon);
			if ((bool)_name)
			{
				_name.text = item.ItemName;
			}
			if ((bool)_num)
			{
				_num.text = item.Amount.ToString();
			}
		}

		public void SetHightLight(bool isShow)
		{
			_hightLight.enabled = isShow;
		}

		protected override void OnDestroy()
		{
			ItemStruct = null;
			base.OnDestroy();
		}
	}
}

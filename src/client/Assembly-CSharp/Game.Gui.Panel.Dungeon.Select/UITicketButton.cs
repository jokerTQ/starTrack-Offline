using Game.Gui.Component.Common.SelectMenu;
using Game.Item;
using Game.Res.Atlas;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class UITicketButton : UISelectButton
	{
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
	}
}

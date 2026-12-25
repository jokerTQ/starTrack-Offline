using Game.Item;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIItem : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _label;

		public void SetItem(ItemStruct item)
		{
			if (!_icon)
			{
				_icon = GetComponent<UISprite>();
			}
			if ((bool)_icon)
			{
				AtlasUtil.LoadAtlas(item.Icon, _icon);
			}
			if ((bool)_label)
			{
				_label.text = item.ItemName;
			}
		}
	}
}

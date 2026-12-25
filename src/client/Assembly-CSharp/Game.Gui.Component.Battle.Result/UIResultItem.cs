using Game.Item;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Battle.Result
{
	public class UIResultItem : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _amount;

		public void SetItem(ItemStruct item)
		{
			AtlasUtil.LoadAtlas(item.Icon, _icon);
			_name.text = item.ItemName;
			_amount.text = item.Amount.ToString();
		}
	}
}

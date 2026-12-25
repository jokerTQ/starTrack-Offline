using Game.Design;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class SectionDropItem : MonoBehaviour
	{
		[SerializeField]
		private UISprite _sprite;

		[SerializeField]
		private UILabel _label;

		public void SetItemInfo(int itemId)
		{
			if (RTDesignUtil.ItemForm.HasRow(itemId))
			{
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
				_label.text = row.ItemName;
				AtlasUtil.LoadAtlas(row.Icon, _sprite);
			}
		}
	}
}

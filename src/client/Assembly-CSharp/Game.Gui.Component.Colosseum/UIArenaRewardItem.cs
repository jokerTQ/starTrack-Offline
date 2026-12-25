using System;
using Game.Design;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	[Serializable]
	public class UIArenaRewardItem
	{
		[SerializeField]
		private UISprite iconSprite;

		[SerializeField]
		private UILabel nameLabel;

		private bool isHiding;

		public void SetValue(int itemid, int count)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemid);
			if (row.Icon != 0)
			{
				AtlasUtil.LoadAtlas(row.Icon, iconSprite);
				iconSprite.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				iconSprite.gameObject.SetGoActive(bActive: false);
			}
			if (row.ItemName.Contains("x"))
			{
				nameLabel.text = row.ItemName;
			}
			else
			{
				nameLabel.text = $"{row.ItemName} x {count}";
			}
			Show();
		}

		public void SetValue(string atlasFileName, string spriteName, string name, int count)
		{
			AtlasUtil.LoadAtlas(atlasFileName, spriteName, iconSprite);
			nameLabel.text = $"{name} x {count}";
			Show();
		}

		public void Hide()
		{
			if (!isHiding)
			{
				nameLabel.gameObject.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		private void Show()
		{
			if (isHiding)
			{
				nameLabel.gameObject.SetGoActive(bActive: true);
				isHiding = false;
			}
		}
	}
}

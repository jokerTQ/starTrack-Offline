using Game.Design;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	public class UIChallengeRewardItem : MonoBehaviour
	{
		[SerializeField]
		private UISprite iconSprite;

		[SerializeField]
		private UILabel nameLabel;

		private bool isHiding;

		public void SetValue(int itemid, int count)
		{
			if (itemid == 0)
			{
				Hide();
				return;
			}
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

		public void Hide()
		{
			if (!isHiding)
			{
				base.gameObject.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		private void Show()
		{
			if (isHiding)
			{
				base.gameObject.SetGoActive(bActive: true);
				isHiding = false;
			}
		}
	}
}

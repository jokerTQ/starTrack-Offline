using Game.Design;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.ExpeditionReport
{
	public class UIRewardItem : MonoBehaviour
	{
		[SerializeField]
		private UISprite iconSprite;

		[SerializeField]
		private UILabel nameLabel;

		[SerializeField]
		private UILabel countLabel;

		private bool isHiding;

		public void Hide()
		{
			if (!isHiding)
			{
				base.gameObject.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		public void SetContent(R_DesignItemRow itemRow, uint count)
		{
			base.gameObject.SetGoActive(bActive: true);
			isHiding = false;
			nameLabel.text = itemRow.ItemName;
			countLabel.text = count.ToString();
			AtlasUtil.LoadAtlas(itemRow.Icon, iconSprite);
		}
	}
}

using System;
using Game.Design;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class UIRewardItem : MonoBehaviour
	{
		private Action<R_DesignItemRow> onHoverItemCB;

		[SerializeField]
		private UILabel nameLabel;

		[SerializeField]
		private UISprite iconSprite;

		private R_DesignItemRow curItemRow;

		private bool isHiding;

		public void Hide()
		{
			if (!isHiding)
			{
				base.gameObject.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		public void SetContent(R_DesignItemRow itemRow)
		{
			curItemRow = itemRow;
			base.gameObject.SetGoActive(bActive: true);
			isHiding = false;
			nameLabel.text = itemRow.ItemName;
			AtlasUtil.LoadAtlas(itemRow.Icon, iconSprite);
		}

		public void AddOnHoverItemCB(Action<R_DesignItemRow> callback)
		{
			onHoverItemCB = (Action<R_DesignItemRow>)Delegate.Combine(onHoverItemCB, callback);
		}

		public void OnHover(bool isOver)
		{
			if (isOver && onHoverItemCB != null)
			{
				onHoverItemCB(curItemRow);
			}
		}
	}
}

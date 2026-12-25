using System;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class ProductListPageIem : UIPageItemBase
	{
		public delegate void OnClickRecipeItemCB(R_DesignCabinRecipeRow designCabinRecipeRow);

		private OnClickRecipeItemCB onClickRecipeItemCB;

		[SerializeField]
		private UILabel nameLabel;

		[SerializeField]
		private UISprite[] rankSprites;

		[SerializeField]
		private UIButton uiButton;

		[SerializeField]
		private UIToggle uiToggle;

		private R_DesignCabinRecipeRow designCabinRecipeRow;

		public void Init()
		{
			EventDelegate.Add(uiButton.onClick, CbOnClickRecipeItem);
		}

		public void SetValue(R_DesignCabinRecipeRow designCabinRecipeRow, R_DesignItemRow designItemRow)
		{
			this.designCabinRecipeRow = designCabinRecipeRow;
			UICabinUtil.SetRank(designCabinRecipeRow.RecipeRank, rankSprites);
			if (string.IsNullOrEmpty(designCabinRecipeRow.TitleStr))
			{
				nameLabel.text = designItemRow.ItemName;
			}
			else
			{
				nameLabel.text = designCabinRecipeRow.TitleStr;
			}
			uiToggle.Set(state: false);
			Show();
		}

		public void AddOnClickRecipeItemCB(OnClickRecipeItemCB callback)
		{
			onClickRecipeItemCB = (OnClickRecipeItemCB)Delegate.Combine(onClickRecipeItemCB, callback);
		}

		private void CbOnClickRecipeItem()
		{
			if (onClickRecipeItemCB != null)
			{
				onClickRecipeItemCB(designCabinRecipeRow);
			}
		}
	}
}

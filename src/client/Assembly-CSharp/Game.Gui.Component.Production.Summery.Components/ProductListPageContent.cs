using System.Collections.Generic;
using Game.Design;
using Game.Gui.Component.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class ProductListPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 8;

		[SerializeField]
		private ProductListPageIem[] pageItems;

		private List<R_DesignCabinRecipeRow> rows;

		public void SetContent(List<R_DesignCabinRecipeRow> rows)
		{
			if (rows == null)
			{
				Log.Warn("rows == null");
				return;
			}
			this.rows = rows;
			for (int i = 0; i < pageItems.Length; i++)
			{
				pageItems[i].Init();
			}
			SetMaxPage(rows.Count, 8);
			SetPage(1);
		}

		public void AddOnClickRecipeItemCB(ProductListPageIem.OnClickRecipeItemCB callback)
		{
			for (int i = 0; i < 8; i++)
			{
				pageItems[i].AddOnClickRecipeItemCB(callback);
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			int num = 8 * (curPageIndex - 1);
			int count = rows.Count;
			for (int i = 0; i < pageItems.Length; i++)
			{
				if (num < count)
				{
					if (!RTDesignUtil.ItemForm.HasRow(rows[num].RecipeID[0]))
					{
						Log.Warn("designItemForm.HasRow = false. ID : " + rows[num].RecipeID[0]);
						pageItems[i].Hide();
					}
					else
					{
						R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(rows[num].RecipeID[0]);
						pageItems[i].SetValue(rows[num], row);
						num++;
					}
				}
				else
				{
					pageItems[i].Hide();
				}
			}
		}
	}
}

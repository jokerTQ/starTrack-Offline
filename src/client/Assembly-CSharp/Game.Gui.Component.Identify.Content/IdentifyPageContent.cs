using System.Collections.Generic;
using Game.Gui.Component.Common;
using Game.Item;
using UnityEngine;

namespace Game.Gui.Component.Identify.Content
{
	public class IdentifyPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 5;

		[SerializeField]
		private UIIdentifyPageItem[] subItems;

		private IdentifyState identifyState;

		private List<ItemStruct> unIdentifyItemList;

		private List<ItemStruct> identifyItemList;

		private Dictionary<int, int> identifyCurrencyList;

		private Dictionary<int, int> identifyRoleList;

		private List<int> roleIdxList;

		private List<int> currencyIdxList;

		private int roleStartIdx;

		private int roleEndIdx;

		private int currencyStartIdx;

		private int currencyEndIdx;

		private int itemStartIdx;

		private int itemEndIdx;

		public ItemStruct GetHoveringItemStruct(GameObject hoveringUIObjFromNGUI)
		{
			ItemStruct result = null;
			for (int i = 0; i < subItems.Length; i++)
			{
				if (identifyState == IdentifyState.UnIdentified)
				{
					if (subItems[i].UnIdfHoverUIObj == hoveringUIObjFromNGUI)
					{
						result = subItems[i].UnIdfItemStruct;
						break;
					}
				}
				else if (subItems[i].IdfHoverUIObj == hoveringUIObjFromNGUI)
				{
					result = subItems[i].IdfItemStruct;
					break;
				}
			}
			return result;
		}

		public void SetUnIdentifyContent(List<ItemStruct> unIdentifyItemList)
		{
			this.unIdentifyItemList = unIdentifyItemList;
			identifyState = IdentifyState.UnIdentified;
			SetMaxPage(unIdentifyItemList.Count, 5);
			SetPage(1);
		}

		public void SetIdentifyContent(Dictionary<int, int> role, Dictionary<int, int> currency, Dictionary<int, int> items)
		{
			List<ItemStruct> list = null;
			if (items != null)
			{
				list = new List<ItemStruct>();
				using (Dictionary<int, int>.Enumerator enumerator = items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ItemStruct itemStruct = new ItemStruct(enumerator.Current.Key);
						itemStruct.Id = enumerator.Current.Key;
						itemStruct.Amount = enumerator.Current.Value;
						list.Add(itemStruct);
					}
				}
			}
			identifyItemList = list;
			identifyRoleList = role;
			identifyCurrencyList = currency;
			if (roleIdxList == null)
			{
				roleIdxList = new List<int>();
			}
			roleIdxList.Clear();
			if (identifyRoleList != null)
			{
				using (Dictionary<int, int>.Enumerator enumerator2 = identifyRoleList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						roleIdxList.Add(enumerator2.Current.Key);
					}
				}
			}
			if (currencyIdxList == null)
			{
				currencyIdxList = new List<int>();
			}
			currencyIdxList.Clear();
			if (identifyCurrencyList != null)
			{
				using (Dictionary<int, int>.Enumerator enumerator3 = identifyCurrencyList.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						currencyIdxList.Add(enumerator3.Current.Key);
					}
				}
			}
			int num = 0;
			roleStartIdx = 0;
			roleEndIdx = 0;
			currencyStartIdx = 0;
			currencyEndIdx = 0;
			itemStartIdx = 0;
			itemEndIdx = 0;
			roleStartIdx = num;
			if (identifyRoleList != null)
			{
				num += identifyRoleList.Count;
			}
			roleEndIdx = num;
			currencyStartIdx = num;
			if (identifyCurrencyList != null)
			{
				num += identifyCurrencyList.Count;
			}
			currencyEndIdx = num;
			itemStartIdx = num;
			if (identifyItemList != null)
			{
				num += identifyItemList.Count;
			}
			itemEndIdx = num;
			identifyState = IdentifyState.Identified;
			for (int i = 0; i < subItems.Length; i++)
			{
				subItems[i].NeedShowIdentifyFx = true;
			}
			SetMaxPage(num, 5);
			SetPage(1);
		}

		public void ChangeIdentifyState(IdentifyState identifyState)
		{
			this.identifyState = identifyState;
			SetPage(curPageIndex);
		}

		public void ShowUnidentifyItem()
		{
			for (int i = 0; i < subItems.Length; i++)
			{
				subItems[i].ShowUnidentifyItem();
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			int num = 5 * (curPageIndex - 1);
			int end = 5 * curPageIndex - 1;
			int num2 = 0;
			int num3 = 0;
			if (identifyState == IdentifyState.Identified)
			{
				for (int i = 0; i < subItems.Length; i++)
				{
					if (IsShowRole(num, end, i))
					{
						num3 = num + i - roleStartIdx;
						subItems[i].SetIdentifyRole(roleIdxList[num3], identifyRoleList[roleIdxList[num3]]);
						subItems[i].Show();
					}
					else if (IsShowCurrency(num, end, i))
					{
						num3 = num + i - currencyStartIdx;
						subItems[i].SetIdentifyCurrency(currencyIdxList[num3], identifyCurrencyList[currencyIdxList[num3]]);
						subItems[i].Show();
					}
					else if (IsShowItem(num, end, i))
					{
						num3 = num + i - itemStartIdx;
						subItems[i].SetIdentifyItem(identifyItemList[num3]);
						subItems[i].Show();
					}
					else
					{
						subItems[i].Hide();
					}
				}
				return;
			}
			num2 = unIdentifyItemList.Count;
			for (int j = 0; j < subItems.Length; j++)
			{
				if (num < num2)
				{
					subItems[j].Show();
					subItems[j].SetUnIdentifyContent(unIdentifyItemList[num]);
					num++;
				}
				else
				{
					subItems[j].Hide();
				}
			}
		}

		private bool IsShowRole(int start, int end, int idx)
		{
			if (identifyRoleList == null)
			{
				return false;
			}
			if (identifyRoleList.Count == 0)
			{
				return false;
			}
			int num = start + idx;
			if (roleStartIdx <= num && roleEndIdx > num)
			{
				return true;
			}
			return false;
		}

		private bool IsShowCurrency(int start, int end, int idx)
		{
			if (identifyCurrencyList == null)
			{
				return false;
			}
			if (identifyCurrencyList.Count == 0)
			{
				return false;
			}
			int num = start + idx;
			if (currencyStartIdx <= num && currencyEndIdx > num)
			{
				return true;
			}
			return false;
		}

		private bool IsShowItem(int start, int end, int idx)
		{
			if (identifyItemList == null)
			{
				return false;
			}
			if (identifyItemList.Count == 0)
			{
				return false;
			}
			int num = start + idx;
			if (itemStartIdx <= num && itemEndIdx > num)
			{
				return true;
			}
			return false;
		}
	}
}

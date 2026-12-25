using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Airship;
using Game.Player.Level;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Modify.Purchase
{
	public class UIPurchasePageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 5;

		[SerializeField]
		private UIPurchasePageItem[] itemHandlers;

		private CabinModleType cabinModleType = CabinModleType.Normal;

		private R_DesignCabinRow[] dataRows;

		private R_DesignCostRow[] costRows;

		public CabinModleType CabinTypeNeedToShow
		{
			get
			{
				return cabinModleType;
			}
			set
			{
				cabinModleType = value;
			}
		}

		private static int CheckFit(R_DesignCabinRow cabinRow)
		{
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			if (cabinRow.BuyLevelCap <= uniqueLevel.Lv && cabinRow.BuyShipRankCap <= SingletonBase<PlayerAirship>.Instance.ShipRank && UICabinUtil.GetPlayerCabinOwnCount(cabinRow.OriginID) < cabinRow.HaveLimit)
			{
				return 0;
			}
			return 10000000;
		}

		private static int CabinRowCompare(R_DesignCabinRow x, R_DesignCabinRow y)
		{
			int num = x.Id + CheckFit(x);
			int num2 = y.Id + CheckFit(y);
			if (num < num2)
			{
				return -1;
			}
			if (num > num2)
			{
				return 1;
			}
			return 0;
		}

		public void Init()
		{
			for (int i = 0; i < itemHandlers.Length; i++)
			{
				itemHandlers[i].Init();
			}
		}

		public void SetContent(R_DesignCabinRow[] rows)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < rows.Length; i++)
			{
				if (!list.Contains(rows[i].OriginID))
				{
					if (cabinModleType == CabinModleType.Normal && rows[i].CabinSize == 1)
					{
						list.Add(rows[i].OriginID);
					}
					else if (cabinModleType == CabinModleType.Medium && rows[i].CabinSize > 1)
					{
						list.Add(rows[i].OriginID);
					}
				}
			}
			List<R_DesignCabinRow> list2 = new List<R_DesignCabinRow>();
			for (int j = 0; j < list.Count; j++)
			{
				for (int k = 0; k < rows.Length; k++)
				{
					if (rows[k].Id == list[j] && rows[k].CabinType != 1 && rows[k].CabinType != 8 && rows[k].BuyPrice > 0)
					{
						list2.Add(rows[k]);
						break;
					}
				}
			}
			list2.Sort(CabinRowCompare);
			dataRows = list2.ToArray();
			costRows = new R_DesignCostRow[dataRows.Length];
			for (int l = 0; l < costRows.Length; l++)
			{
				if (RTDesignUtil.CostForm.HasRow(dataRows[l].BuyPrice))
				{
					ref R_DesignCostRow reference = ref costRows[l];
					reference = RTDesignUtil.CostForm.GetRow(dataRows[l].BuyPrice);
				}
			}
			SetMaxPage(dataRows.Length, 5);
			SetPage(curPageIndex);
		}

		public void AddOnClickPageItemCB(UIPurchasePageItem.OnClickPageItemCB callback)
		{
			for (int i = 0; i < itemHandlers.Length; i++)
			{
				itemHandlers[i].AddOnClickPageItemCB(callback);
			}
		}

		public void RemoveOnClickPageItemCB(UIPurchasePageItem.OnClickPageItemCB callback)
		{
			for (int i = 0; i < itemHandlers.Length; i++)
			{
				itemHandlers[i].RemoveOnClickPageItemCB(callback);
			}
		}

		public void AddOnClickInfoBtnCB(EventDelegate.Callback callback)
		{
			for (int i = 0; i < itemHandlers.Length; i++)
			{
				itemHandlers[i].AddOnClickInfoBtnCB(callback);
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			int num = 5 * (curPageIndex - 1);
			int num2 = dataRows.Length;
			for (int i = 0; i < itemHandlers.Length; i++)
			{
				if (num < num2)
				{
					itemHandlers[i].SetValue(dataRows[num], costRows[num]);
					num++;
				}
				else
				{
					itemHandlers[i].Hide();
				}
			}
		}

		private bool CheckLevelEnough(R_DesignCabinRow cabinRow)
		{
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			return cabinRow.BuyLevelCap <= uniqueLevel.Lv;
		}

		private bool CheckRankEnough(R_DesignCabinRow cabinRow)
		{
			return cabinRow.BuyShipRankCap <= SingletonBase<PlayerAirship>.Instance.ShipRank;
		}
	}
}

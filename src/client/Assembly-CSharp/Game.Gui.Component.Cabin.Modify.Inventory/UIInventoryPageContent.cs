using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Gui.Component.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Modify.Inventory
{
	public class UIInventoryPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 5;

		[SerializeField]
		private UIInventoryPageItem[] uiPageItems;

		private CabinModleType cabinModleType = CabinModleType.Normal;

		private CabinDataInfo[] dataArray;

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

		public void Init()
		{
			for (int i = 0; i < uiPageItems.Length; i++)
			{
				uiPageItems[i].Init();
			}
		}

		public void SetContent(Dictionary<int, CabinDataInfo> cabinDataInfoDic)
		{
			if (cabinDataInfoDic == null)
			{
				Log.Warn("cabinDataInfoDic == null");
				return;
			}
			List<CabinDataInfo> list = new List<CabinDataInfo>();
			using (Dictionary<int, CabinDataInfo>.Enumerator enumerator = cabinDataInfoDic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (cabinModleType == CabinModleType.Medium && enumerator.Current.Value.Row.CabinSize > 1)
					{
						list.Add(enumerator.Current.Value);
					}
					else if (cabinModleType == CabinModleType.Normal && enumerator.Current.Value.Row.CabinSize == 1)
					{
						list.Add(enumerator.Current.Value);
					}
				}
			}
			dataArray = list.ToArray();
			SetMaxPage(dataArray.Length, 5);
			SetPage(1);
		}

		public void AddOnClickPageItemCB(UIInventoryPageItem.OnClickPageItemCB callback)
		{
			for (int i = 0; i < uiPageItems.Length; i++)
			{
				uiPageItems[i].AddOnClickPageItemCB(callback);
			}
		}

		public void RemoveOnClickPageItemCB(UIInventoryPageItem.OnClickPageItemCB callback)
		{
			for (int i = 0; i < uiPageItems.Length; i++)
			{
				uiPageItems[i].RemoveOnClickPageItemCB(callback);
			}
		}

		public void AddOnClickInfoBtnCB(EventDelegate.Callback callback)
		{
			for (int i = 0; i < uiPageItems.Length; i++)
			{
				uiPageItems[i].AddOnClickInfoBtnCB(callback);
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			int num = 5 * (curPageIndex - 1);
			int num2 = dataArray.Length;
			for (int i = 0; i < uiPageItems.Length; i++)
			{
				if (num < num2)
				{
					uiPageItems[i].SetValue(dataArray[num]);
					num++;
				}
				else
				{
					uiPageItems[i].Hide();
				}
			}
		}
	}
}

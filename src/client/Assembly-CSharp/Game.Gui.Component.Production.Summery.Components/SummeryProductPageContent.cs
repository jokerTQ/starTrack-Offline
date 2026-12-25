using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Airship;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class SummeryProductPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 4;

		[SerializeField]
		private SummeryProductPageItem[] productionLines;

		private List<ProductLineData> productLineDataList;

		public int DataCount
		{
			get
			{
				if (productLineDataList == null)
				{
					return 0;
				}
				return productLineDataList.Count;
			}
		}

		public void Init()
		{
			productLineDataList = new List<ProductLineData>();
			for (int i = 0; i < productionLines.Length; i++)
			{
				productionLines[i].Init();
			}
		}

		public void SetContent(int pageIndex)
		{
			productLineDataList.Clear();
			foreach (CabinDataInfo value in SingletonBase<PlayerAirship>.Instance.CabinList.Values)
			{
				R_DesignCabinRow row = value.Row;
				if (value.HavingCrew() && (row.CabinType == 3 || row.CabinType == 5))
				{
					for (int i = 0; i < value.ProduceLineCount; i++)
					{
						ProductLineData productLineData = new ProductLineData();
						productLineData.cabinDataInfo = value;
						productLineData.productIndex = i + 1;
						productLineDataList.Add(productLineData);
					}
				}
			}
			SetMaxPage(productLineDataList.Count, 4);
			SetPage(pageIndex);
		}

		public void UpdateProductLine()
		{
			for (int i = 0; i < 4; i++)
			{
				productionLines[i].UpdateProcessTime();
			}
		}

		public void AddOnClickCollectBtnCB(SummeryProductPageItem.OnClickBtnCB callback)
		{
			for (int i = 0; i < 4; i++)
			{
				productionLines[i].AddOnClickCollectBtnCB(callback);
			}
		}

		public void AddOnClickHasteAPBtnCB(SummeryProductPageItem.OnClickBtnCB callback)
		{
			for (int i = 0; i < 4; i++)
			{
				productionLines[i].AddOnClickHasteAPBtnCB(callback);
			}
		}

		public void AddOnClickCancleBtnCB(SummeryProductPageItem.OnClickBtnCB callback)
		{
			for (int i = 0; i < 4; i++)
			{
				productionLines[i].AddOnClickCancleBtnCB(callback);
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			int num = 4 * (curPageIndex - 1);
			int count = productLineDataList.Count;
			for (int i = 0; i < productionLines.Length; i++)
			{
				if (num < count)
				{
					productionLines[i].SetValue(productLineDataList[num]);
					num++;
				}
				else
				{
					productionLines[i].Hide();
				}
			}
		}
	}
}

using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Airship;
using Game.Player.Expedition;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class SummeryExpedPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 4;

		[SerializeField]
		private SummeryExpedPageItem[] expedPageItems;

		private List<CabinDataInfo> cabinDataInfoList;

		public int DataCount
		{
			get
			{
				if (cabinDataInfoList == null)
				{
					return 0;
				}
				return cabinDataInfoList.Count;
			}
		}

		public void Init()
		{
			cabinDataInfoList = new List<CabinDataInfo>();
			for (int i = 0; i < expedPageItems.Length; i++)
			{
				expedPageItems[i].Init();
			}
		}

		public void SetContent()
		{
			cabinDataInfoList.Clear();
			foreach (CabinDataInfo value in SingletonBase<PlayerAirship>.Instance.CabinList.Values)
			{
				R_DesignCabinRow row = value.Row;
				if (value.HavingCrew() && row.CabinType == 6 && SingletonBase<PlayerExpedition>.Instance.Tasks.ContainsKey((uint)value.SlotID))
				{
					cabinDataInfoList.Add(value);
				}
			}
			SetMaxPage(cabinDataInfoList.Count, 4);
			SetPage(1);
		}

		public void UpdateExploerState()
		{
			for (int i = 0; i < 4; i++)
			{
				expedPageItems[i].UpdateExploerState();
			}
		}

		public void AddOnClickReportBtnCB(Action callback)
		{
			for (int i = 0; i < 4; i++)
			{
				expedPageItems[i].AddOnClickReportBtnCB(callback);
			}
		}

		public void AddOnClickExploreBtnCB(SummeryExpedPageItem.OnClickStartExpeditionCB callback)
		{
			for (int i = 0; i < 4; i++)
			{
				expedPageItems[i].AddOnClickExploreBtnCB(callback);
			}
		}

		public void AddOnClickCancelExploreBtnCB(Action<CabinDataInfo> callback)
		{
			for (int i = 0; i < 4; i++)
			{
				expedPageItems[i].AddOnClickCancelExploreBtnCB(callback);
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			int num = 4 * (curPageIndex - 1);
			int count = cabinDataInfoList.Count;
			for (int i = 0; i < expedPageItems.Length; i++)
			{
				if (num < count)
				{
					expedPageItems[i].SetValue(cabinDataInfoList[num]);
					num++;
				}
				else
				{
					expedPageItems[i].Hide();
				}
			}
		}
	}
}

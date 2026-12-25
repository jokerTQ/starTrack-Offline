using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin.Manage.DCraft;
using Game.Gui.Component.Common;
using Game.Player.Airship;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class SummeryDCraftPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 4;

		[SerializeField]
		private SummeryDCraftPageIem[] uiDCrafts;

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
			for (int i = 0; i < uiDCrafts.Length; i++)
			{
				uiDCrafts[i].Init();
			}
		}

		public void SetContent()
		{
			cabinDataInfoList.Clear();
			foreach (CabinDataInfo value in SingletonBase<PlayerAirship>.Instance.CabinList.Values)
			{
				R_DesignCabinRow row = value.Row;
				if (value.HavingCrew() && (row.CabinType == 4 || row.CabinType == 5))
				{
					cabinDataInfoList.Add(value);
				}
			}
			SetMaxPage(cabinDataInfoList.Count, 4);
			SetPage(1);
		}

		public void UpdateBakingLine()
		{
			for (int i = 0; i < 4; i++)
			{
				uiDCrafts[i].UpdateProcessTime();
			}
		}

		public void AddOnClickActiveBtnCB(UICabinDCraft.OnClickSkillBtnCB callback)
		{
			for (int i = 0; i < 4; i++)
			{
				uiDCrafts[i].AddOnClickActiveBtnCB(callback);
			}
		}

		public void AddOnClickStopBtnCB(UICabinDCraft.OnClickSkillBtnCB callback)
		{
			for (int i = 0; i < 4; i++)
			{
				uiDCrafts[i].AddOnClickStopBtnCB(callback);
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			int num = 4 * (curPageIndex - 1);
			int count = cabinDataInfoList.Count;
			for (int i = 0; i < uiDCrafts.Length; i++)
			{
				if (num < count)
				{
					uiDCrafts[i].SetValue(cabinDataInfoList[num]);
					num++;
				}
				else
				{
					uiDCrafts[i].Hide();
				}
			}
		}
	}
}

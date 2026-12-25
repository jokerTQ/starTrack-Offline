using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Gui.Component.Common;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIRankPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 5;

		[SerializeField]
		private UIRankPageItem[] rankItems;

		[SerializeField]
		private UIPageSwitcher pageSwitcher;

		private List<ArenaPlayerInfo> areaDataList;

		private int focusRank;

		public int FocusRank
		{
			get
			{
				return focusRank;
			}
			set
			{
				focusRank = value;
			}
		}

		public void Init()
		{
			for (int i = 0; i < rankItems.Length; i++)
			{
				rankItems[i].Init();
			}
			SetContent(null);
			pageSwitcher.AddPageClickCallback(base.CbForwardPage, base.CbBackWardPage);
		}

		public void SetContent(List<ArenaPlayerInfo> areaDataList)
		{
			if (areaDataList == null)
			{
				areaDataList = new List<ArenaPlayerInfo>();
			}
			this.areaDataList = areaDataList;
			SetMaxPage(areaDataList.Count, 5);
			curPageIndex = FindFocusRankPage();
			SetPage(curPageIndex);
			pageSwitcher.SetPageInfo(curPageIndex, base.MaxPages);
		}

		protected override void V_SetPage(int pageIndex)
		{
			curPageIndex = pageIndex;
			int num = 5 * (curPageIndex - 1);
			int count = areaDataList.Count;
			for (int i = 0; i < rankItems.Length; i++)
			{
				if (num < count)
				{
					rankItems[i].SetContent(areaDataList[num]);
					rankItems[i].Show();
					num++;
				}
				else
				{
					rankItems[i].Hide();
				}
			}
		}

		private int FindFocusRankPage()
		{
			int num = 0;
			for (int i = 0; i < areaDataList.Count; i++)
			{
				if (areaDataList[i].rank == focusRank)
				{
					num = i;
					break;
				}
			}
			return num / 5 + 1;
		}

		private void OnEnable()
		{
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Down, pageSwitcher.DoBackwardPage);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Up, pageSwitcher.DoForwardPage);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
		}
	}
}

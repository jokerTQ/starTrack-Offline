using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Gui.Component.Common;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIRewardPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 3;

		[SerializeField]
		private UIRewardPageItem[] rewardItems;

		[SerializeField]
		private UIPageSwitcher pageSwitcher;

		private List<ArenaRewardBlock> rewardDataList;

		public int index;

		public void Init()
		{
			SetContent(null);
			pageSwitcher.AddPageClickCallback(base.CbForwardPage, base.CbBackWardPage);
		}

		public void SetContent(List<ArenaRewardBlock> rewardDataList)
		{
			if (rewardDataList == null)
			{
				rewardDataList = new List<ArenaRewardBlock>();
			}
			this.rewardDataList = rewardDataList;
			SetMaxPage(rewardDataList.Count, 3);
			SetPage(1);
			pageSwitcher.SetPageInfo(1, base.MaxPages);
		}

		protected override void V_SetPage(int pageIndex)
		{
			curPageIndex = pageIndex;
			int num = 3 * (curPageIndex - 1);
			int count = rewardDataList.Count;
			for (int i = 0; i < rewardItems.Length; i++)
			{
				if (num < count)
				{
					rewardItems[i].SetContent(rewardDataList[num], index);
					rewardItems[i].Show();
					num++;
				}
				else
				{
					rewardItems[i].Hide();
				}
			}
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

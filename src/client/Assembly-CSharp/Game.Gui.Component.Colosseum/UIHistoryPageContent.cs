using System;
using System.Collections.Generic;
using Game.Gui.Component.Common;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIHistoryPageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 5;

		[SerializeField]
		private UIHistoryPageItem[] historyItems;

		[SerializeField]
		private UIPageSwitcher pageSwitcher;

		private List<FightRecord> fightRecordList;

		public void Init()
		{
			for (int i = 0; i < historyItems.Length; i++)
			{
				historyItems[i].Init();
			}
			SetContent(null);
			pageSwitcher.AddPageClickCallback(base.CbForwardPage, base.CbBackWardPage);
		}

		public void SetContent(List<FightRecord> fightRecordList)
		{
			if (fightRecordList == null)
			{
				fightRecordList = new List<FightRecord>();
			}
			this.fightRecordList = fightRecordList;
			SetMaxPage(fightRecordList.Count, 5);
			SetPage(1);
			pageSwitcher.SetPageInfo(1, base.MaxPages);
		}

		public void AddOnClickFightAgainBtnCB(Action<string> callback)
		{
			for (int i = 0; i < historyItems.Length; i++)
			{
				historyItems[i].AddOnClickFightAgainBtnCB(callback);
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			curPageIndex = pageIndex;
			int num = 5 * (curPageIndex - 1);
			int count = fightRecordList.Count;
			for (int i = 0; i < historyItems.Length; i++)
			{
				if (num < count)
				{
					historyItems[i].SetContent(fightRecordList[num]);
					historyItems[i].Show();
					num++;
				}
				else
				{
					historyItems[i].Hide();
				}
			}
		}
	}
}

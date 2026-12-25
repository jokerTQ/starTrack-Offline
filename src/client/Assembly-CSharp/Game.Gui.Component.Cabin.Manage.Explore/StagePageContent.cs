using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Expedition;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class StagePageContent : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 11;

		[SerializeField]
		private UIStageItem[] stageItems;

		private List<R_DesignExpeditionRow> curExpeditionRows = new List<R_DesignExpeditionRow>();

		public void Init()
		{
			for (int i = 0; i < stageItems.Length; i++)
			{
				stageItems[i].Init();
			}
		}

		public void SetContent(uint worldID)
		{
			curExpeditionRows.Clear();
			if (SingletonBase<PlayerExpedition>.Instance.PermitList.ContainsKey(worldID))
			{
				int num = 0;
				for (int i = 0; i < SingletonBase<PlayerExpedition>.Instance.PermitList[worldID].Count; i++)
				{
					num = (int)SingletonBase<PlayerExpedition>.Instance.PermitList[worldID][i];
					if (!RTDesignUtil.ExpeditionForm.HasRow(num))
					{
						Log.Warn("RTDesignUtil.ExpeditionForm.HasRow = false. ID : " + num);
					}
					else
					{
						curExpeditionRows.Add(RTDesignUtil.ExpeditionForm.GetRow(num));
					}
				}
			}
			SetMaxPage(curExpeditionRows.Count, 11);
			SetPage(1);
		}

		public void AddOnClickStateItemCB(Action<R_DesignExpeditionRow> callback)
		{
			for (int i = 0; i < stageItems.Length; i++)
			{
				stageItems[i].AddOnClickStateItemCB(callback);
			}
		}

		protected override void V_SetPage(int pageIndex)
		{
			int num = 11 * (curPageIndex - 1);
			int count = curExpeditionRows.Count;
			for (int i = 0; i < stageItems.Length; i++)
			{
				if (num < count)
				{
					stageItems[i].SetContent(curExpeditionRows[num]);
					stageItems[i].Show();
					num++;
				}
				else
				{
					stageItems[i].Hide();
				}
			}
		}
	}
}

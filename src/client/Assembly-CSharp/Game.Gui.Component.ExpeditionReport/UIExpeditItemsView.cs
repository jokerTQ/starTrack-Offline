using Game.Design;
using Game.Player.Expedition;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.ExpeditionReport
{
	public class UIExpeditItemsView : UIExpeditSubUIBase
	{
		[SerializeField]
		private UIPanel uiPanel;

		[SerializeField]
		private UIRewardItem[] uiItems;

		public void Init()
		{
			InitBase();
			uiPanel.alpha = 0f;
		}

		public void SetContent(ExpeditionGetEventArgs expeditionArgs)
		{
			int num = 0;
			R_DesignItemRow r_DesignItemRow = default(R_DesignItemRow);
			for (int i = 0; i < expeditionArgs.GetDatas.Count; i += 2)
			{
				r_DesignItemRow = GetItemRow((int)expeditionArgs.GetDatas[i]);
				if (r_DesignItemRow.IsAvailable() && num < uiItems.Length)
				{
					uiItems[num].SetContent(r_DesignItemRow, expeditionArgs.GetDatas[i + 1]);
					num++;
				}
			}
			for (int j = 0; j < expeditionArgs.RewardDatas.Count; j += 2)
			{
				r_DesignItemRow = GetItemRow((int)expeditionArgs.RewardDatas[j]);
				if (r_DesignItemRow.IsAvailable() && num < uiItems.Length)
				{
					uiItems[num].SetContent(r_DesignItemRow, expeditionArgs.RewardDatas[j + 1]);
					num++;
				}
			}
			for (int k = num; k < uiItems.Length; k++)
			{
				uiItems[k].Hide();
			}
		}

		private R_DesignItemRow GetItemRow(int itemRowID)
		{
			if (itemRowID == 0)
			{
				return default(R_DesignItemRow);
			}
			if (!RTDesignUtil.ItemForm.HasRow(itemRowID))
			{
				Log.Warn("RTDesignUtil.ItemForm.HasRow = false. ID : " + itemRowID);
				return default(R_DesignItemRow);
			}
			return RTDesignUtil.ItemForm.GetRow(itemRowID);
		}
	}
}

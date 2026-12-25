using System.Collections.Generic;
using Game.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class UIExploreReward : UICabinSubUIBase
	{
		[SerializeField]
		private UITweener[] showTweeners;

		[SerializeField]
		private UIRewardItem[] certainItems;

		[SerializeField]
		private UIRewardItem[] possibleItems;

		[SerializeField]
		private UILabel noteLabel;

		public void Init()
		{
			InitBase();
			noteLabel.text = string.Empty;
			for (int i = 0; i < certainItems.Length; i++)
			{
				certainItems[i].AddOnHoverItemCB(CbOnHoverItem);
			}
			for (int j = 0; j < possibleItems.Length; j++)
			{
				possibleItems[j].AddOnHoverItemCB(CbOnHoverItem);
			}
			parentObj.SetGoActive(bActive: true);
			Hide();
		}

		public override void Show()
		{
			base.Show();
			for (int i = 0; i < showTweeners.Length; i++)
			{
				showTweeners[i].PlayForward();
			}
		}

		public override void Hide()
		{
			base.Hide();
			for (int i = 0; i < showTweeners.Length; i++)
			{
				showTweeners[i].ResetToBeginning();
			}
		}

		public void SetContent(R_DesignExpeditionRow expeditionRow)
		{
			SetUIItemContent(expeditionRow.certainList, certainItems);
			SetUIItemByDrop(expeditionRow.DropID, possibleItems);
		}

		private void CbOnHoverItem(R_DesignItemRow itemRow)
		{
			noteLabel.text = itemRow.Note1;
		}

		private void SetUIItemContent(List<RollItem> rollItems, UIRewardItem[] uiItems)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < uiItems.Length; i++)
			{
				if (num2 < rollItems.Count)
				{
					num = rollItems[num2].ID;
					if (!RTDesignUtil.ItemForm.HasRow(num))
					{
						Log.Warn("RTDesignUtil.ItemForm.HasRow = false. ID : " + num);
						continue;
					}
					uiItems[i].SetContent(RTDesignUtil.ItemForm.GetRow(num));
					num2++;
				}
				else
				{
					uiItems[i].Hide();
				}
			}
		}

		private void SetUIItemByDrop(int dropID, UIRewardItem[] uiItems)
		{
			R_DesignItemDropRow row = RTDesignUtil.ItemDropForm.GetRow(dropID);
			int num = uiItems.Length;
			int num2 = 0;
			using (Dictionary<int, int>.Enumerator enumerator = row.ItemDic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					uiItems[num2].SetContent(RTDesignUtil.ItemForm.GetRow(enumerator.Current.Key));
					num2++;
					if (num2 == num)
					{
						break;
					}
				}
			}
			for (int i = num2; i < num; i++)
			{
				uiItems[i].Hide();
			}
		}
	}
}

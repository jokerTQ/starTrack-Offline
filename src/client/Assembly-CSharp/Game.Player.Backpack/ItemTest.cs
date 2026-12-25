#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Gm;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Backpack
{
	public class ItemTest : MonoBehaviour
	{
		private const int SPACE = 5;

		private int[] MAX_CAPACITY = new int[3] { 0, 40, 200 };

		private IEnumerator<float> BuyCapacityAndAddItem(Action cb)
		{
			SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"currency 1 9000");
			int bp = 1;
			while (!IsBuyCapacityFull(bp))
			{
				SingletonBase<PlayerBackpack>.Instance.SendBuyBackpackCapacityReq(bp);
				yield return Timing.WaitForSeconds(1f);
			}
			Log.Debug("buy capacity {0} done", bp);
			int id = 30002;
			int amount2 = 99;
			for (int j = 0; j < SingletonBase<PlayerBackpack>.Instance.BackpackInfo[bp].capacity - 5; j++)
			{
				if (SingletonBase<PlayerBackpack>.Instance.GetBackpackSpace((BackpackType)bp) <= 5)
				{
					break;
				}
				SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"item add {bp} {id} {amount2}");
				Log.Debug("item add {0} {1} {2}", bp, id, amount2);
				yield return Timing.WaitForSeconds(0.2f);
				Log.Debug("add item {0} {1} into {2} done", id, amount2, (BackpackType)bp);
			}
			bp = 2;
			while (!IsBuyCapacityFull(bp))
			{
				SingletonBase<PlayerBackpack>.Instance.SendBuyBackpackCapacityReq(bp);
				yield return Timing.WaitForSeconds(1f);
			}
			Log.Debug("buy capacity {0} done", bp);
			for (int k = 0; k < SingletonBase<PlayerBackpack>.Instance.BackpackInfo[bp].capacity - 5; k++)
			{
				if (SingletonBase<PlayerBackpack>.Instance.GetBackpackSpace((BackpackType)bp) <= 5)
				{
					break;
				}
				SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"item add {bp} {id} {amount2}");
				yield return Timing.WaitForSeconds(0.2f);
				Log.Debug("add item {0} {1} into {2} done", id, amount2, (BackpackType)bp);
			}
			bp = 5;
			amount2 = 999;
			for (int i = 300001; i <= 308750; i++)
			{
				if (SingletonBase<PlayerBackpack>.Instance.GetBackpackSpace((BackpackType)bp) <= 800)
				{
					break;
				}
				if (SingletonBase<PlayerBackpack>.Instance.GetItemCount((BackpackType)bp, i) <= 0 && RTDesignUtil.ItemForm.HasRow(i))
				{
					SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"item add {bp} {i} {amount2}");
					yield return Timing.WaitForSeconds(0.1f);
				}
			}
			Log.Debug("add item into {0} done", (BackpackType)bp);
			Timing.RunCoroutine(AutoDecItem(cb));
		}

		private IEnumerator<float> AutoDecItem(Action cb)
		{
			int bp2 = 1;
			int itemId3 = 0;
			int amount3 = 0;
			while (SingletonBase<PlayerBackpack>.Instance.BackpackInfo[bp2].quantity > SingletonBase<PlayerBackpack>.Instance.BackpackInfo[bp2].capacity - 5)
			{
				if (SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList.Count > 0)
				{
					itemId3 = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList[0].Id;
					amount3 = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList[0].Amount * -1;
					SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"item add {bp2} {itemId3} {amount3}");
					yield return Timing.WaitForSeconds(0.5f);
				}
			}
			bp2 = 2;
			while (SingletonBase<PlayerBackpack>.Instance.BackpackInfo[bp2].quantity > SingletonBase<PlayerBackpack>.Instance.BackpackInfo[bp2].capacity - 5)
			{
				if (SingletonBase<PlayerBackpack>.Instance.StorageList.Count > 0)
				{
					itemId3 = SingletonBase<PlayerBackpack>.Instance.StorageList[0].Id;
					amount3 = SingletonBase<PlayerBackpack>.Instance.StorageList[0].Amount * -1;
					SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"item add {bp2} {itemId3} {amount3}");
					yield return Timing.WaitForSeconds(0.5f);
				}
			}
			cb?.Invoke();
		}

		private bool IsBuyCapacityFull(int bp)
		{
			return SingletonBase<PlayerBackpack>.Instance.BackpackInfo[bp].capacity >= MAX_CAPACITY[bp];
		}

		public void Simulate(Action cb)
		{
			Timing.RunCoroutine(BuyCapacityAndAddItem(cb));
		}

		public void OnClick()
		{
			Simulate(null);
		}
	}
}

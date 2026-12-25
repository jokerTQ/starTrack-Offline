using System.Collections.Generic;
using Dungeon2;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common.FloatingText;
using Game.Player.Dungeon;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Dungeon.BreakBox
{
	public class ItemBreakBoxRequestHandler : BaseGiftBoxRequestHandler
	{
		public override void OnExecuteRequest(R_DesignGiftboxRow row, Transform target, BreakBoxRequest request)
		{
			Timing.RunCoroutine(IntervalShowFloatingText(row, target, request));
		}

		private IEnumerator<float> IntervalShowFloatingText(R_DesignGiftboxRow row, Transform target, BreakBoxRequest request)
		{
			R_DesignItemForm itemForm = RTDesignUtil.ItemForm;
			using (Dictionary<int, int>.Enumerator tEnu = row.Items.GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					if (!itemForm.HasRow(tEnu.Current.Key))
					{
						Log.Warn("item row doesn't exist id:{0} which is in the gift box id :{1}", tEnu.Current.Key, row.Id);
						continue;
					}
					R_DesignItemRow itemRow = itemForm.GetRow(tEnu.Current.Key);
					FTData ft = new FTData
					{
						id = 0,
						target = target,
						text = $"{itemRow.ItemName}x{tEnu.Current.Value.ToString()}"
					};
					SingletonBase<DungeonManager>.Instance.ShowFTMessage(ft);
					yield return Timing.WaitForSeconds(0.3f);
				}
			}
		}

		public override int GetFxId()
		{
			return 183;
		}
	}
}

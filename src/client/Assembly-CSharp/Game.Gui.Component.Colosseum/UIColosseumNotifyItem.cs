using Game.Design;
using Game.Player.Arena;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumNotifyItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mAmount;

		public void SetInfo(ArenaRewardItem item)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(item.id);
			if (!row.IsAvailable())
			{
				reset();
				Log.Error($"shop item data is null from ID {item.id}");
			}
			else
			{
				mName.text = row.ItemName;
				mAmount.text = $"x {item.count}";
			}
		}

		private void reset()
		{
			mName.text = string.Empty;
			mAmount.text = "x 0";
		}
	}
}

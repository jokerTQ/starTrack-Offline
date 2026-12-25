using TitanUtil;
using UnityEngine;

namespace Game.Gui.UIBasse
{
	public abstract class UICustomListBase : MonoBehaviour
	{
		[SerializeField]
		protected GameObject slotBase;

		[SerializeField]
		protected UICustomGrid grid;

		[SerializeField]
		protected UICustomScrollView scrollView;

		protected UICustomScrollViewItem[] itemList;

		protected bool initFlag = true;

		protected virtual void OnDestroy()
		{
			if (itemList != null && itemList.Length > 0)
			{
				for (int num = itemList.Length - 1; num >= 0; num--)
				{
					if (itemList[num].GetIsRuntimeCloned())
					{
						Object.DestroyImmediate(itemList[num], allowDestroyingAssets: true);
					}
				}
			}
			itemList = null;
		}

		public void ShowData(int realItemNum, int autoCreateCount, bool autoReset = true)
		{
			if (initFlag)
			{
				itemList = grid.AutoCreateSlot(slotBase, scrollView, autoCreateCount);
				grid.onDragChangeItem = OnGridDragChange;
				initFlag = false;
			}
			scrollView.RealItemNum = realItemNum;
			for (int i = 0; i < itemList.Length; i++)
			{
				itemList[i].gameObject.SetActive(value: false);
				ItemDataBind(i, itemList[i]);
			}
			if (autoReset)
			{
				scrollView.ResetPosition();
				grid.Reposition();
			}
			base.gameObject.SetGoActive(bActive: true);
		}

		public UICustomScrollViewItem[] GetItemList()
		{
			return itemList;
		}

		public UICustomScrollViewItem GetItemByIndex(int idx)
		{
			for (int i = 0; i < itemList.Length; i++)
			{
				UICustomScrollViewItem uICustomScrollViewItem = itemList[i];
				if (uICustomScrollViewItem.Index == idx)
				{
					return uICustomScrollViewItem;
				}
			}
			Log.Error("itemList has no idx ({0}), size = {1}", idx, itemList.Length);
			return null;
		}

		protected bool OnGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (idx < 0 || idx >= scrollView.RealItemNum)
			{
				return false;
			}
			ItemDataBind(idx, scrollViewItem);
			return true;
		}

		protected void ItemDataBind(int idx, UICustomScrollViewItem scrollViewItem)
		{
			bool flag = idx >= 0 && idx < scrollView.RealItemNum;
			scrollViewItem.gameObject.SetActive(flag);
			if (flag)
			{
				OnItemActive(idx, scrollViewItem);
			}
		}

		protected abstract void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem);
	}
}

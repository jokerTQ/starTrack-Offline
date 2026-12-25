using System.Collections.Generic;
using Game.Gui.Component.Cabin.Bridge.SubUI;
using UnityEngine;

namespace Game.Gui.Component.Cabin
{
	public class UICabinLabelItemMgr
	{
		private UICabinLabelItem sampleItem;

		private List<UICabinLabelItem> labelItems = new List<UICabinLabelItem>();

		private Transform itemParent;

		private int curIndex;

		public UICabinLabelItemMgr(UICabinLabelItem sampleItem, Transform itemParent)
		{
			this.sampleItem = sampleItem;
			this.itemParent = itemParent;
			sampleItem.Hide();
		}

		public UICabinLabelItem GetNewLabelItem()
		{
			UICabinLabelItem uICabinLabelItem;
			if (curIndex < labelItems.Count)
			{
				uICabinLabelItem = labelItems[curIndex];
				uICabinLabelItem.MyTransf.parent = itemParent;
				uICabinLabelItem.Show();
			}
			else
			{
				GameObject gameObject = Object.Instantiate(sampleItem.MyGameObj) as GameObject;
				uICabinLabelItem = gameObject.GetComponent<UICabinLabelItem>();
				uICabinLabelItem.MyTransf.parent = itemParent;
				uICabinLabelItem.MyTransf.localPosition = Vector3.zero;
				uICabinLabelItem.MyTransf.localScale = Vector3.one;
				uICabinLabelItem.Show();
				labelItems.Add(uICabinLabelItem);
			}
			curIndex++;
			return uICabinLabelItem;
		}

		public void ClearAllLabelItems()
		{
			for (int i = 0; i < labelItems.Count; i++)
			{
				labelItems[i].Hide();
			}
			curIndex = 0;
		}
	}
}

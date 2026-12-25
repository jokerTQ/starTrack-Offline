using System;
using Game.Item;
using UnityEngine;

namespace Game.Gui.Panel.Tutor.Reward
{
	public class UIRewardItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _lv;

		[SerializeField]
		private UILabel _name;

		public Action<UIRewardItem, bool> OnHoverCB { get; set; }

		public ItemStruct Item { get; private set; }

		public void SetItem(int lv, ItemStruct item)
		{
			Item = item;
			_lv.text = lv.ToString();
			_name.text = Item.ItemName;
		}

		private void OnHover(bool isOver)
		{
			if (OnHoverCB != null)
			{
				OnHoverCB(this, isOver);
			}
		}
	}
}

using System;
using Game.Core.Extension;
using Game.Player.Orbment;

namespace Game.Gui.Component.Orbment.Common
{
	public class UIQuartzInventory : UIPageViewBase<Quartz>
	{
		public Action<UISlotBase> OnSlotClicked { get; set; }

		public Action<UISlotBase, bool> OnSlotHovered { get; set; }

		public void ResetToggleState()
		{
			for (int i = 0; i < base.views.Count; i++)
			{
				UIQuartzInventoryItem uIQuartzInventoryItem = (UIQuartzInventoryItem)base.views[i];
				uIQuartzInventoryItem.ToggleState = false;
			}
		}

		private void OnSlotBaseClickedDo(UISlotBase slot)
		{
			OnSlotClicked.SafeInvoke(slot);
		}

		private void OnSlotBaseHoveredDo(UISlotBase slot, bool isOver)
		{
			OnSlotHovered.SafeInvoke(slot, isOver);
		}

		protected override void OnInit()
		{
			for (int i = 0; i < base.views.Count; i++)
			{
				UIQuartzInventoryItem uIQuartzInventoryItem = (UIQuartzInventoryItem)base.views[i];
				UIQuartzInventorySlot slot = uIQuartzInventoryItem.Slot;
				slot.OnClicked = (Action<UISlotBase>)Delegate.Combine(slot.OnClicked, new Action<UISlotBase>(OnSlotBaseClickedDo));
				UIQuartzInventorySlot slot2 = uIQuartzInventoryItem.Slot;
				slot2.OnHovered = (Action<UISlotBase, bool>)Delegate.Combine(slot2.OnHovered, new Action<UISlotBase, bool>(OnSlotBaseHoveredDo));
			}
		}

		public override void UpdateDataList()
		{
			int num = (base.Paging - 1) * base.views.Count;
			for (int i = 0; i < base.views.Count; i++)
			{
				UIQuartzInventoryItem uIQuartzInventoryItem = (UIQuartzInventoryItem)base.views[i];
				uIQuartzInventoryItem.ToggleState = false;
				if (num < datas.Count)
				{
					base.views[i].SetData(datas[num]);
					num++;
				}
				else
				{
					base.views[i].OnCancelData();
					num++;
				}
			}
		}

		public void InitDataList()
		{
			base.Paging = 1;
			UpdateUIPagingNumber();
			int num = (base.Paging - 1) * base.views.Count;
			for (int i = 0; i < base.views.Count; i++)
			{
				UIQuartzInventoryItem uIQuartzInventoryItem = (UIQuartzInventoryItem)base.views[i];
				uIQuartzInventoryItem.ToggleState = false;
				if (num < datas.Count)
				{
					base.views[i].SetData(datas[num]);
					num++;
				}
				else
				{
					base.views[i].OnCancelData();
					num++;
				}
			}
		}
	}
}

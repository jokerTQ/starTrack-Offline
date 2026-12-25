using System;
using Game.AirshipSimulation;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Generic
{
	public class UICabinGeneric : UICabinTabContent
	{
		[SerializeField]
		private UIGenericInfo uiInfo;

		public UIMemberSlotCtrl MemberSlotCtrl => uiInfo.MemberSlotCtrl;

		public void Init()
		{
			InitBase();
			uiInfo.Init();
		}

		public override void Show()
		{
			if (!base.IsShowing)
			{
				base.Show();
				uiInfo.Show();
			}
		}

		public void HideUIInfo()
		{
			uiInfo.Hide();
		}

		public override void Refresh()
		{
			uiInfo.Refresh();
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			uiInfo.SetContent(cabinDataInfo);
		}

		public void SetContentWithSimpleMode(R_DesignCabinRow cabinRow)
		{
			uiInfo.SetSimpleContent(cabinRow);
		}

		public void SetContentWithSimpleMode(CabinDataInfo cabinDataInfo)
		{
			uiInfo.SetSimpleContent(cabinDataInfo);
		}

		public void AddOnClickMemberSlotCB(UIMemberSlot.OnClickSlotCB callback)
		{
			uiInfo.AddOnClickMemberSlotCB(callback);
		}

		public void AddOnDoubleClickMemberSlotCB(Action callback)
		{
			uiInfo.AddOnDoubleClickMemberSlotCB(callback);
		}

		public void AddOnDragMemberSlotCB(Action callback)
		{
			uiInfo.AddOnDragMemberSlotCB(callback);
		}

		public void AddOnUIInfoShowCB(UIGenericInfo.OnShow callback)
		{
			uiInfo.AddOnShowCB(callback);
		}

		public void AddConfirmSellCabinCB(UIGenericInfo.SellCabin callback)
		{
			uiInfo.AddConfirmSellCabinCB(callback);
		}

		public void RemoveConfirmSellCabinCB(UIGenericInfo.SellCabin callback)
		{
			uiInfo.RemoveConfirmSellCabinCB(callback);
		}

		public void TriggerSellCabinDone()
		{
			uiInfo.TriggerSellCabinDone();
		}
	}
}

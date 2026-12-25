using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Gui.Component.Cabin.Components;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.EditCrew
{
	public abstract class UIEditCrewBase : UICabinSubUIBase
	{
		public delegate void OnClickDismissBtnCB(CabinDataInfo cabinDataInfo);

		public delegate void OnAssignMultiMemberCB(CabinDataInfo cabinDataInfo, List<string> chaUIDs);

		protected OnClickDismissBtnCB onClickDismissBtnCB;

		protected OnAssignMultiMemberCB onAssignMultiMemberCB;

		public UIMemberSlot.OnClickSlotCB onClickMemberSlot;

		public abstract void Init();

		public abstract void LinkUIMemberSlotControl(UIMemberSlotCtrl slotControl);

		public abstract void UpdateHoveringItem(GameObject hoveringObj);

		public void AddAssignMultiMemberCB(OnAssignMultiMemberCB callback)
		{
			onAssignMultiMemberCB = (OnAssignMultiMemberCB)Delegate.Combine(onAssignMultiMemberCB, callback);
		}
	}
}

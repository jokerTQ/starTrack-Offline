using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.DCraft
{
	public class UICabinDCraft : UICabinTabContent
	{
		public delegate void OnClickSkillBtnCB(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, List<string> membersNeedChange);

		private OnClickSkillBtnCB onClickActiveSkillBtnCB;

		private OnClickSkillBtnCB onClickStopSkillBtnCB;

		[SerializeField]
		private UIDCraftInfo uiDCraftInfo;

		private CabinDataInfo cabinDataInfo;

		public UIMemberSlotCtrl MemberSlotCtrl => uiDCraftInfo.MemberSlotCtrl;

		public void Init()
		{
			uiDCraftInfo.Init();
			uiDCraftInfo.AddOnClickActiveBtn(CbOnClickActiveSkillBtn);
			uiDCraftInfo.AddOnClickStopBtn(CbOnClickStopSkillBtn);
		}

		public override void Refresh()
		{
			uiDCraftInfo.Refresh();
		}

		public override void Show()
		{
			if (!base.IsShowing)
			{
				base.Show();
				uiDCraftInfo.Show();
			}
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			this.cabinDataInfo = cabinDataInfo;
			uiDCraftInfo.SetContent(cabinDataInfo);
		}

		public void UpdateSkillProcessBar()
		{
			uiDCraftInfo.UpdateProcessBar();
		}

		public void HideUIInfo()
		{
			uiDCraftInfo.Hide();
		}

		public void AddOnClickMemberSlotCB(UIMemberSlot.OnClickSlotCB callback)
		{
			uiDCraftInfo.AddOnClickMemberSlotCB(callback);
		}

		public void AddOnDoubleClickMemberSlotCB(Action callback)
		{
			uiDCraftInfo.AddOnDoubleClickMemberSlotCB(callback);
		}

		public void AddOnDragMemberSlotCB(Action callback)
		{
			uiDCraftInfo.AddOnDragMemberSlotCB(callback);
		}

		public void AddOnUIInfoShowCB(UIDCraftInfo.OnShow callback)
		{
			uiDCraftInfo.AddOnShowCB(callback);
		}

		public void AddOnClickActiveSkillBtn(OnClickSkillBtnCB callback)
		{
			onClickActiveSkillBtnCB = (OnClickSkillBtnCB)Delegate.Combine(onClickActiveSkillBtnCB, callback);
		}

		public void AddOnClickStopSkillBtn(OnClickSkillBtnCB callback)
		{
			onClickStopSkillBtnCB = (OnClickSkillBtnCB)Delegate.Combine(onClickStopSkillBtnCB, callback);
		}

		private void CbOnClickActiveSkillBtn()
		{
			if (uiDCraftInfo.GetMemberCountInCabin() == 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(800042, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			List<string> membersNeedChange = null;
			if (uiDCraftInfo.HaveChangeMembers())
			{
				membersNeedChange = uiDCraftInfo.GetMemberUIDsInSlot();
			}
			if (onClickActiveSkillBtnCB != null)
			{
				onClickActiveSkillBtnCB(cabinDataInfo, uiDCraftInfo.CurRecipeRow, membersNeedChange);
			}
		}

		private void CbOnClickStopSkillBtn()
		{
			if (onClickStopSkillBtnCB != null)
			{
				onClickStopSkillBtnCB(cabinDataInfo, uiDCraftInfo.CurRecipeRow, null);
			}
		}
	}
}

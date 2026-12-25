using System;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Gui.Component.Cabin.Components;
using Game.Player.Expedition;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class UICabinExplore : UICabinTabContent
	{
		private Action onShowCB;

		private Action onStartWaitingExpeditionListCB;

		[SerializeField]
		private UIExploreContent uiExploreContent;

		[SerializeField]
		private UIExploreStage uiExploreStage;

		[SerializeField]
		private UIExploreReward uiExploreReward;

		public UIMemberSlotCtrl MemberSlotCtrl => uiExploreContent.MemberSlotCtrl;

		public void Init()
		{
			InitBase();
			uiExploreContent.Init();
			uiExploreStage.Init();
			uiExploreReward.Init();
			uiExploreContent.AddOnClickStageBtnCB(CbOnClickStageBtn);
			uiExploreContent.AddOnClickRewardBtnCB(OnClickRewardBtn);
			uiExploreContent.AddOnClickReportBtnCB(uiExploreReward.Hide);
			uiExploreContent.AddOnClickReportBtnCB(uiExploreStage.Hide);
			uiExploreStage.AddOnClickStateItemCB(uiExploreContent.CbOnChangeStage);
			AddOnClickMemberSlotCB(HideExploreStage);
			AddOnClickMemberSlotCB(HideExploreReward);
		}

		public override void Show()
		{
			if (!base.IsShowing)
			{
				base.Show();
				uiExploreContent.Show();
				if (onShowCB != null)
				{
					onShowCB();
				}
			}
		}

		public override bool Hide()
		{
			if (uiExploreStage.IsShowing)
			{
				uiExploreStage.Hide();
				return false;
			}
			if (uiExploreReward.IsShowing)
			{
				uiExploreReward.Hide();
				return false;
			}
			base.Hide();
			return true;
		}

		public override void ForceHide()
		{
			uiExploreStage.Hide();
			uiExploreReward.Hide();
			base.ForceHide();
		}

		public override void Refresh()
		{
			uiExploreStage.Hide();
			uiExploreReward.Hide();
			uiExploreContent.Refresh();
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			uiExploreContent.SetContent(cabinDataInfo);
		}

		public void UpdateContent()
		{
			if (uiExploreContent.IsShowing)
			{
				uiExploreContent.UpdateContent();
			}
		}

		public void AddOnShowCB(Action callback)
		{
			onShowCB = (Action)Delegate.Combine(onShowCB, callback);
		}

		public void AddOnClickMemberSlotCB(UIMemberSlot.OnClickSlotCB callback)
		{
			uiExploreContent.AddOnClickMemberSlotCB(callback);
		}

		public void AddOnDoubleClickMemberSlotCB(Action callback)
		{
			uiExploreContent.AddOnDoubleClickMemberSlotCB(callback);
		}

		public void AddOnDragMemberSlotCB(Action callback)
		{
			uiExploreContent.AddOnDragMemberSlotCB(callback);
		}

		public void AddOnClickStageBtnCB(Action callback)
		{
			uiExploreContent.AddOnClickStageBtnCB(callback);
		}

		public void AddOnClickRewardBtnCB(Action callback)
		{
			uiExploreContent.AddOnClickRewardBtnCB(callback);
		}

		public void AddOnClickReportBtnCB(Action callback)
		{
			uiExploreContent.AddOnClickReportBtnCB(callback);
		}

		public void AddOnClickExploreBtnCB(UIExploreContent.OnClickStartExpeditionCB callback)
		{
			uiExploreContent.AddOnClickExploreBtnCB(callback);
		}

		public void AddOnClickRecallBtnCB(Action<CabinDataInfo> callback)
		{
			uiExploreContent.AddOnClickRecallBtnCB(callback);
		}

		public void AddOnStartWaitingExpeditionListCB(Action callback)
		{
			onStartWaitingExpeditionListCB = (Action)Delegate.Combine(onStartWaitingExpeditionListCB, callback);
		}

		public void TriggerExpeditionListReceived()
		{
			uiExploreReward.Hide();
			uiExploreStage.Show();
		}

		public void TriggerStartExpeditionDone()
		{
			uiExploreContent.TriggerStartExpeditionDone();
		}

		private void OnClickRewardBtn()
		{
			if (uiExploreReward.IsShowing)
			{
				uiExploreReward.Hide();
				return;
			}
			uiExploreReward.SetContent(uiExploreContent.CurExpeditionRow);
			uiExploreReward.Show();
			uiExploreStage.Hide();
		}

		private void CbOnClickStageBtn()
		{
			if (uiExploreStage.IsShowing)
			{
				uiExploreStage.Hide();
				return;
			}
			uiExploreReward.Hide();
			if (SingletonBase<PlayerExpedition>.Instance.WaitingList)
			{
				onStartWaitingExpeditionListCB();
			}
			else
			{
				uiExploreStage.Show();
			}
		}

		private void HideExploreStage(UIMemberSlot memberSlot)
		{
			uiExploreStage.Hide();
		}

		private void HideExploreReward(UIMemberSlot memberSlot)
		{
			uiExploreReward.Hide();
		}
	}
}

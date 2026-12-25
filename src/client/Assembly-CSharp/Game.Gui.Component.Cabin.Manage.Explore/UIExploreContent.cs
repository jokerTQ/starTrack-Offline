using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using Game.Player.Expedition;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class UIExploreContent : UICabinSubUIBase
	{
		public delegate void OnClickStartExpeditionCB(CabinDataInfo cabinDataInfo, R_DesignExpeditionRow curStageRow, bool useMira, bool useItem, List<string> membersUidNeedChange);

		private OnClickStartExpeditionCB onClickStartExpeditionCB;

		private Action<CabinDataInfo> onClickRecallBtnCB;

		[SerializeField]
		private UIMemberSlotCtrl memberSlotCtrl;

		[SerializeField]
		private UILabel noMemberLabel;

		[SerializeField]
		private SubContentStage contentStage;

		[SerializeField]
		private SubContentExploring contentExploring;

		[SerializeField]
		private SubContentOption contentOption;

		[SerializeField]
		private ConfirmBtn exploreBtn;

		[SerializeField]
		private ConfirmBtn reportBtn;

		[SerializeField]
		private ConfirmBtn recallBtn;

		private bool isConfirmRecallWinShowing;

		public UIMemberSlotCtrl MemberSlotCtrl => memberSlotCtrl;

		public R_DesignExpeditionRow CurExpeditionRow => contentStage.CurStageRow;

		public void Init()
		{
			InitBase();
			exploreBtn.Init();
			reportBtn.Init();
			recallBtn.Init();
			contentStage.Init();
			contentStage.AddOnChangeStageByTimeCB(contentOption.CbOnChangeStage);
			contentExploring.AddProcessDoneCB(ShowFinishExploreState);
			memberSlotCtrl.Init();
			memberSlotCtrl.AddSetSlotContentCB(CbCheckMemberChange);
			exploreBtn.AddOnClickBtnCB(CbOnClickExploreBtn);
			recallBtn.AddOnClickBtnCB(CbOnClickRecallBtn);
			HideContent();
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			base.SetContent(cabinDataInfo);
			if (base.IsShowing)
			{
				memberSlotCtrl.SetMaxSlotNum(cabinDataInfo.Row.PeopleLimit);
				memberSlotCtrl.SetContent(cabinDataInfo);
				ShowContent();
			}
		}

		public void UpdateContent()
		{
			if (!contentExploring.IsHiding)
			{
				contentExploring.UpdateProcessBar();
			}
		}

		public void AddOnClickMemberSlotCB(UIMemberSlot.OnClickSlotCB callback)
		{
			memberSlotCtrl.AddOnClickSlotCB(callback);
		}

		public void AddOnDoubleClickMemberSlotCB(Action callback)
		{
			memberSlotCtrl.AddOnDoubleClickSlotCB(callback);
		}

		public void AddOnDragMemberSlotCB(Action callback)
		{
			memberSlotCtrl.AddOnDragCB(callback);
		}

		public void AddOnClickStageBtnCB(Action callback)
		{
			contentStage.AddOnClickStageBtnCB(callback);
		}

		public void AddOnClickRewardBtnCB(Action callback)
		{
			contentStage.AddOnClickRewardBtnCB(callback);
		}

		public void CbOnChangeStage(R_DesignExpeditionRow stageRow)
		{
			contentStage.CurRoleUIDs = memberSlotCtrl.GetMemberUIDsInSlot();
			contentStage.OnChangeStage(stageRow);
		}

		public void AddOnClickReportBtnCB(Action callback)
		{
			reportBtn.AddOnClickBtnCB(callback);
		}

		public void AddOnClickExploreBtnCB(OnClickStartExpeditionCB callback)
		{
			onClickStartExpeditionCB = (OnClickStartExpeditionCB)Delegate.Combine(onClickStartExpeditionCB, callback);
		}

		public void AddOnClickRecallBtnCB(Action<CabinDataInfo> callback)
		{
			onClickRecallBtnCB = (Action<CabinDataInfo>)Delegate.Combine(onClickRecallBtnCB, callback);
		}

		public void TriggerStartExpeditionDone()
		{
			contentStage.SetEnableChangeStage(enabelState: false);
		}

		private void CbOnClickRecallBtn()
		{
			ShowConfirmRecallWin();
		}

		private void ShowConfirmRecallWin()
		{
			isConfirmRecallWinShowing = true;
			BR.GSceneMgr.ShowConfirmCacelMsg(800172, (Action<UnitSettingOption[]>)CbOnClickConfirmRecall, (Action<UnitSettingOption[]>)CbOnClickCancelRecall, (UnitSettingOption[])null);
		}

		private void CbOnClickConfirmRecall(UnitSettingOption[] obj)
		{
			isConfirmRecallWinShowing = false;
			if (onClickRecallBtnCB != null)
			{
				onClickRecallBtnCB(cabinDataInfo);
			}
		}

		private void CbOnClickCancelRecall(UnitSettingOption[] obj)
		{
			isConfirmRecallWinShowing = false;
		}

		private void CbOnClickExploreBtn()
		{
			if (onClickStartExpeditionCB != null)
			{
				if (memberSlotCtrl.HaveChangedMembers)
				{
					onClickStartExpeditionCB(cabinDataInfo, contentStage.CurStageRow, contentOption.IsTogglingMira, contentOption.IsTogglingItem, memberSlotCtrl.GetMemberUIDsInSlot());
				}
				else
				{
					onClickStartExpeditionCB(cabinDataInfo, contentStage.CurStageRow, contentOption.IsTogglingMira, contentOption.IsTogglingItem, null);
				}
			}
		}

		private void CbCheckMemberChange(UIMemberSlot uiMemberSlot)
		{
			if (memberSlotCtrl.GetMembersCount() == 0)
			{
				HideContent();
				return;
			}
			contentStage.CurRoleUIDs = memberSlotCtrl.GetMemberUIDsInSlot();
			ShowContent();
		}

		private void HideContent()
		{
			contentStage.Hide();
			contentExploring.Hide();
			contentOption.Hide();
			exploreBtn.Hide();
			reportBtn.Hide();
			recallBtn.Hide();
		}

		private void ShowContent()
		{
			if (memberSlotCtrl.GetMembersCount() > 0)
			{
				noMemberLabel.enabled = false;
				uint slotID = (uint)cabinDataInfo.SlotID;
				if (SingletonBase<PlayerExpedition>.Instance.Tasks.ContainsKey(slotID))
				{
					contentStage.SetEnableChangeStage(enabelState: false);
					Expedition expedition = SingletonBase<PlayerExpedition>.Instance.Tasks[slotID];
					if (RTDesignUtil.ExpeditionForm.HasRow(expedition.EID))
					{
						CbOnChangeStage(RTDesignUtil.ExpeditionForm.GetRow(expedition.EID));
						if (expedition.EndTime == -1)
						{
							contentStage.SetEnableChangeStage(enabelState: true);
							ShowBeforeExploreState();
							return;
						}
						float num = UICabinUtil.GetExpeditionLeftSeconds(expedition);
						if (num > 0f)
						{
							float totalSeconds = (float)contentStage.CurStageRow.CostTime * 60f;
							contentExploring.SetProcessBarValue(num, totalSeconds);
							ShowExploringState();
						}
						else
						{
							float totalSeconds2 = (float)contentStage.CurStageRow.CostTime * 60f;
							contentExploring.SetProcessBarValue(0f, totalSeconds2);
							ShowFinishExploreState();
						}
					}
					else
					{
						Log.Warn("designExpeditionForm.HasRow = false. ID : " + expedition.EID);
					}
					return;
				}
				contentStage.SetEnableChangeStage(enabelState: true);
				R_DesignExpeditionRow stageRow = default(R_DesignExpeditionRow);
				using (Dictionary<uint, List<uint>>.Enumerator enumerator = SingletonBase<PlayerExpedition>.Instance.PermitList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Value.Count > 0)
						{
							stageRow = RTDesignUtil.ExpeditionForm.GetRow((int)enumerator.Current.Value[0]);
							break;
						}
					}
				}
				CbOnChangeStage(stageRow);
				ShowBeforeExploreState();
			}
			else
			{
				HideContent();
				noMemberLabel.enabled = true;
			}
		}

		private void ShowExploringState()
		{
			contentStage.Show();
			contentExploring.Show();
			contentOption.Hide();
			recallBtn.Show();
			exploreBtn.Hide();
			reportBtn.Hide();
		}

		private void ShowBeforeExploreState()
		{
			contentStage.Show();
			contentOption.Show();
			contentExploring.Hide();
			exploreBtn.Show();
			reportBtn.Hide();
			recallBtn.Hide();
		}

		private void ShowFinishExploreState()
		{
			contentStage.Show();
			contentExploring.Show();
			contentOption.Hide();
			reportBtn.Show();
			exploreBtn.Hide();
			recallBtn.Hide();
			if (isConfirmRecallWinShowing)
			{
				isConfirmRecallWinShowing = false;
				BR.GSceneMgr.CloseSysMsg();
			}
		}
	}
}

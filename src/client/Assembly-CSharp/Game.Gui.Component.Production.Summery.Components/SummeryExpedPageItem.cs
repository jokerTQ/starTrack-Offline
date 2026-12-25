using System;
using Game.AirshipSimulation;
using Game.Common;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Common;
using Game.Player.Expedition;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class SummeryExpedPageItem : UIPageItemBase
	{
		public delegate void OnClickStartExpeditionCB(CabinDataInfo cabinDataInfo, R_DesignExpeditionRow curStageRow, bool useMira, bool useItem);

		private OnClickStartExpeditionCB onClickStartExpeditionCB;

		private Action<CabinDataInfo> onClickCancelExpeditionCB;

		private Action onClickReportBtnCB;

		[SerializeField]
		private UISprite chaSprite;

		[SerializeField]
		private UILabel cabinNameLabel;

		[SerializeField]
		private UILabel cabinRankLabel;

		[SerializeField]
		private UILabel stageNameLabel;

		[SerializeField]
		private UILabel leftTimeLabel;

		[SerializeField]
		private UILabel percentLabel;

		[SerializeField]
		private GameObject idleStateParentObj;

		[SerializeField]
		private GameObject workingStateParentObj;

		[SerializeField]
		private GameObject finishStateParentObj;

		[SerializeField]
		private ConfirmBtn startExpeditionBtn;

		[SerializeField]
		private ConfirmBtn stopExpeditionBtn;

		[SerializeField]
		private ConfirmBtn reportExpeditionBtn;

		private Expedition expeditionData;

		private float leftSeconds;

		private float lastLeftSeconds;

		private float totalSeconds;

		private float curPercent;

		private CabinDataInfo curCabinDataInfo;

		private R_DesignExpeditionRow curStageRow;

		public void Init()
		{
			startExpeditionBtn.Init();
			stopExpeditionBtn.Init();
			reportExpeditionBtn.Init();
			startExpeditionBtn.AddOnClickBtnCB(CbOnClickStartExploreBtn);
			stopExpeditionBtn.AddOnClickBtnCB(CbOnClickCancelBtn);
			reportExpeditionBtn.AddOnClickBtnCB(CbOnClickRepotBtn);
		}

		public void SetValue(CabinDataInfo cabinDataInfo)
		{
			curCabinDataInfo = cabinDataInfo;
			SetCabinInfo(cabinDataInfo);
			SetChaInfo(cabinDataInfo);
			curStageRow = default(R_DesignExpeditionRow);
			expeditionData = null;
			uint slotID = (uint)cabinDataInfo.SlotID;
			if (!SingletonBase<PlayerExpedition>.Instance.Tasks.ContainsKey(slotID))
			{
				return;
			}
			expeditionData = SingletonBase<PlayerExpedition>.Instance.Tasks[slotID];
			totalSeconds = 0f;
			if (!RTDesignUtil.ExpeditionForm.HasRow(expeditionData.EID))
			{
				Log.Warn("RTDesignUtil.ExpeditionForm.HasRow = false. ID : expeditionData.EID.");
			}
			else
			{
				curStageRow = RTDesignUtil.ExpeditionForm.GetRow(expeditionData.EID);
				totalSeconds = curStageRow.CostTime * 60;
				if (totalSeconds == 0f)
				{
					totalSeconds = 1f;
					Log.Warn("totalSeconds == 0");
				}
				SetStageName(curStageRow);
			}
			if (expeditionData.EndTime == -1)
			{
				curStageRow = RTDesignUtil.ExpeditionForm.GetRow(expeditionData.EID);
				leftTimeLabel.text = UICabinUtil.GetTimeStringFromSeconds(curStageRow.CostTime * 60);
				ShowIdleState();
			}
			else
			{
				leftSeconds = UICabinUtil.GetExpeditionLeftSeconds(expeditionData);
				if (leftSeconds < 0f)
				{
					leftSeconds = 0f;
				}
				lastLeftSeconds = leftSeconds;
				leftTimeLabel.text = UICabinUtil.GetTimeStringFromSeconds((int)leftSeconds);
				if (leftSeconds == 0f)
				{
					ShowFinishedState();
				}
				else
				{
					ShowWorkingState();
				}
				SetPercent(leftSeconds / totalSeconds);
			}
			Show();
		}

		public void UpdateExploerState()
		{
			if (isHiding || leftSeconds <= 0f || expeditionData.EndTime == -1)
			{
				return;
			}
			leftSeconds -= RealTime.deltaTime;
			if (leftSeconds < 0f)
			{
				leftSeconds = 0f;
			}
			if (lastLeftSeconds - leftSeconds > 1f || (leftSeconds == 0f && lastLeftSeconds != 0f))
			{
				lastLeftSeconds = leftSeconds;
				SetPercent(leftSeconds / totalSeconds);
				leftTimeLabel.text = UICabinUtil.GetTimeStringFromSeconds((int)lastLeftSeconds);
				if (leftSeconds == 0f)
				{
					ShowFinishedState();
				}
			}
		}

		public void AddOnClickReportBtnCB(Action callback)
		{
			onClickReportBtnCB = (Action)Delegate.Combine(onClickReportBtnCB, callback);
		}

		public void AddOnClickExploreBtnCB(OnClickStartExpeditionCB callback)
		{
			onClickStartExpeditionCB = (OnClickStartExpeditionCB)Delegate.Combine(onClickStartExpeditionCB, callback);
		}

		public void AddOnClickCancelExploreBtnCB(Action<CabinDataInfo> callback)
		{
			onClickCancelExpeditionCB = (Action<CabinDataInfo>)Delegate.Combine(onClickCancelExpeditionCB, callback);
		}

		private void CbOnClickCancelBtn()
		{
			if (onClickCancelExpeditionCB != null)
			{
				onClickCancelExpeditionCB(curCabinDataInfo);
			}
		}

		private void CbOnClickRepotBtn()
		{
			UICabinUtil.DoExpeditionReport(curCabinDataInfo.SlotID, onClickReportBtnCB);
		}

		private void CbOnClickStartExploreBtn()
		{
			if (onClickStartExpeditionCB != null)
			{
				onClickStartExpeditionCB(curCabinDataInfo, curStageRow, useMira: false, useItem: false);
			}
		}

		private void SetStageName(R_DesignExpeditionRow expeditionRow)
		{
			stageNameLabel.text = CommonUtil.GetText(expeditionRow.NameID);
		}

		private void SetPercent(float percent)
		{
			if (idleStateParentObj.activeSelf)
			{
				percentLabel.text = "0%";
			}
			else
			{
				percentLabel.text = $"{(int)((1f - percent) * 100f)}%";
			}
		}

		private void ShowFinishedState()
		{
			finishStateParentObj.SetGoActive(bActive: true);
			idleStateParentObj.SetGoActive(bActive: false);
			workingStateParentObj.SetGoActive(bActive: false);
		}

		private void ShowIdleState()
		{
			idleStateParentObj.SetGoActive(bActive: true);
			finishStateParentObj.SetGoActive(bActive: false);
			workingStateParentObj.SetGoActive(bActive: false);
		}

		private void ShowWorkingState()
		{
			workingStateParentObj.SetGoActive(bActive: true);
			idleStateParentObj.SetGoActive(bActive: false);
			finishStateParentObj.SetGoActive(bActive: false);
		}

		private void SetCabinInfo(CabinDataInfo cabinDataInfo)
		{
			R_DesignCabinRow row = cabinDataInfo.Row;
			cabinNameLabel.text = row.CabinNameString;
			cabinRankLabel.text = $"LV{row.CabinRank}";
		}

		private void SetChaInfo(CabinDataInfo cabinDataInfo)
		{
			string[] crewUIDs = cabinDataInfo.GetCrewUIDs();
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(crewUIDs[0]);
			AtlasUtil.LoadAtlas(role.Portrait110, chaSprite);
		}

		private void SetExpeditionContent(CabinDataInfo cabinDataInfo)
		{
			Expedition expedition = SingletonBase<PlayerExpedition>.Instance.Tasks[(uint)cabinDataInfo.SlotID];
			if (!RTDesignUtil.ExpeditionForm.HasRow(expedition.EID))
			{
				Log.Warn("RTDesignUtil.ExpeditionForm.HasRow = false. ID :" + expedition.EID);
			}
			else
			{
				stageNameLabel.text = string.Empty;
			}
		}
	}
}

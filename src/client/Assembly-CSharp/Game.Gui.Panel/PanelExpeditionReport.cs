#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.ExpeditionReport;
using Game.Player.Expedition;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelExpeditionReport : PanelBase
	{
		private const string PANEL_LOADING_LOCK_KEY = "PanelExpeditionReport";

		[SerializeField]
		protected UIExpeditionReport uiExpeditionReport;

		private ExpeditionGetEventArgs eventArgs;

		private bool isWaitingServerResponse;

		public bool IsShowing => !uiExpeditionReport.IsHiding;

		protected override void OnPanelAwake()
		{
			SingletonBase<PlayerExpedition>.Instance.Event.AddNotExistListener(6, CbExpeditionSuccesss);
		}

		protected override void OnPanelStart()
		{
			base.enabled = false;
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerExpedition>.Instance.Event.RemoveExistListener(6, CbExpeditionSuccesss);
		}

		public void CheckExpeditionReport(uint cabinSlotID, Action finishedCB)
		{
			if (!SingletonBase<PlayerExpedition>.Instance.Tasks.ContainsKey(cabinSlotID))
			{
				finishedCB();
				return;
			}
			Expedition expedition = SingletonBase<PlayerExpedition>.Instance.Tasks[cabinSlotID];
			if (expedition.EndTime == -1)
			{
				finishedCB();
				return;
			}
			int expeditionLeftSeconds = UICabinUtil.GetExpeditionLeftSeconds(expedition);
			if (expeditionLeftSeconds <= 0)
			{
				SingletonBase<PlayerExpedition>.Instance.RequestServerGet(cabinSlotID);
				OpenPanelLoadingMinor();
				isWaitingServerResponse = true;
				uiExpeditionReport.AddOnFinishExpeditionReportCB(finishedCB);
				Timing.RunCoroutine(WaitForServerResponse());
			}
			else
			{
				finishedCB();
			}
		}

		public void Show()
		{
			uiExpeditionReport.Show();
		}

		public void Hide()
		{
			uiExpeditionReport.Hide();
		}

		private void CbExpeditionSuccesss(ExpeditionEvent e)
		{
			Log.Debug("CbExpeditionSuccesss() in PanelExpeditionReport.");
			eventArgs = e.EventArgs as ExpeditionGetEventArgs;
			isWaitingServerResponse = false;
		}

		private void OpenPanelLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("PanelExpeditionReport");
		}

		private IEnumerator<float> WaitForServerResponse()
		{
			yield return Timing.WaitForSeconds(1f);
			float waitingTimer = 0f;
			while (isWaitingServerResponse)
			{
				waitingTimer += Time.deltaTime;
				if (waitingTimer > 20f)
				{
					Log.Warn("Wait too long in PanelCabinManage.");
					BR.GPanelMgr.UnRegPureNeedShow("PanelExpeditionReport");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("PanelExpeditionReport");
			if (eventArgs != null)
			{
				uiExpeditionReport.SetContent(eventArgs);
				eventArgs = null;
			}
			else
			{
				Log.Warn("eventArgs = null");
			}
		}
	}
}

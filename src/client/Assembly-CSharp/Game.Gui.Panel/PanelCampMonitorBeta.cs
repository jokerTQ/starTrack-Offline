using System;
using Game.Avg;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Camping;
using Game.Player.Camping;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelCampMonitorBeta : PanelBase
	{
		[SerializeField]
		private UICampConsole _console;

		[SerializeField]
		private UICampInteractionRevised _interaction;

		private AvgPlayerCtrl _avgPlayerCtrl;

		private CampingGiftSentEventArgs _giftSentArgs;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			InitUI();
			AddEvent();
		}

		protected override void OnPanelDisable()
		{
			RemoveEvent();
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ShowConsole()
		{
			_console.gameObject.SetGoActive(bActive: true);
			_interaction.gameObject.SetGoActive(bActive: false);
		}

		public void ShowGivingContent()
		{
			_console.gameObject.SetGoActive(bActive: false);
			_interaction.gameObject.SetGoActive(bActive: true);
			_interaction.ShowGivingContent();
			SingletonBase<PlayerCamping>.Instance.Event.Dispatch(16, new CampingEvent());
		}

		public void ShowBGMGalleryContent()
		{
			_console.gameObject.SetGoActive(bActive: false);
			_interaction.gameObject.SetGoActive(bActive: true);
			_interaction.ShowBGMGalleryContent();
			SingletonBase<PlayerCamping>.Instance.Event.Dispatch(16, new CampingEvent());
		}

		private void OnCampingTalking(CampingEvent evt)
		{
			CampingTalkingEventArgs campingTalkingEventArgs = (CampingTalkingEventArgs)evt.EventArgs;
			int avgID = campingTalkingEventArgs.AvgID;
			PlayAvg(avgID, OnTalkingAvgFinish);
		}

		private void OnCampingGiftSent(CampingEvent evt)
		{
			int avgID = (_giftSentArgs = (CampingGiftSentEventArgs)evt.EventArgs).AvgID;
			PlayAvg(avgID, OnGiftSentAvgFinish);
		}

		private void OnCampingExit(CampingEvent evt)
		{
			_console.gameObject.SetGoActive(bActive: false);
			_interaction.gameObject.SetGoActive(bActive: false);
		}

		private void OnApIsNotEnough(CampingEvent evt)
		{
			BR.GSceneMgr.ShowConfirmMsg(7919, (Action<UnitSettingOption[]>)AbortUIOpening, (UnitSettingOption[])null);
		}

		private void GivingButtonOnClickAction()
		{
			ShowGivingContent();
		}

		private void TentButtonOnClickAction()
		{
			ShowSystemNotOpenedMessage();
		}

		private void BGMButtonOnClickAction()
		{
			ShowBGMGalleryContent();
		}

		private void FishingButtonOnClickAction()
		{
			ShowSystemNotOpenedMessage();
		}

		private void ShowSystemNotOpenedMessage()
		{
			BR.GSceneMgr.ShowConfirmMsg(1046, (Action<UnitSettingOption[]>)AbortUIOpening, (UnitSettingOption[])null);
			SingletonBase<PlayerCamping>.Instance.Event.Dispatch(16, new CampingEvent());
		}

		private void AbortUIOpening(UnitSettingOption[] option)
		{
			SingletonBase<PlayerCamping>.Instance.Event.Dispatch(26, new CampingEvent());
		}

		private void InteractionUIClosedAction()
		{
			ShowConsole();
			SingletonBase<PlayerCamping>.Instance.Event.Dispatch(26, new CampingEvent());
		}

		private void GetAvgPlayerCtrl()
		{
			if (_avgPlayerCtrl == null)
			{
				_avgPlayerCtrl = new GameObject("AvgPlayerCtrl").AddComponent<AvgPlayerCtrl>();
			}
		}

		private void PlayAvg(int avgID, Action finishCB)
		{
			GetAvgPlayerCtrl();
			_console.gameObject.SetGoActive(bActive: false);
			_interaction.gameObject.SetGoActive(bActive: false);
			if (avgID <= 0)
			{
				Log.Error("Invalid avg ID {0} to play", avgID);
			}
			else
			{
				_avgPlayerCtrl.CBAvgFinish = finishCB;
				_avgPlayerCtrl.Play(new AvgPlayCmd(avgID));
				SingletonBase<PlayerCamping>.Instance.Event.Dispatch(5, new CampingEvent());
			}
		}

		private void OnTalkingAvgFinish()
		{
			_avgPlayerCtrl.Close();
			SingletonBase<PlayerCamping>.Instance.Event.Dispatch(6, new CampingEvent());
			ShowConsole();
		}

		private void OnGiftSentAvgFinish()
		{
			_avgPlayerCtrl.Close();
			SingletonBase<PlayerCamping>.Instance.Event.Dispatch(6, new CampingEvent());
			ShowGivingContent();
			if (_giftSentArgs != null)
			{
				_interaction.ShowRelationShip(_giftSentArgs.RoleUID, _giftSentArgs.OriRelationValue);
			}
		}

		private void InitUI()
		{
			_console.SetGiftButtonOnClickAction(GivingButtonOnClickAction);
			_console.SetTentButtonOnClickAction(TentButtonOnClickAction);
			_console.SetBGMButtonOnClickAction(BGMButtonOnClickAction);
			_console.SetFishingButtonOnClickAction(FishingButtonOnClickAction);
			_interaction.SetUIClosedAction(InteractionUIClosedAction);
		}

		private void AddEvent()
		{
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(9, OnCampingTalking);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(8, OnCampingGiftSent);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(7, OnCampingExit);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(27, OnApIsNotEnough);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(9, OnCampingTalking);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(8, OnCampingGiftSent);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(7, OnCampingExit);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(27, OnApIsNotEnough);
		}
	}
}

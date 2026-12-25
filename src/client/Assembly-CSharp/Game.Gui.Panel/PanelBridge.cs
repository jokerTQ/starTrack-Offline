using System;
using Defines;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Panel.Cabin;
using Game.Gui.Panel.Production;
using Game.Player.Exploration;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelBridge : PanelBase
	{
		private const int TWEEN_NONE = 0;

		private const int TWEEN_ENTER = 1;

		private const int TWEEN_LEAVE = 2;

		public UIButton BtnStartFly;

		public UIButton BtnAirShip;

		public UIButton BtnTelegram;

		public UIButton BtnStorage;

		public UIButton BtnProduction;

		public UIButton BtnElseOptions;

		public UIButton BtnExit;

		public UIButton BtnBack;

		[SerializeField]
		private UIPlayTween _playGroupTween1;

		[SerializeField]
		private UIPlayTween _playGroupTween2;

		private EventDispatcher<PanelBridgeEvent> _event;

		public EventDispatcher<PanelBridgeEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelBridgeEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			UIEventListener.Get(BtnStartFly.gameObject).onClick = startFly;
			UIEventListener.Get(BtnAirShip.gameObject).onClick = airShip;
			UIEventListener.Get(BtnStorage.gameObject).onClick = storage;
			EventDelegate.Add(BtnProduction.onClick, production);
			UIEventListener.Get(BtnElseOptions.gameObject).onClick = elseOptions;
			UIEventListener.Get(BtnExit.gameObject).onClick = exit;
			UIEventListener.Get(BtnBack.gameObject).onClick = back;
		}

		protected unsafe override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(new FProcOfVoid(() => exit()), BR.GCorePanelMgr.GetPanel("panel_main_titlelist"));
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, BR.GCorePanelMgr.GetPanel("panel_main_titlelist"));
			_playGroupTween1.tweenGroup = 1;
			_playGroupTween1.Play(forward: true);
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			_playGroupTween2.tweenGroup = 0;
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void startFly(GameObject go)
		{
			Event.Dispatch(1, new PanelBridgeEvent());
			BR.GCorePanelMgr.ClosePanel("panel_bridge");
		}

		private static void OnAirShipLaunchedPanelCabinDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelCabin panel = BR.GCorePanelMgr.GetPanel<PanelCabin>("panel_cabin");
			panel.Show();
		}

		private void airShip(GameObject go)
		{
			Event.Dispatch(3, new PanelBridgeEvent());
			BR.GCorePanelMgr.LaunchPanel("panel_cabin", PanelAnchor.Center, OnAirShipLaunchedPanelCabinDo, PanelControlOption.ActivePanel);
			BR.GCorePanelMgr.ClosePanel("panel_bridge");
		}

		private static void OnTelegramTweenFinishDo()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_telegram", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void telegram(GameObject go)
		{
			_playGroupTween1.tweenGroup = 2;
			SetTweenOnFinish(_playGroupTween1, OnTelegramTweenFinishDo);
		}

		private static void OnStorageTweenFinishDo()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_storage", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void storage(GameObject go)
		{
			_playGroupTween1.tweenGroup = 2;
			SetTweenOnFinish(_playGroupTween1, OnStorageTweenFinishDo);
		}

		private void OnProductionLaunchedPanelProductionSummeryDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelProductionSummery panel = BR.GCorePanelMgr.GetPanel<PanelProductionSummery>();
			panel.Show();
		}

		private void production()
		{
			_playGroupTween1.tweenGroup = 2;
			_playGroupTween1.Play(forward: true);
			BR.GCorePanelMgr.LaunchPanel("panel_production_summery", PanelAnchor.Center, OnProductionLaunchedPanelProductionSummeryDo, PanelControlOption.ActivePanel);
		}

		private void OnElseOptTweenFinishDo()
		{
			_playGroupTween2.Play(forward: true);
		}

		private void elseOptions(GameObject go)
		{
			_playGroupTween1.tweenGroup = 2;
			_playGroupTween2.tweenGroup = 1;
			SetTweenOnFinish(_playGroupTween1, OnElseOptTweenFinishDo);
		}

		private void exit(GameObject go = null)
		{
			SingletonBase<PlayerExploration>.Instance.Event.Dispatch(64, new ExplorationEvent());
			BR.GCorePanelMgr.ClosePanel("panel_bridge");
		}

		private void OnBackTweenFinishDo()
		{
			_playGroupTween1.Play(forward: true);
		}

		private void back(GameObject go)
		{
			_playGroupTween1.tweenGroup = 1;
			_playGroupTween2.tweenGroup = 2;
			SetTweenOnFinish(_playGroupTween2, OnBackTweenFinishDo);
		}

		private void SetTweenOnFinish(UIPlayTween pt, EventDelegate.Callback cb)
		{
			EventDelegate.Add(pt.onFinished, cb, oneShot: true);
			pt.Play(forward: true);
		}

		public unsafe void OnReturn()
		{
			_playGroupTween1.tweenGroup = 1;
			_playGroupTween1.Play(forward: true);
			BR.GPanelMgr.PushReturnEvent(new FProcOfVoid(() => exit()), BR.GCorePanelMgr.GetPanel("panel_main_titlelist"));
		}

		public void OnHideList()
		{
			_playGroupTween1.tweenGroup = 2;
			_playGroupTween1.Play(forward: true);
		}

		public void GoToAirShip()
		{
			airShip(BtnAirShip.gameObject);
		}
	}
}

using System;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerGuild.Transmute;
using Game.Gui.Component.Shop;
using Game.Player.Backpack;
using Game.Player.Camping;
using Game.Player.Shop;
using Game.Res.Atlas;
using Game.Res.Audio;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelShop : PanelBase
	{
		private const int tweenPlayEnter = 1;

		private const int tweenPlayExit = 99;

		private const int tweenPlayEnterShop = 11;

		private const int tweenPlayExitShop = 19;

		private const int tweenPlayExitSellSepith = 29;

		[SerializeField]
		private UIButton _btnShop;

		[SerializeField]
		private UIButton _btnSell;

		[SerializeField]
		private UIButton _btnSellSepith;

		[SerializeField]
		private UISprite _npc;

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UIShopBuy _uiShopBuy;

		[SerializeField]
		private UISellSepithList _uiSellSepithList;

		[SerializeField]
		private UILabel _hint;

		[SerializeField]
		private UIWidget _uiMenuWidget;

		private bool _mbTweenInited;

		private UIPlayTween _tweenEnterSelection;

		private UIPlayTween _tweenExitSelection;

		private UIPlayTween _tweenEnterShop;

		private UIPlayTween _tweenExitShop;

		private UIPlayTween _tweenExitSellSepith;

		private int _shopId;

		private PanelShopStep _step;

		private EventDispatcher<PanelShopEvent> _event;

		public EventDispatcher<PanelShopEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelShopEvent>();
				}
				return _event;
			}
		}

		public int ShopId
		{
			get
			{
				return _shopId;
			}
			set
			{
				_shopId = value;
				SetNpc(_shopId);
				SetBackground(_shopId);
				SetBgm(_shopId);
				SetText(_shopId);
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			InitUiTweens();
			_shopId = 1;
		}

		protected override void OnPanelStart()
		{
			if (_btnShop != null)
			{
				EventDelegate.Add(_btnShop.onClick, GoShop);
			}
			if (_btnSell != null)
			{
				EventDelegate.Add(_btnSell.onClick, GoStorage);
			}
			if (_btnSellSepith != null)
			{
				EventDelegate.Add(_btnSellSepith.onClick, GoSellSepith);
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			SingletonBase<PlayerShop>.Instance.Event.AddNotExistListener(1, OnOpenShop);
			bool flag = true;
			if (customParameters != null && customParameters.Length > 0)
			{
				ShopId = (int)customParameters[0];
				if (customParameters.Length > 1)
				{
					flag = (bool)customParameters[1];
				}
			}
			if (flag)
			{
				PlayTweenForward(_tweenEnterSelection);
			}
		}

		private void PlayTweenForward(UIPlayTween cTween)
		{
			if ((bool)cTween)
			{
				cTween.Play(forward: true);
			}
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(1, OnOpenShop);
				SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(1, OnOpenPowderShop);
			}
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void InitUiTweens()
		{
			if (_mbTweenInited)
			{
				return;
			}
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				uIPlayTween.resetOnPlay = false;
				uIPlayTween.resetIfDisabled = true;
				switch (uIPlayTween.tweenGroup)
				{
				case 1:
					_tweenEnterSelection = uIPlayTween;
					break;
				case 99:
					_tweenExitSelection = uIPlayTween;
					break;
				case 11:
					_tweenEnterShop = uIPlayTween;
					break;
				case 19:
					_tweenExitShop = uIPlayTween;
					break;
				case 29:
					_tweenExitSellSepith = uIPlayTween;
					break;
				}
			}
			_mbTweenInited = true;
		}

		private void Back(GameObject go)
		{
			R_DesignStoreForm storeForm = RTDesignUtil.StoreForm;
			if (storeForm != null)
			{
				_hint.text = storeForm.GetRow(_shopId).Text;
			}
			switch (_step)
			{
			case PanelShopStep.Init:
				ClosePanel();
				break;
			case PanelShopStep.Shop:
				CloseShop();
				break;
			case PanelShopStep.SellSepith:
				CloseSellSepith();
				break;
			case PanelShopStep.CombineQuartz:
				break;
			}
		}

		private void ClosePanel()
		{
			ResumeBgm();
			if (SingletonBase<PlayerCamping>.Instance.isCamping)
			{
				SingletonBase<PlayerCamping>.Instance.UseTentCancel();
				SingletonBase<PlayerCamping>.Instance.OpenCampMonitor();
			}
			if (_uiMenuWidget != null)
			{
				_uiMenuWidget.alpha = 0f;
			}
			BR.GCorePanelMgr.ClosePanel("panel_shop");
		}

		private void GoShop()
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				SingletonBase<PlayerShop>.Instance.OpenShop(_shopId);
			}
		}

		private void OnOpenShop(ShopEvent evt)
		{
			int shop = (int)evt.EventArgs;
			_step = PanelShopStep.Shop;
			_uiShopBuy.SetShop(shop);
			PlayTweenForward(_tweenEnterShop);
			BR.GPanelMgr.PushReturnEvent(CloseShop);
		}

		private void CloseShop()
		{
			_step = PanelShopStep.Init;
			PlayTweenForward(_tweenExitShop);
		}

		internal void OpenPowderChangeShop()
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(1, OnOpenShop);
				SingletonBase<PlayerShop>.Instance.Event.AddNotExistListener(1, OnOpenPowderShop);
				GoShop();
				BR.GPanelMgr.RemoveReturnEvent(ClosePanel);
				BR.GPanelMgr.PushReturnEvent(ClosePowderChangeShop);
			}
		}

		internal void ClosePowderChangeShop()
		{
			_uiShopBuy.HideItemShop();
			ClosePanel();
		}

		private void OnFinishEnterPowderShopRestoreModifiedTween()
		{
			_tweenEnterShop.resetOnPlay = false;
		}

		private void OnOpenPowderShop(ShopEvent evt)
		{
			int itemPowderShop = (int)evt.EventArgs;
			_step = PanelShopStep.Shop;
			_uiShopBuy.SetItemPowderShop(itemPowderShop);
			ForceEnterPowderShopTween();
		}

		private void ForceEnterPowderShopTween()
		{
			if ((bool)_tweenEnterShop)
			{
				_tweenEnterShop.resetOnPlay = true;
				EventDelegate.Add(_tweenEnterShop.onFinished, OnFinishEnterPowderShopRestoreModifiedTween, oneShot: true);
				_step = PanelShopStep.Shop;
				_tweenEnterShop.Play(forward: true);
			}
		}

		private void GoStorage()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_storage", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void OnGoUpgradeLaunchedPanelTransmuteDo()
		{
			BR.GCorePanelMgr.GetPanel<PanelTransmute>().EnterUpgrade(TransmuteType.Equipment);
		}

		private void GoUpgrade()
		{
			PanelUtil.CheckToLaunchPanel("panel_transmute", PanelAnchor.Center, OnGoUpgradeLaunchedPanelTransmuteDo, PanelControlOption.ActivePanel, -1);
		}

		private void GoSellSepith()
		{
			_step = PanelShopStep.SellSepith;
			_uiSellSepithList.OpenSellSepithList(_shopId);
			BR.GPanelMgr.PushReturnEvent(CloseSellSepith);
		}

		private void OpenSellSepith()
		{
			_uiSellSepithList.OpenSellSepithList(_shopId);
		}

		private void CloseSellSepith()
		{
			_step = PanelShopStep.Init;
			PlayTweenForward(_tweenExitSellSepith);
		}

		private void SetNpc(int shopId)
		{
			R_DesignStoreForm storeForm = RTDesignUtil.StoreForm;
			string text = null;
			if (storeForm != null)
			{
				text = storeForm.GetRow(shopId).Npc;
			}
			if (text == string.Empty)
			{
				_npc.gameObject.SetGoActive(bActive: false);
				return;
			}
			string spriteName = string.Format("{0}_{1}", text, "half");
			string pathWithFileName = string.Format("{0}/{1}/{1}_avg", "character_bust", text);
			AtlasUtil.LoadAtlas(pathWithFileName, spriteName, _npc, LoadAtlasOptions.MakePixelPerfect);
			_npc.gameObject.SetGoActive(bActive: true);
		}

		private void SetBackground(int shopId)
		{
			R_DesignStoreForm storeForm = RTDesignUtil.StoreForm;
			string text = null;
			if (storeForm != null)
			{
				text = storeForm.GetRow(shopId).Background;
			}
			if (text == string.Empty)
			{
				_background.gameObject.SetGoActive(bActive: false);
				return;
			}
			string spriteName = $"{text}";
			string pathWithFileName = string.Format("{0}/{1}", "single_atlases", text);
			AtlasUtil.LoadAtlas(pathWithFileName, spriteName, _background);
			_background.gameObject.SetGoActive(bActive: true);
		}

		private void SetBgm(int shopId)
		{
			R_DesignStoreForm storeForm = RTDesignUtil.StoreForm;
			int num = 0;
			if (storeForm != null)
			{
				num = storeForm.GetRow(shopId).Bgm;
			}
			if (num != 0)
			{
				SetResumeBgm(num);
				AudioUtil.LoadBgm(num);
			}
		}

		private void SetText(int shopId)
		{
			R_DesignStoreForm storeForm = RTDesignUtil.StoreForm;
			if (storeForm != null)
			{
				_hint.text = storeForm.GetRow(shopId).Text;
			}
		}

		private void SetResumeBgm(int bgm)
		{
			AudioChannel channel = BR.GAudioMgr.GetChannel(Game.Res.Audio.AudioType.Bgm, 0);
			string[] array = RTDesignUtil.BgmForm.GetRow(bgm).BgmName.Split(new string[1] { "." }, StringSplitOptions.None);
			string text = array[0];
			if (channel.PlayingCmd != null && channel.PlayingCmd.Clip.name != text)
			{
				AudioUtil.SetResumeBgm();
			}
		}

		private void ResumeBgm()
		{
			R_DesignStoreForm storeForm = RTDesignUtil.StoreForm;
			int num = 0;
			if (storeForm != null)
			{
				num = storeForm.GetRow(_shopId).Bgm;
			}
			if (num != 0)
			{
				AudioUtil.ResumeBgm();
			}
		}
	}
}

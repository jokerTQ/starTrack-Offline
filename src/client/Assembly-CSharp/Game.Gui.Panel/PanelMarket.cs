using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Currency;
using Game.Gui.Component.Market;
using Game.Gui.Component.Shop;
using Game.Player.Backpack;
using Game.Player.Market;
using Game.Player.Shop;
using Game.Res.Audio;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelMarket : PanelBase
	{
		[SerializeField]
		private UILabel _marketTitle;

		[SerializeField]
		private UIButton _btnShop;

		[SerializeField]
		private UIButton _btnSell;

		[SerializeField]
		private UIButton _btnSellSepith;

		[SerializeField]
		private UISellSepithList _uiSellSepithList;

		[SerializeField]
		private UILabel _hint;

		[SerializeField]
		private UIMarketList uiMarketPanel;

		[SerializeField]
		private UICurrencyCost uiCurrencyCost;

		private readonly int tweenPlayEnter = 1;

		private readonly int tweenPlayExit = 99;

		private readonly int tweenPlayEnterShop = 11;

		private readonly int tweenPlayExitShop = 19;

		private readonly int tweenPlayExitSellSepith = 29;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private EventDispatcher<PanelShopEvent> _event;

		private int marketID;

		private PanelMarketStep _step;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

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

		protected override void OnPanelAwake()
		{
			InitUiTweens();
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
				EventDelegate.Add(_btnSellSepith.onClick, SellSepith);
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(Back, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
		}

		protected override void OnPanelDisable()
		{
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
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
			EventDelegate.Add(_uiTweens[tweenPlayExit].onFinished, BackOnFinished, oneShot: false);
		}

		private void BackOnFinished()
		{
			ResumeBgm();
			BR.GCorePanelMgr.ClosePanel("panel_market");
		}

		public void SetMarketID(int id)
		{
			marketID = id;
			switch ((MarketType)marketID)
			{
			case MarketType.Guild:
				_marketTitle.text = CommonUtil.GetText(2001902);
				uiCurrencyCost.SetStoreType(StoreType.GuildPoints);
				break;
			case MarketType.Colosseum:
			case MarketType.BanColosseum:
				_marketTitle.text = CommonUtil.GetText(2001901);
				uiCurrencyCost.SetStoreType(StoreType.ColosseumPoints);
				break;
			default:
				_marketTitle.text = CommonUtil.GetText(2001900);
				uiCurrencyCost.SetStoreType(StoreType.Currency);
				break;
			}
			SetBgm();
		}

		private void Back()
		{
			switch (_step)
			{
			case PanelMarketStep.Init:
				ClosePanel();
				break;
			case PanelMarketStep.Shop:
				CloseShop();
				break;
			case PanelMarketStep.SellSepith:
				CloseSellSepith();
				break;
			case PanelMarketStep.CombineQuartz:
				break;
			}
		}

		private void ClosePanel()
		{
			ResumeBgm();
			BR.GCorePanelMgr.ClosePanel("panel_market");
		}

		private void GoInit()
		{
			_step = PanelMarketStep.Init;
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
		}

		private void GoShop()
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				_step = PanelMarketStep.Shop;
				uiMarketPanel.MarketID = (uint)marketID;
				BR.GPanelMgr.PushReturnEvent(CloseShop, this);
				SingletonBase<PlayerMarket>.Instance.OnOpenUI();
				if (_uiTweens.ContainsKey(tweenPlayEnterShop))
				{
					_uiTweens[tweenPlayEnterShop].Play(forward: true);
				}
			}
		}

		private void CloseShop()
		{
			_step = PanelMarketStep.Init;
			if (_uiTweens.ContainsKey(tweenPlayExitShop))
			{
				_uiTweens[tweenPlayExitShop].Play(forward: true);
			}
		}

		private void GoStorage()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_storage", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void SellSepith()
		{
			GoSellSepith();
		}

		private void GoSellSepith()
		{
			_step = PanelMarketStep.SellSepith;
			BR.GPanelMgr.PushReturnEvent(CloseSellSepith, this);
			OpenSellSepith();
		}

		private void CloseSellSepith()
		{
			_step = PanelMarketStep.Init;
			if (_uiTweens.ContainsKey(tweenPlayExitSellSepith))
			{
				_uiTweens[tweenPlayExitSellSepith].Play(forward: true);
			}
		}

		private void OpenSellSepith()
		{
			_uiSellSepithList.OpenSellSepithList(13);
		}

		private void SetText()
		{
			_hint.text = RTDesignUtil.StoreForm.GetRow(marketID).Text;
		}

		private void SetBgm()
		{
			int bgm = RTDesignUtil.StoreForm.GetRow(marketID).Bgm;
			if (bgm != 0)
			{
				SetResumeBgm(bgm);
				AudioUtil.LoadBgm(bgm);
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
			if (RTDesignUtil.StoreForm.GetRow(marketID).Bgm != 0)
			{
				AudioUtil.ResumeBgm();
			}
		}
	}
}

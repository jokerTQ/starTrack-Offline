using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Panel.Mall;
using Game.Mall;
using Game.Player.Mall;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelMall : PanelBase
	{
		[SerializeField]
		[Header("Mall UI")]
		private UIMallList _uiMallList;

		[Header("Page Button")]
		[SerializeField]
		private UIButton _pageBcBtn;

		[SerializeField]
		private UIButton _PageMiraBtn;

		[SerializeField]
		private UIButton _pageDailyBtn;

		[SerializeField]
		private UIButton _pageCardBtn;

		[Header("Page Toggle")]
		[SerializeField]
		private UIToggle[] _pageToggles;

		[SerializeField]
		private UIGrid _pagTabGrid;

		[Header("Page Object")]
		[SerializeField]
		private GameObject _noDataTip;

		[SerializeField]
		private GameObject _content;

		[SerializeField]
		private UIPlayTween _flipTween;

		[SerializeField]
		private UIPlaySound _flipSound;

		[SerializeField]
		[Header("Law")]
		private UIButton _lawOpenBtn;

		[SerializeField]
		private UIButton _lawCloseBtn;

		[SerializeField]
		private UITweener _lawTween;

		private MallPageType _pageType;

		private object[] _customParameters;

		private List<GoodsData> _goodsDataList;

		private EventDispatcher<PanelMallEvent> _event;

		private static string _mstrOnCloseLaunch;

		public MallPageType PageType
		{
			get
			{
				return _pageType;
			}
			set
			{
				if (value != _pageType)
				{
					SingletonBase<PlayerMall>.Instance.RequestSync();
					_flipTween.Play(forward: true);
					_flipSound.Play();
				}
				_pageType = value;
				UpdateMallist();
				UpdateTab();
			}
		}

		public List<GoodsData> GoodsDataList
		{
			get
			{
				return _goodsDataList;
			}
			set
			{
				if (_goodsDataList == null)
				{
					_goodsDataList = new List<GoodsData>();
				}
				_goodsDataList = value;
			}
		}

		public EventDispatcher<PanelMallEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelMallEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
			SingletonBase<PlayerMall>.Instance.Event.AddNotExistListener(1, OnMallSync);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			OnActSetCommonObj();
			_customParameters = customParameters;
			EventDelegate.Add(_pageBcBtn.onClick, OnBcClick);
			EventDelegate.Add(_PageMiraBtn.onClick, OnMiraClick);
			EventDelegate.Add(_pageDailyBtn.onClick, OnDailyClick);
			EventDelegate.Add(_pageCardBtn.onClick, OnCardClick);
			if (BR.Edition == E_Edition.JAPAN)
			{
				_lawTween.PlayReverse();
				_lawOpenBtn.gameObject.SetGoActive(bActive: true);
				EventDelegate.Add(_lawOpenBtn.onClick, OnLawOpen);
				EventDelegate.Add(_lawCloseBtn.onClick, OnLawClose);
			}
			else
			{
				_lawTween.gameObject.SetGoActive(bActive: false);
				_lawOpenBtn.gameObject.SetGoActive(bActive: false);
			}
			ReFreshTab();
			if (_customParameters == null || _customParameters.Length == 0)
			{
				PageType = MallPageType.BC;
			}
			else if (_customParameters[0] is MallPageType)
			{
				MallPageType pageType = (MallPageType)(int)_customParameters[0];
				PageType = pageType;
			}
			else
			{
				if (!(_customParameters[0] is int))
				{
					return;
				}
				int num = (int)_customParameters[0];
				if (num == 0 && _customParameters[1] != null)
				{
					try
					{
						MallPageType mallPageType = (MallPageType)(int)_customParameters[1];
						if (mallPageType != MallPageType.NONE)
						{
							PageType = mallPageType;
						}
						return;
					}
					catch (Exception ex)
					{
						Debug.LogError("Trigger OpenMallPage Error." + ex.Message);
						return;
					}
				}
				MallPageType goodsageType = SingletonBase<PlayerMall>.Instance.MallData.GetGoodsageType(num);
				if (goodsageType != MallPageType.NONE)
				{
					PageType = goodsageType;
					_uiMallList.SetScrollValue(SingletonBase<PlayerMall>.Instance.MallData.GetGoodsScrollValue(num));
				}
			}
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			for (int i = 0; i < _pageToggles.Length; i++)
			{
				_pageToggles[i].Set(state: false);
			}
			if (!GameRuntime.IsShuttingDown)
			{
				EventDelegate.Remove(_pageBcBtn.onClick, OnBcClick);
				EventDelegate.Remove(_PageMiraBtn.onClick, OnMiraClick);
				EventDelegate.Remove(_pageDailyBtn.onClick, OnDailyClick);
				EventDelegate.Remove(_pageCardBtn.onClick, OnCardClick);
				if (BR.Edition == E_Edition.JAPAN)
				{
					EventDelegate.Remove(_lawOpenBtn.onClick, OnLawOpen);
					EventDelegate.Remove(_lawCloseBtn.onClick, OnLawClose);
				}
			}
		}

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerMall>.Instance.Event.RemoveExistListener(1, OnMallSync);
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_goodsDataList = null;
			_customParameters = null;
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_mall");
			DoLaunchReturn();
		}

		public void OnActSetCommonObj()
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
		}

		private void OnBcClick()
		{
			PageType = MallPageType.BC;
		}

		private void OnMiraClick()
		{
			PageType = MallPageType.MIRA;
		}

		private void OnDailyClick()
		{
			PageType = MallPageType.DAILY;
		}

		private void OnCardClick()
		{
			PageType = MallPageType.OTHER;
		}

		private void OnLawOpen()
		{
			_lawTween.PlayForward();
		}

		private void OnLawClose()
		{
			_lawTween.PlayReverse();
		}

		public void ReFreshTab()
		{
			for (int i = 0; i < _pageToggles.Length; i++)
			{
				_pageToggles[i].gameObject.SetGoActive(SingletonBase<PlayerMall>.Instance.MallData.GetPageData(i) != null && SingletonBase<PlayerMall>.Instance.MallData.GetPageData(i).Count > 0);
			}
			_pagTabGrid.Reposition();
		}

		public void UpdateTab()
		{
			_pageToggles[(int)_pageType].Set(state: true);
		}

		public void UpdateMallist()
		{
			_goodsDataList = SingletonBase<PlayerMall>.Instance.MallData.GetPageData((int)_pageType);
			if (_goodsDataList == null || _goodsDataList.Count == 0)
			{
				_uiMallList.Reposition();
				_content.SetGoActive(bActive: false);
				_noDataTip.SetGoActive(bActive: true);
			}
			else
			{
				_uiMallList.ShowData((_goodsDataList != null) ? _goodsDataList.Count : 0, 6);
				_uiMallList.Reposition();
				_noDataTip.SetGoActive(bActive: false);
				_content.SetGoActive(bActive: true);
			}
		}

		private void OnMallSync(MallEvent evt)
		{
			_goodsDataList = SingletonBase<PlayerMall>.Instance.MallData.GetPageData((int)_pageType);
			_uiMallList.ReflashList();
		}

		public static void SetAfterCloseLaunch(string strPanelName)
		{
			if (!string.IsNullOrEmpty(_mstrOnCloseLaunch) && !_mstrOnCloseLaunch.Equals(strPanelName, StringComparison.Ordinal) && BR.GDeveLog)
			{
				Debug.Log("panel_charexchange 重複設定不同的返回介面");
			}
			_mstrOnCloseLaunch = strPanelName;
		}

		private static void DoLaunchReturn()
		{
			if (!string.IsNullOrEmpty(_mstrOnCloseLaunch))
			{
				string mstrOnCloseLaunch = _mstrOnCloseLaunch;
				_mstrOnCloseLaunch = null;
				switch (mstrOnCloseLaunch)
				{
				case "panel_gacha":
					PanelUtil.LaunchPanel(mstrOnCloseLaunch, PanelAnchor.Center, OnBackGachaPanelDo, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
					break;
				default:
					PanelUtil.LaunchPanel(mstrOnCloseLaunch, PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
					break;
				}
			}
		}

		private static void OnBackGachaPanelDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>();
			if (!panel.GetLockButton)
			{
				panel.StartPanel();
			}
		}
	}
}

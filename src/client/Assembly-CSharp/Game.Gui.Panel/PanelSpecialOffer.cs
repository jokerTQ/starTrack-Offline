using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel.Mall;
using Game.Mall;
using Game.Player.Mall;
using Game.Utility;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelSpecialOffer : PanelBase
	{
		private const string c_btn_selected_name = "_Selected";

		private readonly MallPageType[] _pages = new MallPageType[7]
		{
			MallPageType.LIMIT,
			MallPageType.PERIOD,
			MallPageType.BEST,
			MallPageType.LEVELUP,
			MallPageType.NOVICE,
			MallPageType.GACHA,
			MallPageType.CARD
		};

		[SerializeField]
		[Header("===活動頁面===")]
		private GameObject[] _eventPages;

		[Header("===側邊按鈕===")]
		[SerializeField]
		private UIButton[] _eventButtons;

		[SerializeField]
		private UIGrid _eventBtnGrid;

		[SerializeField]
		[Header("==商品內容說明==")]
		private UITweener _contentTween;

		[SerializeField]
		private UILabel _goodsContent;

		[SerializeField]
		private UIButton _buyBtn;

		[Header("===限時優惠禮包上下個商品按鈕===")]
		[SerializeField]
		private UIButton _nextGoodsButton;

		[SerializeField]
		private UIButton _lastGoodsButton;

		private MallPageType _pageType;

		private object[] _customParameters;

		private GoodsData _goodsData;

		private UIMallItem[][] _itemTables;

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
					_pageType = value;
					if (SingletonBase<PlayerMall>.Instance.RequestSync())
					{
						BR.GPanelMgr.RegPureNeedShow("SpecialOffer");
					}
					else
					{
						UpdatePage();
					}
				}
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			if (_eventButtons.Length != _pages.Length)
			{
				Debug.LogWarning($"Button count({_eventButtons.Length}) is not match page count({_pages.Length})");
			}
			if (_eventPages.Length != _pages.Length)
			{
				Debug.LogWarning($"Event page count({_eventPages.Length}) is not match page count({_pages.Length})");
			}
			_itemTables = new UIMallItem[_eventPages.Length][];
			for (int i = 0; i < _eventPages.Length; i++)
			{
				_itemTables[i] = _eventPages[i].GetComponentsInChildren<UIMallItem>(includeInactive: true);
				for (int j = 0; j < _itemTables[i].Length; j++)
				{
					_itemTables[i][j].SetDataInfoFunc(ShowContent);
					_itemTables[i][j].SetCountDownEndFunc(OnItemCountDownEnd);
				}
			}
			for (int k = 0; k < _eventButtons.Length; k++)
			{
				EventDelegate.Add(_eventButtons[k].onClick, OnEventBtnClick);
			}
			EventDelegate.Add(_buyBtn.onClick, OnBuyClick);
			EventDelegate.Add(_nextGoodsButton.onClick, OnNextGoodsButtonClick);
			EventDelegate.Add(_lastGoodsButton.onClick, OnLastGoodsButtonClick);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			SingletonBase<PlayerMall>.Instance.Event.AddNotExistListener(1, OnMallSync);
			_customParameters = customParameters;
			_pageType = _pages[0];
			HideAllPages();
			SingletonBase<PlayerMall>.Instance.RequestSync();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			SingletonBase<PlayerMall>.Instance.Event.RemoveExistListener(1, OnMallSync);
			_goodsData = null;
		}

		protected override void OnPanelDestroy()
		{
		}

		private void OnEventBtnClick()
		{
			for (int i = 0; i < _eventButtons.Length; i++)
			{
				if (_eventButtons[i] == UIButton.current)
				{
					if (i < _pages.Length)
					{
						PageType = _pages[i];
					}
					break;
				}
			}
		}

		public void OnBuyClick()
		{
			if (_goodsData.CurrencyType == 0 && BR.Edition == E_Edition.JAPAN)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_age_warning", PanelAnchor.Center, CheckAndBuy, PanelControlOption.ActivePanel);
			}
			else
			{
				RunPay();
			}
		}

		public void OnNextGoodsButtonClick()
		{
			List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData((int)_pageType);
			for (int i = 0; i < pageData.Count; i++)
			{
				if (pageData[i] == _itemTables[0][0]._goodsData)
				{
					if (i + 1 < pageData.Count)
					{
						_itemTables[0][0].SetItem(pageData[i + 1]);
						CheckCanShowArrow();
					}
					break;
				}
			}
		}

		public void OnLastGoodsButtonClick()
		{
			List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData((int)_pageType);
			for (int i = 0; i < pageData.Count; i++)
			{
				if (pageData[i] == _itemTables[0][0]._goodsData)
				{
					if (i - 1 >= 0)
					{
						_itemTables[0][0].SetItem(pageData[i - 1]);
						CheckCanShowArrow();
					}
					break;
				}
			}
		}

		private void OnMallSync(MallEvent evt)
		{
			MallPageType mallPageType = _pageType;
			if (_customParameters != null && _customParameters.Length > 0)
			{
				MallPageType mallPageType2 = (MallPageType)(int)_customParameters[0];
				if (Array.IndexOf(_pages, mallPageType2) != -1)
				{
					mallPageType = mallPageType2;
				}
				_customParameters = null;
			}
			for (int i = 0; i < _pages.Length; i++)
			{
				List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData((int)_pages[i]);
				if (i >= _eventButtons.Length)
				{
					continue;
				}
				bool bActive = false;
				if (pageData != null)
				{
					for (int j = 0; j < pageData.Count; j++)
					{
						if (pageData[j].TimesLimited == 0 || pageData[j].TimesLimited - pageData[j].BuyTimes > 0)
						{
							bActive = true;
							break;
						}
					}
				}
				_eventButtons[i].gameObject.SetGoActive(bActive);
			}
			_eventBtnGrid.Reposition();
			int k = Array.IndexOf(_pages, mallPageType);
			if (k < _eventButtons.Length && !_eventButtons[k].gameObject.activeSelf)
			{
				for (k = 0; k < _pages.Length; k++)
				{
					if (k < _eventButtons.Length && _eventButtons[k].gameObject.activeSelf)
					{
						mallPageType = _pages[k];
						break;
					}
				}
			}
			if (k < 0 || k >= _pages.Length)
			{
				HideAllPages();
			}
			else
			{
				_pageType = mallPageType;
				UpdatePage();
			}
			BR.GPanelMgr.UnRegPureNeedShow("SpecialOffer");
		}

		private void UpdatePage()
		{
			int index = Array.IndexOf(_pages, _pageType);
			List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData((int)_pageType);
			SetPageItems(index, pageData);
			ShowPage(index);
			CheckCanShowArrow();
		}

		private void ShowPage(int index)
		{
			for (int i = 0; i < _pages.Length; i++)
			{
				if (i < _eventPages.Length)
				{
					_eventPages[i].gameObject.SetGoActive(i == index);
				}
				if (i < _eventButtons.Length)
				{
					GameObject gameObject = GlobalFunc.FindObjChild(_eventButtons[i].gameObject, "_Selected");
					if ((bool)gameObject)
					{
						gameObject.SetGoActive(i == index);
					}
				}
			}
		}

		private void HideAllPages()
		{
			for (int i = 0; i < _pages.Length; i++)
			{
				if (i < _eventPages.Length)
				{
					_eventPages[i].gameObject.SetGoActive(bActive: false);
				}
				if (i < _eventButtons.Length)
				{
					_eventButtons[i].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void SetPageItems(int index, List<GoodsData> goodsList)
		{
			if (goodsList == null || index < 0 || index >= _itemTables.Length)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < _itemTables[index].Length; i++)
			{
				if (i < goodsList.Count)
				{
					_itemTables[index][i].gameObject.SetGoActive(bActive: true);
					if (PageType == MallPageType.LIMIT)
					{
						for (int j = 0; j < goodsList.Count; j++)
						{
							if (_itemTables[index][i]._goodsData != null && _itemTables[index][i]._goodsData.Id == goodsList[j].Id && (_itemTables[index][i]._goodsData.TimesLimited - _itemTables[index][i]._goodsData.BuyTimes > 0 || _itemTables[index][i]._goodsData.TimesLimited == 0))
							{
								_itemTables[index][i].SetItem(goodsList[j]);
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						_itemTables[index][i].SetItem(goodsList[i]);
					}
				}
				else
				{
					_itemTables[index][i].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void ShowContent(bool isEnable, GoodsData goodsData)
		{
			_goodsData = goodsData;
			_buyBtn.isEnabled = isEnable;
			_goodsContent.text = goodsData.Desc;
			_contentTween.Play(forward: true);
		}

		private void RunPay()
		{
			SingletonBase<PlayerMall>.Instance.RequestBuy(_goodsData.Id, _goodsData.BuyTimes, _goodsData.Price, _goodsData.CurrencyType);
		}

		private void CheckAndBuy(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelAgeWarning panel = BR.GCorePanelMgr.GetPanel<PanelAgeWarning>();
			if ((bool)panel)
			{
				panel.CheckAge(RunPay);
			}
		}

		private void CheckCanShowArrow()
		{
			if (_pageType != MallPageType.LIMIT)
			{
				return;
			}
			List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData((int)_pageType);
			for (int i = 0; i < pageData.Count; i++)
			{
				if (pageData[i] == _itemTables[0][0]._goodsData)
				{
					_nextGoodsButton.transform.localScale = ((i >= pageData.Count - 1) ? new Vector3(0f, 0f, 0f) : new Vector3(1f, 1f, 1f));
					_lastGoodsButton.transform.localScale = ((i <= 0) ? new Vector3(0f, 0f, 0f) : new Vector3(1f, 1f, 1f));
					_nextGoodsButton.gameObject.SetGoActive(_nextGoodsButton.transform.localScale != Vector3.zero);
					_lastGoodsButton.gameObject.SetGoActive(_lastGoodsButton.transform.localScale != Vector3.zero);
					break;
				}
			}
		}

		private void OnItemCountDownEnd(GoodsData goodsData)
		{
			SingletonBase<PlayerMall>.Instance.RequestSync();
		}

		private void ClosePanel()
		{
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_special_offer");
		}
	}
}

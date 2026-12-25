using Game.Common;
using Game.Common.DailyNotifySysMsg;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Mall;
using Game.Pandora;
using Game.Player.Currency;
using Game.Player.Trigger;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel.Pandora
{
	public class PanelPandora : PanelBase
	{
		[Header("Pandora UI")]
		public UIPandoraList uiPandoraList;

		[SerializeField]
		[Header("Prompt")]
		private UITexture _promptTexture;

		[SerializeField]
		private UIButton _promptBtn;

		[SerializeField]
		private UITweener _promptTween;

		[Header("Page Button")]
		[SerializeField]
		private UIButton _bulletinBtn;

		[SerializeField]
		private UIButton _actionBtn;

		[SerializeField]
		private UIButton _dayRechargeBtn;

		[SerializeField]
		private UIButton _accRechargeBtn;

		[SerializeField]
		[Header("Page Notifier")]
		private GameObject[] _notifiers;

		[SerializeField]
		[Header("Page Object")]
		private GameObject _pandoraErrorTip;

		[SerializeField]
		private GameObject _pandoraPage;

		[SerializeField]
		[Header("Bulletin")]
		private GameObject _bulletin;

		[SerializeField]
		private UILabel _bulletinTitle;

		[SerializeField]
		private UILabel _bulletinContent;

		[SerializeField]
		private UIScrollView _bulletinScrollView;

		[Header("Banner")]
		[SerializeField]
		private GameObject _banner;

		[SerializeField]
		private UITexture _bannerTexture;

		[SerializeField]
		private UIGrid _bannerGrid;

		[SerializeField]
		private UIButton _bannerBtn;

		[SerializeField]
		private UILabel _bannerBtnLabel;

		[SerializeField]
		private GameObject _priceTip;

		[SerializeField]
		private UILabel _priceLabel;

		private PageType _pageType;

		private int _selectIndex;

		private object[] _customParameters;

		private PandoraManager PandoraMgr => SingletonBase<PandoraManager>.FInstanced;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		public PageType PageType
		{
			get
			{
				return _pageType;
			}
			set
			{
				_pageType = value;
				_selectIndex = 0;
				UpdatePandoraList();
				InitSelect();
			}
		}

		public int SelectIndex
		{
			get
			{
				return _selectIndex;
			}
			set
			{
				_selectIndex = value;
				OpenPage();
				Timing.RunCoroutine(PandoraMgr.UpdateNotifierData());
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			SingletonBase<PlayerCurrency>.Instance.SendSyncServerTimeCmd();
			PandoraMgr.GetPandoraData();
			PandoraMgr.LoadPandoraLocalData();
			_customParameters = customParameters;
			EventDelegate.Add(_promptBtn.onClick, OnPromptClick);
			EventDelegate.Add(_actionBtn.onClick, OnDailyActionClick);
			EventDelegate.Add(_bulletinBtn.onClick, OnBulletinClick);
			EventDelegate.Add(_dayRechargeBtn.onClick, OnDailyRechargeClick);
			EventDelegate.Add(_accRechargeBtn.onClick, OnAccumRechargeClick);
			EventDelegate.Add(_bannerBtn.onClick, OnBannerBtnClick);
			if (_customParameters == null || _customParameters.Length == 0)
			{
				PageType = PageType.BULLETIN;
				return;
			}
			int num = (int)_customParameters[0];
			if (num > 0 && num < _notifiers.Length)
			{
				PageType = (PageType)num;
				return;
			}
			Debug.LogError("分頁碼錯誤!，請檢查Tirgger表中的a_panel_param1參數，範圍 0~3");
			PageType = PageType.BULLETIN;
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			EventDelegate.Remove(_promptBtn.onClick, OnPromptClick);
			EventDelegate.Remove(_actionBtn.onClick, OnDailyActionClick);
			EventDelegate.Remove(_bulletinBtn.onClick, OnBulletinClick);
			EventDelegate.Remove(_dayRechargeBtn.onClick, OnDailyRechargeClick);
			EventDelegate.Remove(_accRechargeBtn.onClick, OnAccumRechargeClick);
			EventDelegate.Remove(_bannerBtn.onClick, OnBannerBtnClick);
		}

		protected override void OnPanelDestroy()
		{
		}

		public void InitPanel()
		{
			ShowPrompt();
		}

		public void InitSelect()
		{
			SelectIndex = 0;
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_pandora");
		}

		private void ShowPrompt()
		{
			if (PandoraMgr.ActionList != null && PandoraMgr.ActionList.Count > 0 && !DailyNotifySysMsg.IsIgnoreDailyNotifySysMsg("PANDORA_READING_RRCORD"))
			{
				Timing.RunCoroutine(PandoraMgr.DownloadPic(PandoraMgr.ActionList[0].pic, PandoraMgr.ActionList[0].picVersion, ShowPromptCallBack));
			}
		}

		private void ShowPromptCallBack(Texture2D tex)
		{
			_promptTexture.mainTexture = tex;
			_promptTween.Play(forward: true);
			DailyNotifySysMsg.SetLastTime("PANDORA_READING_RRCORD");
		}

		public void OpenPage()
		{
			switch (_pageType)
			{
			case PageType.ACTION:
				OpenActionBanner();
				break;
			case PageType.BULLETIN:
				OpenBulletin();
				break;
			case PageType.DAYRECHARGE:
				OpenGiftBanner();
				break;
			case PageType.ACCRECHARGE:
				OpenIncentiveBanner();
				break;
			}
		}

		private void OpenActionBanner()
		{
			if (PandoraMgr.ActionList != null && PandoraMgr.ActionList.Count > 0)
			{
				_pandoraErrorTip.SetGoActive(bActive: false);
				_pandoraPage.SetGoActive(bActive: true);
				PandoraActionData pandoraActionData = PandoraMgr.ActionList[_selectIndex];
				_bulletin.SetGoActive(bActive: false);
				_bannerTexture.mainTexture = null;
				Timing.RunCoroutine(PandoraMgr.DownloadPic(pandoraActionData.pic, pandoraActionData.picVersion, BannerDownloadCallBack));
				_bannerBtnLabel.text = PandoraMgr.ActionList[_selectIndex].linkText;
				if (pandoraActionData.link != 0)
				{
					_bannerBtn.gameObject.SetGoActive(bActive: true);
					_bannerBtn.isEnabled = true;
				}
				else
				{
					_bannerBtn.gameObject.SetGoActive(bActive: false);
				}
				_priceTip.SetGoActive(bActive: false);
				_bannerGrid.Reposition();
				_banner.SetGoActive(bActive: true);
				PandoraMgr.Notifiers.actionDic[pandoraActionData.title] = false;
			}
			else
			{
				_pandoraErrorTip.SetGoActive(bActive: true);
				_pandoraPage.SetGoActive(bActive: false);
			}
		}

		private void OpenBulletin()
		{
			if (PandoraMgr.BoardList != null && PandoraMgr.BoardList.Count > 0)
			{
				_bulletinContent.gameObject.SetActive(value: false);
				_pandoraErrorTip.SetGoActive(bActive: false);
				_pandoraPage.SetGoActive(bActive: true);
				PandoraBoardData pandoraBoardData = PandoraMgr.BoardList[_selectIndex];
				_banner.SetGoActive(bActive: false);
				_bulletinTitle.text = pandoraBoardData.title;
				_bulletinContent.text = pandoraBoardData.content;
				_bulletin.SetGoActive(bActive: true);
				PandoraMgr.Notifiers.boardDic[pandoraBoardData.title] = false;
				_bulletinContent.gameObject.SetActive(value: true);
				_bulletinScrollView.ResetPosition();
			}
			else
			{
				_pandoraErrorTip.SetGoActive(bActive: true);
				_pandoraPage.SetGoActive(bActive: false);
			}
		}

		private void OpenGiftBanner()
		{
			if (PandoraMgr.GiftPackageList != null && PandoraMgr.GiftPackageList.Count > 0)
			{
				_pandoraErrorTip.SetGoActive(bActive: false);
				_pandoraPage.SetGoActive(bActive: true);
				GoodsData goodsData = PandoraMgr.GiftPackageList[_selectIndex];
				_bulletin.SetGoActive(bActive: false);
				_bannerBtn.gameObject.SetGoActive(bActive: false);
				_bannerTexture.mainTexture = null;
				Timing.RunCoroutine(PandoraMgr.DownloadPic(goodsData.Banner, goodsData.BannerVer, BannerDownloadCallBack));
				UpdateBought();
				_banner.SetGoActive(bActive: true);
			}
			else
			{
				_pandoraErrorTip.SetGoActive(bActive: true);
				_pandoraPage.SetGoActive(bActive: false);
			}
		}

		private void OpenIncentiveBanner()
		{
			if (PandoraMgr.IncentiveList != null && PandoraMgr.IncentiveList.Count > 0)
			{
				_pandoraErrorTip.SetGoActive(bActive: false);
				_pandoraPage.SetGoActive(bActive: true);
				PandoraIncentiveData pandoraIncentiveData = PandoraMgr.IncentiveList[_selectIndex];
				_bulletin.SetGoActive(bActive: false);
				_bannerBtn.gameObject.SetGoActive(bActive: true);
				_bannerTexture.mainTexture = null;
				Timing.RunCoroutine(PandoraMgr.DownloadPic(pandoraIncentiveData.pic, pandoraIncentiveData.picVersion, BannerDownloadCallBack));
				UpdateDifference();
				_banner.SetGoActive(bActive: true);
			}
			else
			{
				_pandoraErrorTip.SetGoActive(bActive: true);
				_pandoraPage.SetGoActive(bActive: false);
			}
		}

		public void UpdateNotifierUI()
		{
			for (int i = 0; i < _notifiers.Length; i++)
			{
				_notifiers[i].SetGoActive(PandoraMgr.PageNotifiers[i]);
			}
			uiPandoraList.ReflashList();
		}

		public void UpdatePandoraList()
		{
			switch (_pageType)
			{
			case PageType.ACTION:
				uiPandoraList.ShowData((PandoraMgr.ActionList != null) ? PandoraMgr.ActionList.Count : 0, 7);
				break;
			case PageType.BULLETIN:
				uiPandoraList.ShowData((PandoraMgr.BoardList != null) ? PandoraMgr.BoardList.Count : 0, 7);
				break;
			case PageType.DAYRECHARGE:
				uiPandoraList.ShowData((PandoraMgr.GiftPackageList != null) ? PandoraMgr.GiftPackageList.Count : 0, 7);
				break;
			case PageType.ACCRECHARGE:
				uiPandoraList.ShowData((PandoraMgr.IncentiveList != null) ? PandoraMgr.IncentiveList.Count : 0, 7);
				break;
			}
		}

		public void UpdateBought()
		{
			if (PandoraMgr.GiftPackageList[SelectIndex].BuyTimes > 0)
			{
				_bannerBtn.isEnabled = false;
				_bannerBtnLabel.text = CommonUtil.GetText(200006019);
			}
			else
			{
				_bannerBtn.isEnabled = true;
				_bannerBtnLabel.text = CommonUtil.GetText(200006018);
			}
			_priceTip.SetGoActive(bActive: false);
			_bannerGrid.Reposition();
		}

		public void UpdateDifference(bool updateBtn = true)
		{
			if (PandoraMgr.IncentiveList == null || PandoraMgr.IncentiveList.Count <= 0)
			{
				return;
			}
			PandoraIncentiveData pandoraIncentiveData = PandoraMgr.IncentiveList[_selectIndex];
			string key = pandoraIncentiveData.group.ToString();
			int num = pandoraIncentiveData.purchase;
			if (PandoraMgr.GetIncentiveRecord != null && PandoraMgr.GetIncentiveRecord.ContainsKey(key))
			{
				num = pandoraIncentiveData.purchase - PandoraMgr.GetIncentiveRecord[key];
			}
			if (num > 0)
			{
				_priceLabel.text = num.ToString();
				_priceTip.SetGoActive(pandoraIncentiveData.purchase != 1);
				_bannerBtn.isEnabled = true;
				_bannerBtnLabel.text = CommonUtil.GetText(200006020);
			}
			else
			{
				_priceTip.SetGoActive(bActive: false);
				if (updateBtn)
				{
					if (PandoraMgr.IncentiveMailsData.ContainsKey(_selectIndex))
					{
						_bannerBtn.isEnabled = true;
						_bannerBtnLabel.text = CommonUtil.GetText(200006022);
					}
					else
					{
						_bannerBtn.isEnabled = false;
						_bannerBtnLabel.text = CommonUtil.GetText(200006023);
					}
				}
				else
				{
					_bannerBtn.isEnabled = false;
					_bannerBtnLabel.text = CommonUtil.GetText(200006020);
				}
			}
			_bannerGrid.Reposition();
		}

		private void BannerDownloadCallBack(Texture2D tex)
		{
			_bannerTexture.mainTexture = tex;
		}

		private void OnPromptClick()
		{
			_promptTween.Play(forward: false);
		}

		private void OnDailyActionClick()
		{
			SingletonBase<PlayerCurrency>.Instance.SendSyncServerTimeCmd();
			PageType = PageType.ACTION;
		}

		private void OnBulletinClick()
		{
			SingletonBase<PlayerCurrency>.Instance.SendSyncServerTimeCmd();
			PageType = PageType.BULLETIN;
		}

		private void OnDailyRechargeClick()
		{
			SingletonBase<PlayerCurrency>.Instance.SendSyncServerTimeCmd();
			PageType = PageType.DAYRECHARGE;
		}

		private void OnAccumRechargeClick()
		{
			SingletonBase<PlayerCurrency>.Instance.SendSyncServerTimeCmd();
			PageType = PageType.ACCRECHARGE;
		}

		private void OnBannerBtnClick()
		{
			if (_pageType == PageType.ACTION)
			{
				int link = PandoraMgr.ActionList[_selectIndex].link;
				if (link != 0 && TriggerUtil.IsTriggerable(link))
				{
					switch (link)
					{
					case 100000008:
						CommonUtil.LaunchMall();
						break;
					case 100000013:
						CommonUtil.LaunchMall(MallPageType.DAILY);
						break;
					default:
						SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(link);
						break;
					}
				}
				ClosePanel();
				BR.GPanelMgr.RemoveReturnEvent(ClosePanel);
			}
			else if (_pageType == PageType.DAYRECHARGE)
			{
				CommonUtil.LaunchMall();
				SingletonBase<PlayerCurrency>.Instance.SendSyncIncentiveRecordCmd();
			}
			else if (_pageType == PageType.ACCRECHARGE)
			{
				if (PandoraMgr.IncentiveMailsData.ContainsKey(_selectIndex))
				{
					CommonUtil.ReadTargetMails(PandoraMgr.IncentiveMailsData[_selectIndex]);
				}
				else
				{
					CommonUtil.LaunchMall(MallPageType.BC, bIsDupOpen: true);
				}
			}
		}
	}
}

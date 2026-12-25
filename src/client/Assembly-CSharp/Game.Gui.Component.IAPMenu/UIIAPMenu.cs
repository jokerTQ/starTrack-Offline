using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Currency;
using Game.Player.Energy;
using Game.Player.LoginBonus;
using Game.Player.Mail;
using Game.Res.Atlas;
using Game.Utility;
using UnityEngine;

namespace Game.Gui.Component.IAPMenu
{
	public class UIIAPMenu : MonoBehaviour
	{
		private const int MONTHLY_CARD_MAIL_ID = 5001;

		private const int SEASONALLY_CARD_MAIL_ID = 5002;

		private const int LIFELONG_CARD_MAIL_ID = 5003;

		[SerializeField]
		private PanelIAPMenu _panelIAPMenu;

		[SerializeField]
		private UIButton _btnBuyBC;

		[SerializeField]
		private UIButton _btnBuyAp;

		[SerializeField]
		private UIButton _btnBuyMira;

		[SerializeField]
		private UIButton _btnMonthlyCard;

		[SerializeField]
		private UIButton _btnSeasonallyCard;

		[SerializeField]
		private UIButton _btnlifelongCard;

		[SerializeField]
		private UIButton _btnGoGacha;

		[SerializeField]
		private UILabel _monthlyBtnLabel;

		[SerializeField]
		private UILabel _seasonallyBtnLabel;

		[SerializeField]
		private UILabel _lifelongBtnLabel;

		[SerializeField]
		private UILabel _bc;

		[SerializeField]
		private UILabel _ap;

		[SerializeField]
		private UILabel _mira;

		[SerializeField]
		private UILabel _monExpTitle;

		[SerializeField]
		private UILabel _seaExpTitle;

		[SerializeField]
		private UILabel _monthlyExpiration;

		[SerializeField]
		private UILabel _seasonallyExpiration;

		[SerializeField]
		private List<UISprite> _gachaBannerList;

		[SerializeField]
		private UIScrollView _boxScrollView;

		[SerializeField]
		private UIScrollView _miscScrollView;

		[SerializeField]
		private UIGrid _boxGrid;

		[SerializeField]
		private UIGrid _miscGrid;

		[SerializeField]
		private UISprite _gachaBanner;

		private readonly int BUY_MSG_ID = 2000401;

		private string BUY;

		private string RECEIVE;

		private List<Mail> _monthlyCardMail;

		private List<Mail> _seasonallyCardMail;

		private List<Mail> _lifelongCardMail;

		private void Awake()
		{
			BUY = CommonUtil.GetText(2001815);
			RECEIVE = CommonUtil.GetText(2001816);
		}

		private void Start()
		{
			EventDelegate.Add(_btnBuyBC.onClick, BuyBC);
			EventDelegate.Add(_btnBuyAp.onClick, BuyAp);
			EventDelegate.Add(_btnBuyMira.onClick, BuyMira);
			EventDelegate.Add(_btnMonthlyCard.onClick, MonthlyCard);
			EventDelegate.Add(_btnSeasonallyCard.onClick, SeasonallyCard);
			EventDelegate.Add(_btnlifelongCard.onClick, LifelongCard);
			EventDelegate.Add(_btnGoGacha.onClick, GoGacha);
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerGacha"))
			{
				_btnGoGacha.isEnabled = false;
			}
		}

		private void OnEnable()
		{
			SingletonBase<PlayerMail>.Instance.SendMailListReq();
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnCurrencyChange);
			SingletonBase<PlayerEnergy>.Instance.Event.AddNotExistListener(2, EnergyUpdated);
			SingletonBase<PlayerMail>.Instance.Event.AddNotExistListener(1, OnReceiveMailList);
			SingletonBase<PlayerLoginBonus>.Instance.Event.AddNotExistListener(1, OnVipGeneralChange);
			Reset();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnCurrencyChange);
				SingletonBase<PlayerEnergy>.Instance.Event.RemoveExistListener(2, EnergyUpdated);
				SingletonBase<PlayerMail>.Instance.Event.RemoveExistListener(1, OnReceiveMailList);
				SingletonBase<PlayerLoginBonus>.Instance.Event.RemoveExistListener(1, OnVipGeneralChange);
			}
		}

		public void InitGachaBanner()
		{
			for (int i = 0; i < _gachaBannerList.Count; i++)
			{
				_gachaBannerList[i].gameObject.SetGoActive(bActive: false);
			}
		}

		public void SetGachaBanner(List<R_DesignGachaBoxRow> gachaRows)
		{
			if (_gachaBannerList == null)
			{
				return;
			}
			for (int i = 0; i < gachaRows.Count; i++)
			{
				if (i < _gachaBannerList.Count)
				{
					AtlasUtil.LoadAtlas(gachaRows[i].BoxCover, _gachaBannerList[i]);
					_gachaBannerList[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					UISprite uISprite = (UISprite)UnityEngine.Object.Instantiate(_gachaBanner);
					uISprite.transform.SetParent(_boxGrid.transform);
					uISprite.transform.localScale = Vector3.one;
					uISprite.transform.localPosition = Vector3.zero;
					AtlasUtil.LoadAtlas(gachaRows[i].BoxCover, uISprite.GetComponent<UISprite>());
					uISprite.gameObject.SetGoActive(bActive: true);
					_gachaBannerList.Add(uISprite.GetComponentInChildren<UISprite>());
				}
				_gachaBannerList[i].gameObject.name = i.ToString();
			}
			_boxGrid.Reposition();
			_boxScrollView.ResetPosition();
		}

		private void Reset()
		{
			RefreshMisc();
			ShowBC();
			ShowAP();
			ShowMira();
		}

		private void RefreshMisc()
		{
			_btnMonthlyCard.gameObject.SetGoActive(RTDesignUtil.MallForm.HasRow(501));
			_btnSeasonallyCard.gameObject.SetGoActive(RTDesignUtil.MallForm.HasRow(502));
			_btnlifelongCard.gameObject.SetGoActive(RTDesignUtil.MallForm.HasRow(503));
			_miscGrid.Reposition();
			_miscScrollView.ResetPosition();
		}

		private void OnCurrencyChange(CurrencyEvent evt)
		{
			ShowBC();
			ShowMira();
		}

		private void EnergyUpdated(EnergyEvent evt)
		{
			ShowAP();
		}

		private void OnVipGeneralChange(LoginBonusEvent evt)
		{
			SingletonBase<PlayerMail>.Instance.SendMailListReq();
		}

		private void OnReceiveMailList(MailEvent evt)
		{
			ShowVip();
		}

		private void ShowBC()
		{
			_bc.text = SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash).ToString();
		}

		private void BuyBC()
		{
			CommonUtil.LaunchMall();
		}

		private void ShowAP()
		{
			_ap.text = GlobalFunc.MemSafeToString(_ap.text, SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action));
		}

		private void BuyAp()
		{
			CommonUtil.ShowApPanel();
		}

		private void ShowMira()
		{
			_mira.text = SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira).ToString();
		}

		private void BuyMira()
		{
			CommonUtil.LaunchMall(MallPageType.MIRA);
		}

		private void ShowVip()
		{
			_monthlyCardMail = CommonUtil.UnreadTargetMails(5001);
			_seasonallyCardMail = CommonUtil.UnreadTargetMails(5002);
			_lifelongCardMail = CommonUtil.UnreadTargetMails(5003);
			if (SingletonBase<PlayerLoginBonus>.Instance.Vip1Enable())
			{
				_monthlyBtnLabel.text = RECEIVE;
				int vip1Duetime = SingletonBase<PlayerLoginBonus>.Instance.Vip1Duetime;
				DateTime dateTime = new DateTime(1970, 1, 1).AddSeconds(Convert.ToInt32(vip1Duetime));
				_monthlyExpiration.text = dateTime.ToString();
				_monthlyExpiration.gameObject.SetGoActive(bActive: true);
				_monExpTitle.gameObject.SetGoActive(bActive: true);
				_btnMonthlyCard.isEnabled = _monthlyCardMail.Count > 0;
			}
			else
			{
				_monthlyBtnLabel.text = BUY;
				_btnMonthlyCard.isEnabled = true;
				_monExpTitle.gameObject.SetGoActive(bActive: false);
				_monthlyExpiration.gameObject.SetGoActive(bActive: false);
			}
			if (SingletonBase<PlayerLoginBonus>.Instance.Vip2Enable())
			{
				_seasonallyBtnLabel.text = RECEIVE;
				int vip2Duetime = SingletonBase<PlayerLoginBonus>.Instance.Vip2Duetime;
				DateTime dateTime2 = new DateTime(1970, 1, 1).AddSeconds(Convert.ToInt32(vip2Duetime));
				_seasonallyExpiration.text = dateTime2.ToString();
				_seasonallyExpiration.gameObject.SetGoActive(bActive: true);
				_seaExpTitle.gameObject.SetGoActive(bActive: true);
				_btnSeasonallyCard.isEnabled = _seasonallyCardMail.Count > 0;
			}
			else
			{
				_seasonallyBtnLabel.text = BUY;
				_btnSeasonallyCard.isEnabled = true;
				_seaExpTitle.gameObject.SetGoActive(bActive: false);
				_seasonallyExpiration.gameObject.SetGoActive(bActive: false);
			}
			if (SingletonBase<PlayerLoginBonus>.Instance.Vip3Enable())
			{
				_lifelongBtnLabel.text = RECEIVE;
				_btnlifelongCard.isEnabled = _lifelongCardMail.Count > 0;
			}
			else
			{
				_lifelongBtnLabel.text = BUY;
				_btnlifelongCard.isEnabled = true;
			}
		}

		private void MonthlyCard()
		{
			if (!SingletonBase<PlayerLoginBonus>.Instance.Vip1Enable())
			{
				CommonUtil.LaunchMall(MallPageType.CARD);
			}
			else if (_monthlyCardMail.Count > 0)
			{
				CommonUtil.ReadTargetMails(_monthlyCardMail);
			}
			else
			{
				Debug.LogError("已經領取過月卡每日獎勵");
			}
		}

		private void SeasonallyCard()
		{
			if (!SingletonBase<PlayerLoginBonus>.Instance.Vip2Enable())
			{
				CommonUtil.LaunchMall(MallPageType.CARD);
			}
			else if (_seasonallyCardMail.Count > 0)
			{
				CommonUtil.ReadTargetMails(_seasonallyCardMail);
			}
			else
			{
				Debug.LogError("已經領取過季卡每日獎勵");
			}
		}

		private void LifelongCard()
		{
			if (!SingletonBase<PlayerLoginBonus>.Instance.Vip3Enable())
			{
				CommonUtil.LaunchMall(MallPageType.CARD);
			}
			else if (_lifelongCardMail.Count > 0)
			{
				CommonUtil.ReadTargetMails(_lifelongCardMail);
			}
			else
			{
				Debug.LogError("已經領取過終身卡每日獎勵");
			}
		}

		private void GoGacha()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_gacha", PanelAnchor.Center, OnGoGachaLaunchedPanelGachaDo, PanelControlOption.ActivePanel);
		}

		private void OnGoGachaLaunchedPanelGachaDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelGacha panel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			if ((bool)panel)
			{
				panel.StartPanel();
				panel.OpenGemBook();
			}
		}
	}
}

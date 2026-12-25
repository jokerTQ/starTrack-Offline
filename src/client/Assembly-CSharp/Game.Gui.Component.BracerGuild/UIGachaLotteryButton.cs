using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Player.Currency;
using Game.Player.Gacha;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGachaLotteryButton : UIClickBase
	{
		public const int GACHA_GEM = 1041;

		public const int GACHA_FRIENDSHIP = 1042;

		public const int GACHA_TICKET = 1047;

		public const int GACHA_TOKEN = 1049;

		public const int GACHA_TOKEN_VALUE = 1360;

		public const int GACHA_TOKEN_POINT_VALUE = 1361;

		private const int IconBCSpriteId = 1090000;

		private const int IconFriendshipSpriteId = 1090001;

		private const int IconMiraSpriteId = 1090002;

		private const int _EXPAND_TIMES = 2;

		[SerializeField]
		private UIButton _button;

		[SerializeField]
		private UIGachaLotteryButtonInfo normalBtn;

		[SerializeField]
		private UIGachaLotteryButtonInfo dailyBtn;

		[SerializeField]
		private UISprite _coverBackground;

		[SerializeField]
		private GameObject _spTicketInfoUI;

		[SerializeField]
		private UISprite _spTicketSprite;

		[SerializeField]
		private UILabel _spTicketOwn;

		[SerializeField]
		private UILabel _spTicketTitle;

		[SerializeField]
		private GameObject _pregachaTitle;

		private int _boxID;

		private GachaMethodType _gachaMethodType;

		private BoxCollider _collider;

		private R_DesignGachaMethodRow _methodRow;

		private bool _tokenEnough;

		private bool _reserveEnough;

		private int _priceType;

		private int _amount;

		private int _demand;

		private int _tokenNumber;

		private int _discount = 5;

		private bool _autoBuy;

		private SpTicketType spTicketType;

		private bool _isSpTicket;

		private bool _isPregacha;

		public bool IsDailyGacha { get; private set; }

		public void UpdateLotteryButton(int boxID, GachaMethodType gachaMethodType, bool isCredit, bool isAgainBtn = false)
		{
			base.gameObject.SetGoActive(bActive: true);
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxID);
			_methodRow = default(R_DesignGachaMethodRow);
			R_DesignGachaMethodRow row2 = default(R_DesignGachaMethodRow);
			R_DesignGachaMethodRow row3 = default(R_DesignGachaMethodRow);
			R_DesignGachaMethodRow row4 = default(R_DesignGachaMethodRow);
			if (row.GachaMethod != 0)
			{
				row2 = RTDesignUtil.GachaMethodForm.GetRow(row.GachaMethod);
			}
			if (row.GachaMethod2 != 0)
			{
				row3 = RTDesignUtil.GachaMethodForm.GetRow(row.GachaMethod2);
			}
			if (row.DailyGachaMethod != 0)
			{
				row4 = RTDesignUtil.GachaMethodForm.GetRow(row.DailyGachaMethod);
			}
			_boxID = boxID;
			_gachaMethodType = gachaMethodType;
			_isPregacha = false;
			if (row.PregachaVersion != 0)
			{
				_isPregacha = true;
			}
			bool flag = false;
			IsDailyGacha = false;
			if (row.ProgressPrice != 0)
			{
				if (gachaMethodType == GachaMethodType.A)
				{
					SetButton(-1, gachaMethodType, isCredit, isShow: true, isAgainBtn, row.ProgressPrice);
				}
				else
				{
					SetButton(-1, gachaMethodType, isCredit, isShow: false, isAgainBtn, row.ProgressPrice);
				}
			}
			else if (row.DailyGachaMethod != 0 && SingletonBase<PlayerGacha>.Instance.CanDailyGacha(boxID, gachaMethodType))
			{
				IsDailyGacha = true;
				SetButton(row4, gachaMethodType, isCredit, isAgainBtn);
			}
			else if (row.GachaMethod2 != 0 && IsTokenEnough(boxID, row.GachaMethod2, gachaMethodType))
			{
				SetButton(row3, gachaMethodType, isCredit, isAgainBtn);
			}
			else
			{
				SetButton(row2, gachaMethodType, isCredit, isAgainBtn);
			}
		}

		public void UpdateSpTicketButton(int boxID, SpTicketButtonType spTicketButtonType)
		{
			if (!SingletonBase<PlayerGacha>.Instance.HasSpTicketType(boxID))
			{
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			if ((bool)_spTicketInfoUI)
			{
				_spTicketInfoUI.SetGoActive(bActive: true);
			}
			_boxID = boxID;
			_gachaMethodType = GachaMethodType.A;
			int num = 0;
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxID);
			_isPregacha = false;
			if (row.PregachaVersion != 0)
			{
				_isPregacha = true;
			}
			switch (spTicketButtonType)
			{
			case SpTicketButtonType.high:
				num = SingletonBase<PlayerGacha>.Instance.GetHighSpTicket(boxID);
				spTicketType = SingletonBase<PlayerGacha>.Instance.GetHighSpTicketKey(boxID);
				SingletonBase<PlayerGacha>.Instance.HighSpTicketItemId = num;
				break;
			case SpTicketButtonType.low:
				num = SingletonBase<PlayerGacha>.Instance.GetLowSpTicket(boxID);
				spTicketType = SingletonBase<PlayerGacha>.Instance.GetLowSpTicketKey(boxID);
				SingletonBase<PlayerGacha>.Instance.LowSpTicketItemId = num;
				break;
			}
			if (SingletonBase<PlayerGacha>.Instance.HighSpTicketItemId == SingletonBase<PlayerGacha>.Instance.LowSpTicketItemId)
			{
				base.gameObject.SetGoActive(bActive: false);
				if ((bool)_spTicketInfoUI)
				{
					_spTicketInfoUI.SetGoActive(bActive: false);
				}
				return;
			}
			if (_spTicketTitle != null)
			{
				switch (spTicketType)
				{
				case SpTicketType.star4:
					_spTicketTitle.text = CommonUtil.GetText(200002758);
					break;
				case SpTicketType.star5:
					_spTicketTitle.text = CommonUtil.GetText(200002759);
					break;
				case SpTicketType.star6:
					_spTicketTitle.text = CommonUtil.GetText(200002760);
					break;
				}
			}
			if (num != 0)
			{
				_priceType = num;
				SetIcon(RTDesignUtil.ItemForm.GetRow(num).Icon);
				int gachaPriceNumberByPriceType = SingletonBase<PlayerGacha>.Instance.GetGachaPriceNumberByPriceType(num);
				_amount = 1;
				_demand = 1;
				if (gachaPriceNumberByPriceType >= _amount)
				{
					SetTokenEnough(enough: true);
				}
				else
				{
					SetTokenEnough(enough: false);
				}
				int boxReserveRoleNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveRoleNumber(_boxID);
				int num2 = 1;
				if (boxReserveRoleNumber >= num2)
				{
					SetReserveEnough(enough: true);
				}
				else
				{
					SetReserveEnough(enough: false);
				}
				SetButtonInfo(_amount, _demand, CommonUtil.GetText(1360), gachaPriceNumberByPriceType);
			}
		}

		private bool IsTokenEnough(int boxId, int methodId, GachaMethodType gachaMethodType)
		{
			if (methodId == 0)
			{
				return false;
			}
			R_DesignGachaMethodRow row = RTDesignUtil.GachaMethodForm.GetRow(methodId);
			int num = GetGachaPrice(row, gachaMethodType);
			int token = GetToken(row, gachaMethodType);
			if (SingletonBase<PlayerGacha>.Instance.IsFastGacha(boxId) && gachaMethodType == GachaMethodType.B)
			{
				num = GetGachaPrice(row, GachaMethodType.A) * 2;
			}
			return token >= num;
		}

		private int GetToken(R_DesignGachaMethodRow row, GachaMethodType gachaMethodType)
		{
			if (!row.IsAvailable())
			{
				return 0;
			}
			return SingletonBase<PlayerGacha>.Instance.GetGachaPriceNumberByPriceType(row.PriceType);
		}

		private void SetButton(R_DesignGachaMethodRow row, GachaMethodType gachaMethodType, bool isCredit, bool isAgainBtn)
		{
			if (GetGachaNumber(row, gachaMethodType) == 0)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			_methodRow = row;
			_priceType = row.PriceType;
			if (isCredit ^ (row.PriceType == -1))
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				base.gameObject.SetGoActive(bActive: true);
			}
			SetButtonInfo(row, gachaMethodType);
			if (isAgainBtn)
			{
				if (_isPregacha || BR.GCorePanelMgr.GetPanel<PanelGacha>().PreGachaFinish)
				{
					base.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					base.gameObject.SetGoActive(bActive: true);
				}
			}
		}

		private void SetButton(int priceType, GachaMethodType gachaMethodType, bool isCredit, bool isShow, bool isAgainBtn, int progressPrice)
		{
			if (!isShow)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			_methodRow = default(R_DesignGachaMethodRow);
			_priceType = priceType;
			if (isCredit ^ (priceType == -1))
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				base.gameObject.SetGoActive(bActive: true);
			}
			int amount = 1;
			int num = 0;
			num = ((!SingletonBase<PlayerGacha>.Instance.ProgressGachaTimes.ContainsKey(_boxID)) ? 1 : SingletonBase<PlayerGacha>.Instance.ProgressGachaTimes[_boxID]);
			int gachaPrice = RTDesignUtil.ProgressivePriceForm.GetGachaPrice(num, progressPrice);
			SetButtonInfo(amount, gachaPrice, priceType, gachaMethodType);
			if (isAgainBtn)
			{
				if (_isPregacha || BR.GCorePanelMgr.GetPanel<PanelGacha>().PreGachaFinish)
				{
					base.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					base.gameObject.SetGoActive(bActive: true);
				}
			}
		}

		private int GetGachaPrice(R_DesignGachaMethodRow row, GachaMethodType gachaMethodType)
		{
			switch (gachaMethodType)
			{
			case GachaMethodType.A:
				return row.PriceA;
			case GachaMethodType.B:
				return row.PriceB;
			default:
				return row.PriceA;
			}
		}

		private int GetGachaNumber(R_DesignGachaMethodRow row, GachaMethodType gachaMethodType)
		{
			switch (gachaMethodType)
			{
			case GachaMethodType.A:
				return row.NumberA;
			case GachaMethodType.B:
				return row.NumberB;
			default:
				return row.NumberA;
			}
		}

		private string GetButtonString(R_DesignGachaMethodRow row)
		{
			switch (row.PriceType)
			{
			case -6:
			case -5:
			case -4:
			case -2:
			case -1:
				return CommonUtil.GetText(1360);
			case -3:
				return CommonUtil.GetText(1361);
			default:
				return CommonUtil.GetText(1360);
			}
		}

		private void SetButtonInfo(int amount, int demand, string demandType, int tokenNumber)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(_boxID);
			int pregachaVersion = row.PregachaVersion;
			if ((bool)_pregachaTitle)
			{
				_pregachaTitle.SetGoActive(_isPregacha);
			}
			if (_isPregacha && SingletonBase<PlayerGacha>.Instance.PayPregachaType == PayPregachaType.Cash)
			{
				int mallId = row.MallId;
				demand = RTDesignUtil.MallForm.GetRow(mallId).Price;
			}
			if (IsDailyGacha)
			{
				if (normalBtn != null)
				{
					normalBtn.gameObject.SetGoActive(bActive: false);
				}
				if (dailyBtn != null)
				{
					dailyBtn.gameObject.SetGoActive(!_isPregacha);
					dailyBtn.SetInfo(amount, demand, demandType, _discount, pregachaVersion);
				}
			}
			else
			{
				if (dailyBtn != null)
				{
					dailyBtn.gameObject.SetGoActive(bActive: false);
				}
				if (normalBtn != null)
				{
					normalBtn.gameObject.SetGoActive(!_isPregacha);
					normalBtn.SetInfo(amount, demand, demandType, _discount, pregachaVersion);
				}
			}
			if (BR.GCorePanelMgr.GetPanel<PanelGacha>().PreGachaFinish)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			SetSpTicketReserveNumber(tokenNumber);
		}

		public void SetIcon(R_DesignGachaMethodRow row)
		{
			R_DesignItemRow r_DesignItemRow = default(R_DesignItemRow);
			switch (row.PriceType)
			{
			case -5:
			case -4:
			case -1:
				SetIcon(1090000);
				break;
			case -2:
				SetIcon(RTDesignUtil.ItemForm.GetRow(121).Icon);
				break;
			case -3:
				SetIcon(1090001);
				break;
			case -6:
				SetIcon(1090002);
				break;
			default:
				SetIcon(RTDesignUtil.ItemForm.GetRow(row.PriceType).Icon);
				break;
			}
		}

		public void SetIcon(int id)
		{
			if (IsDailyGacha)
			{
				if (dailyBtn != null)
				{
					dailyBtn.SetIcon(id);
				}
			}
			else if (normalBtn != null)
			{
				normalBtn.SetIcon(id);
			}
			SetSpTicketReserveIcon(id);
		}

		public void SetSpTicketReserveNumber(int reserve)
		{
			if (SingletonBase<PlayerGacha>.Instance.HasSpTicketType(_boxID) && _spTicketOwn != null)
			{
				_spTicketOwn.text = reserve.ToString();
			}
		}

		public void SetSpTicketReserveIcon(int iconId)
		{
			if (SingletonBase<PlayerGacha>.Instance.HasSpTicketType(_boxID) && _spTicketSprite != null)
			{
				AtlasUtil.LoadAtlas(iconId, _spTicketSprite, LoadAtlasOptions.MakePixelPerfect);
			}
		}

		public void SetIsSpTicketBtn(bool isSpTicket)
		{
			_isSpTicket = isSpTicket;
		}

		private void SetButtonInfo(R_DesignGachaMethodRow row, GachaMethodType gachaMethodType)
		{
			_tokenNumber = GetToken(row, gachaMethodType);
			int boxReserveRoleNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveRoleNumber(_boxID);
			int boxReserveLimitNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveLimitNumber(_boxID);
			SetReserveEnough(enough: true);
			int num = 0;
			switch (gachaMethodType)
			{
			case GachaMethodType.A:
				num = row.NumberA;
				_amount = row.NumberA;
				_demand = row.PriceA;
				if (row.PriceA <= _tokenNumber)
				{
					SetTokenEnough(enough: true);
				}
				else
				{
					SetTokenEnough(enough: false);
				}
				if (boxReserveRoleNumber >= row.NumberA)
				{
					SetReserveEnough(enough: true);
				}
				else
				{
					SetReserveEnough(enough: false);
				}
				break;
			case GachaMethodType.B:
				if (SingletonBase<PlayerGacha>.Instance.IsFastGacha(_boxID))
				{
					if (_tokenNumber >= row.PriceB)
					{
						if (boxReserveRoleNumber >= row.NumberB)
						{
							num = row.NumberB;
							_amount = row.NumberB;
							_demand = row.PriceB;
						}
						else if (SingletonBase<PlayerGacha>.Instance.IsProbabilityBox(_boxID))
						{
							num = row.NumberB;
							_amount = row.NumberB;
							_demand = row.PriceB;
						}
						else
						{
							num = boxReserveRoleNumber * row.NumberA;
							_amount = boxReserveRoleNumber * row.NumberA;
							_demand = boxReserveRoleNumber * row.PriceA;
						}
						SetTokenEnough(enough: true);
					}
					else if (_tokenNumber >= row.PriceA * 2)
					{
						int num2 = _tokenNumber / row.PriceA;
						if (boxReserveRoleNumber >= num2)
						{
							num = row.NumberA * num2;
							_amount = row.NumberA * num2;
							_demand = row.PriceA * num2;
						}
						else if (SingletonBase<PlayerGacha>.Instance.IsProbabilityBox(_boxID))
						{
							num = row.NumberA * num2;
							_amount = row.NumberA * num2;
							_demand = row.PriceA * num2;
						}
						else
						{
							num = boxReserveRoleNumber * row.NumberA;
							_amount = boxReserveRoleNumber * row.NumberA;
							_demand = boxReserveRoleNumber * row.PriceA;
						}
						SetTokenEnough(enough: true);
					}
					else
					{
						SetTokenEnough(enough: false);
						_amount = row.NumberB;
						_demand = row.PriceB;
					}
					break;
				}
				_amount = row.NumberB;
				_demand = row.PriceB;
				if (row.PriceB <= _tokenNumber)
				{
					SetTokenEnough(enough: true);
					if (boxReserveRoleNumber >= row.NumberB)
					{
						num = row.NumberB;
						SetReserveEnough(enough: true);
					}
					else
					{
						SetReserveEnough(enough: false);
					}
				}
				else
				{
					SetTokenEnough(enough: false);
				}
				break;
			}
			SetButtonInfo(_amount, _demand, GetButtonString(row), _tokenNumber);
			SetIcon(row);
			if (SingletonBase<PlayerGacha>.Instance.IsLimitedBox(_boxID) && num > boxReserveLimitNumber)
			{
				SetReserveEnough(enough: false);
			}
		}

		private void SetButtonInfo(int amount, int price, int priceType, GachaMethodType gachaMethodType)
		{
			_tokenNumber = SingletonBase<PlayerGacha>.Instance.GetGachaPriceNumberByPriceType(priceType);
			int boxReserveLimitNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveLimitNumber(_boxID);
			_amount = amount;
			_demand = price;
			if (price <= _tokenNumber)
			{
				SetTokenEnough(enough: true);
			}
			else
			{
				SetTokenEnough(enough: false);
			}
			SetButtonInfo(_amount, _demand, CommonUtil.GetText(1360), _tokenNumber);
			SetIcon(1090000);
			SetReserveEnough(enough: true);
			if (SingletonBase<PlayerGacha>.Instance.IsLimitedBox(_boxID) && amount > boxReserveLimitNumber)
			{
				SetReserveEnough(enough: false);
			}
		}

		private void SetTokenEnough(bool enough)
		{
			_tokenEnough = enough;
		}

		private void SetReserveEnough(bool enough)
		{
			_reserveEnough = enough;
		}

		public void OnLotteryButton()
		{
			if (BR.GCorePanelMgr.GetPanel<PanelGacha>().GetLockButton)
			{
				return;
			}
			PanelGacha panel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			if (SingletonBase<PlayerGacha>.Instance.HasSpTicketType(_boxID) && _gachaMethodType == GachaMethodType.A && !panel.OpenSpTicketUI)
			{
				panel.ShowSpTicketButton(active: true);
			}
			else
			{
				if (panel.OpenSpTicketUI && !_isSpTicket)
				{
					return;
				}
				if (SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: false))
				{
					int num = SingletonBase<PlayerRole>.Instance.MaxNumber + 10;
					int num2 = 140;
					if (num <= SingletonBase<PlayerRole>.Instance.MaxCapacity && SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash) >= num2)
					{
						List<string> list = new List<string>();
						list.Add(num2.ToString());
						list.Add(num.ToString());
						BR.GSceneMgr.ShowConfirmCacelMsg(200009609, SendRoleExpandRpc, null, UnitSettingOption.TextFormatParam(list.ToArray()));
					}
					else
					{
						BR.GSceneMgr.ShowConfirmMsg(83, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					}
					return;
				}
				panel.LockButton();
				if (_boxID == 0)
				{
					_boxID = panel.LastGachaBoxID;
				}
				int pregachaVersion = RTDesignUtil.GachaBoxForm.GetRow(_boxID).PregachaVersion;
				if (!_reserveEnough && pregachaVersion == 0)
				{
					BR.GSceneMgr.ShowConfirmMsg(174, (Action<UnitSettingOption[]>)CancelLotteryButton, (UnitSettingOption[])null);
				}
				else if (SingletonBase<PlayerGacha>.Instance.CheckDailyLimited(_boxID, _amount))
				{
					BR.GSceneMgr.ShowConfirmMsg(200002775, (Action<UnitSettingOption[]>)CancelLotteryButton, (UnitSettingOption[])null);
				}
				else if (!_tokenEnough && pregachaVersion == 0)
				{
					if (_priceType > -1 && _priceType < -6 && _priceType != -2)
					{
						int num3 = _priceType;
						if (num3 == -2)
						{
							num3 = 121;
						}
						long num4 = SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);
						R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(num3);
						int num5 = row.Param1;
						if (num5 == 0)
						{
							num5 = 1;
							string strMsg = $"道具{row.ItemName}沒填價格，請儘快填寫!";
							BR.GSceneMgr.ShowConfirmMsg(strMsg, null);
						}
						string itemName = row.ItemName;
						if (num5 == -1)
						{
							BR.GSceneMgr.ShowConfirmMsg(178, CancelLotteryButton, UnitSettingOption.TextFormatParam(itemName));
							return;
						}
						int num6 = _demand - _tokenNumber;
						int num7 = num6 * num5;
						if ((int)num4 >= num7)
						{
							BR.GSceneMgr.ShowConfirmCacelMsgDailyNotify(176, "DailyNotifySysMsgAutoGacha", LotteryButtonBcAutoBuy, CancelLotteryButton, UnitSettingOption.TextFormatParam(itemName, num7.ToString(), num6.ToString()));
						}
						else
						{
							BR.GSceneMgr.ShowConfirmCacelMsgDailyNotify(177, "DailyNotifySysMsgGachaPrepaid", OpenPrepaid, CancelLotteryButton, UnitSettingOption.TextFormatParam(itemName, num7.ToString(), num6.ToString()));
						}
					}
					else if (_priceType == -1 || _priceType == -4 || _priceType == -5)
					{
						string itemName = CommonUtil.GetCurrencyTextString(CurrencyType.Cash);
						BR.GSceneMgr.ShowConfirmCacelMsgDailyNotify(177, "DailyNotifySysMsgGachaPrepaid", OpenPrepaid, CancelLotteryButton, UnitSettingOption.TextFormatParam(itemName));
					}
					else
					{
						BR.GSceneMgr.ShowConfirmMsg(1018, (Action<UnitSettingOption[]>)CancelLotteryButton, (UnitSettingOption[])null);
					}
				}
				else if (pregachaVersion != 0)
				{
					Gacha();
				}
				else
				{
					switch (_priceType)
					{
					case -5:
					case -4:
					case -1:
						BR.GSceneMgr.ShowConfirmCacelMsg(1041, LotteryButton, CancelLotteryButton, UnitSettingOption.TextFormatParam(_demand.ToString(), _amount.ToString()));
						break;
					case -2:
						BR.GSceneMgr.ShowConfirmCacelMsg(1047, LotteryButton, CancelLotteryButton, UnitSettingOption.TextFormatParam(_demand.ToString(), _amount.ToString()));
						break;
					case -3:
						BR.GSceneMgr.ShowConfirmCacelMsg(1042, LotteryButton, CancelLotteryButton, UnitSettingOption.TextFormatParam(_demand.ToString(), _amount.ToString()));
						break;
					case -6:
					{
						string itemName = CommonUtil.GetCurrencyTextString(CurrencyType.Mira);
						BR.GSceneMgr.ShowConfirmCacelMsg(1049, LotteryButton, CancelLotteryButton, UnitSettingOption.TextFormatParam(_demand.ToString(), itemName, _amount.ToString()));
						break;
					}
					default:
					{
						string itemName = RTDesignUtil.ItemForm.GetRow(_priceType).ItemName;
						BR.GSceneMgr.ShowConfirmCacelMsg(1049, LotteryButton, CancelLotteryButton, UnitSettingOption.TextFormatParam(_demand.ToString(), itemName, _amount.ToString()));
						break;
					}
					}
				}
			}
		}

		private void CancelLotteryButton(UnitSettingOption[] settingOption)
		{
			BR.GCorePanelMgr.GetPanel<PanelSysMsg>().transform.localPosition = Vector3.zero;
			BR.GCorePanelMgr.GetPanel<PanelGacha>().UnLockButton();
		}

		private void LotteryButton(UnitSettingOption[] settingOption)
		{
			BR.GCorePanelMgr.GetPanel<PanelSysMsg>().transform.localPosition = Vector3.zero;
			Gacha();
		}

		private void LotteryButtonBcAutoBuy(UnitSettingOption[] settingOption)
		{
			_autoBuy = true;
			LotteryButton(null);
		}

		private void OpenPrepaid(UnitSettingOption[] settingOption)
		{
			PanelGacha panel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			panel.UnLockButton();
			panel.ExitGacha(DoNothing, MallPageType.BC);
		}

		private void DoNothing()
		{
		}

		public void Gacha()
		{
			switch (_gachaMethodType)
			{
			case GachaMethodType.A:
				SingletonBase<PlayerGacha>.Instance.SendGachaReq(_boxID, GachaMethodType.A, _autoBuy, spTicketType, retryPregacha: false);
				break;
			case GachaMethodType.B:
				if (SingletonBase<PlayerGacha>.Instance.IsFastGacha(_boxID))
				{
					int gachaPriceNumberByPriceType = SingletonBase<PlayerGacha>.Instance.GetGachaPriceNumberByPriceType(_priceType);
					int num = gachaPriceNumberByPriceType / _methodRow.PriceA;
					int boxReserveRoleNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveRoleNumber(_boxID);
					bool flag = false;
					if (!SingletonBase<PlayerGacha>.Instance.IsProbabilityBox(_boxID) && num > boxReserveRoleNumber)
					{
						num = boxReserveRoleNumber;
						flag = true;
					}
					if (SingletonBase<PlayerGacha>.Instance.IsLimitedBox(_boxID))
					{
						int boxReserveLimitNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveLimitNumber(_boxID);
						if (num > boxReserveLimitNumber)
						{
							num = boxReserveLimitNumber;
							flag = true;
						}
					}
					if (num <= 0)
					{
						if (_autoBuy && !flag)
						{
							SingletonBase<PlayerGacha>.Instance.SendGachaReq(_boxID, GachaMethodType.B, _autoBuy, SpTicketType.none, retryPregacha: false);
						}
						else
						{
							int num2 = _priceType;
							if (num2 == -2)
							{
								num2 = 121;
							}
							string itemName = RTDesignUtil.ItemForm.GetRow(num2).ItemName;
							BR.GSceneMgr.ShowConfirmMsg(178, null, UnitSettingOption.TextFormatParam(itemName));
							BR.GCorePanelMgr.GetPanel<PanelGacha>().UnLockButton();
						}
						_autoBuy = false;
						return;
					}
					if (num >= _methodRow.NumberB)
					{
						SingletonBase<PlayerGacha>.Instance.SendGachaReq(_boxID, GachaMethodType.B, _autoBuy, SpTicketType.none, retryPregacha: false);
					}
					else
					{
						SingletonBase<PlayerGacha>.Instance.SendGachaReq(_boxID, GachaMethodType.A, _autoBuy, SpTicketType.none, retryPregacha: false, num);
					}
				}
				else
				{
					SingletonBase<PlayerGacha>.Instance.SendGachaReq(_boxID, GachaMethodType.B, _autoBuy, SpTicketType.none, retryPregacha: false);
				}
				break;
			}
			_autoBuy = false;
		}

		private void SendRoleExpandRpc(UnitSettingOption[] settingOption)
		{
			BR.GPanelMgr.RegPureNeedShow("RoleExpand");
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(12, OnRoleExpanded);
			SingletonBase<PlayerRole>.Instance.Expand(2u);
		}

		private void OnRoleExpanded(RoleEvent evt)
		{
			BR.GPanelMgr.UnRegPureNeedShow("RoleExpand");
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(12, OnRoleExpanded);
			OnLotteryButton();
		}

		protected override void Awake()
		{
			base.Awake();
			_collider = _button.GetComponent<BoxCollider>();
		}

		protected override void Update()
		{
			base.Update();
			if (!_collider.enabled)
			{
				_collider.enabled = true;
			}
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			OnLotteryButton();
		}

		protected override void OnRightClick(bool isHeavy)
		{
		}

		protected override void OnMiddleClick(bool isHeavy)
		{
		}

		protected override void OnDoubleLeftClick(bool isHeavy)
		{
		}

		protected override void OnDoubleRightClick(bool isHeavy)
		{
		}

		protected override void OnDoubleMiddleClick(bool isHeavy)
		{
		}
	}
}

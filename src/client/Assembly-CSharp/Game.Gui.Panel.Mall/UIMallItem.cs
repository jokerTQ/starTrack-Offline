using System;
using System.Collections.Generic;
using System.Globalization;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Mall;
using Game.Player.Mall;
using Game.Player.TrainingEvent;
using Game.Res.Atlas;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel.Mall
{
	public class UIMallItem : MonoBehaviour
	{
		private enum DeallineType
		{
			DateTime,
			CountDown
		}

		public delegate void ShowDataDelegate(bool isEnable, GoodsData goodsData);

		public delegate void CountDownEndDelegate(GoodsData goodsData);

		private const int _toTaiwanTime = 8;

		private const int _minutesToSeconds = 60;

		private const int _realLabelFixValue = 5;

		[Header("Item")]
		[SerializeField]
		private UILabel _tagLabel;

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _amountLabel;

		[SerializeField]
		private UILabel _deadlineLabel;

		[SerializeField]
		private UILabel _priceLabel;

		[SerializeField]
		private UILabel _specialRealLabel;

		[SerializeField]
		private UISprite _itemIcon;

		[SerializeField]
		private UISprite _itemText;

		[SerializeField]
		private UISprite _currencyIcon;

		[SerializeField]
		private UIButton _itemButton;

		[SerializeField]
		private UIButton _buyButton;

		[SerializeField]
		private UIGrid _buyGrid;

		[SerializeField]
		private GameObject _tagObj;

		[SerializeField]
		private GameObject _currencyObj;

		[SerializeField]
		private DeallineType _dealineType;

		private int _itemIndex;

		private bool _inStock = true;

		[NonSerialized]
		public GoodsData _goodsData;

		private DateTime _dealline;

		private ShowDataDelegate _showDataFunc;

		private CountDownEndDelegate _countDownEndFunc;

		private GameObject _real;

		private bool _isNeedShowRealText;

		private static Action<DateTime> _countDown;

		private static CoroutineHandle _handle;

		private void Awake()
		{
			if ((bool)_itemButton)
			{
				EventDelegate.Add(_itemButton.onClick, OnItemClick);
			}
			if ((bool)_buyButton)
			{
				EventDelegate.Add(_buyButton.onClick, OnBuyClick);
			}
		}

		private void OnDestory()
		{
			if ((bool)_itemButton)
			{
				EventDelegate.Remove(_itemButton.onClick, OnItemClick);
			}
			if ((bool)_buyButton)
			{
				EventDelegate.Remove(_buyButton.onClick, OnBuyClick);
			}
		}

		private void OnDisable()
		{
			RemoveTask(CountDown);
		}

		private void SetTag(string tagText)
		{
			if ((bool)_tagObj && (bool)_tagLabel)
			{
				if (_goodsData.BonusMailId != 0 && _goodsData.BuyTimes == 0)
				{
					_tagLabel.text = CommonUtil.GetText(2001811);
					_tagObj.SetGoActive(bActive: true);
				}
				else if (tagText != null && tagText != string.Empty)
				{
					_tagLabel.text = tagText;
					_tagObj.SetGoActive(bActive: true);
				}
				else
				{
					_tagObj.SetGoActive(bActive: false);
				}
			}
		}

		private void SetIcon(int iconID, int goodsID)
		{
			AtlasUtil.LoadAtlas(iconID, _itemIcon);
			if ((bool)_itemText)
			{
				switch (goodsID)
				{
				case 501:
					_itemText.spriteName = "ui_prepaid_card_07";
					_itemText.gameObject.SetGoActive(bActive: true);
					break;
				case 502:
					_itemText.spriteName = "ui_prepaid_card_09";
					_itemText.gameObject.SetGoActive(bActive: true);
					break;
				case 503:
					_itemText.spriteName = "ui_prepaid_card_08";
					_itemText.gameObject.SetGoActive(bActive: true);
					break;
				default:
					_itemText.gameObject.SetGoActive(bActive: false);
					break;
				}
			}
		}

		private void SetAmount(int buyTimes, int buyLimit)
		{
			if (buyLimit != 0)
			{
				int num = buyLimit - buyTimes;
				num = ((num >= 0) ? num : 0);
				if ((bool)_amountLabel)
				{
					_amountLabel.text = num.ToString();
				}
				_inStock = num != 0;
			}
			else
			{
				_inStock = true;
				if ((bool)_amountLabel)
				{
					_amountLabel.text = CommonUtil.GetText(2001812);
				}
			}
		}

		private void SetDeadLine(string endTime = null, long startCountTime = 0)
		{
			if (!_deadlineLabel)
			{
				return;
			}
			if (startCountTime != 0L)
			{
				_dealineType = DeallineType.CountDown;
			}
			else if (endTime != null && startCountTime == 0L)
			{
				_dealineType = DeallineType.DateTime;
			}
			else if (endTime == null && startCountTime == 0L)
			{
				return;
			}
			if (_goodsData.HoldTime == 0 && string.IsNullOrEmpty(endTime))
			{
				_deadlineLabel.text = CommonUtil.GetText(2001813);
				RemoveTask(CountDown);
			}
			else if (startCountTime != 0L)
			{
				_dealline = new DateTime(1970, 1, 1, 0, 0, 0).AddHours(8.0).AddSeconds(startCountTime + _goodsData.HoldTime * 60);
				if (!string.IsNullOrEmpty(endTime))
				{
					DateTime dateTime = DateTime.ParseExact(endTime, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
					if (dateTime < _dealline)
					{
						_dealline = dateTime;
					}
				}
				if (_dealineType == DeallineType.CountDown)
				{
					AddTask(CountDown);
				}
				else
				{
					RemoveTask(CountDown);
				}
			}
			else if (!string.IsNullOrEmpty(endTime))
			{
				_dealline = DateTime.ParseExact(endTime, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
				if (_dealineType == DeallineType.DateTime)
				{
					_deadlineLabel.text = _dealline.ToString("yyyy/MM/dd HH:mm");
					RemoveTask(CountDown);
				}
				else
				{
					AddTask(CountDown);
				}
			}
			else
			{
				_deadlineLabel.text = CommonUtil.GetText(2001813);
				RemoveTask(CountDown);
			}
		}

		private void SetPrice(int currencyType, int price)
		{
			string empty = string.Empty;
			bool flag = false;
			bool flag2 = false;
			_isNeedShowRealText = false;
			if (price > 0)
			{
				switch ((CurrencyType)currencyType)
				{
				case CurrencyType.Money:
				{
					float num = (float)price * 0.01f;
					empty = CommonUtil.GetText(2001817) + num;
					flag = false;
					break;
				}
				case CurrencyType.BC:
					empty = price.ToString();
					AtlasUtil.LoadAtlas(91, _currencyIcon);
					flag = true;
					break;
				case CurrencyType.BC_Real:
					empty = price.ToString();
					AtlasUtil.LoadAtlas(91, _currencyIcon);
					flag = true;
					_isNeedShowRealText = true;
					break;
				case CurrencyType.Mira:
					empty = price.ToString();
					AtlasUtil.LoadAtlas(93, _currencyIcon);
					flag = true;
					break;
				default:
					empty = "CURRENCY_ERROR";
					flag = false;
					flag2 = true;
					break;
				}
				if (!_inStock)
				{
					empty = CommonUtil.GetText(2001804);
					flag = false;
					flag2 = false;
				}
				else
				{
					flag2 = true;
				}
			}
			else
			{
				empty = "PRICE_ERROR";
				flag = false;
				flag2 = false;
			}
			if ((bool)_priceLabel)
			{
				_priceLabel.text = empty;
			}
			if ((bool)_currencyObj)
			{
				_currencyObj.SetGoActive(flag);
			}
			if ((bool)_buyButton)
			{
				_buyButton.isEnabled = flag2;
			}
			if ((bool)_buyGrid)
			{
				_buyGrid.Reposition();
			}
			ShowLabelReal(_isNeedShowRealText && _inStock);
		}

		private void ShowAskMsg(int content, params string[] args)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(args);
			BR.GSceneMgr.ShowConfirmCacelMsg(content, 13, 14, ConfirmAndPay, null, unitSettingOption);
		}

		private void ConfirmAndPay(UnitSettingOption[] unitSettingOption = null)
		{
			RunPay();
		}

		private void RunPay()
		{
			SingletonBase<PlayerMall>.Instance.RequestBuy(_goodsData.Id, _goodsData.BuyTimes, _goodsData.Price, _goodsData.CurrencyType);
		}

		private void CountDown(DateTime current)
		{
			if (_dealline < current)
			{
				RemoveTask(CountDown);
				_deadlineLabel.text = string.Format(CommonUtil.GetText(200010847), 0, 0, 0);
				if (_countDownEndFunc != null)
				{
					_countDownEndFunc(_goodsData);
				}
			}
			else
			{
				TimeSpan timeSpan = _dealline - current;
				_deadlineLabel.text = string.Format(CommonUtil.GetText(200010847), timeSpan.Days * 24 + timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
			}
		}

		private void ShowLabelReal(bool isShow)
		{
			if (_specialRealLabel != null)
			{
				_specialRealLabel.text = CommonUtil.GetText(200010708);
				_specialRealLabel.gameObject.SetGoActive(isShow);
				return;
			}
			if (isShow)
			{
				if (_real == null)
				{
					_real = (GameObject)UnityEngine.Object.Instantiate(_priceLabel.gameObject);
					_real.transform.parent = _buyButton.transform;
					_real.transform.localScale = Vector3.one;
				}
				UILabel component = _real.GetComponent<UILabel>();
				component.pivot = UIWidget.Pivot.Right;
				component.text = CommonUtil.GetText(200010708);
				float num = ((!(_currencyIcon != null)) ? 0f : _currencyIcon.transform.localPosition.x);
				float num2 = ((!(_currencyIcon != null)) ? 0f : ((float)(_currencyIcon.width + 5)));
				float x = num - num2;
				_real.transform.localPosition = new Vector3(x, 0f, 0f);
			}
			_real.SetGoActive(isShow);
		}

		private void OnItemClick()
		{
			if (_showDataFunc != null)
			{
				_showDataFunc(_inStock, _goodsData);
			}
		}

		private void OnBuyClick()
		{
			if (_goodsData.CurrencyType != 0)
			{
				string text = null;
				if (_goodsData.CurrencyType == 1)
				{
					text = CommonUtil.GetText(1000);
				}
				else if (_goodsData.CurrencyType == 2)
				{
					text = CommonUtil.GetText(200010707);
				}
				else if (_goodsData.CurrencyType == 16)
				{
					text = CommonUtil.GetText(1001);
				}
				ShowAskMsg(2001810, _goodsData.Price.ToString(), text, _goodsData.Name);
			}
			else if (BR.Edition == E_Edition.JAPAN)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_age_warning", PanelAnchor.Center, CheckAndBuy, PanelControlOption.ActivePanel);
			}
			else
			{
				RunPay();
			}
		}

		private void CheckAndBuy(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelAgeWarning panel = BR.GCorePanelMgr.GetPanel<PanelAgeWarning>();
			if ((bool)panel)
			{
				panel.CheckAge(RunPay);
			}
		}

		public void SetItem(GoodsData goodsData)
		{
			_goodsData = goodsData;
			if ((bool)_titleLabel)
			{
				_titleLabel.text = _goodsData.Name;
			}
			SetTag(goodsData.TagText);
			SetIcon(goodsData.Icon, goodsData.Id);
			SetAmount(goodsData.BuyTimes, goodsData.TimesLimited);
			SetDeadLine(goodsData.EndTime, goodsData.TimeLimitStartingTime);
			SetPrice(goodsData.CurrencyType, goodsData.Price);
		}

		public void SetDataInfoFunc(ShowDataDelegate func)
		{
			_showDataFunc = func;
		}

		public void SetCountDownEndFunc(CountDownEndDelegate func)
		{
			_countDownEndFunc = func;
		}

		private static void AddTask(Action<DateTime> task)
		{
			if (task != null)
			{
				_countDown = (Action<DateTime>)Delegate.Remove(_countDown, task);
				_countDown = (Action<DateTime>)Delegate.Combine(_countDown, task);
				if (!_handle.IsRunning)
				{
					_handle = Timing.RunCoroutine(CountDownTask(), Segment.RealtimeUpdate);
				}
			}
		}

		private static void RemoveTask(Action<DateTime> task)
		{
			if (task != null)
			{
				_countDown = (Action<DateTime>)Delegate.Remove(_countDown, task);
				if (_countDown == null && _handle.IsRunning)
				{
					Timing.KillCoroutines(_handle);
				}
			}
		}

		private static IEnumerator<float> CountDownTask()
		{
			while (true)
			{
				if (_countDown != null)
				{
					DateTime current = SingletonBase<PlayerTrainingEvent>.Instance.RealTime;
					_countDown(current);
				}
				else
				{
					Timing.KillCoroutines(_handle);
				}
				yield return Timing.WaitForSeconds(0.2f);
			}
		}
	}
}

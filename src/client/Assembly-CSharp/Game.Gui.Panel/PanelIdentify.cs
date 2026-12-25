using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Identify.Content;
using Game.Player.Backpack;
using Game.Player.Currency;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelIdentify : PanelBase
	{
		private const string PANEL_LOADING_LOCK_KEY = "PanelIdentify";

		[SerializeField]
		private UIIdentifyContent uiIdentifyContent;

		[SerializeField]
		private UIPlayTween bgPlayTween;

		private bool isWaitingServerResponse;

		private Dictionary<int, int> itemList;

		private Dictionary<int, int> currencyList;

		private Dictionary<int, int> roleList;

		protected override void OnPanelAwake()
		{
			uiIdentifyContent.Init();
		}

		protected override void OnPanelStart()
		{
			uiIdentifyContent.AddOnClickIdentifyBottonCB(CbOnClickIdentifyButton);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(8, CbOnIdentifyDone);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(8, CbOnIdentifyDone);
		}

		public void Show()
		{
			BR.GPanelMgr.PushReturnEvent(Hide);
			bgPlayTween.tweenGroup = 1;
			bgPlayTween.Play(forward: true);
			uiIdentifyContent.Show();
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
		}

		public void Hide()
		{
			bgPlayTween.tweenGroup = 99;
			bgPlayTween.Play(forward: true);
			uiIdentifyContent.Hide();
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		private bool CanDeposit()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			Dictionary<CurrencyType, int> dictionary = new Dictionary<CurrencyType, int>();
			Dictionary<CurrencyType, int> dictionary2 = new Dictionary<CurrencyType, int>();
			for (int i = 0; i < SingletonBase<PlayerBackpack>.Instance.EqRemainsList.Count; i++)
			{
				num = SingletonBase<PlayerBackpack>.Instance.EqRemainsList[i].Param1;
				num2 = SingletonBase<PlayerBackpack>.Instance.EqRemainsList[i].Param2;
				num3 = SingletonBase<PlayerBackpack>.Instance.EqRemainsList[i].Amount;
				switch (num2)
				{
				case 0:
					dictionary = RTDesignUtil.ItemDropForm.GetRow(num).CurrencyDic;
					break;
				case 1:
					dictionary = RTDesignUtil.GiftboxForm.GetRow(num).Currency;
					break;
				}
				using (Dictionary<CurrencyType, int>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (dictionary2.ContainsKey(enumerator.Current.Key))
						{
							Dictionary<CurrencyType, int> dictionary3;
							Dictionary<CurrencyType, int> dictionary4 = (dictionary3 = dictionary2);
							CurrencyType key;
							CurrencyType key2 = (key = enumerator.Current.Key);
							int num4 = dictionary3[key];
							dictionary4[key2] = num4 + enumerator.Current.Value * num3;
						}
						else
						{
							dictionary2[enumerator.Current.Key] = enumerator.Current.Value * num3;
						}
					}
				}
			}
			bool flag = false;
			using (Dictionary<CurrencyType, int>.Enumerator enumerator2 = dictionary2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (!SingletonBase<PlayerCurrency>.Instance.CanDeposit(enumerator2.Current.Key, enumerator2.Current.Value))
					{
						ShowCurrencyMaxMsg(enumerator2.Current.Key);
						return false;
					}
				}
			}
			return true;
		}

		private void ShowCurrencyMaxMsg(CurrencyType currencyType)
		{
			switch (currencyType)
			{
			case CurrencyType.Cash:
				BR.GSceneMgr.ShowConfirmMsg(1149, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				break;
			case CurrencyType.Mira:
				BR.GSceneMgr.ShowConfirmMsg(1150, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				break;
			case CurrencyType.SepithEarth:
			case CurrencyType.SepithWater:
			case CurrencyType.SepithFire:
			case CurrencyType.SepithWind:
			case CurrencyType.SepithTime:
			case CurrencyType.SepithSpace:
			case CurrencyType.SepithMirage:
				BR.GSceneMgr.ShowConfirmMsg(1148, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				break;
			case CurrencyType.Friendship:
				BR.GSceneMgr.ShowConfirmMsg(1147, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				break;
			}
		}

		private void CbOnClickIdentifyButton()
		{
			if (CanDeposit())
			{
				SingletonBase<PlayerBackpack>.Instance.SendIdentifyReq();
				currencyList = null;
				roleList = null;
				itemList = null;
				OpenPanelLoadingMinor();
			}
		}

		private void CbOnIdentifyDone(BackpackEvent eventPara)
		{
			isWaitingServerResponse = false;
			IdentifyItems identifyItems = eventPara.EventArgs as IdentifyItems;
			if (identifyItems.identifiedItem.Count > 0)
			{
				itemList = identifyItems.identifiedItem;
			}
			if (identifyItems.identifiedCurrency.Count > 0)
			{
				currencyList = identifyItems.identifiedCurrency;
			}
			if (identifyItems.identifiedRole.Count > 0)
			{
				roleList = identifyItems.identifiedRole;
			}
			if (itemList == null && currencyList == null && roleList == null)
			{
				Log.Warn("identifiedList == null");
			}
			BR.GPanelMgr.UnRegPureNeedShow("Identify");
			uiIdentifyContent.SetIdentifyItem(roleList, currencyList, itemList);
			uiIdentifyContent.DisableIdentifyButton();
		}

		private void OpenPanelLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("Identify");
		}
	}
}

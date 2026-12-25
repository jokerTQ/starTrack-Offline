using System;
using Defines;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using Game.Gui.Component.Currency;
using Game.Gui.Component.Shop;
using Game.Gui.Component.ToolTip;
using Game.Gui.Panel;
using Game.Item;
using Game.Player.Orbment;
using UnityEngine;
using Game.Core.Extension;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIQuartzUpgrade : MonoBehaviour
	{
		[SerializeField]
		private UIQuartzInfo _currQuartzInfo;

		[SerializeField]
		private UIQuartzInfo _nextQuartzInfo;

		[SerializeField]
		private UICurrencyCost _currencyCostInfo;

		[SerializeField]
		private UIItemCost _itemCostInfo;

		[SerializeField]
		private UIButton _upgradeButton;

		[SerializeField]
		private BoxCollider[] _notifierCollider;

		[SerializeField]
		private UIButton _btnToStorage;

		[SerializeField]
		private UIButton _btnToShop;

		[SerializeField]
		private int _shopID;

		private Quartz _quartz;

		public Quartz Quartz => _quartz;

		public Action OnUpgradeButtonClicked { get; set; }

		public void SetUpgradeQuartz(Quartz value, bool bForceUpdate = false)
		{
			if (value == null || _quartz != value || bForceUpdate)
			{
				_quartz = value;
				UpdateQuartzInfos();
				UpdateCostInfos();
				UpdateUpgradeButton();
			}
		}

		private void Awake()
		{
			EventDelegate.Add(_upgradeButton.onClick, OnUpgradeButtonClicked.SafeInvoke);
			_btnToStorage.AddOnClickEvent(OnClickOpenStorage);
			_btnToShop.AddOnClickEvent(OnClickOpenShop);
		}

		private void UpdateUpgradeButton()
		{
			if (!(_upgradeButton == null))
			{
				_upgradeButton.isEnabled = Quartz != null && Quartz.IsUpgradable();
			}
		}

		private void UpdateQuartzInfos()
		{
			_currQuartzInfo.SetInfoQuartz(Quartz, bForceUpdate: true);
			_nextQuartzInfo.SetInfoQuartz((Quartz == null) ? null : OrbmentUtil.GetNextRankQuartz(Quartz), bForceUpdate: true);
			bool bActive = Quartz != null && OrbmentUtil.GetNextRankQuartz(Quartz) != null;
			_nextQuartzInfo.gameObject.SetGoActive(bActive);
		}

		private void UpdateCostInfos()
		{
			if (_currencyCostInfo != null)
			{
				if (HasCostOnUpgrade())
				{
					_currencyCostInfo.InitCostInfo(Quartz.CostOnUpgrade);
				}
				else
				{
					_currencyCostInfo.Reset();
				}
			}
			if (_itemCostInfo != null)
			{
				if (HasCostOnUpgrade())
				{
					_itemCostInfo.SetCostInfo(Quartz.CostOnUpgrade);
				}
				else
				{
					_itemCostInfo.Reset();
				}
				UpdateNotifier();
			}
		}

		private UIToolTipNotifier AddToolTipNotify(GameObject tarObj)
		{
			UIToolTipNotifier uIToolTipNotifier = tarObj.AddComponent<UIToolTipNotifier>();
			uIToolTipNotifier.TitleSetting = new ToolTipTextSetting();
			uIToolTipNotifier.TitleSetting.TypeSetting = new ToolTipTypeSetting();
			uIToolTipNotifier.TitleSetting.TypeSetting.Type = ToolTipTextType.Customize;
			uIToolTipNotifier.ContentSetting = new ToolTipTextSetting();
			uIToolTipNotifier.ContentSetting.TypeSetting = new ToolTipTypeSetting();
			uIToolTipNotifier.ContentSetting.TypeSetting.Type = ToolTipTextType.SysmsgID;
			return uIToolTipNotifier;
		}

		private void SetToolTipContent(ItemStruct item, UIToolTipNotifier cTar)
		{
			cTar.TitleSetting.TypeSetting.Value = item.ItemName;
			if (item.Id == 501)
			{
				cTar.ContentSetting.TypeSetting.Value = 200003908.ToString();
			}
			else
			{
				cTar.ContentSetting.TypeSetting.Value = 200003909.ToString();
			}
		}

		private void UpdateNotifier()
		{
			if (_notifierCollider == null || _notifierCollider.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < _notifierCollider.Length; i++)
			{
				GameObject gameObject = _notifierCollider[i].gameObject;
				ItemView component = gameObject.GetComponent<ItemView>();
				bool flag = false;
				if ((bool)component && component.ItemStruct != null)
				{
					flag = DesignGamePlayConst.C_ALL_ORB_POWDER.Contains(component.ItemStruct.Id);
				}
				UIToolTipNotifier uIToolTipNotifier = gameObject.GetComponent<UIToolTipNotifier>();
				if (flag)
				{
					if (!uIToolTipNotifier)
					{
						uIToolTipNotifier = AddToolTipNotify(gameObject);
					}
					SetToolTipContent(component.ItemStruct, uIToolTipNotifier);
					uIToolTipNotifier.enabled = true;
				}
				else if ((bool)uIToolTipNotifier)
				{
					uIToolTipNotifier.enabled = false;
				}
			}
		}

		private bool HasCostOnUpgrade()
		{
			return Quartz != null && Quartz.HasCostOnUpgrade();
		}

		private void CbLaunchStorageDo(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelStorage panelStorage = resObj as PanelStorage;
			if ((bool)panelStorage)
			{
				panelStorage.DoOpenToPowderChange();
			}
		}

		private void OnClickOpenStorage()
		{
			PanelUtil.LaunchPanel("panel_storage", PanelAnchor.Center, CbLaunchStorageDo, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void CbLaunchShopDo(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelShop panelShop = resObj as PanelShop;
			if ((bool)panelShop)
			{
				panelShop.OpenPowderChangeShop();
			}
		}

		private void OnClickOpenShop()
		{
			PanelUtil.LaunchPanel("panel_shop", PanelAnchor.Center, CbLaunchShopDo, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, _shopID, false);
		}
	}
}

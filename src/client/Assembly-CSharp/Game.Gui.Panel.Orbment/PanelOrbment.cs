using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.BracerGuild.Transmute;
using Game.Player.Backpack;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Orbment
{
	public class PanelOrbment : PanelBase
	{
		[Serializable]
		private sealed class HomeMenu
		{
			[SerializeField]
			public OrbmentHomeMenuType type;

			[SerializeField]
			public GameObject menu;
		}

		[SerializeField]
		private HomeMenu[] _homeMenus;

		[SerializeField]
		private SubPanelOrbmentShop _subPanelOrbmentShop;

		[SerializeField]
		private SubPanelOrbmentSellSepith _subPanelOrbmentSellSepith;

		[Header("Tween")]
		[SerializeField]
		private UIPlayTween _tweenIn;

		public UIPlayTween _exitOrbmentTween;

		public UIPlayTween _enterOrbmentTween;

		public UIPlayTween _buyTween;

		public UIPlayTween _sellTween;

		public UIPlayTween _exchangeTween;

		public UIPlayTween _menuEntrance;

		private Dictionary<OrbmentHomeMenuType, HomeMenu> _homeMenuLookup;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		public void OnBuyCLick()
		{
			BR.GPanelMgr.PushReturnEvent(BuyExit);
		}

		public void OnSellCLick()
		{
			BR.GPanelMgr.PushReturnEvent(SellExit);
		}

		public void OnExchangeCLick()
		{
			BR.GPanelMgr.PushReturnEvent(ExchangeExit);
		}

		public void BuyExit()
		{
			_buyTween.Play(forward: true);
		}

		public void SellExit()
		{
			_sellTween.Play(forward: true);
		}

		public void ExchangeExit()
		{
			_exchangeTween.Play(forward: true);
		}

		public void OpenSubPanelOrbmentQuartzs(Action action = null)
		{
			OpenSubPanel("panel_sub_orbment", action);
			CloseSubPanel("panel_sub_orbment_slots");
			CloseSubPanel("panel_sub_orbment_inventory");
			_subPanelOrbmentShop.gameObject.SetGoActive(bActive: false);
			_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: false);
		}

		public void OpenSubPanelOrbmentSlots()
		{
			OpenSubPanel("panel_sub_orbment_slots");
			CloseSubPanel("panel_sub_orbment");
			CloseSubPanel("panel_sub_orbment_inventory");
			_subPanelOrbmentShop.gameObject.SetGoActive(bActive: false);
			_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: false);
		}

		public void OpenSubPanelInventoryQuartzs()
		{
			CloseSubPanel("panel_sub_orbment");
			CloseSubPanel("panel_sub_orbment_slots");
			OpenSubPanel("panel_sub_orbment_inventory");
			_subPanelOrbmentShop.gameObject.SetGoActive(bActive: false);
			_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: false);
		}

		public void OpenSubPanelOrbmentShop()
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				CloseSubPanel("panel_sub_orbment");
				CloseSubPanel("panel_sub_orbment_slots");
				CloseSubPanel("panel_sub_orbment_inventory");
				_subPanelOrbmentShop.gameObject.SetGoActive(bActive: true);
				_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: false);
				_subPanelOrbmentShop.OpenShop();
			}
		}

		public void OpenSubPanelOrbmentSellSepith()
		{
			CloseSubPanel("panel_sub_orbment");
			CloseSubPanel("panel_sub_orbment_slots");
			CloseSubPanel("panel_sub_orbment_inventory");
			_subPanelOrbmentShop.gameObject.SetGoActive(bActive: false);
			_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: true);
		}

		public void OpenSubPanelOrbmentStorage()
		{
			CloseSubPanel("panel_sub_orbment");
			CloseSubPanel("panel_sub_orbment_slots");
			CloseSubPanel("panel_sub_orbment_inventory");
			_subPanelOrbmentShop.gameObject.SetGoActive(bActive: false);
			_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: false);
			OpenStorage();
		}

		public void OpenSubPanelOrbmentUpgrade()
		{
			CloseSubPanel("panel_sub_orbment");
			CloseSubPanel("panel_sub_orbment_slots");
			CloseSubPanel("panel_sub_orbment_inventory");
			_subPanelOrbmentShop.gameObject.SetGoActive(bActive: false);
			_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: false);
			OpenUpgrade();
		}

		public void OpenSubPanelOrbmentRecreate()
		{
			CloseSubPanel("panel_sub_orbment");
			CloseSubPanel("panel_sub_orbment_slots");
			CloseSubPanel("panel_sub_orbment_inventory");
			_subPanelOrbmentShop.gameObject.SetGoActive(bActive: false);
			_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: false);
			OpenRecreate();
		}

		public void CloseSubPanels()
		{
			CloseSubPanel("panel_sub_orbment");
			CloseSubPanel("panel_sub_orbment_slots");
			CloseSubPanel("panel_sub_orbment_inventory");
			_subPanelOrbmentShop.gameObject.SetGoActive(bActive: false);
			_subPanelOrbmentSellSepith.gameObject.SetGoActive(bActive: false);
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel(base.name);
		}

		public void ExitOrbment()
		{
			DoDisableCommBackground();
			CloseSubPanels();
			_exitOrbmentTween.Play(forward: true);
		}

		public void MainMenuEntranceTweenOut()
		{
			_menuEntrance.Play(forward: true);
		}

		protected override void OnPanelAwake()
		{
			InitHomeMenuLookup();
			BR.GPanelMgr.AddPanelAliveRef("panel_sub_orbment", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_sub_orbment_inventory", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_sub_orbment_slots", this);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ExitOrbment);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			OrbmentHomeMenuType type = ((customParameters.Length >= 1) ? ((OrbmentHomeMenuType)(int)customParameters[0]) : OrbmentHomeMenuType.Default);
			InitHomeMenu(type);
			if (_tweenIn != null)
			{
				_tweenIn.Play(forward: true);
			}
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			RemoveAllSubPanel();
		}

		protected override void OnPanelDestroy()
		{
			if (_homeMenuLookup != null)
			{
				_homeMenuLookup.Clear();
			}
			_homeMenuLookup = null;
		}

		private void InitHomeMenuLookup()
		{
			_homeMenuLookup = new Dictionary<OrbmentHomeMenuType, HomeMenu>(OrbmentHomeMenuTypeComparer.CommInst);
			for (int i = 0; i < _homeMenus.Length; i++)
			{
				HomeMenu homeMenu = _homeMenus[i];
				if (_homeMenuLookup.ContainsKey(homeMenu.type))
				{
					Log.Warn("'{0}' menu already existed", homeMenu.type);
				}
				_homeMenuLookup[homeMenu.type] = homeMenu;
			}
			if (_homeMenuLookup.Count == 0)
			{
				Log.Error("No menu object found");
			}
		}

		private void InitHomeMenu(OrbmentHomeMenuType type)
		{
			HomeMenu value = null;
			if (!_homeMenuLookup.TryGetValue(type, out value))
			{
				Log.Error("'{0}' menu not found", type);
				return;
			}
			using (Dictionary<OrbmentHomeMenuType, HomeMenu>.Enumerator enumerator = _homeMenuLookup.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!(enumerator.Current.Value.menu == null))
					{
						enumerator.Current.Value.menu.SetGoActive(enumerator.Current.Key == value.type);
					}
				}
			}
		}

		private void OpenSubPanel(string subPanelName, Action action = null)
		{
			PanelUtil.CheckToLaunchPanel(subPanelName, PanelAnchor.Center, (action == null) ? new Action(DoNothing) : action, PanelControlOption.ActivePanel, -1);
		}

		private void DoNothing()
		{
		}

		private void CloseSubPanel(string subPanelName)
		{
			if ((bool)BR.GCorePanelMgr.GetPanel(subPanelName))
			{
				BR.GCorePanelMgr.ClosePanel(subPanelName);
			}
		}

		private void RemoveAllSubPanel()
		{
			if (!BR.IsShuttingdown && (bool)BR.GCorePanelMgr)
			{
				if ((bool)BR.GCorePanelMgr.GetPanel("panel_sub_orbment"))
				{
					BR.GCorePanelMgr.RemovePanel("panel_sub_orbment");
				}
				if ((bool)BR.GCorePanelMgr.GetPanel("panel_sub_orbment_slots"))
				{
					BR.GCorePanelMgr.RemovePanel("panel_sub_orbment_slots");
				}
				if ((bool)BR.GCorePanelMgr.GetPanel("panel_sub_orbment_inventory"))
				{
					BR.GCorePanelMgr.RemovePanel("panel_sub_orbment_inventory");
				}
			}
		}

		private void OpenStorage()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_storage", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void CbEnterUpgrade(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException == null)
			{
				BR.GCorePanelMgr.GetPanel<PanelTransmute>().EnterUpgrade(TransmuteType.Quartz);
			}
		}

		private void CbEnterRecreate(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException == null)
			{
				BR.GCorePanelMgr.GetPanel<PanelTransmute>().EnterRecreate(TransmuteType.Quartz);
			}
		}

		private void OpenUpgrade()
		{
			PanelUtil.LaunchPanel("panel_transmute", PanelAnchor.Center, CbEnterUpgrade, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OpenRecreate()
		{
			PanelUtil.LaunchPanel("panel_transmute", PanelAnchor.Center, CbEnterRecreate, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}
	}
}

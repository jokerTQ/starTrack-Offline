using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.CharExchang;
using Game.Gui.Component.CharExchange;
using Game.Player.Role;
using Game.Player.RoleShop;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelCharExchange : PanelBase
	{
		[SerializeField]
		private UIPlayTween _FadeIn;

		[SerializeField]
		private UIPlayTween _FadeOut;

		[SerializeField]
		private UILabel mPageInfo;

		[SerializeField]
		private GameObject[] mBtnShopTabs;

		[SerializeField]
		private GameObject[] mBtnPageSwitch;

		[SerializeField]
		private FreeCoupon mFreeCoupon;

		[SerializeField]
		private UICharExchangeNotifier mNotifier;

		[SerializeField]
		private UICharExchangeItem[] mCharArray;

		[SerializeField]
		private UICharExChangeCount _uiCharExChangeCount;

		[SerializeField]
		private RoleExpandButton _roleExpandButton;

		private static string _mstrOnCloseLaunch;

		private int nowPage;

		private int maxPage;

		private List<RoleShopData> curr_Resource;

		private R_DesignRoleForm roleTable;

		private EventDispatcher<PanelCharExchangeEvent> _event;

		private readonly int TWEEN_ENTER_PANEL = 1;

		private readonly int TWEEN_LEAVE_PANEL = 99;

		private Dictionary<int, List<UIPlayTween>> _uiTweens;

		public EventDispatcher<PanelCharExchangeEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelCharExchangeEvent>();
				}
				return _event;
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			InitUiTweens();
			int num = 0;
			for (num = 0; num < mBtnPageSwitch.Length; num++)
			{
				UIEventListener.Get(mBtnPageSwitch[num]).onClick = onClick_PageSwitch;
			}
			for (num = 0; num < mBtnShopTabs.Length; num++)
			{
				UIEventListener.Get(mBtnShopTabs[num]).onClick = onClick_ShopTab;
			}
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(Back);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			SingletonBase<PlayerRoleShop>.Instance.Event.AddNotExistListener(1, onUpdate_RoleShop);
			SingletonBase<PlayerRoleShop>.Instance.Event.AddNotExistListener(2, onGetVal_RoleShop);
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			if (mBtnPageSwitch.Length >= 2)
			{
				BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Right, delegate
				{
					onSwipe_PageSwitch(mBtnPageSwitch[1]);
				});
				BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Left, delegate
				{
					onSwipe_PageSwitch(mBtnPageSwitch[0]);
				});
			}
			_uiCharExChangeCount.Close();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			SingletonBase<PlayerRoleShop>.Instance.Event.RemoveExistListener(1, onUpdate_RoleShop);
			SingletonBase<PlayerRoleShop>.Instance.Event.RemoveExistListener(2, onGetVal_RoleShop);
			BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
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
			_uiTweens = new Dictionary<int, List<UIPlayTween>>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					_uiTweens[uIPlayTween.tweenGroup].Add(uIPlayTween);
					continue;
				}
				_uiTweens.Add(uIPlayTween.tweenGroup, new List<UIPlayTween> { uIPlayTween });
			}
			AddEventDelegate(TWEEN_LEAVE_PANEL, onClick_Leave);
		}

		private void AddEventDelegate(int id, EventDelegate.Callback callback)
		{
			for (int i = 0; i < _uiTweens[id].Count; i++)
			{
				EventDelegate.Add(_uiTweens[id][i].onFinished, callback);
			}
		}

		public static void SetAfterCloseLaunch(string strPanelName)
		{
			if (!string.IsNullOrEmpty(_mstrOnCloseLaunch) && !_mstrOnCloseLaunch.Equals(strPanelName, StringComparison.Ordinal) && BR.GDeveLog)
			{
				Debug.Log("panel_charexchange 重複設定不同的返回介面");
			}
			_mstrOnCloseLaunch = strPanelName;
		}

		private static void OnBackGachaPanelDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>();
			if (!panel.GetLockButton)
			{
				panel.StartPanel();
			}
		}

		public void OpenPanel()
		{
			BR.GPanelMgr.RegPureNeedShow("CharExchange");
			base.gameObject.SetGoActive(bActive: true);
			_uiTweens[TWEEN_ENTER_PANEL][0].Play(forward: true);
			SingletonBase<PlayerRoleShop>.Instance.RequestServerGetValidIds();
		}

		public UICharExChangeCount GetUICharExChange()
		{
			return _uiCharExChangeCount;
		}

		public void SortShop(int id, bool ascending)
		{
			if (ascending)
			{
				PlayerRoleShop.Ascend = 1;
			}
			else
			{
				PlayerRoleShop.Ascend = -1;
			}
			if (PlayerRoleShop.NowTab < PlayerRoleShop.RoleShopDatas.Count)
			{
				SingletonBase<PlayerRoleShop>.Instance.SortUseRule(PlayerRoleShop.NowTab, id + 1);
				refreshShop();
			}
		}

		private void init()
		{
			UIToggle component = mBtnShopTabs[0].GetComponent<UIToggle>();
			if (component != null)
			{
				component.Set(state: true);
			}
			getCurrentShopData(0);
		}

		private void getCurrentShopData(int index)
		{
			if (index < 0 || index >= PlayerRoleShop.RoleShopDatas.Count)
			{
				curr_Resource = null;
				resetShop();
				return;
			}
			PlayerRoleShop.NowTab = index;
			curr_Resource = PlayerRoleShop.RoleShopDatas[index];
			mFreeCoupon.SetCouponInfo(index);
			nowPage = 0;
			calculateMaxPage();
			SortShop(PlayerRoleShop.NowRuleID - 1, PlayerRoleShop.Ascend == 1);
		}

		private void resetShop()
		{
			for (int i = 0; i < mCharArray.Length; i++)
			{
				mCharArray[i].gameObject.SetGoActive(bActive: false);
			}
			mPageInfo.text = string.Empty;
			mFreeCoupon.Hide();
		}

		private void refreshShop()
		{
			int num = mCharArray.Length;
			int num2 = nowPage * num;
			int num3 = 0;
			int amount = mFreeCoupon.GetAmount();
			RoleData roleData = null;
			RoleShopData roleShopData = null;
			for (int i = 0; i < num; i++)
			{
				num3 = i + num2;
				if (num3 < curr_Resource.Count)
				{
					roleShopData = curr_Resource[num3];
					roleData = getLVMaxRole(roleShopData.RoleID, mCharArray[i].DummyRole);
					mCharArray[i].SetInfo(roleShopData.RoleID, roleShopData.HaveCount, roleShopData.NeedCount, amount, roleData, roleShopData, this);
					mCharArray[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					mCharArray[i].gameObject.SetGoActive(bActive: false);
				}
			}
			mPageInfo.text = $"{nowPage + 1} / {maxPage}";
			_roleExpandButton.ShowMember();
		}

		private void calculateMaxPage()
		{
			int num = mCharArray.Length;
			int num2 = curr_Resource.Count + (num - 1);
			maxPage = num2 / num;
			if (maxPage <= 0)
			{
				maxPage = 1;
			}
			if (nowPage >= maxPage)
			{
				nowPage = maxPage - 1;
			}
		}

		private RoleData getLVMaxRole(int rid, RoleData cOrigRow)
		{
			if (roleTable == null)
			{
				roleTable = RTDesignUtil.RoleForm;
			}
			R_DesignRoleRow row = roleTable.GetRow(rid);
			if (!row.IsAvailable())
			{
				return null;
			}
			R_DesignLevelRow row2 = RTDesignUtil.LevelForm.GetRow(row.LevelGroup);
			if (!row2.IsAvailable())
			{
				return null;
			}
			return SingletonBase<PlayerRole>.Instance.CreateDummyRole(rid, row2.LvMax, cOrigRow);
		}

		private void onClick_ShopTab(GameObject go)
		{
			int index = Array.IndexOf(mBtnShopTabs, go);
			getCurrentShopData(index);
		}

		private void onSwipe_PageSwitch(GameObject go)
		{
			if (!_uiCharExChangeCount.isActiveAndEnabled)
			{
				onClick_PageSwitch(go);
			}
		}

		private void onClick_PageSwitch(GameObject go)
		{
			int num = 0;
			int num2 = maxPage - 1;
			if (num2 > 0)
			{
				num = ((Array.IndexOf(mBtnPageSwitch, go) <= 0) ? ((nowPage + 1) % maxPage) : ((nowPage + num2) % maxPage));
				nowPage = num;
				refreshShop();
			}
		}

		private void onUpdate_RoleShop(RoleShopEvent e)
		{
			int iRowId = (int)e.EventArgs;
			string strRoleName = string.Empty;
			int iAvgHeadId = 0;
			Game.Player.Role.Utility.GetRoleModuleNameHead(iRowId, out strRoleName, out iAvgHeadId);
			mNotifier.Init(strRoleName, iAvgHeadId);
			refreshShop();
		}

		private void onGetVal_RoleShop(RoleShopEvent e)
		{
			BR.GPanelMgr.UnRegPureNeedShow("CharExchange");
			init();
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

		private void onClick_Leave()
		{
			base.gameObject.SetGoActive(bActive: false);
			mNotifier.gameObject.SetGoActive(bActive: false);
			BR.GCorePanelMgr.ClosePanel("panel_charexchange");
			DoLaunchReturn();
		}

		private void Back()
		{
			DoDisableCommBackground();
			onClick_Leave();
		}
	}
}

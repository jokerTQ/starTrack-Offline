using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Battle.SelectMenu;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Result
{
	public class UIBattleResult : MonoBehaviour
	{
		[SerializeField]
		private UISelectMenuCtrl _menuCtrl;

		[SerializeField]
		private UIPageFlip _pageFlip;

		[SerializeField]
		private List<UISwitch> _menus;

		[SerializeField]
		private UIPlayTween _battleRating;

		private UIPanel _panel;

		private UITeamMenu _teamMenu;

		private UISepithMenu _sepithMenu;

		private UIResultItemMenu _itemMenu;

		private UISwitch _currMenu;

		private int _lastPage;

		private int RateId
		{
			get
			{
				int num = 103 - Rate;
				if (num > 103)
				{
					return 103;
				}
				if (num < 100)
				{
					return 100;
				}
				return num;
			}
		}

		public int Rate { get; set; }

		public Action OnFinish { get; set; }

		public UITeamMenu TeamMenu
		{
			get
			{
				if (_teamMenu == null)
				{
					_teamMenu = GetUIMenu<UITeamMenu>();
				}
				return _teamMenu;
			}
		}

		public UISepithMenu SepithMenu
		{
			get
			{
				if (_sepithMenu == null)
				{
					_sepithMenu = GetUIMenu<UISepithMenu>();
				}
				return _sepithMenu;
			}
		}

		public UIResultItemMenu ItemMenu
		{
			get
			{
				if (_itemMenu == null)
				{
					_itemMenu = GetUIMenu<UIResultItemMenu>();
				}
				return _itemMenu;
			}
		}

		public void Play()
		{
			_panel.alpha = 1f;
			_battleRating.tweenGroup = RateId;
			_battleRating.Play(forward: true);
			_menuCtrl.OnClickCB = OnMenuClick;
			_menuCtrl.PlayIn();
			_pageFlip.gameObject.SetGoActive(bActive: true);
			ShowMenu();
		}

		public void Reset()
		{
			_panel.alpha = 0f;
			_battleRating.tweenGroup = 0;
			_menuCtrl.OnClickCB = null;
			_pageFlip.RemoveCallBack(OnChangePage);
			_pageFlip.ToFirstPage();
			_pageFlip.gameObject.SetGoActive(bActive: false);
			Rate = 0;
		}

		private void Awake()
		{
			_pageFlip.gameObject.SetGoActive(bActive: false);
			_panel = GetComponent<UIPanel>();
			_panel.alpha = 0f;
		}

		private void OnEnable()
		{
			BR.GPanelMgr.DoAllReturnFunc();
			BR.GPanelMgr.SetCommObj(PanelCommObj.PnlSettingBtn, isShow: false);
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Right, _pageFlip.Previous);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Left, _pageFlip.Next);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
		}

		private void OnDestroy()
		{
			_teamMenu = null;
			_sepithMenu = null;
			_itemMenu = null;
			_currMenu = null;
			OnFinish = null;
		}

		private void OnMenuClick()
		{
			_teamMenu.Skip();
			OnFinish.SafeInvoke();
		}

		private void ShowMenu()
		{
			_currMenu = _menus[_pageFlip.Page];
			_currMenu.OnInFinish = OnMenuInFinish;
			_currMenu.PlayIn();
		}

		private void OnMenuInFinish()
		{
			_currMenu.OnInFinish = null;
			if (!_pageFlip.IsLastPage && _menus[_pageFlip.Page + 1].NeedShow)
			{
				_currMenu.OnOutFinish = OnMenuOutFinish;
				_currMenu.PlayOut();
			}
			else
			{
				_lastPage = _pageFlip.Page;
				_pageFlip.Active = true;
				_pageFlip.AddCallBack(OnChangePage);
			}
		}

		private void OnMenuOutFinish()
		{
			_currMenu.OnOutFinish = null;
			_pageFlip.Next();
			ShowMenu();
		}

		private void OnChangePage()
		{
			if (_pageFlip.IsLastPage && _lastPage == _pageFlip.Page)
			{
				OnFinish.SafeInvoke();
			}
			else if (!_menus[_pageFlip.Page].NeedShow)
			{
				bool flag = _pageFlip.Page > _lastPage;
				_lastPage = _pageFlip.Page;
				if (flag)
				{
					_pageFlip.Next();
				}
				else
				{
					_pageFlip.Previous();
				}
			}
			else
			{
				_lastPage = _pageFlip.Page;
				_currMenu.OnOutFinish = OnCurrMenuTweenOut;
				_currMenu.PlayOut();
			}
		}

		private void OnCurrMenuTweenOut()
		{
			_currMenu = _menus[_pageFlip.Page];
		}

		private T GetUIMenu<T>() where T : UISwitch
		{
			for (int i = 0; i < _menus.Count; i++)
			{
				if ((bool)(_menus[i] as T))
				{
					return (T)_menus[i];
				}
			}
			return (T)null;
		}
	}
}

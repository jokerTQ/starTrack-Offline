#define LOG_DEBUG
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Mailbox;
using Game.Player.Friend;
using Game.Player.Mail;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelMailbox : PanelBase
	{
		public const int TAB_MAILBOX = 0;

		public const int TAB_INVITATION = 1;

		public const int TAB_REQUEST = 2;

		[SerializeField]
		private UIMailboxApplication mApplication;

		[SerializeField]
		private UIMailboxInvitation mInvitation;

		[SerializeField]
		private UIMailboxMailList mMailList;

		[SerializeField]
		private UIToggle[] _toggles;

		[SerializeField]
		private UIButton[] _tabBtns;

		public GameObject[] notifications;

		private readonly int tweenPlayEnter = 1;

		private readonly int tweenPlayExit = 99;

		private readonly int tweenCloseMailDetail = 119;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private EventDispatcher<PanelMailboxEvent> _event;

		private bool _awaked;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		public EventDispatcher<PanelMailboxEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelMailboxEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
			if (!_awaked)
			{
				_awaked = true;
				InitUiTweens();
				mApplication.Chk_Notification = chk_NewWaiting;
				mInvitation.Chk_Notification = chk_NewAppls;
				mMailList.Chk_Notification = chk_NewMails;
			}
		}

		protected override void OnPanelStart()
		{
			EventDelegate.Add(_tabBtns[0].onClick, MailboxOnClick);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(Exit, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			resetToggle();
			mMailList.CloseMailDetail();
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
			if (customParameters != null && customParameters.Length > 0)
			{
				int tab = (int)customParameters[0];
				SetTab(tab);
			}
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			mMailList.SetAlpha(1f);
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
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
		}

		public void SetTab(int tabIndex)
		{
			for (int i = 0; i < _toggles.Length; i++)
			{
				_toggles[i].optionCanBeNone = true;
				_toggles[i].value = i == tabIndex;
				_toggles[i].optionCanBeNone = false;
			}
		}

		private void Exit()
		{
			DoDisableCommBackground();
			BR.GCorePanelMgr.ClosePanel("panel_mailbox");
		}

		private void resetToggle()
		{
			for (int i = 0; i < notifications.Length; i++)
			{
				notifications[i].SetGoActive(bActive: false);
			}
			chk_NewMails();
			chk_NewAppls();
		}

		private void chk_NewMails()
		{
			if (BR.GDeveLog)
			{
				Log.Debug("mail count {0}", SingletonBase<PlayerMail>.Instance.UnreadMailCount);
			}
			if (SingletonBase<PlayerMail>.Instance.UnreadMailCount > 0)
			{
				notifications[0].SetGoActive(bActive: true);
			}
			else
			{
				notifications[0].SetGoActive(bActive: false);
			}
		}

		private void chk_NewAppls()
		{
			if (PlayerFriend.applys != null)
			{
				if (PlayerFriend.applys.Count > 0)
				{
					notifications[1].SetGoActive(bActive: true);
				}
				else
				{
					notifications[1].SetGoActive(bActive: false);
				}
			}
		}

		private void chk_NewWaiting()
		{
			if (PlayerFriend.waitings != null)
			{
				if (PlayerFriend.waitings.Count > 0)
				{
					notifications[2].SetGoActive(bActive: true);
				}
				else
				{
					notifications[2].SetGoActive(bActive: false);
				}
			}
		}

		private void MailboxOnClick()
		{
			mMailList.CloseMailDetail();
		}
	}
}

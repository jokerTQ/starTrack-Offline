using System;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberInfo : MonoBehaviour
	{
		private const int IDX_MEMBER = 0;

		private const int IDX_APPLICANT = 1;

		private const int IDX_LOG = 2;

		private const int IDX_DEFINE = 3;

		[SerializeField]
		private GameObject[] mTabConsole;

		[SerializeField]
		private UIGuildMemberMgr m_MemberMgr;

		[SerializeField]
		private UIGuildMemberApply m_MemberApply;

		[SerializeField]
		private UIGuildMemberLog m_MemberLog;

		[SerializeField]
		private UIGuildPageSwitch m_PageSwitch;

		[SerializeField]
		private GameObject _goApplyNotification;

		private GuildMemberConsoleBase nowConsole;

		private bool IsPresident => SingletonBase<PlayerGuild>.Instance.SelfGuildRank == GuildRank.President;

		public void Init()
		{
			mTabConsole[3].SetGoActive(IsPresident);
			UIToggle component = mTabConsole[0].GetComponent<UIToggle>();
			if (component != null)
			{
				component.Set(state: true);
			}
			m_PageSwitch.CurrPage = 0;
			nowConsole = m_MemberMgr;
			nowConsole.Init();
		}

		public void Refresh()
		{
			mTabConsole[3].SetGoActive(IsPresident);
			if (nowConsole != null)
			{
				nowConsole.Refresh();
				m_PageSwitch.Setting(nowConsole.ItemAmount, nowConsole.DataTotally);
				m_PageSwitch.Refresh_Page();
			}
		}

		private void onSwitch_Page()
		{
			if (nowConsole != null)
			{
				nowConsole.OnSwitchPage(m_PageSwitch.CurrPage);
			}
		}

		private void onClick_Tab(GameObject go)
		{
			switch (Array.IndexOf(mTabConsole, go))
			{
			case 0:
				nowConsole = m_MemberMgr;
				break;
			case 1:
				nowConsole = m_MemberApply;
				break;
			case 2:
				nowConsole = m_MemberLog;
				break;
			default:
				nowConsole = m_MemberMgr;
				break;
			}
			m_PageSwitch.CurrPage = 0;
			nowConsole.Init();
		}

		private void RefreshApplyNotification(GuildEvent evt)
		{
			if (SingletonBase<PlayerGuild>.Instance.ApplyChecked)
			{
				_goApplyNotification.SetGoActive(bActive: false);
				return;
			}
			GuildInfo myGuild = SingletonBase<PlayerGuild>.Instance.MyGuild;
			if (myGuild == null || myGuild.Applys == null)
			{
				_goApplyNotification.SetGoActive(bActive: false);
			}
			else
			{
				_goApplyNotification.SetGoActive(myGuild.Applys.Count > 0);
			}
		}

		private void Awake()
		{
			m_PageSwitch.CB_PageRefresh = onSwitch_Page;
			for (int i = 0; i < mTabConsole.Length; i++)
			{
				UIEventListener.Get(mTabConsole[i]).onClick = onClick_Tab;
			}
		}

		private void OnEnable()
		{
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Down, m_PageSwitch.DoBackwardPage);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Up, m_PageSwitch.DoForwardPage);
			SingletonBase<PlayerGuild>.Instance.Event.AddNotExistListener(4, RefreshApplyNotification);
			RefreshApplyNotification(null);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
				SingletonBase<PlayerGuild>.Instance.Event.RemoveExistListener(4, RefreshApplyNotification);
			}
		}
	}
}

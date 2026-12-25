using System;
using Game.Core.Common;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberMgr : MonoBehaviour, GuildMemberConsoleBase
	{
		private const string LOADING_LOCK_KEY = "UIGuildMemberMgr";

		[SerializeField]
		private UIGuildMemberMgrItem[] m_MemberItems;

		[SerializeField]
		private RankSwitch m_RankSwitch;

		private GuildMember[] mMembers;

		private int mItems;

		private int mTotlally;

		public int ItemAmount => mItems;

		public int DataTotally => mTotlally;

		public void Init()
		{
			mItems = m_MemberItems.Length;
			reset();
			SingletonBase<PlayerGuild>.Instance.RequestMemberList();
		}

		public void Refresh()
		{
			mTotlally = SingletonBase<PlayerGuild>.Instance.MyGuild.Members.Count;
			mMembers = new GuildMember[mTotlally];
			SingletonBase<PlayerGuild>.Instance.MyGuild.Members.Values.CopyTo(mMembers, 0);
			Array.Sort(mMembers, ComparisonMethod);
			BR.GPanelMgr.UnRegPureNeedShow("UIGuildMemberMgr");
		}

		public void OnSwitchPage(int page)
		{
			int num = 0;
			for (int i = 0; i < mItems; i++)
			{
				num = mItems * page + i;
				if (num >= mTotlally)
				{
					m_MemberItems[i].SetActive(active: false);
					continue;
				}
				m_MemberItems[i].SetActive(active: true);
				m_MemberItems[i].Init(mMembers[num]);
			}
		}

		private int ComparisonMethod(GuildMember x, GuildMember y)
		{
			int num = y.Rank.CompareTo(x.Rank);
			if (num != 0)
			{
				return num;
			}
			num = y.ALV.CompareTo(x.ALV);
			if (num != 0)
			{
				return num;
			}
			return x.Name.CompareTo(y.Name);
		}

		private void reset()
		{
			for (int i = 0; i < m_MemberItems.Length; i++)
			{
				m_MemberItems[i].SetActive(active: false);
			}
		}

		private void onClick_ShowSwitch(GameObject go)
		{
			UIGuildMemberMgrItem component = go.GetComponent<UIGuildMemberMgrItem>();
			if (component != null)
			{
				m_RankSwitch.SetMemberData(component.UID);
			}
			else
			{
				m_RankSwitch.SetActive(active: false);
			}
		}

		private void Awake()
		{
			for (int i = 0; i < m_MemberItems.Length; i++)
			{
				UIEventListener.Get(m_MemberItems[i].gameObject).onClick = onClick_ShowSwitch;
			}
		}

		private void OnEnable()
		{
			m_RankSwitch.Init();
		}
	}
}

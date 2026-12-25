using Game.Core.Common;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberLog : MonoBehaviour, GuildMemberConsoleBase
	{
		[SerializeField]
		private UIGuildMemberInfo m_UIParent;

		[SerializeField]
		private UIGuildMemberLogItem[] m_LogItems;

		private GuildLogInfo[] mLogs;

		private int mItems;

		private int mTotlally;

		public int ItemAmount => mItems;

		public int DataTotally => mTotlally;

		public void Init()
		{
			mItems = m_LogItems.Length;
			m_UIParent.Refresh();
		}

		public void Refresh()
		{
			mTotlally = SingletonBase<PlayerGuild>.Instance.MyGuild.listLog.Count;
			mLogs = new GuildLogInfo[mTotlally];
			SingletonBase<PlayerGuild>.Instance.MyGuild.listLog.CopyTo(mLogs);
		}

		public void OnSwitchPage(int page)
		{
			int num = 0;
			for (int i = 0; i < mItems; i++)
			{
				num = mTotlally - (mItems * page + i);
				if (num < 1)
				{
					m_LogItems[i].SetActive(active: false);
					continue;
				}
				m_LogItems[i].SetActive(active: true);
				m_LogItems[i].Init(mLogs[num - 1]);
			}
		}
	}
}

using Game.Core.Common;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberApply : MonoBehaviour, GuildMemberConsoleBase
	{
		[SerializeField]
		private UIGuildMemberApplyItem[] m_ApplyItems;

		private GuildMember[] mApplys;

		private int mItems;

		private int mTotlally;

		public int ItemAmount => mItems;

		public int DataTotally => mTotlally;

		public void Init()
		{
			mItems = m_ApplyItems.Length;
			reset();
			SingletonBase<PlayerGuild>.Instance.ApplyChecked = true;
			SingletonBase<PlayerGuild>.Instance.RequestApplyList();
		}

		public void Refresh()
		{
			mTotlally = SingletonBase<PlayerGuild>.Instance.MyGuild.Applys.Count;
			mApplys = new GuildMember[mTotlally];
			SingletonBase<PlayerGuild>.Instance.MyGuild.Applys.Values.CopyTo(mApplys, 0);
		}

		public void OnSwitchPage(int page)
		{
			int num = 0;
			for (int i = 0; i < mItems; i++)
			{
				num = mItems * page + i;
				if (num >= mTotlally)
				{
					m_ApplyItems[i].SetActive(active: false);
					continue;
				}
				m_ApplyItems[i].SetActive(active: true);
				m_ApplyItems[i].Init(mApplys[num], Check_LOA());
			}
		}

		private bool Check_LOA()
		{
			if (SingletonBase<PlayerGuild>.Instance.SelfGuildRank > GuildRank.Elder)
			{
				return true;
			}
			return false;
		}

		private void reset()
		{
			for (int i = 0; i < m_ApplyItems.Length; i++)
			{
				m_ApplyItems[i].SetActive(active: false);
			}
		}
	}
}

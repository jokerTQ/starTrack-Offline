using System;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Player.Friend;
using Game.Player.General;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberMgrItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_PlayerName;

		[SerializeField]
		private UILabel m_PlayerLV;

		[SerializeField]
		private UILabel m_MemberRank;

		[SerializeField]
		private UILabel _contribution;

		[SerializeField]
		private UILabel m_OnlineStatus;

		[SerializeField]
		private UIButton _memberBtn;

		private GuildMember mPersonalData;

		public string UID => mPersonalData.UID;

		public Vector3 HotPoint => m_MemberRank.transform.position;

		private void OnEnable()
		{
			EventDelegate.Add(_memberBtn.onClick, OnMemberClick);
		}

		private void OnDisable()
		{
			EventDelegate.Remove(_memberBtn.onClick, OnMemberClick);
		}

		public void Init(GuildMember data)
		{
			if (data == null)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			mPersonalData = data;
			m_PlayerName.text = data.Name;
			m_PlayerLV.text = data.ALV.ToString();
			SetRank(data.Rank);
			if (data.Contribution > 9999)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(Math.Round((float)data.Contribution / 10000f, 1)).Append("万");
				_contribution.text = stringBuilder.ToString();
			}
			else
			{
				_contribution.text = data.Contribution.ToString();
			}
			onlineTime();
		}

		public void SetRank(GuildRank rank)
		{
			int num = 0;
			switch (rank)
			{
			case GuildRank.President:
				num = 0;
				break;
			case GuildRank.VicePresident:
				num = 1;
				break;
			case GuildRank.Elder:
				num = 2;
				break;
			case GuildRank.Officer:
				num = 3;
				break;
			case GuildRank.Elite:
				num = 4;
				break;
			default:
				num = 5;
				break;
			}
			m_MemberRank.text = SingletonBase<PlayerGuild>.Instance.GetMemberRankLabel(num + 1);
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetGoActive(active);
		}

		private void onlineTime()
		{
			string empty = string.Empty;
			if (mPersonalData.OnlineTime == 0)
			{
				empty = CommonUtil.GetText(2001218);
			}
			else
			{
				double value = mPersonalData.OnlineTime;
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(value);
				TimeSpan timeSpan = new TimeSpan(DateTime.UtcNow.Ticks);
				TimeSpan timeSpan2 = timeSpan.Subtract(new TimeSpan(dateTime.Ticks));
				if (timeSpan2.TotalHours < 23.0)
				{
					empty = string.Format(CommonUtil.GetText(2001215), (int)timeSpan2.TotalHours + 1);
				}
				else if (timeSpan2.TotalDays < 30.0)
				{
					empty = string.Format(CommonUtil.GetText(2001216), (int)timeSpan2.TotalDays + 1);
				}
				else
				{
					int num = (int)timeSpan2.TotalDays / 30;
					empty = string.Format(CommonUtil.GetText(2001217), num);
				}
			}
			m_OnlineStatus.text = empty;
		}

		private void OnMemberClick()
		{
			if (mPersonalData.UID != SingletonBase<PlayerGeneral>.Instance.Uid)
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerQueryPlayer(mPersonalData.UID);
			}
		}
	}
}

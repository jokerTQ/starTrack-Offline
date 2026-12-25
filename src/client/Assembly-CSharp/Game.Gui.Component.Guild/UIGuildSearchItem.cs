using Game.Common;
using Game.Design;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildSearchItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_TxtName;

		[SerializeField]
		private UILabel m_TxtLevel;

		[SerializeField]
		private UILabel m_TxtLeader;

		[SerializeField]
		private UILabel m_TxtMembers;

		[SerializeField]
		private GameObject m_TipApply;

		private GuildSimpleInfo guildData;

		public void Init(string aUid, GuildSimpleInfo data)
		{
			guildData = data;
			if (guildData != null)
			{
				m_TxtName.text = guildData.Name;
				m_TxtLevel.text = guildData.Level.ToString();
				m_TxtLeader.text = guildData.OwnerName;
				int skillID = RTDesignUtil.GuildForm.BuildMap[1][(int)guildData.Level].skillID;
				m_TxtMembers.text = string.Format(CommonUtil.GetText(2001204), guildData.MemberCount, skillID);
				if (guildData.UID == aUid)
				{
					m_TipApply.SetGoActive(bActive: true);
				}
				else
				{
					m_TipApply.SetGoActive(bActive: false);
				}
			}
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetGoActive(active);
		}
	}
}

using System;
using Defines;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberLogItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_TxtTime;

		[SerializeField]
		private UILabel m_TxtLog;

		public void Init(GuildLogInfo log)
		{
			if (log == null)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			m_TxtTime.text = getTime(log.time);
			m_TxtLog.text = log.eventLog;
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetGoActive(active);
		}

		private string getTime(uint time)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(time).AddHours((BR.Lang != E_Lang.Jp) ? 8 : 9);
			return $"{dateTime:yyyy MM/dd HH:mm}";
		}
	}
}

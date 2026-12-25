using System;
using System.Globalization;
using Game.Core.Common;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildBulletin : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_LastUptime;

		[SerializeField]
		private GameObject m_BtnEditor;

		[SerializeField]
		private GameObject m_BtnConfirm;

		[SerializeField]
		private GameObject m_BtnCancle;

		[SerializeField]
		private UIBulletinEditor m_BulletinEditor;

		public void RefreshOfficialInfo()
		{
			if (SingletonBase<PlayerGuild>.Instance.MyGuild.EditTime == 0)
			{
				m_LastUptime.text = string.Empty;
			}
			else
			{
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(SingletonBase<PlayerGuild>.Instance.MyGuild.EditTime).AddHours(BR.TimeZone);
				IFormatProvider formatProvider = new CultureInfo(BR.SystemCode);
				m_LastUptime.text = dateTime.ToString("dddd yyyy/MM/dd HH:mm:ss", formatProvider);
			}
			string comment = SingletonBase<PlayerGuild>.Instance.MyGuild.Comment;
			m_BulletinEditor.SetOfficialInfo(comment);
			if (SingletonBase<PlayerGuild>.Instance.IsLeader)
			{
				m_BtnEditor.SetGoActive(bActive: true);
			}
			else
			{
				m_BtnEditor.SetGoActive(bActive: false);
			}
		}

		public void Init()
		{
			RefreshOfficialInfo();
			m_BulletinEditor.SwitchOfficial();
		}

		private void OnEditorClick(GameObject go)
		{
			m_BulletinEditor.SwitchEditor();
		}

		private void OnSaveClick(GameObject go)
		{
			string newOfficial = m_BulletinEditor.GetNewOfficial();
			if (!string.IsNullOrEmpty(newOfficial))
			{
				SingletonBase<PlayerGuild>.Instance.RequestServerEditInter(EditType.COMMENT, newOfficial);
				m_BulletinEditor.SwitchOfficial();
			}
		}

		private void OnCancelClick(GameObject go)
		{
			m_BulletinEditor.SwitchOfficial();
		}

		private void Awake()
		{
			UIEventListener.Get(m_BtnEditor).onClick = OnEditorClick;
			UIEventListener.Get(m_BtnConfirm).onClick = OnSaveClick;
			UIEventListener.Get(m_BtnCancle).onClick = OnCancelClick;
			m_BulletinEditor.SwitchOfficial();
		}
	}
}

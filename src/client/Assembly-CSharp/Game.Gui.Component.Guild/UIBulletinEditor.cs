using System;
using Game.Gui.Component.BraceInput;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	[Serializable]
	public class UIBulletinEditor
	{
		[SerializeField]
		private GameObject m_OfficialBoard;

		[SerializeField]
		private GameObject m_EditorBoard;

		[SerializeField]
		private UILabel m_OfficialInfo;

		[SerializeField]
		private BRInput m_EditorInfo;

		public void SwitchOfficial()
		{
			m_OfficialBoard.SetGoActive(bActive: true);
			m_EditorBoard.SetGoActive(bActive: false);
		}

		public void SwitchEditor()
		{
			m_OfficialBoard.SetGoActive(bActive: false);
			m_EditorInfo.value = m_OfficialInfo.text;
			m_EditorInfo.SaveValue();
			m_EditorBoard.SetGoActive(bActive: true);
		}

		public void SetOfficialInfo(string info)
		{
			if (string.IsNullOrEmpty(info))
			{
				info = string.Empty;
			}
			m_OfficialInfo.text = info;
		}

		public string GetNewOfficial()
		{
			m_EditorInfo.Submit();
			return m_EditorInfo.value.ToString();
		}
	}
}

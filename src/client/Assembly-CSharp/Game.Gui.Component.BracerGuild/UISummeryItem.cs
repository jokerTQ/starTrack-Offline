using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UISummeryItem : MonoBehaviour
	{
		private int m_partNum = -1;

		private int m_questId = -1;

		public int partNum
		{
			get
			{
				return m_partNum;
			}
			set
			{
				m_partNum = value;
			}
		}

		public int questId
		{
			get
			{
				return m_questId;
			}
			set
			{
				m_questId = value;
			}
		}
	}
}

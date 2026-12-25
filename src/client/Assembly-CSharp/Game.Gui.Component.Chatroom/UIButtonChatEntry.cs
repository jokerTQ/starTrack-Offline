using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIButtonChatEntry : MonoBehaviour
	{
		[SerializeField]
		private PanelAnchor m_chatAnchar;

		private GameObject m_btn;

		private int chatLayer = -1;

		private void onClick_Switcher(GameObject go)
		{
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			if (panel.ChatRoomType != PanelChat.ShowType.Hide)
			{
				panel.OnCloseChatRoomClick();
			}
			else
			{
				panel.ChatRoomType = PanelChat.ShowType.Show;
			}
		}

		private void Start()
		{
			m_btn = base.gameObject;
			UIEventListener.Get(m_btn).onClick = onClick_Switcher;
		}
	}
}

using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Common
{
	public class GlobalChatroomHandler : MonoBehaviour
	{
		private bool isEditor;

		private PanelChat m_Chatroom;

		private void Update()
		{
			if (!isEditor)
			{
				return;
			}
			if (m_Chatroom == null)
			{
				m_Chatroom = BR.GCorePanelMgr.GetPanel<PanelChat>();
			}
			if (Input.GetKey(KeyCode.LeftAlt) && Input.GetKeyDown(KeyCode.X))
			{
				if (m_Chatroom.isActiveAndEnabled)
				{
					BR.GCorePanelMgr.ClosePanel("panel_main_chat");
				}
				else
				{
					BR.GCorePanelMgr.LaunchPanel("panel_main_chat", PanelAnchor.Top_Right, PanelControlOption.ActivePanel, 490, PanelGroup.GameTopUI);
				}
			}
		}

		private void Awake()
		{
			isEditor = false;
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
			}
		}
	}
}

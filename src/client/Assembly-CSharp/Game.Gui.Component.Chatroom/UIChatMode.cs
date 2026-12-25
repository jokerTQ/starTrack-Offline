using Game.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIChatMode : MonoBehaviour
	{
		public ChatMode chatMode;

		private void OnEnable()
		{
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>();
			panel.SetChatMode(chatMode);
		}
	}
}

using Game.Gui.Component.Common;
using Game.Gui.UIBasse;

namespace Game.Gui.Component.Chatroom
{
	public class UIEmojiList : UIAutoCreateListBase
	{
		public UIPage uiPage;

		protected override void OnListAwake()
		{
			uiPage.Init(18, 31, OnPageChange);
		}

		public void OpenPanel()
		{
			base.gameObject.SetGoActive(bActive: true);
			ShowData(18);
		}

		private void OnPageChange()
		{
			ShowData(18);
		}
	}
}

using Game.Gui.Panel;
using Game.Gui.UIBasse;
using Game.Player.ChatRoom;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIEmojiSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UISprite _emojiSprite;

		private UIEmojiList _uiEmojiList;

		private void Awake()
		{
			UIEventListener.Get(base.gameObject).onClick = OnOwnButtonClick;
		}

		protected override void ShowData(bool isUpdate)
		{
			_uiEmojiList = uIStableListBase.GetComponent<UIEmojiList>();
			int realDataIndex = _uiEmojiList.uiPage.GetRealDataIndex(slotIndex);
			if (realDataIndex >= 31)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			_emojiSprite.spriteName = GetOwnEmojiSpriteName();
		}

		private string GetOwnEmojiSpriteName()
		{
			return string.Format("{0}{1}", "MK_", GetOwnEmojiNum());
		}

		private void OnOwnButtonClick(GameObject go)
		{
			_uiEmojiList.Close(null);
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>();
			panel.SendSpecialMessage(ChatMsgType.emoji, GetOwnEmojiNum(), string.Empty);
		}

		private string GetOwnEmojiNum()
		{
			int realDataIndex = _uiEmojiList.uiPage.GetRealDataIndex(slotIndex);
			return $"{realDataIndex + 1:000}";
		}
	}
}

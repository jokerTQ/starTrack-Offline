using Game.Design;
using Game.Player.ChatRoom;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramRoomItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mID;

		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mHolder;

		[SerializeField]
		private UILabel mTag;

		[SerializeField]
		private UILabel mMemberAmount;

		private R_DesignTextForm textTable;

		public int index;

		public void SetInfo(ChatRoom room, bool hasOwnerName)
		{
			mID.text = room.RID;
			mName.text = room.Name;
			mHolder.text = ((!hasOwnerName) ? room.ADText : room.ADText);
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			mTag.text = textTable.GetText(7110 + room.Tag);
			mMemberAmount.text = room.MemberCount.ToString();
		}
	}
}

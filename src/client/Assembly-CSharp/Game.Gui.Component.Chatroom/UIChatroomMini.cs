using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Player.ChatRoom;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIChatroomMini : MonoBehaviour
	{
		[SerializeField]
		private PanelChat mPanelChat;

		[SerializeField]
		private BRTableManager mTableMgr;

		private int currentIndex;

		private R_DesignTextForm textTable;

		public void Init()
		{
			currentIndex = 0;
		}

		public void ChangeChannel(string rid)
		{
			currentIndex = 0;
			mTableMgr.Reset();
			UpdateChatroomData(rid, isChange: true);
		}

		public void UpdateChatroomData(string rid, bool isChange = false)
		{
			List<ChatMsgInfo> channelMsgInfoList = SingletonBase<PlayerChatRoom>.Instance.GetChannelMsgInfoList(rid);
			if (channelMsgInfoList.Count > 100 && isChange)
			{
				currentIndex = channelMsgInfoList.Count - 100;
			}
			if (currentIndex > channelMsgInfoList.Count)
			{
				currentIndex = 0;
			}
			List<ChatMsgInfo> range = channelMsgInfoList.GetRange(currentIndex, channelMsgInfoList.Count - currentIndex);
			for (int i = 0; i < range.Count; i++)
			{
				refreshChatroom(i + currentIndex, range[i]);
			}
			currentIndex = channelMsgInfoList.Count;
			mTableMgr.Reposition();
		}

		private void refreshChatroom(int id, ChatMsgInfo info)
		{
			GameObject gameObject = mTableMgr.AddNewItem();
			UIChatroomMessageItem component = gameObject.GetComponent<UIChatroomMessageItem>();
			string showMsg = getShowMsg(info);
			component.SetInfo(id.ToString(), info.uid, info.name, showMsg, info.time, 0, mTableMgr.GetScrollPanelSize());
		}

		private string getShowMsg(ChatMsgInfo info)
		{
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			if (info.uid == string.Empty)
			{
				return string.Format(textTable.GetRow(7309).Text, info.bbcode, info.msg);
			}
			string arg = info.name;
			if (info.pname != null && info.pname != string.Empty)
			{
				arg = $"{info.name}({info.pname})";
			}
			else if (info.area >= 0)
			{
				arg = $"{info.name}({CommonUtil.AreaName((int)info.area)})";
			}
			return string.Format(textTable.GetRow(7306).Text, info.bbcode, arg, info.msg);
		}
	}
}

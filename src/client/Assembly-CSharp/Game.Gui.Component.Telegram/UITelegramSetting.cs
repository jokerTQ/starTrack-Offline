using System;
using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.ChatRoom;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramSetting : MonoBehaviour
	{
		private const int PAGE_ITEM_AMOUNT = 4;

		[SerializeField]
		private UILabel mRoomPage;

		[SerializeField]
		private GameObject[] mBtnPageSwitch;

		[SerializeField]
		private UITelegramRoomItem[] mRoomArray;

		private int maxPage;

		private int currentPage;

		private List<ChatRoom> chatrooms;

		public void Init()
		{
			chatrooms = PlayerChatRoom.MyChatRooms;
			if (chatrooms == null)
			{
				chatrooms = new List<ChatRoom>();
			}
			currentPage = 0;
			calculateMaxPage();
			refreshRoom();
		}

		private void refreshRoom()
		{
			int num = 0;
			int i = currentPage * 4;
			ChatRoom chatRoom = null;
			resetPage();
			for (; i < chatrooms.Count; i++)
			{
				chatRoom = chatrooms[i];
				if (chatRoom != null)
				{
					mRoomArray[num].SetInfo(chatRoom, hasOwnerName: true);
					mRoomArray[num].index = i;
					mRoomArray[num].gameObject.SetGoActive(bActive: true);
					num++;
				}
				if (num >= 4)
				{
					break;
				}
			}
			mRoomPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void calculateMaxPage()
		{
			int num = chatrooms.Count + 3;
			maxPage = num / 4;
			if (maxPage <= 0)
			{
				maxPage = 1;
			}
			if (currentPage >= maxPage)
			{
				currentPage = maxPage - 1;
			}
			mRoomPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void resetPage()
		{
			for (int i = 0; i < mRoomArray.Length; i++)
			{
				mRoomArray[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void OnClick_RoomSelection(GameObject go)
		{
			UITelegramRoomItem room = go.GetComponent<UITelegramRoomItem>();
			if (!(room == null))
			{
				PanelUtil.CheckToLaunchPanel("panel_telegram", PanelAnchor.Center, delegate
				{
					PanelTelegram panel = BR.GCorePanelMgr.GetPanel<PanelTelegram>("panel_telegram");
					panel.SettingGuestInfo(chatrooms[room.index]);
				}, PanelControlOption.ActivePanel, -1);
			}
		}

		private void OnClick_PageSwitch(GameObject go)
		{
			int num = 0;
			int num2 = maxPage - 1;
			if (num2 > 0)
			{
				num = ((Array.IndexOf(mBtnPageSwitch, go) <= 0) ? ((currentPage + 1) % maxPage) : ((currentPage + num2) % maxPage));
				currentPage = num;
				refreshRoom();
			}
		}

		private void Awake()
		{
			int num = 0;
			for (num = 0; num < mRoomArray.Length; num++)
			{
				UIEventListener.Get(mRoomArray[num].gameObject).onClick = OnClick_RoomSelection;
			}
			for (num = 0; num < mBtnPageSwitch.Length; num++)
			{
				UIEventListener.Get(mBtnPageSwitch[num]).onClick = OnClick_PageSwitch;
			}
		}
	}
}

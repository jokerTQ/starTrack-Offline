#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BraceInput;
using Game.Gui.Panel;
using Game.Player.ChatRoom;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramApply : MonoBehaviour
	{
		private const int PAGE_ITEM_AMOUNT = 4;

		[SerializeField]
		private UILabel _roomPage;

		[SerializeField]
		private BRInput _roomInput;

		[SerializeField]
		private UIButton _btnSearch;

		[SerializeField]
		private UIPanel _filterMeun;

		[SerializeField]
		private GameObject[] _btnPageSwitch;

		[SerializeField]
		private GameObject[] _togTagSelection;

		[SerializeField]
		private UITelegramRoomItem[] _roomArray;

		private int nowTag;

		private int maxPage;

		private int currentPage;

		private List<ChatRoom> chatrooms;

		public void Init()
		{
			_filterMeun.alpha = 0f;
		}

		public void SetSearchRoom(List<ChatRoom> list)
		{
			if (base.gameObject.activeSelf)
			{
				currentPage = 0;
				chatrooms = list;
				filterMyChatroom();
				calculateMaxPage();
				refreshRoom();
			}
		}

		public void UpdateSearchRoom()
		{
			filterMyChatroom();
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
					_roomArray[num].SetInfo(chatRoom, hasOwnerName: false);
					_roomArray[num].index = i;
					_roomArray[num].gameObject.SetGoActive(bActive: true);
					num++;
				}
				if (num >= 4)
				{
					break;
				}
			}
			_roomPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void filterMyChatroom()
		{
			if (chatrooms == null)
			{
				Log.Debug("Resource is null !!!");
				chatrooms = new List<ChatRoom>();
			}
			else
			{
				if (chatrooms.Count == 0)
				{
					return;
				}
				int num = 0;
				for (int i = 0; i < chatrooms.Count; i++)
				{
					for (num = 0; num < PlayerChatRoom.MyChatRooms.Count; num++)
					{
						if (chatrooms[i].RID == PlayerChatRoom.MyChatRooms[num].RID)
						{
							chatrooms.RemoveAt(i);
							i--;
							break;
						}
					}
				}
			}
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
			_roomPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void resetPage()
		{
			for (int i = 0; i < _roomArray.Length; i++)
			{
				_roomArray[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void onSubmit_IDSearch()
		{
			if (!_roomInput.hasResidue)
			{
				SingletonBase<PlayerChatRoom>.Instance.RequestServerSearchRoom(_roomInput.value);
			}
		}

		private void onClick_IDSearch(GameObject go)
		{
			if (_roomInput.value == string.Empty)
			{
				R_DesignTextForm textForm = RTDesignUtil.TextForm;
				_roomInput.label.text = textForm.GetRow(7115).Text;
				SingletonBase<PlayerChatRoom>.Instance.RequestServerSearchTagRoom(0u, 0u);
			}
			else if (!_roomInput.hasResidue)
			{
				_roomInput.Submit();
			}
		}

		private void onClick_TagSelection(GameObject go)
		{
			UILabel componentInChildren = go.GetComponentInChildren<UILabel>();
			_roomInput.label.text = componentInChildren.text;
			uint num = uint.Parse(go.name.Split('_')[1]);
			SingletonBase<PlayerChatRoom>.Instance.RequestServerSearchTagRoom(num, 0u);
		}

		private void onClick_RoomSelection(GameObject go)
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

		private void onClick_PageSwitch(GameObject go)
		{
			int num = 0;
			int num2 = maxPage - 1;
			if (num2 > 0)
			{
				num = ((Array.IndexOf(_btnPageSwitch, go) <= 0) ? ((currentPage + 1) % maxPage) : ((currentPage + num2) % maxPage));
				currentPage = num;
				refreshRoom();
			}
		}

		private void Awake()
		{
			int num = 0;
			for (num = 0; num < _togTagSelection.Length; num++)
			{
				UIEventListener.Get(_togTagSelection[num]).onClick = onClick_TagSelection;
			}
			for (num = 0; num < _roomArray.Length; num++)
			{
				UIEventListener.Get(_roomArray[num].gameObject).onClick = onClick_RoomSelection;
			}
			for (num = 0; num < _btnPageSwitch.Length; num++)
			{
				UIEventListener.Get(_btnPageSwitch[num]).onClick = onClick_PageSwitch;
			}
			UIEventListener.Get(_btnSearch.gameObject).onClick = onClick_IDSearch;
			EventDelegate.Add(_roomInput.onSubmit, onSubmit_IDSearch);
		}
	}
}

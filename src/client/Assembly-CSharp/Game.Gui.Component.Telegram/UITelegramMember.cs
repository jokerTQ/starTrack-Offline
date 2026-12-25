using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Player.ChatRoom;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramMember : MonoBehaviour
	{
		private const int PAGE_ITEM_AMOUNT = 7;

		[SerializeField]
		private UILabel mID;

		[SerializeField]
		private UILabel mPage;

		[SerializeField]
		private UIButton mBtnAgree;

		[SerializeField]
		private UIButton mBtnDecline;

		[SerializeField]
		private UIButton mBtnKickout;

		[SerializeField]
		private UITelegramMemberInfo mUiMemberInfo;

		[SerializeField]
		private GameObject[] mBtnPageSwitch;

		[SerializeField]
		private UITelegramMemberItem[] mMemberArray;

		private int nowTag;

		private int maxPage;

		private int currentPage;

		private int currentMember;

		private bool isMineRoom;

		private List<RoomMember> resource;

		private int roomType;

		public string RID;

		public int RoomType
		{
			get
			{
				return roomType;
			}
			set
			{
				roomType = value;
			}
		}

		public void SetRoomMemeber(List<RoomMember> list, bool isMine)
		{
			resource = list;
			isMineRoom = isMine;
			calculateMaxPage();
			refreshRoom();
		}

		public void DefaultRoom()
		{
			resource = null;
			isMineRoom = false;
			resetPage();
			mPage.text = "0 / 0";
			mBtnAgree.gameObject.SetGoActive(bActive: false);
			mBtnDecline.gameObject.SetGoActive(bActive: false);
			mBtnKickout.gameObject.SetGoActive(bActive: false);
		}

		private void refreshRoom()
		{
			int num = 0;
			int i = currentPage * 7;
			string empty = string.Empty;
			RoomMember roomMember = null;
			resetPage();
			for (; i < resource.Count; i++)
			{
				roomMember = resource[i];
				if (roomMember != null)
				{
					empty = CommonUtil.PName((int)roomMember.ptype, roomMember.pid);
					mMemberArray[num].SetInfo(roomMember.ALV, roomMember.Name, empty, roomMember.UpdateTime);
					mMemberArray[num].index = i;
					mMemberArray[num].gameObject.SetGoActive(bActive: true);
					num++;
				}
				if (num >= 7)
				{
					break;
				}
			}
			mPage.text = $"{currentPage + 1} / {maxPage}";
			mBtnAgree.gameObject.SetGoActive(bActive: false);
			mBtnDecline.gameObject.SetGoActive(bActive: false);
			mBtnKickout.gameObject.SetGoActive(bActive: false);
		}

		private void calculateMaxPage()
		{
			int num = resource.Count + 6;
			maxPage = num / 7;
			if (maxPage <= 0)
			{
				maxPage = 1;
			}
			if (currentPage >= maxPage)
			{
				currentPage = maxPage - 1;
			}
			mPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void setManageType()
		{
			if (isMineRoom)
			{
				if (SingletonBase<PlayerGeneral>.Instance.Uid == resource[currentMember].UID)
				{
					mBtnAgree.gameObject.SetGoActive(bActive: false);
					mBtnDecline.gameObject.SetGoActive(bActive: false);
					mBtnKickout.gameObject.SetGoActive(bActive: false);
				}
				else if (roomType == 1)
				{
					mBtnAgree.gameObject.SetGoActive(bActive: false);
					mBtnDecline.gameObject.SetGoActive(bActive: false);
					mBtnKickout.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					mBtnAgree.gameObject.SetGoActive(bActive: true);
					mBtnDecline.gameObject.SetGoActive(bActive: true);
					mBtnKickout.gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void resetPage()
		{
			for (int i = 0; i < mMemberArray.Length; i++)
			{
				mMemberArray[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void onClick_PageSwitch(GameObject go)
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

		private void onClick_Memeber(GameObject go)
		{
			int index = go.GetComponent<UITelegramMemberItem>().index;
			RoomMember roomMember = resource[index];
			if (roomMember != null)
			{
				currentMember = index;
				mUiMemberInfo.SetInfo(roomMember);
			}
			setManageType();
		}

		private void onClick_Agree(GameObject go)
		{
			SingletonBase<PlayerChatRoom>.Instance.RequestServerApplyCheck(RID, resource[currentMember].UID, 1u);
		}

		private void onClick_Decline(GameObject go)
		{
			SingletonBase<PlayerChatRoom>.Instance.RequestServerApplyCheck(RID, resource[currentMember].UID, 2u);
		}

		private void onClick_Kickout(GameObject go)
		{
			if (SingletonBase<PlayerGeneral>.Instance.Uid != resource[currentMember].UID)
			{
				SingletonBase<PlayerChatRoom>.Instance.RequestServerKickMember(RID, resource[currentMember].UID);
			}
		}

		private void Awake()
		{
			int num = 0;
			for (num = 0; num < mBtnPageSwitch.Length; num++)
			{
				UIEventListener.Get(mBtnPageSwitch[num]).onClick = onClick_PageSwitch;
			}
			for (num = 0; num < mMemberArray.Length; num++)
			{
				UIEventListener.Get(mMemberArray[num].gameObject).onClick = onClick_Memeber;
			}
			UIEventListener.Get(mBtnAgree.gameObject).onClick = onClick_Agree;
			UIEventListener.Get(mBtnDecline.gameObject).onClick = onClick_Decline;
			UIEventListener.Get(mBtnKickout.gameObject).onClick = onClick_Kickout;
			resetPage();
		}
	}
}

using System;
using System.Collections.Generic;
using Game.Design;
using Game.Player.Friend;
using UnityEngine;

namespace Game.Gui.Component.Mailbox
{
	public class UIMailboxApplication : MonoBehaviour
	{
		public delegate void TipLight();

		private const int MAX_FRIEND = 50;

		[SerializeField]
		private UILabel mFriendAmount;

		[SerializeField]
		private UIButton mBtnAllDecline;

		[SerializeField]
		private GameObject mNomemberTip;

		[SerializeField]
		private UICustomGrid mGrid;

		[SerializeField]
		private UICustomScrollView mScrollView;

		[SerializeField]
		private UImailboxApplicationItem[] mItemList;

		private List<Friend> mFriendList;

		public TipLight Chk_Notification;

		private void OnDestroy()
		{
			mFriendList = null;
			Chk_Notification = null;
		}

		private void Init()
		{
			int num = 0;
			int num2 = 0;
			mFriendList = PlayerFriend.waitings;
			if (mFriendList != null && mFriendList.Count > 0)
			{
				while (num2 < mItemList.Length && num < mFriendList.Count)
				{
					Friend f = mFriendList[num];
					if (settingItem(f, mItemList[num2]))
					{
						mItemList[num2].SendResponse = removeItem;
						num2++;
					}
					num++;
				}
				mScrollView.movement = UICustomScrollView.Movement.Vertical;
				mScrollView.RealItemNum = mFriendList.Count;
				mScrollView.ResetPosition();
				mGrid.Reposition();
				mBtnAllDecline.gameObject.SetGoActive(bActive: true);
				mNomemberTip.SetGoActive(bActive: false);
			}
			else
			{
				mBtnAllDecline.gameObject.SetGoActive(bActive: false);
				mNomemberTip.SetGoActive(bActive: false);
			}
			mFriendAmount.text = PlayerFriend.friends.Count + " / " + 50;
			if (Chk_Notification != null)
			{
				Chk_Notification();
			}
		}

		private bool settingItem(Friend _f, UImailboxApplicationItem _item)
		{
			if (_f.helper == null)
			{
				return false;
			}
			_item.SetInfo(_f.uid, _f.playername, _f.teamname, _f.alv.ToString(), getLastLogingMsg(_f.updatetime), _f.helper);
			_item.gameObject.SetGoActive(bActive: true);
			return true;
		}

		private string getLastLogingMsg(int lastTime)
		{
			long num = ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds - lastTime) / 3600;
			if (num <= 0)
			{
				num = 1L;
			}
			return string.Format(RTDesignUtil.TextForm.GetText(140), num);
		}

		private bool onGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (idx < 0 || idx >= mFriendList.Count)
			{
				return false;
			}
			UImailboxApplicationItem component = scrollViewItem.gameObject.GetComponent<UImailboxApplicationItem>();
			return settingItem(mFriendList[idx], component);
		}

		private void allDecline()
		{
			if (mFriendList.Count != 0)
			{
				mFriendList.Clear();
				mScrollView.RealItemNum = mFriendList.Count;
				mBtnAllDecline.gameObject.SetGoActive(bActive: false);
				if (Chk_Notification != null)
				{
					Chk_Notification();
				}
				reset();
			}
		}

		private void removeItem(UICustomScrollViewItem item)
		{
			if (!(item == null))
			{
				int index = item.Index;
				mFriendList.RemoveAt(index);
				mScrollView.RealItemNum = mFriendList.Count;
				mScrollView.RemoveItem(index, mGrid);
				if (Chk_Notification != null)
				{
					Chk_Notification();
				}
			}
		}

		private void reset()
		{
			for (int i = 0; i < mItemList.Length; i++)
			{
				mItemList[i].gameObject.SetGoActive(bActive: false);
			}
			mScrollView.RealItemNum = 0;
		}

		private void OnEnable()
		{
			reset();
			Init();
		}

		private void Awake()
		{
			mGrid.onDragChangeItem = onGridDragChange;
			EventDelegate.Add(mBtnAllDecline.onClick, allDecline);
		}
	}
}

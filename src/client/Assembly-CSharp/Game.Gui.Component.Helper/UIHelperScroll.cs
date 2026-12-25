using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Friend;
using UnityEngine;

namespace Game.Gui.Component.Helper
{
	public class UIHelperScroll : MonoBehaviour
	{
		private const int MAX_FRIEND_AMOUNT = 5;

		private const int MAX_HELPER_AMOUNT = 9;

		[SerializeField]
		private UICustomGrid mGrid;

		[SerializeField]
		private UICustomScrollView mScrollView;

		[SerializeField]
		private HelperSorting mHelperSorting;

		[SerializeField]
		private UIHelperItem[] mhelperItemArray;

		private string nowUID;

		private string nowHelperName;

		private Friend nowHelper;

		private List<Friend> mDicBuddy;

		private float ui_timer1;

		public void Init()
		{
			if (PlayerFriend.helpers != null)
			{
				ui_timer1 = 0f;
				mDicBuddy = new List<Friend>();
				createRoster();
			}
		}

		private void createRoster()
		{
			mDicBuddy.Clear();
			Reset();
			if (mHelperSorting != null)
			{
				mHelperSorting.SetAndSort(mDicBuddy, refreshScroll);
			}
		}

		public int SiftBuddy(int max, int amount, int rang, List<Friend> resource)
		{
			if (rang == 0)
			{
				return 0;
			}
			int num = 0;
			if (rang <= 5)
			{
				for (num = 0; num < rang; num++)
				{
					mDicBuddy.Add(resource[num]);
					amount++;
				}
				return amount;
			}
			int num2 = 0;
			int num3 = 0;
			List<int> list = new List<int>();
			max -= amount;
			do
			{
				num3 = Random.Range(0, rang);
				if (!list.Contains(num3))
				{
					list.Add(num3);
					num2++;
				}
			}
			while (num2 < max);
			for (num = 0; num < max; num++)
			{
				mDicBuddy.Add(resource[list[num]]);
				amount++;
			}
			return amount;
		}

		private void refreshScroll(HelperSortType sortType)
		{
			Friend friend = null;
			for (int i = 0; i < 9 && i < mDicBuddy.Count; i++)
			{
				friend = mDicBuddy[i];
				if (friend.helper != null)
				{
					string fPoint = SingletonBase<PlayerFriend>.Instance.CalFriendshipPoint(friend).ToString();
					string oid = CommonUtil.PName(friend.otype, friend.oid);
					mhelperItemArray[i].SetHelperInfo(fPoint, oid, friend, friend.helper);
					mhelperItemArray[i].EnsureHelper = SetButton;
					mhelperItemArray[i].gameObject.SetGoActive(bActive: true);
				}
			}
			mGrid.Reposition();
			mScrollView.ResetPosition();
			mScrollView.RealItemNum = mhelperItemArray.Length;
		}

		public void SetButton(int index, string uid, string name)
		{
			if (uid == string.Empty)
			{
				Debug.Log("UID is null");
			}
			else if (mDicBuddy.Count <= index)
			{
				Debug.Log($"{name}'s Helper is Null !!!");
			}
			else if (!(ui_timer1 >= Time.time))
			{
				ui_timer1 = Time.time + 1.2f;
				nowUID = uid;
				nowHelperName = name;
				nowHelper = mDicBuddy[index];
				BR.GSceneMgr.ShowConfirmCacelMsg(134, SendHelper, null, UnitSettingOption.TextFormatParam(nowHelperName));
			}
		}

		public void SendHelper(UnitSettingOption[] settingOption)
		{
			ui_timer1 = Time.time + 2.2f;
		}

		public void Reset()
		{
			for (int i = 0; i < mhelperItemArray.Length; i++)
			{
				mhelperItemArray[i].gameObject.SetGoActive(bActive: false);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.BraceInput;
using Game.Player.Friend;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIBlockListManager : MonoBehaviour
	{
		private const int MAX_BLOCK_ITEM = 6;

		private const int MAX_BLOCK_NUM = 30;

		[SerializeField]
		private UILabel mAmount;

		[SerializeField]
		private UILabel mPage;

		[SerializeField]
		private BRInput mNameInput;

		[SerializeField]
		private UIButton mBtnSubmit;

		[SerializeField]
		private GameObject[] mBtnPage;

		[SerializeField]
		private UIBlockListItem[] mBlockArray;

		private int currentPage;

		private int maxPage;

		private List<Friend> mBlockList;

		public void Init()
		{
			mBlockList = PlayerFriend.block_list;
			currentPage = 0;
			calculateMaxPage();
			refreshBlockScroll();
		}

		public void RespondBlockData()
		{
			if (base.gameObject.activeSelf)
			{
				mBlockList = PlayerFriend.block_list;
				calculateMaxPage();
				refreshBlockScroll();
			}
		}

		private void deception()
		{
			mBlockList.Clear();
			for (int i = 0; i < 30; i++)
			{
				Friend friend = new Friend();
				friend.playername = "JERK_" + i.ToString("00");
				friend.uid = "JERK_ID_" + i.ToString("00");
				mBlockList.Add(friend);
			}
		}

		private void calculateMaxPage()
		{
			int num = mBlockList.Count + 5;
			maxPage = num / 6;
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

		private void refreshBlockScroll()
		{
			if (mBlockList == null)
			{
				return;
			}
			int num = 0;
			int count = mBlockList.Count;
			int num2 = currentPage * 6;
			for (int i = 0; i < 6; i++)
			{
				num = i + num2;
				if (num < count)
				{
					Friend friend = mBlockList[num];
					mBlockArray[i].SetInfo(friend.uid, friend.playername);
					mBlockArray[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					mBlockArray[i].gameObject.SetGoActive(bActive: false);
				}
			}
			mAmount.text = count + " / 30";
			mPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private int chkCanBlock(string name)
		{
			if (SingletonBase<PlayerGeneral>.Instance.Name == name)
			{
				return 7301;
			}
			if (mBlockList.Count >= 30)
			{
				return 7302;
			}
			for (int i = 0; i < mBlockList.Count; i++)
			{
				if (mBlockList[i].playername == name)
				{
					return 7308;
				}
			}
			return 0;
		}

		private void onSubmit_BlockRequire()
		{
			if (mNameInput.hasResidue)
			{
				BR.GSceneMgr.ShowConfirmMsg(mNameInput.ErrorCode, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			string value = mNameInput.value;
			int num = chkCanBlock(value);
			if (num == 0)
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerSetBlock(value);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(num, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void onClick_BlockRequire(GameObject go)
		{
			mNameInput.Submit();
		}

		private void onClick_JerkSelection(GameObject go)
		{
			UIBlockListItem component = go.GetComponent<UIBlockListItem>();
			SingletonBase<PlayerFriend>.Instance.RequestServerRemoveBlock(component.mUID);
		}

		private void onClick_PageSwitch(GameObject go)
		{
			int num = 0;
			int num2 = maxPage - 1;
			if (num2 > 0)
			{
				num = ((Array.IndexOf(mBtnPage, go) <= 0) ? ((currentPage + 1) % maxPage) : ((currentPage + num2) % maxPage));
				currentPage = num;
				refreshBlockScroll();
			}
		}

		private void OnEnable()
		{
			if (PlayerFriend.block_list != null)
			{
				Init();
			}
		}

		private void Awake()
		{
			int num = 0;
			EventDelegate.Add(mNameInput.onSubmit, onSubmit_BlockRequire);
			UIEventListener.Get(mBtnSubmit.gameObject).onClick = onClick_BlockRequire;
			for (num = 0; num < 2; num++)
			{
				UIEventListener.Get(mBtnPage[num].gameObject).onClick = onClick_PageSwitch;
			}
			for (num = 0; num < 6; num++)
			{
				UIEventListener.Get(mBlockArray[num].GetComponent<UIButton>().gameObject).onClick = onClick_JerkSelection;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.BraceInput;
using Game.Player.ChatRoom;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIWhisperManager : MonoBehaviour
	{
		[SerializeField]
		private UILabel mPage;

		[SerializeField]
		private BRInput mNameInput;

		[SerializeField]
		private UIButton mBtnSubmit;

		[SerializeField]
		private GameObject[] mBtnPage;

		[SerializeField]
		private UIBlockListItem[] mWhisperArray;

		[SerializeField]
		private UIChatroom uiChatroom;

		private int currentPage;

		private int maxPage;

		private List<InterestedsInfo> whisperList;

		public void Init()
		{
			currentPage = 0;
			getInterestedsInfo();
			calculateMaxPage();
			refreshScroll();
		}

		private void getInterestedsInfo()
		{
			whisperList = new List<InterestedsInfo>();
			whisperList = SingletonBase<PlayerChatRoom>.Instance.Interesteds.Values.ToList();
			whisperList.Sort(sortCompare);
			chkWhisperAmount();
		}

		private void chkWhisperAmount()
		{
			if (whisperList.Count > 15)
			{
				InterestedsInfo interestedsInfo = whisperList.Last();
				whisperList.Remove(interestedsInfo);
				SingletonBase<PlayerChatRoom>.Instance.DelInteresteds(interestedsInfo.name);
				chkWhisperAmount();
			}
		}

		private void calculateMaxPage()
		{
			int num = mWhisperArray.Length;
			int num2 = SingletonBase<PlayerChatRoom>.Instance.Interesteds.Count + (num - 1);
			maxPage = num2 / num;
			if (maxPage <= 0)
			{
				maxPage = 1;
			}
			if (currentPage >= maxPage)
			{
				currentPage = maxPage - 1;
			}
		}

		private void refreshScroll()
		{
			if (SingletonBase<PlayerChatRoom>.Instance.Interesteds == null)
			{
				return;
			}
			int num = 0;
			int count = SingletonBase<PlayerChatRoom>.Instance.Interesteds.Count;
			int num2 = currentPage * mWhisperArray.Length;
			for (int i = 0; i < mWhisperArray.Length; i++)
			{
				num = i + num2;
				if (num < count)
				{
					InterestedsInfo interestedsInfo = whisperList[num];
					mWhisperArray[i].SetInfo(interestedsInfo.uid, interestedsInfo.name);
					mWhisperArray[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					mWhisperArray[i].gameObject.SetGoActive(bActive: false);
				}
			}
			mPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void setWhisper(string name)
		{
			uiChatroom.SetWhisper(name);
			base.gameObject.SetGoActive(bActive: false);
		}

		private int sortCompare(InterestedsInfo x, InterestedsInfo y)
		{
			if (x.update > y.update)
			{
				return -1;
			}
			return 1;
		}

		private void onSubmit_WhisperRequire()
		{
			if (mNameInput.hasResidue)
			{
				BR.GSceneMgr.ShowConfirmMsg(mNameInput.ErrorCode, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				setWhisper(mNameInput.value);
			}
		}

		private void onClick_WhisperRequire(GameObject go)
		{
			mNameInput.Submit();
		}

		private void onClick_Whisper(GameObject go)
		{
			UIBlockListItem component = go.GetComponent<UIBlockListItem>();
			setWhisper(component.mPlayerName);
		}

		private void onClick_PageSwitch(GameObject go)
		{
			int num = 0;
			int num2 = maxPage - 1;
			if (num2 > 0)
			{
				num = ((Array.IndexOf(mBtnPage, go) <= 0) ? ((currentPage + 1) % maxPage) : ((currentPage + num2) % maxPage));
				currentPage = num;
				refreshScroll();
			}
		}

		private void OnEnable()
		{
			Init();
		}

		private void Awake()
		{
			int num = 0;
			EventDelegate.Add(mNameInput.onSubmit, onSubmit_WhisperRequire);
			UIEventListener.Get(mBtnSubmit.gameObject).onClick = onClick_WhisperRequire;
			for (num = 0; num < 2; num++)
			{
				UIEventListener.Get(mBtnPage[num].gameObject).onClick = onClick_PageSwitch;
			}
			for (num = 0; num < mWhisperArray.Length; num++)
			{
				UIEventListener.Get(mWhisperArray[num].GetComponent<UIButton>().gameObject).onClick = onClick_Whisper;
			}
		}
	}
}

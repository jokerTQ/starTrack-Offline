#define LOG_DEBUG
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.UIBasse;
using Game.Player.Friend;
using Game.Player.General;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UICardcase : UICustomListBase
	{
		private const int FRIEND_AMOUNT_MAX = 50;

		private const string FILTER_BRACER_NAME = "Toggle_Name";

		private const string FILTER_BRACER_LEVEL = "Toggle_Level";

		private const string FILTER_HELPER_LEVEL = "Toggle_HelperLevel";

		private const string FILTER_LAST_LOGIN = "Toggle_LastLogin";

		private const string LOADING_LOCK_KEY = "UICardcase";

		[SerializeField]
		private UILabel mTxtFriendNum;

		[SerializeField]
		private UIPlayTween mTweenPlay;

		private string customText = string.Empty;

		private CommunityCase _case;

		private List<Friend> _resourceList;

		public CommunityCase Case
		{
			set
			{
				_case = value;
			}
		}

		public List<Friend> ResourceList
		{
			set
			{
				_resourceList = new List<Friend>(value.ToArray());
				usabilityFilter();
			}
		}

		private void Awake()
		{
			mTweenPlay.resetOnPlay = false;
			mTweenPlay.resetIfDisabled = true;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerFriend>.Instance.Event.AddNotExistListener(1, FriendSynced);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerFriend>.Instance.Event.RemoveExistListener(1, FriendSynced);
			}
		}

		protected override void OnDestroy()
		{
			if (_resourceList != null)
			{
				_resourceList.Clear();
			}
			_resourceList = null;
			base.OnDestroy();
		}

		private void UpdateFriendCount()
		{
			mTxtFriendNum.text = PlayerFriend.friends.Count + " / " + 50;
		}

		private void FriendSynced(FriendEvent evt)
		{
			UpdateFriendCount();
		}

		private void init()
		{
			UpdateFriendCount();
			if (_resourceList != null)
			{
				customText = RTDesignUtil.TextForm.GetRow(140).Text;
				ShowData(_resourceList.Count, 7);
			}
		}

		private void usabilityFilter()
		{
			if (_case != CommunityCase.Helper)
			{
				return;
			}
			if (_resourceList == null)
			{
				Log.Debug("Helper resource is null");
				return;
			}
			int num = 0;
			int num2 = _resourceList.Count;
			while (num < num2)
			{
				if (!_resourceList[num].uid.Contains("sys") && !(_resourceList[num].uid == SingletonBase<PlayerGeneral>.Instance.Uid) && !PlayerFriend.friends_log.ContainsKey(_resourceList[num].uid) && !PlayerFriend.friends_applying.ContainsKey(_resourceList[num].uid))
				{
					num++;
					continue;
				}
				_resourceList.RemoveAt(num);
				num2--;
			}
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UICardcaseItem component = scrollViewItem.GetComponent<UICardcaseItem>();
			Friend friend = _resourceList[idx];
			if (friend != null && friend.helper != null)
			{
				component.SetCardInfo(friend, friend.uid, friend.playername, friend.teamname, friend.helper, friend.alv.ToString(), friend.rbp.ToString(), friend.updatetime.ToString(), customText, friend.friendnum, _case, CommonUtil.PName(friend.otype, friend.oid), friend.GetAttrBonusText());
				component.SendRequest = RemoveItem;
				component.gameObject.SetGoActive(bActive: true);
			}
		}

		private IEnumerator<float> WaitForServerResponse(int index)
		{
			yield return Timing.WaitForSeconds(0.5f);
			_resourceList.RemoveAt(index);
			ShowData(_resourceList.Count, 7);
			BR.GPanelMgr.UnRegPureNeedShow("UICardcase");
		}

		private void RemoveItem(UICustomScrollViewItem item)
		{
			if (!(item == null))
			{
				BR.GPanelMgr.RegPureNeedShow("UICardcase");
				Timing.RunCoroutine(WaitForServerResponse(item.Index));
			}
		}

		public void UIRefresh()
		{
			init();
			mTweenPlay.Play(forward: true);
		}
	}
}

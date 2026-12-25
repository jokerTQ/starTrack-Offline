using System;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.BraceInput;
using Game.Player.Friend;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UICardRequest : MonoBehaviour
	{
		[SerializeField]
		private BRInput mInput;

		[SerializeField]
		private UIButton mButton;

		[SerializeField]
		private UILabel playerID;

		[SerializeField]
		private UILabel pName;

		private void SendRequest()
		{
			if (mInput.hasResidue)
			{
				BR.GSceneMgr.ShowConfirmMsg(mInput.ErrorCode, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (PlayerFriend.friends.Count >= 50)
			{
				BR.GSceneMgr.ShowConfirmMsg(135, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			string value = mInput.value;
			if (SingletonBase<PlayerGeneral>.Instance.Name == value)
			{
				BR.GSceneMgr.ShowConfirmMsg(138, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			bool flag = false;
			for (int i = 0; i < PlayerFriend.friends.Count; i++)
			{
				Friend friend = PlayerFriend.friends[i];
				if (friend.playername == value)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				BR.GSceneMgr.ShowConfirmMsg(137, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerQueryfriendsByName(value);
			}
		}

		private void OnClick_Submit()
		{
			mInput.Submit();
		}

		private void Awake()
		{
			EventDelegate.Add(mInput.onSubmit, SendRequest);
			EventDelegate.Add(mButton.onClick, OnClick_Submit);
		}

		private void OnEnable()
		{
			playerID.text = SingletonBase<PlayerGeneral>.Instance.Name;
			pName.text = CommonUtil.PName(SingletonBase<PlayerGeneral>.Instance.Ptype, SingletonBase<PlayerGeneral>.Instance.Pid);
		}
	}
}

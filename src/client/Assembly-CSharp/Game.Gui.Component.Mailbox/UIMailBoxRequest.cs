using System;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.BraceInput;
using Game.Player.Friend;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Component.Mailbox
{
	public class UIMailBoxRequest : MonoBehaviour
	{
		[SerializeField]
		private UILabel mUID;

		[SerializeField]
		private BRInput mInput;

		[SerializeField]
		private UIButton mBtnSubmit;

		private void Init()
		{
			mUID.text = SingletonBase<PlayerGeneral>.Instance.Name;
		}

		public void OnClick()
		{
			mInput.Submit();
		}

		public void OnSubmit()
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
			for (int i = 0; i < PlayerFriend.friends.Count; i++)
			{
				if (PlayerFriend.friends[i].playername == value)
				{
					BR.GSceneMgr.ShowConfirmMsg(137, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					return;
				}
			}
			SingletonBase<PlayerFriend>.Instance.RequestServerQueryfriendsByName(value);
		}

		private void OnEnable()
		{
			if (base.isActiveAndEnabled)
			{
				Init();
			}
		}

		private void Awake()
		{
			EventDelegate.Add(mInput.onSubmit, OnSubmit);
			EventDelegate.Add(mBtnSubmit.onClick, OnClick);
		}
	}
}

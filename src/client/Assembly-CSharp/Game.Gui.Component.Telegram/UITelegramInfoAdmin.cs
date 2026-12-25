using System;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.BraceInput;
using Game.Gui.Panel;
using Game.Player.ChatRoom;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramInfoAdmin : MonoBehaviour
	{
		private const int MAX_MEMBER_AMOUNT = 50;

		[SerializeField]
		private UILabel mRoomID;

		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mType;

		[SerializeField]
		private UILabel mHolder;

		[SerializeField]
		private UILabel mHolderPID;

		[SerializeField]
		private UILabel mMemberNum;

		[SerializeField]
		private UILabel mTag;

		[SerializeField]
		private UILabel mSlogan;

		[SerializeField]
		private UILabel mIntroduction;

		[SerializeField]
		private BRInput mInputSlogan;

		[SerializeField]
		private BRInput mInputIntro;

		[SerializeField]
		private UIButton mBtnViewApply;

		[SerializeField]
		private UIButton mBtnViewMember;

		[SerializeField]
		private UIButton mBtnEditSlogan;

		[SerializeField]
		private UIButton mBtnEditIntro;

		[SerializeField]
		private UIButton mBtnDismiss;

		[SerializeField]
		private PanelTelegram mPanel;

		private int roomIndex;

		private int roomType;

		private int followType;

		private string UID;

		private string RID;

		private R_DesignTextForm textTable;

		public void SetInfo(int indexer, ChatRoom room)
		{
			UID = room.UID;
			RID = room.RID;
			roomType = room.RoomType;
			followType = (int)room.FollowType;
			mRoomID.text = RID;
			mName.text = room.Name;
			mHolder.text = room.OwnerName;
			mHolderPID.text = CommonUtil.PName(room.OwnerPtype, room.OwnerPid);
			mSlogan.text = room.ADText;
			mIntroduction.text = room.Comment;
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			int iRowId = room.Tag + 7110;
			mTag.text = textTable.GetRow(iRowId).Text;
			iRowId = roomType + 7051;
			mType.text = string.Format(textTable.GetRow(7051).Text, textTable.GetRow(iRowId).Text);
			mMemberNum.text = $"{room.MemberCount} / {50}";
			float y = mBtnDismiss.transform.localPosition.y;
			if (roomType == 1)
			{
				mBtnViewApply.gameObject.SetGoActive(bActive: true);
				mBtnDismiss.transform.localPosition = new Vector3(362f, y);
			}
			else
			{
				mBtnViewApply.gameObject.SetGoActive(bActive: false);
				mBtnDismiss.transform.localPosition = new Vector3(280f, y);
			}
		}

		private void showErr_Wordfilter(int errCode)
		{
			BR.GSceneMgr.ShowConfirmMsg(errCode, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void onDisbandRoom(UnitSettingOption[] unitSettingOption = null)
		{
			SingletonBase<PlayerChatRoom>.Instance.RequestServerDisbandRoom(RID);
		}

		private void onChange_Slogan()
		{
			mBtnEditSlogan.gameObject.SetGoActive(bActive: true);
		}

		private void onChange_Intor()
		{
			mBtnEditIntro.gameObject.SetGoActive(bActive: true);
		}

		private void onClick_EditSlogan()
		{
			mInputSlogan.Submit();
			if (mInputSlogan.hasResidue)
			{
				showErr_Wordfilter(mInputSlogan.ErrorCode);
				return;
			}
			string value = mInputSlogan.value;
			mInputSlogan.value = string.Empty;
			mInputSlogan.label.text = value;
			mInputSlogan.defaultText = value;
			mBtnEditSlogan.gameObject.SetGoActive(bActive: false);
			SingletonBase<PlayerChatRoom>.Instance.RequestServerEdit(RID, 2u, value);
		}

		private void onClick_EditIntor()
		{
			mInputIntro.Submit();
			if (mInputIntro.hasResidue)
			{
				showErr_Wordfilter(mInputIntro.ErrorCode);
				return;
			}
			string value = mInputIntro.value;
			mInputIntro.value = string.Empty;
			mInputIntro.label.text = value;
			mInputIntro.defaultText = value;
			mBtnEditIntro.gameObject.SetGoActive(bActive: false);
			SingletonBase<PlayerChatRoom>.Instance.RequestServerEdit(RID, 3u, value);
		}

		private void onClick_ViewApply()
		{
			mPanel.RequestRoomApply(RID, UID);
		}

		private void onClick_ViewMember()
		{
			mPanel.RequestRoomMember(RID, UID);
		}

		private void onClick_Dismiss()
		{
			if (followType == 3)
			{
				SingletonBase<PlayerChatRoom>.Instance.RequestServerApplyFollow(RID, UID, 0u);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(7017, (Action<UnitSettingOption[]>)onDisbandRoom, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void Awake()
		{
			base.gameObject.SetGoActive(bActive: false);
			EventDelegate.Add(mInputSlogan.onChange, onChange_Slogan);
			EventDelegate.Add(mInputIntro.onChange, onChange_Intor);
			EventDelegate.Add(mBtnEditSlogan.onClick, onClick_EditSlogan);
			EventDelegate.Add(mBtnEditIntro.onClick, onClick_EditIntor);
			EventDelegate.Add(mBtnViewApply.onClick, onClick_ViewApply);
			EventDelegate.Add(mBtnViewMember.onClick, onClick_ViewMember);
			EventDelegate.Add(mBtnDismiss.onClick, onClick_Dismiss);
		}
	}
}

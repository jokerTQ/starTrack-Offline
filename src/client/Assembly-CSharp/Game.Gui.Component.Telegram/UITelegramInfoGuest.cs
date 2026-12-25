using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.ChatRoom;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramInfoGuest : MonoBehaviour
	{
		private const int MAX_MEMBER_AMOUNT = 50;

		[SerializeField]
		private UILabel mRoomID;

		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mHolder;

		[SerializeField]
		private UILabel mHolderPID;

		[SerializeField]
		private UILabel mType;

		[SerializeField]
		private UILabel mTopic;

		[SerializeField]
		private UILabel mAmount;

		[SerializeField]
		private UILabel mTitle;

		[SerializeField]
		private UILabel mIntroduction;

		[SerializeField]
		private UIButton mBtnAdmin;

		[SerializeField]
		private UIButton mBtnApply;

		[SerializeField]
		private UIButton mBtnQuit;

		[SerializeField]
		private UIButton mBtnView;

		[SerializeField]
		private UIButton mBtnClose;

		[SerializeField]
		private PanelTelegram mPanel;

		private int roomType;

		private int followType;

		private string UID;

		private string RID;

		private R_DesignTextForm textTable;

		public void SetInfo(int followType, ChatRoom room)
		{
			UID = room.UID;
			RID = room.RID;
			roomType = room.RoomType;
			this.followType = followType;
			mRoomID.text = RID;
			mName.text = room.Name;
			mHolder.text = room.OwnerName;
			mHolderPID.text = CommonUtil.PName(room.OwnerPtype, room.OwnerPid);
			mIntroduction.text = room.Comment;
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			int iRowId = room.Tag + 7110;
			mTopic.text = textTable.GetRow(iRowId).Text;
			iRowId = roomType + 7051;
			mType.text = string.Format(textTable.GetRow(7051).Text, textTable.GetRow(iRowId).Text);
			mAmount.text = $"{room.MemberCount} / {50}";
			if (this.followType == 0)
			{
				mBtnView.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				mBtnView.gameObject.SetGoActive(bActive: true);
			}
			setButton();
		}

		private void setButton()
		{
			mBtnAdmin.gameObject.SetGoActive(bActive: false);
			mBtnApply.gameObject.SetGoActive(bActive: false);
			mBtnQuit.gameObject.SetGoActive(bActive: false);
			switch (followType)
			{
			case 1:
				mBtnAdmin.gameObject.SetGoActive(bActive: true);
				break;
			case 2:
			case 3:
				mBtnQuit.gameObject.SetGoActive(bActive: true);
				break;
			default:
				mBtnApply.gameObject.SetGoActive(bActive: true);
				break;
			}
		}

		private void entryProtectRoom()
		{
			PanelUtil.CheckToLaunchPanel("panel_dialog_input", PanelAnchor.Center, OnEntryProtectRoomLaunchedPanelDialogDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnEntryProtectRoomLaunchedPanelDialogDo()
		{
			PanelDialogInput panel = BR.GCorePanelMgr.GetPanel<PanelDialogInput>("panel_dialog_input");
			panel.SubmitRequest = onSubmit_Password;
			BR.GCorePanelMgr.OpenPanel("panel_dialog_input");
		}

		private void onSubmit_Password(string password)
		{
			SingletonBase<PlayerChatRoom>.Instance.RequestServerJoinPublic(RID, UID, password);
			BR.GCorePanelMgr.ClosePanel("panel_dialog_input");
		}

		private void OnClick_Admin()
		{
			mPanel.OpenAdminInfo();
		}

		private void OnClick_Apply()
		{
			switch ((RoomType)roomType)
			{
			case RoomType.Private:
				SingletonBase<PlayerChatRoom>.Instance.RequestServerApplyFollow(RID, UID, 1u);
				break;
			case RoomType.Protect:
				entryProtectRoom();
				break;
			case RoomType.Public:
				SingletonBase<PlayerChatRoom>.Instance.RequestServerJoinPublic(RID, UID, string.Empty);
				break;
			}
		}

		private void OnClick_Quit()
		{
			if (followType == 3)
			{
				SingletonBase<PlayerChatRoom>.Instance.RequestServerApplyFollow(RID, UID, 0u);
			}
			else
			{
				SingletonBase<PlayerChatRoom>.Instance.RequestServerQuitRoom(RID);
			}
		}

		private void OnClick_View()
		{
			mPanel.RequestRoomMember(RID, UID);
		}

		private void Awake()
		{
			EventDelegate.Add(mBtnAdmin.onClick, OnClick_Admin);
			EventDelegate.Add(mBtnApply.onClick, OnClick_Apply);
			EventDelegate.Add(mBtnQuit.onClick, OnClick_Quit);
			EventDelegate.Add(mBtnView.onClick, OnClick_View);
		}
	}
}

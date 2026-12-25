using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.BraceInput;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Player.ChatRoom;
using Game.Player.Friend;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIChatroom : MonoBehaviour
	{
		[SerializeField]
		private UILabel mWhisper;

		[SerializeField]
		private BRInput mInput;

		[SerializeField]
		private BRInput mInputWhisper;

		[SerializeField]
		private UIButton mBtnSpeak;

		[SerializeField]
		private UIButton mBtnWhisper;

		[SerializeField]
		private UIButton mBtnSendWhisper;

		[SerializeField]
		private UIButton mBtnCancel;

		[SerializeField]
		private PanelChat mPanelChat;

		[SerializeField]
		private BRTableManager mTableMgr;

		[SerializeField]
		private UIWhisperManager uiWhipserMgr;

		private int nowTag;

		private int currentIndex;

		private string nowWhisper;

		private R_DesignTextForm textTable;

		private List<string> listTog;

		private bool _isBtnSpeakClick;

		private bool _isBtnSendWhisperClick = true;

		public string NowWhisper => nowWhisper;

		private void Awake()
		{
			mTableMgr.OnClick_Item = OnMessageItemClick;
			EventDelegate.Add(mInput.onSubmit, OnMessageSubmit);
			EventDelegate.Add(mInputWhisper.onSubmit, OnWhisperSubmit);
			EventDelegate.Add(mBtnSpeak.onClick, OnBtnSpeakClick);
			EventDelegate.Add(mBtnSendWhisper.onClick, OnBtnSendWhisperClick);
			EventDelegate.Add(mBtnWhisper.onClick, OnWhisperClick);
			EventDelegate.Add(mBtnCancel.onClick, OnCancelClick);
		}

		public void Init()
		{
			currentIndex = 0;
			nowWhisper = string.Empty;
		}

		public void ChangeChannel(string rid)
		{
			currentIndex = 0;
			mTableMgr.Reset();
			UpdateChatroomData(rid, isChange: true);
		}

		public void UpdateChatroomData(string rid, bool isChange = false)
		{
			List<ChatMsgInfo> channelMsgInfoList = SingletonBase<PlayerChatRoom>.Instance.GetChannelMsgInfoList(rid);
			if (channelMsgInfoList.Count > 100 && isChange)
			{
				currentIndex = channelMsgInfoList.Count - 100;
			}
			if (currentIndex > channelMsgInfoList.Count)
			{
				currentIndex = 0;
			}
			List<ChatMsgInfo> range = channelMsgInfoList.GetRange(currentIndex, channelMsgInfoList.Count - currentIndex);
			for (int i = 0; i < range.Count; i++)
			{
				RefreshChatroom(i + currentIndex, range[i]);
			}
			currentIndex = channelMsgInfoList.Count;
			mTableMgr.Reposition();
		}

		public void SetWhisper(string whisper)
		{
			nowWhisper = whisper;
			mWhisper.text = whisper;
			mPanelChat.OnSwitch_InputMode();
		}

		public void SendSpecialMessage(ChatMsgType chatMsgType, string param1, string param2)
		{
			string specialMsg = SpecialMessageDefine.GetSpecialMsg(chatMsgType, param1, param2);
			mPanelChat.OnSubmit_SendMessage(specialMsg, nowWhisper);
		}

		private void RefreshChatroom(int id, ChatMsgInfo info)
		{
			GameObject gameObject = mTableMgr.AddNewItem();
			UIChatroomMessageItem component = gameObject.GetComponent<UIChatroomMessageItem>();
			string showMsg = GetShowMsg(info);
			component.SetInfo(id.ToString(), info.uid, info.name, showMsg, info.time, 0, mTableMgr.GetScrollPanelSize());
		}

		private string GetShowMsg(ChatMsgInfo info)
		{
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			if (info.uid == string.Empty)
			{
				return string.Format(textTable.GetRow(7309).Text, info.bbcode, info.msg);
			}
			string text = info.name;
			return string.Format(arg1: (info.pname == null || !(info.pname != string.Empty)) ? $"{info.name}({CommonUtil.AreaName((int)info.area)})" : $"({info.pname}){info.name}", format: textTable.GetRow(7306).Text, arg0: info.bbcode, arg2: info.msg);
		}

		private void ResetWhisper()
		{
			nowWhisper = string.Empty;
			mWhisper.text = string.Empty;
		}

		private bool ResidueCheck(BRInput nowInput)
		{
			if (nowInput.hasResidue)
			{
				BR.GSceneMgr.ShowConfirmMsg(nowInput.ErrorCode, null, UnitSettingOption.TextFormatParam(nowInput.mResidue));
				return false;
			}
			return true;
		}

		private void OnBtnSpeakClick()
		{
			_isBtnSpeakClick = true;
			mInput.Submit();
		}

		private void OnBtnSendWhisperClick()
		{
			_isBtnSendWhisperClick = true;
			mInputWhisper.Submit();
		}

		private void OnMessageSubmit()
		{
			if (_isBtnSpeakClick)
			{
				_isBtnSpeakClick = false;
				if (ResidueCheck(mInput))
				{
					mPanelChat.OnSubmit_SendMessage(mInput.value, string.Empty);
					mInput.value = string.Empty;
				}
			}
		}

		private void OnWhisperSubmit()
		{
			if (_isBtnSendWhisperClick)
			{
				_isBtnSendWhisperClick = false;
				if (!(nowWhisper == string.Empty) && ResidueCheck(mInputWhisper))
				{
					mPanelChat.OnSubmit_SendWhisper(mInputWhisper.value, nowWhisper);
					mInputWhisper.value = string.Empty;
				}
			}
		}

		private void OnSubmitClick()
		{
			if (mInput.gameObject.activeSelf)
			{
				mInput.Submit();
			}
			else
			{
				mInputWhisper.Submit();
			}
		}

		private void OnMessageItemClick(GameObject go)
		{
			UIChatroomMessageItem component = go.GetComponent<UIChatroomMessageItem>();
			if (component != null)
			{
				if (component.GetShareRoleData() != string.Empty)
				{
					CommonUtil.ShowSharedRole(component.GetShareRoleData());
				}
				else if (component.GetUID() != SingletonBase<PlayerGeneral>.Instance.Uid && component.GetUID() != string.Empty)
				{
					SingletonBase<PlayerFriend>.Instance.RequestServerQueryPlayer(component.GetUID());
				}
			}
		}

		private void OnWhisperClick()
		{
			uiWhipserMgr.Init();
		}

		private void OnCancelClick()
		{
			ResetWhisper();
		}
	}
}

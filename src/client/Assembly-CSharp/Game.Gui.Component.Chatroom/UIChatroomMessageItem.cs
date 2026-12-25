using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Player.ChatRoom;
using Game.Talk;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIChatroomMessageItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mComment;

		[SerializeField]
		private UISprite mBackground;

		[SerializeField]
		private UIButton mBtnClick;

		[SerializeField]
		private BoxCollider mBoxCollider;

		private ChatMsgType _nowChatMsgType;

		[SerializeField]
		private UISprite mEmoji;

		[SerializeField]
		private GameObject mTalkMsgBtn;

		[SerializeField]
		private UISprite mTalkBgSprite;

		[SerializeField]
		private UILabel _uiTalkTime;

		[SerializeField]
		private GameObject _playingIcon;

		private string _remotePath;

		private double _talkTime;

		private float _talkEndTime;

		private bool _isMarsVoicePlayEnd;

		private string mShareRoleData = string.Empty;

		private int mType;

		private string mID;

		private string mPlayerID;

		private string mPlayerName;

		private string mTimestamp;

		private void Awake()
		{
			if (CommonUtil.MarsSDKEnabled())
			{
				UIEventListener.Get(mTalkMsgBtn).onClick = MarsDownLoadTalkAndPlay;
			}
			else
			{
				UIEventListener.Get(mTalkMsgBtn).onClick = CosDownLoadTalkAndPlay;
			}
		}

		private void OnDisable()
		{
			Timing.KillCoroutines(GetInstanceID(), "ShowTalkTime");
			Timing.KillCoroutines(GetInstanceID(), "MarsShowPlayingIcon");
		}

		public void SetInfo(string id, string pid, string name, string comment, uint time, int type, int maxStringWidth)
		{
			mID = id;
			mPlayerID = pid;
			mPlayerName = name;
			mTimestamp = time.ToString();
			mType = type;
			float y = mComment.localSize.y;
			mBoxCollider.size = new Vector3(390f, y);
			mBackground.height = (int)y;
			_nowChatMsgType = ChatMsgType.normal;
			mShareRoleData = string.Empty;
			_remotePath = string.Empty;
			mEmoji.gameObject.SetGoActive(bActive: false);
			mTalkMsgBtn.SetGoActive(bActive: false);
			_uiTalkTime.gameObject.SetGoActive(bActive: false);
			string[] array = comment.Split("\a".ToCharArray());
			if (array.Length < 5)
			{
				ShowNormalComment(comment, maxStringWidth);
				return;
			}
			string command = array[1];
			string text = array[2];
			string text2 = array[3];
			_nowChatMsgType = SpecialMessageDefine.GetChatMsgType(command);
			switch (_nowChatMsgType)
			{
			case ChatMsgType.normal:
				ShowNormalComment(comment, maxStringWidth);
				break;
			case ChatMsgType.emoji:
				mEmoji.gameObject.SetGoActive(bActive: true);
				mEmoji.spriteName = SpecialMessageDefine.GetEmojiSpriteName(text);
				SetObjAfterPlayerName(array, mEmoji.gameObject, mEmoji);
				break;
			case ChatMsgType.shareRole:
				mComment.text = text2;
				mShareRoleData = text;
				mComment.overflowMethod = UILabel.Overflow.ResizeHeight;
				break;
			case ChatMsgType.shareAchievement:
				ShowNormalComment(comment, maxStringWidth);
				break;
			case ChatMsgType.talk:
				mTalkMsgBtn.SetGoActive(bActive: true);
				_uiTalkTime.gameObject.SetGoActive(bActive: true);
				if (CommonUtil.MarsSDKEnabled())
				{
					_uiTalkTime.text = string.Empty;
				}
				else
				{
					_talkTime = Math.Round(double.Parse(text2), 1);
					_uiTalkTime.text = _talkTime.ToString();
				}
				_remotePath = text;
				SetObjAfterPlayerName(array, mTalkMsgBtn, mTalkBgSprite);
				break;
			}
		}

		private void SetObjAfterPlayerName(string[] msgArray, GameObject moveObj, UISprite bgSprite)
		{
			mComment.text = $"{msgArray[0]}{msgArray[4]}";
			mComment.overflowMethod = UILabel.Overflow.ResizeFreely;
			Vector3 vector = new Vector3(mComment.localSize.x + bgSprite.localSize.x / 2f, 0f, 0f);
			moveObj.transform.localPosition = mComment.transform.localPosition + vector;
		}

		private void ShowNormalComment(string comment, int width)
		{
			mComment.overflowMethod = UILabel.Overflow.ResizeHeight;
			mComment.width = width;
			mComment.text = comment;
		}

		public void SetCommentWidth(int width)
		{
			if (mComment.overflowMethod == UILabel.Overflow.ResizeHeight)
			{
				mComment.width = width;
			}
		}

		public string GetWhisper()
		{
			return mPlayerName;
		}

		public string SendMessage()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(mID);
			stringBuilder.Append("_");
			stringBuilder.Append(mPlayerID);
			stringBuilder.Append("_");
			stringBuilder.Append(mType);
			stringBuilder.Append("_");
			stringBuilder.Append(mTimestamp);
			return stringBuilder.ToString();
		}

		public string GetUID()
		{
			return mPlayerID;
		}

		public string GetShareRoleData()
		{
			return mShareRoleData;
		}

		private void CosDownLoadTalkAndPlay(GameObject go)
		{
			if (string.IsNullOrEmpty(_remotePath))
			{
				Debug.LogError("_remotePath is null or empty");
			}
			else
			{
				SingletonBase<TalkLogic>.Instance.CheckDownLoadAndPlay(_remotePath, StartShowTalkTime);
			}
		}

		private void StartShowTalkTime()
		{
			_talkEndTime = Time.realtimeSinceStartup + (float)_talkTime;
			Timing.RunCoroutine(ShowTalkTime(), GetInstanceID(), "ShowTalkTime");
		}

		private IEnumerator<float> ShowTalkTime()
		{
			while (_talkEndTime - Time.realtimeSinceStartup > 0f)
			{
				_playingIcon.SetGoActive(!_playingIcon.activeInHierarchy);
				yield return Timing.WaitForSeconds(0.5f);
			}
			_playingIcon.SetGoActive(bActive: true);
		}

		private void MarsDownLoadTalkAndPlay(GameObject go)
		{
		}

		private void StartMarsShowPlayingIcon()
		{
			_isMarsVoicePlayEnd = false;
			Timing.RunCoroutine(MarsShowPlayingIcon(), GetInstanceID(), "MarsShowPlayingIcon");
		}

		private IEnumerator<float> MarsShowPlayingIcon()
		{
			while (!_isMarsVoicePlayEnd)
			{
				_playingIcon.SetGoActive(!_playingIcon.activeInHierarchy);
				yield return Timing.WaitForSeconds(0.5f);
			}
			_playingIcon.SetGoActive(bActive: true);
		}

		public void doMsgProcessVoicePlayComplete(string[] args)
		{
			_isMarsVoicePlayEnd = true;
			string arg = args[0];
			Debug.Log($"[doMsgProcessVoicePlayComplete] DownloadKey: {arg}");
		}

		public void doMsgProcessVoicePlayError(string[] args)
		{
			_isMarsVoicePlayEnd = true;
			string arg = args[0];
			string arg2 = args[1];
			string arg3 = args[2];
			Debug.Log($"[doMsgProcessVoicePlayError] DownloadKey: {arg}, what = {arg2}, exstra = {arg3}");
		}
	}
}

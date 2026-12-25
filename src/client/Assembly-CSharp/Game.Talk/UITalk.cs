using System;
using Defines;
using Game.Core.Common;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Talk
{
	public class UITalk : MonoBehaviour
	{
		public enum ChatInputState
		{
			keyboard,
			mike
		}

		private const float CANCEL_TALK_NOVE_Y_MIN = 3f;

		private ChatInputState _nowChatInputState;

		[SerializeField]
		private GameObject _changeTalkButton;

		[SerializeField]
		private GameObject _mikeSprite;

		[SerializeField]
		private GameObject _keyboardSprite;

		[SerializeField]
		private GameObject _talkButton;

		[SerializeField]
		private GameObject _inputButton;

		[SerializeField]
		private GameObject _talkSprite;

		private TalkLogic _talkLogic;

		public bool cancelTalk;

		private bool _isTalkError;

		private void Awake()
		{
			UIEventListener.Get(_changeTalkButton).onClick = ChangeChatInputMode;
			UIEventListener.Get(_talkButton).onDrag = OnTalkBtnDrag;
			UIEventListener.Get(_talkButton).onPress = OnTalkBtnPress;
		}

		private void Start()
		{
			ChangeChatInputMode(_nowChatInputState);
			_talkSprite.SetActive(value: false);
			TalkLogicInit();
		}

		private void ChangeChatInputMode(GameObject go)
		{
			if (_isTalkError)
			{
				ChangeChatInputMode(ChatInputState.keyboard);
				return;
			}
			try
			{
				if (!_talkLogic.HasPermission())
				{
					if (BR.Edition == E_Edition.CNAN || BR.Edition == E_Edition.CNCH || BR.Edition == E_Edition.CNIOS)
					{
						BR.GSceneMgr.ShowConfirmMsg(120, null);
					}
					return;
				}
			}
			catch (Exception message)
			{
				Debug.LogError(message);
				_isTalkError = true;
				ChangeChatInputMode(ChatInputState.keyboard);
				return;
			}
			if (_nowChatInputState == ChatInputState.keyboard)
			{
				_nowChatInputState = ChatInputState.mike;
			}
			else
			{
				_nowChatInputState = ChatInputState.keyboard;
			}
			ChangeChatInputMode(_nowChatInputState);
		}

		private void ChangeChatInputMode(ChatInputState chatInputState)
		{
			bool flag = chatInputState == ChatInputState.mike;
			_talkButton.SetActive(flag);
			_keyboardSprite.SetActive(flag);
			_inputButton.SetActive(!flag);
			_mikeSprite.SetActive(!flag);
		}

		private void OnTalkBtnPress(GameObject go, bool state)
		{
			PanelGameSetting panel = BR.GCorePanelMgr.GetPanel<PanelGameSetting>();
			if (state)
			{
				if (!_talkLogic.CanCreateNewTalk())
				{
					return;
				}
				cancelTalk = false;
				_talkLogic.StartSpeaking();
				panel.TemporarilyMuteAll();
			}
			else
			{
				if (cancelTalk)
				{
					_talkLogic.Cancel();
				}
				else
				{
					_talkLogic.StopSpeaking();
				}
				panel.ReductionSetting();
			}
			_talkSprite.SetActive(state);
		}

		private void OnTalkBtnDrag(GameObject go, Vector2 delta)
		{
			if (!(delta.y < 3f))
			{
				cancelTalk = true;
			}
		}

		public void DownLoadAndPlay(string cosRemotePath, Action loadDoneCallBack)
		{
			_talkLogic.CheckDownLoadAndPlay(cosRemotePath, loadDoneCallBack);
		}

		private void TalkLogicInit()
		{
			_talkLogic = SingletonBase<TalkLogic>.Instance;
			_talkLogic.SetUITalk(this);
			if (!_talkLogic.IsUsingMars)
			{
				_talkLogic.SetMaxRecordInterval(30f);
				_talkLogic.SetRecognizeEnable(enableRecognize: true);
				_talkLogic.SetDebug(debug: false);
				_talkLogic.SetSaveAudio(save: false);
				_talkLogic.SetVolumeGain(3f);
				_talkLogic.SetAutoStop(autoStop: false);
				_talkLogic.SetVadThreshold(20.0);
			}
		}
	}
}

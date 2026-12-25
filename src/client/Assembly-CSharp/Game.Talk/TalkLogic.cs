using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.Common;
using Game.Core.Common;
using UnityEngine;
using com.cyou.media.speech;

namespace Game.Talk
{
	public class TalkLogic : SingletonBase<TalkLogic>
	{
		private const string SAVE_FILE_EXT = ".wav";

		private TalkLogicState _nowTalkLogicState;

		private DateTime _talkBeginTime;

		private string _talkTime;

		private DateTime _textProcessBeginTime;

		private string _talkText = string.Empty;

		private bool _isError;

		private UITalk _uiTalk;

		private Dictionary<string, byte[]> _talkAudio = new Dictionary<string, byte[]>();

		private bool _isUsingMars;

		public bool IsUsingMars => _isUsingMars;

		private void Awake()
		{
			if (CommonUtil.MarsSDKEnabled())
			{
				MarsVoiceSDKInit();
			}
			else
			{
				SpeechAndCosSDKInit();
			}
		}

		private void SpeechAndCosSDKInit()
		{
			if (Directory.Exists(TalkDefine.GetFolderPath()))
			{
				string[] files = Directory.GetFiles(TalkDefine.GetFolderPath());
				string[] array = files;
				foreach (string path in array)
				{
					File.SetAttributes(path, FileAttributes.Normal);
					File.Delete(path);
				}
			}
			else
			{
				Directory.CreateDirectory(TalkDefine.GetFolderPath());
			}
			SpeechManager.Instance.Init("YFCG3805", "fDQf0320");
			SpeechManager.Instance.SetTextProcessHandler(ReceiveSpeechText);
			SpeechManager.Instance.SetErrorProcessHandler(ReceiveErrorCode);
			SpeechManager.Instance.SetRecordBeginHandler(DoRecordBegin);
			SpeechManager.Instance.SetRecordEndHandler(DoRecordEnd);
			SpeechManager.Instance.SetTaskCancleHandler(DoTaskCancle);
			SpeechManager.Instance.SetTaskOverHandler(DoTaskOver);
			SpeechManager.Instance.SetTaskStartHandler(DoTaskStart);
			SpeechManager.Instance.SetAudioPlayOverHandler(PlayRecordOver);
			SpeechManager.Instance.SetValidVoiceDetectedHandler(ReceiveValidVoice);
			SpeechManager.Instance.SetHasPermissionHandler(ReceiveHasPermission);
			SingletonBase<BRCosManager>.Instance.InitCos();
			_isUsingMars = false;
		}

		private void MarsVoiceSDKInit()
		{
			SingletonBase<BRMarsVoiceManager>.Instance.InitMarsVoice();
			_isUsingMars = true;
		}

		public bool CanCreateNewTalk()
		{
			if (!_isUsingMars)
			{
				if (SingletonBase<BRCosManager>.Instance.GetNowState() != 0)
				{
					Debug.Log("還不能錄製, nowCosState = " + SingletonBase<BRCosManager>.Instance.GetNowState());
					return false;
				}
				if (_nowTalkLogicState != 0)
				{
					Debug.Log("還不能錄製, TalkLogicState = " + _nowTalkLogicState);
					return false;
				}
			}
			return true;
		}

		public void SetUITalk(UITalk uiTalk)
		{
			_uiTalk = uiTalk;
		}

		public bool HasPermission()
		{
			bool flag = false;
			if (_isUsingMars)
			{
				string empty = string.Empty;
				empty = "android.permission.RECORD_AUDIO";
				flag = PermissionHandler.CheckPermission(empty);
				if (!flag)
				{
					PermissionHandler.CheckMicrophonePermission();
				}
			}
			else
			{
				flag = SpeechManager.Instance.HasPermission();
			}
			return flag;
		}

		public void StartSpeaking()
		{
			Debug.Log("開始錄音");
			if (_isUsingMars)
			{
				SingletonBase<BRMarsVoiceManager>.Instance.StartRecording();
				return;
			}
			_talkBeginTime = DateTime.Now;
			_isError = false;
			SpeechManager.Instance.StartRecording();
		}

		public void CheckDownLoadAndPlay(string serverURL, Action loadDoneCallBack)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else if (SpeechManager.Instance.Status != 0)
			{
				Debug.Log("語音系統忙碌中，不播放下一個語音 ,now Status = " + SpeechManager.Instance.Status);
			}
			else if (_talkAudio.ContainsKey(serverURL))
			{
				byte[] buffer = _talkAudio[serverURL];
				SpeechManager.Instance.PlayAudio(buffer);
				loadDoneCallBack();
				Debug.Log("記憶體有檔案直接播放:  " + serverURL);
			}
			else
			{
				StartCoroutine(DownLoadAndPlay(serverURL, loadDoneCallBack));
			}
		}

		private IEnumerator DownLoadAndPlay(string serverURL, Action loadDoneCallBack)
		{
			Debug.Log("DownLoadAndPlay");
			WWW www = new WWW(serverURL);
			yield return www;
			if (www.error != null)
			{
				Debug.Log("On DownLoadAndPlay Fail, error msg = " + www.error);
				yield break;
			}
			SpeechManager.Instance.PlayAudio(www.bytes);
			loadDoneCallBack();
			Debug.Log("www LoadDone PlayAudio");
		}

		public bool SaveRecordSendToCos(string audioID, byte[] audioBuff)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
				return false;
			}
			string filePath = TalkDefine.GetFilePath(audioID);
			if (!File.Exists(filePath))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(File.Open(filePath, FileMode.Create)))
				{
					binaryWriter.Write(audioBuff);
				}
			}
			SingletonBase<BRCosManager>.Instance.UploadFile(filePath, audioID, _talkTime);
			Debug.Log("SaveRecord:" + filePath);
			return true;
		}

		public void RemoveAllRecord()
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else
			{
				new DirectoryInfo(TalkDefine.GetFolderPath())?.Delete(recursive: true);
			}
		}

		public void StopSpeaking()
		{
			Debug.Log("停止录音");
			if (_isUsingMars)
			{
				SingletonBase<BRMarsVoiceManager>.Instance.StopRecording();
			}
			else
			{
				SpeechManager.Instance.StopRecording();
			}
		}

		public void Cancel()
		{
			Debug.Log("取消录音");
			if (_isUsingMars)
			{
				SingletonBase<BRMarsVoiceManager>.Instance.CancleTask();
			}
			else
			{
				SpeechManager.Instance.CancleTask();
			}
		}

		public void Play(string audioID)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
				return;
			}
			string filePath = TalkDefine.GetFilePath(audioID);
			if (File.Exists(filePath))
			{
				BinaryReader binaryReader = new BinaryReader(new FileStream(filePath, FileMode.Open));
				byte[] array = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
				if (array != null)
				{
					SpeechManager.Instance.PlayAudio(array);
					Debug.Log("Play Audio from local file:" + filePath);
				}
			}
		}

		public void StopPlay()
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
				return;
			}
			Debug.Log("停止播放当前录音");
			SpeechManager.Instance.StopAudio();
		}

		public void SetMaxRecordInterval(float maxRecordInterval)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else
			{
				SpeechManager.Instance.SetMaxRecordInterval(maxRecordInterval);
			}
		}

		public void SetRecognizeEnable(bool enableRecognize)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else
			{
				SpeechManager.Instance.SetRecognizeEnable(enableRecognize);
			}
		}

		public void SetDebug(bool debug)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else
			{
				SpeechManager.Instance.SetDebug(debug);
			}
		}

		public void SetSaveAudio(bool save)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else
			{
				SpeechManager.Instance.SetSaveAudio(save);
			}
		}

		public void SetVolumeGain(float gain)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else
			{
				SpeechManager.Instance.SetVolumeGain(gain);
			}
		}

		public void SetAutoStop(bool autoStop)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else
			{
				SpeechManager.Instance.SetAutoStop(autoStop);
			}
		}

		public void SetVadThreshold(double vadThreshold)
		{
			if (_isUsingMars)
			{
				Debug.Log("Mars語音不支援此功能");
			}
			else
			{
				SpeechManager.Instance.SetVadThreshold(vadThreshold);
			}
		}

		private void ReceiveSpeechText(string text)
		{
			StringBuilder stringBuilder = new StringBuilder(string.Empty);
			stringBuilder.Append(_talkText);
			stringBuilder.Append(text);
			_talkText = stringBuilder.ToString();
			Debug.Log("CallBack: 语音识别结果 = " + _talkText);
		}

		private void ReceiveValidVoice(bool isValid)
		{
			_isError = !isValid;
			if (!isValid)
			{
				Debug.LogError("CallBack: 错误：录音无效，请重新录入");
			}
		}

		private void ReceiveHasPermission(bool hasPermission)
		{
			_isError = !hasPermission;
			if (!hasPermission)
			{
				Debug.LogError("CallBack: 错误：应用访问麦克风受限，请在设置中开启");
			}
		}

		private void ReceiveErrorCode(string errorCode)
		{
			_isError = true;
			Debug.LogError("CallBack: 错误：" + errorCode);
			_nowTalkLogicState = TalkLogicState.Idle;
			string strMsg = $"{CommonUtil.GetText(118)}{errorCode}";
			BR.GSceneMgr.ShowConfirmMsg(strMsg, null);
		}

		private void DoTaskStart()
		{
			Debug.Log("CallBack: 开始语音任务。。。");
			_nowTalkLogicState = TalkLogicState.TaskStart;
		}

		private void DoTaskOver()
		{
			TimeSpan timeSpan = DateTime.Now.Subtract(_textProcessBeginTime);
			_nowTalkLogicState = TalkLogicState.Idle;
			if (!_uiTalk.cancelTalk)
			{
				if (!_isError)
				{
					byte[] audioBuffer = SpeechManager.Instance.GetAudioBuffer();
					string audioID = GetAudioID();
					SaveRecordSendToCos(audioID, audioBuffer);
					Debug.Log(_talkText + " 耗时：" + timeSpan.TotalMilliseconds + "毫秒");
					_talkText = string.Empty;
					_isError = false;
					Debug.Log("DoTaskOver:successes");
				}
				else
				{
					_isError = true;
					Debug.Log("DoTaskOver:failed");
				}
			}
		}

		private string GetAudioID()
		{
			return DateTime.Now.ToFileTimeUtc().ToString();
		}

		private void DoTaskCancle()
		{
			Debug.Log("CallBack: 取消语音任务。。。");
		}

		private void DoRecordBegin()
		{
			Debug.Log("CallBack: 开始录音。。。");
		}

		private void DoRecordEnd()
		{
			_talkTime = DateTime.Now.Subtract(_talkBeginTime).TotalSeconds.ToString();
			_textProcessBeginTime = DateTime.Now;
			Debug.Log("CallBack: 正在识别。。。 this._talkTime = " + _talkTime);
		}

		private void PlayRecordOver()
		{
			Debug.Log("CallBack: 播放录音结束。。。");
		}
	}
}

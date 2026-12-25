using Game.Core.Common;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Talk
{
	public class BRMarsVoiceManager : SingletonBase<BRMarsVoiceManager>
	{
		private string _talkTime = string.Empty;

		public void InitMarsVoice()
		{
			RegistCallbacks();
		}

		public void RegistCallbacks()
		{
		}

		public void DoMsgProcessVoiceUploadSuccess(string[] args)
		{
			string text = args[0];
			if (string.IsNullOrEmpty(text))
			{
				Debug.Log("MarsVoice upload key is null");
				return;
			}
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>();
			panel.SendTalkRemotePath(text, _talkTime);
		}

		public void StartRecording()
		{
		}

		public void StopRecording()
		{
		}

		public void CancleTask()
		{
		}
	}
}

#define LOG_DEBUG
using System.IO;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Panel;
using Game.Player.General;
using TitanUtil;
using com.cyou.media;
using com.cyou.media.cos;

namespace Game.Talk
{
	public class BRCosManager : SingletonBase<BRCosManager>
	{
		private const string APP_ID = "1252347920";

		private const string BUCKET_NAME = "sloh-voice";

		private const string SECREID = "AKIDfFgzCGHuUt7B4mRiuwy8ED1fCYjjFXhg";

		private const string SECRETKEY = "XvCXjlcO0UnuqcEnFalcJpBMMAnFWdZL";

		private const string REGION = "gz";

		private string _fakeImageRemotePath = string.Empty;

		private bool _isDebug = true;

		private CosState _nowCosState;

		private string _talkTime;

		public void InitCos()
		{
			SA_Singleton<TXCosManager>.Instance.InitCos("1252347920", "sloh-voice", "AKIDfFgzCGHuUt7B4mRiuwy8ED1fCYjjFXhg", "XvCXjlcO0UnuqcEnFalcJpBMMAnFWdZL", "gz", _isDebug);
			SA_Singleton<TXCosManager>.Instance.OnUploadFileAction = UploadCallback;
			SA_Singleton<TXCosManager>.Instance.OnDeleteFileAction = DeleteCallback;
			SA_Singleton<TXCosManager>.Instance.SetFakeImageRemotePath(_fakeImageRemotePath);
		}

		public void UploadFile(string filePath, string audioID, string talkTime)
		{
			_nowCosState = CosState.Upload;
			_talkTime = talkTime;
			bool flag = File.Exists(filePath);
			Log.Debug("OnUploadFile, filePath = {0}, FileExist = {1}", filePath, flag);
			string dir = string.Format("{0}/{1}", "BRSpeech", SingletonBase<PlayerGeneral>.Instance.Uid);
			SA_Singleton<TXCosManager>.Instance.UploadFile(filePath, dir, -1L);
		}

		public CosState GetNowState()
		{
			return _nowCosState;
		}

		private void UploadCallback(string code, string localPath, string remotePath)
		{
			if (code != "0")
			{
				Log.Error("Upload, code = {0}, localPath = {1}, remotePath = {2}", code, localPath, remotePath);
				string strMsg = $"{CommonUtil.GetText(119)}{code}";
				BR.GSceneMgr.ShowConfirmMsg(strMsg, null);
			}
			else
			{
				Log.Debug("Upload, code = {0}, localPath = {1}, remotePath = {2}", code, localPath, remotePath);
				PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>();
				panel.SendTalkRemotePath(remotePath, _talkTime);
				_nowCosState = CosState.Idle;
			}
		}

		private void DeleteCallback(string code, string msg, string remotePath)
		{
			Log.Debug("Delete, code = {0}, msg = {1}, remotePath = {2}", code, msg, remotePath);
		}

		private float GetUpLoadProgress()
		{
			return SA_Singleton<TXCosManager>.Instance.GetUpLoadProgress() * 100f;
		}
	}
}

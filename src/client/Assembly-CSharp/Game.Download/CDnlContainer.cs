using System;
using System.IO;
using Defines;
using Game.Utility;
using UnityEngine;

namespace Game.Download
{
	public class CDnlContainer : CBaseSmallObj
	{
		private const string C_SplitDirKey = "/";

		private E_DownloadStatus FStatus;

		private WWW m_cMainBody;

		private byte m_byDownloadCount;

		private byte m_byNotFoundCount;

		private bool m_bDoNotAutoRedownThisTime;

		private string m_strRegisterTrace;

		internal RDnlContainInfo RequestInfo;

		internal bool IsTxtFile => GlobalFunc.IsTxtFile(PureFileName);

		internal E_DownloadStatus CurrentStatus => FStatus;

		internal byte DownloadCount
		{
			get
			{
				return m_byDownloadCount;
			}
			private set
			{
				m_byDownloadCount = value;
			}
		}

		internal byte FileNotFoundCount
		{
			get
			{
				return m_byNotFoundCount;
			}
			private set
			{
				m_byNotFoundCount = value;
			}
		}

		internal bool DoNotAutoRedown
		{
			get
			{
				return m_bDoNotAutoRedownThisTime;
			}
			private set
			{
				m_bDoNotAutoRedownThisTime = value;
			}
		}

		internal string InputFileName => RequestInfo.FInputName;

		internal string PureFileName => RequestInfo.FTargetname;

		internal string SubUrlDir => RequestInfo.FSubDirPath;

		internal bool IsKeep => (RequestInfo.FDnlOpt & E_DownloadOption.UseKeeper) == E_DownloadOption.UseKeeper;

		internal bool IsNoCacheDownload => (RequestInfo.FDnlOpt & E_DownloadOption.NoVersionCtrl) == E_DownloadOption.NoVersionCtrl;

		internal bool IsFullUrlPath => (RequestInfo.FDnlOpt & E_DownloadOption.IsFullUrlPath) == E_DownloadOption.IsFullUrlPath;

		internal bool IsU3dBundle => (RequestInfo.FDnlOpt & E_DownloadOption.IsUnity3dPack) == E_DownloadOption.IsUnity3dPack;

		internal bool NoFixExtension => (RequestInfo.FDnlOpt & E_DownloadOption.DontChgExtension) == E_DownloadOption.DontChgExtension;

		internal bool IsBigAss => RequestInfo.FSuccCallBackList != null && RequestInfo.FSuccCallBackList.Count > 0;

		internal float DownloadProgress
		{
			get
			{
				if (m_cMainBody == null)
				{
					return 0f;
				}
				return m_cMainBody.progress;
			}
		}

		public WWW CompleteWWW
		{
			get
			{
				if (CurrentStatus != E_DownloadStatus.Complete)
				{
					return null;
				}
				return m_cMainBody;
			}
		}

		public string GetCallDownloadTrace()
		{
			return m_strRegisterTrace;
		}

		internal static CDnlContainer Create(string strName, E_DownloadOption eOpts, FDnlCallBack fCbSucc, FStrProcOfVoid fCbFailed)
		{
			CDnlContainer cDnlContainer = ScriptableObject.CreateInstance<CDnlContainer>();
			string text = strName;
			string text2 = string.Empty;
			if (strName.IndexOf("http://") == 0 || strName.IndexOf("https://", StringComparison.OrdinalIgnoreCase) == 0 || strName.IndexOf("file:///", StringComparison.OrdinalIgnoreCase) == 0 || strName.IndexOf("file://", StringComparison.OrdinalIgnoreCase) == 0 || strName.IndexOf(GlobalFunc.GetLocalRootPath(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				eOpts |= E_DownloadOption.IsFullUrlPath;
				if (strName.IndexOf("file:///") == 0 || strName.IndexOf(GlobalFunc.GetLocalRootPath(), StringComparison.OrdinalIgnoreCase) == 0 || strName.IndexOf("file://", StringComparison.OrdinalIgnoreCase) == 0)
				{
					eOpts |= E_DownloadOption.NoVersionCtrl;
				}
			}
			else if (strName.Contains("/"))
			{
				string[] separator = new string[1] { "/" };
				string[] array = strName.Split(separator, StringSplitOptions.None);
				int num = array.Length - 1;
				text = array[num];
				if (array.Length > 2)
				{
					for (int i = 0; i < num; i++)
					{
						text2 = text2 + array[i] + "/";
					}
				}
				else
				{
					text2 = array[0];
				}
			}
			string extension = Path.GetExtension(text);
			if (string.IsNullOrEmpty(extension) || string.Equals(extension, ".unity3d"))
			{
				eOpts |= E_DownloadOption.IsUnity3dPack;
				if (!cDnlContainer.NoFixExtension && string.Equals(extension, ".unity3d"))
				{
					text = text.Replace(".unity3d", string.Empty);
				}
			}
			else if ((eOpts & E_DownloadOption.IsUnity3dPack) == E_DownloadOption.IsUnity3dPack)
			{
				eOpts ^= E_DownloadOption.IsUnity3dPack;
			}
			cDnlContainer.RequestInfo = new RDnlContainInfo(strName, text, text2, eOpts, fCbSucc, fCbFailed);
			cDnlContainer.m_strRegisterTrace = GlobalFunc.GetTraceMethodName(8, 1, "->");
			return cDnlContainer;
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			m_cMainBody = null;
			FStatus = E_DownloadStatus.NotStart;
			DownloadCount = 0;
			FileNotFoundCount = 0;
		}

		protected override void OnDestroy()
		{
			DoFreeWWW();
			RequestInfo.OnDestroy();
			base.OnDestroy();
		}

		private void DoFreeWWW()
		{
			if (m_cMainBody == null)
			{
				return;
			}
			try
			{
				if (CurrentStatus != E_DownloadStatus.Complete || IsTxtFile)
				{
					return;
				}
				if (m_cMainBody.assetBundle != null)
				{
					m_cMainBody.assetBundle.Unload(unloadAllLoadedObjects: true);
				}
			}
			catch (Exception message)
			{
				Debug.LogError(message);
			}
			m_cMainBody.Dispose();
			m_cMainBody = null;
		}

		internal void RecGo(WWW goMain)
		{
			DoFreeWWW();
			if (goMain == null)
			{
				FStatus = E_DownloadStatus.Error;
				return;
			}
			m_cMainBody = goMain;
			DownloadCount = (byte)Mathf.Min(255, DownloadCount + 1);
			FStatus = E_DownloadStatus.NotFinish;
		}

		internal void DeattachWWW()
		{
			m_cMainBody = null;
		}

		internal void DoFixDirectDown(bool bIsON)
		{
			if (bIsON)
			{
				RequestInfo.FDnlOpt |= E_DownloadOption.NoVersionCtrl;
			}
			else
			{
				RequestInfo.FDnlOpt &= ~E_DownloadOption.NoVersionCtrl;
			}
		}

		internal void DoUpdateDownloadStatus()
		{
			if (FStatus == E_DownloadStatus.Complete || FStatus == E_DownloadStatus.Error)
			{
				return;
			}
			if (m_cMainBody == null)
			{
				FStatus = E_DownloadStatus.NotStart;
				return;
			}
			try
			{
				if (!m_cMainBody.isDone)
				{
					FStatus = E_DownloadStatus.NotFinish;
					return;
				}
				try
				{
					if (m_cMainBody.error != null)
					{
						bool flag = false;
						string error = m_cMainBody.error;
						if (error.IndexOf("404 Not Found") >= 0 || error.IndexOf("Couldn't open file") >= 0)
						{
							flag = true;
							FileNotFoundCount++;
						}
						if (error.IndexOf("could not be loaded because it references scripts that are not compatible with the currently loaded ones.") >= 0)
						{
							Debug.LogError(InputFileName + " 下載完畢但內容太舊，請Reimport後重新生成Bundle！(OLD VERSION bundle reference scripts)");
							DoNotAutoRedown = true;
						}
						else if (error.IndexOf("can't be loaded because another AssetBundle with the same files is already loaded") >= 0)
						{
							Debug.LogError(InputFileName + " 已經下載且尚保留在記憶體內，請嘗試使用Keeper的方法載入檔案!(DUP download call)");
							DoNotAutoRedown = true;
						}
						else if (flag)
						{
							Debug.LogError(m_cMainBody.url + " 目標檔案不存在(target file NOT EXISTS).");
						}
						else
						{
							Debug.LogError(InputFileName + " 下載失敗(other error) 錯誤內容1:" + error);
						}
						FStatus = E_DownloadStatus.Error;
						return;
					}
					if (!IsTxtFile)
					{
						try
						{
							if (m_cMainBody.assetBundle != null)
							{
								FStatus = E_DownloadStatus.Complete;
								Debug.Log("** DnlMgr Complete ** " + m_cMainBody.url);
								return;
							}
						}
						catch (Exception ex)
						{
							Debug.LogError("Maybe get assetbundle err ? " + ex.Message);
						}
					}
					if (IsTxtFile)
					{
						if (!string.IsNullOrEmpty(m_cMainBody.text) && !m_cMainBody.text.Contains("404 Not Found"))
						{
							FStatus = E_DownloadStatus.Complete;
							try
							{
								Debug.Log("** DnlMgr Complete (TxtFile) ** " + m_cMainBody.url);
								return;
							}
							catch
							{
								return;
							}
						}
						if (!string.IsNullOrEmpty(m_cMainBody.text))
						{
							if (BR.GDeveLogDownload)
							{
								Debug.LogWarning("下載失敗 錯誤內容2:" + m_cMainBody.text);
							}
							if (m_cMainBody.text.Contains("404 Not Found"))
							{
								FileNotFoundCount++;
							}
						}
						FStatus = E_DownloadStatus.Error;
						return;
					}
					FStatus = E_DownloadStatus.Complete;
					try
					{
						Debug.Log("** DnlMgr Complete ** " + m_cMainBody.url);
					}
					catch
					{
					}
				}
				catch (Exception message)
				{
					if (BR.GDeveLogDownload)
					{
						Debug.LogWarning(message);
					}
					FStatus = E_DownloadStatus.Error;
				}
			}
			catch (Exception message2)
			{
				if (BR.GDeveLogDownload)
				{
					Debug.LogWarning(message2);
				}
				FStatus = E_DownloadStatus.Error;
			}
		}
	}
}

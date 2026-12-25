using System;
using System.Collections.Generic;
using Defines;
using Game.Utility;
using UnityEngine;

namespace Game.Download
{
	public class CDownloadMgr : MonoBehaviour
	{
		private Dictionary<string, CDnlContainer> mtRegisterdMap;

		private List<CDnlContainer> mtDownloadingList;

		private List<string> mtDownloadingNameList;

		private List<string> mtNeverDownloadList;

		private byte mbyRedownloadLimit;

		private byte mbyCompleteCallPerUpd;

		private FStrFunc FGetUrlRootPath;

		private IBundleVerHolder FVerHolder;

		private IWWWKeeper FKeeper;

		private byte MaxRedownload => mbyRedownloadLimit;

		private string UrlBase
		{
			get
			{
				if (FGetUrlRootPath != null)
				{
					return FGetUrlRootPath();
				}
				return "http://127.0.0.1/";
			}
		}

		public static CDownloadMgr Create(GameObject oParent, FStrFunc GetUrlFunc, byte byProjRedownloadLimit, IWWWKeeper cKeeper)
		{
			if (!oParent)
			{
				throw new Exception("必須給予建立下載管理者的掛載物件");
			}
			if (GetUrlFunc == null)
			{
				throw new Exception("必須定義基礎Url路徑的方法");
			}
			CDownloadMgr cDownloadMgr = GlobalFunc.AddComponent<CDownloadMgr>(oParent);
			cDownloadMgr.FGetUrlRootPath = GetUrlFunc;
			cDownloadMgr.mbyRedownloadLimit = byProjRedownloadLimit;
			cDownloadMgr.mbyCompleteCallPerUpd = (byte)Mathf.Max(1, SystemInfo.processorCount / 2);
			cDownloadMgr.mtRegisterdMap = new Dictionary<string, CDnlContainer>();
			cDownloadMgr.mtDownloadingList = new List<CDnlContainer>();
			cDownloadMgr.mtDownloadingNameList = new List<string>();
			cDownloadMgr.mtNeverDownloadList = new List<string>();
			cDownloadMgr.FKeeper = cKeeper;
			return cDownloadMgr;
		}

		private void Destroy()
		{
			DoClearAll();
			mtRegisterdMap = null;
			mtNeverDownloadList.Clear();
			mtNeverDownloadList = null;
		}

		private void DoClearAll()
		{
			if (mtRegisterdMap != null && mtRegisterdMap.Count > 0)
			{
				foreach (KeyValuePair<string, CDnlContainer> item in mtRegisterdMap)
				{
					CDnlContainer value = item.Value;
					BR.KillObject(value);
					value = null;
				}
			}
			mtRegisterdMap.Clear();
			mtDownloadingList.Clear();
			mtDownloadingNameList.Clear();
		}

		private string GetFullDnlPathName(CDnlContainer cContain)
		{
			string strOrig = ((cContain.SubUrlDir != null) ? cContain.SubUrlDir : string.Empty);
			if (UrlBase.StartsWith("file:///") && !cContain.IsNoCacheDownload)
			{
				cContain.DoFixDirectDown(bIsON: true);
			}
			string text = UrlBase.checkAddSplitDir() + strOrig.checkAddSplitDir();
			text += cContain.PureFileName;
			if (cContain.IsU3dBundle && !cContain.NoFixExtension)
			{
				text += ".unity3d";
			}
			return text;
		}

		private void Update()
		{
			if (!DoUpdateRednlOrDel())
			{
				DoUpdateRefreshNotFinish();
				if (!DoUpdateProcessComplete())
				{
					DoUpdateStartDownload();
				}
			}
		}

		private bool DoEraseOneInUpd(int iListIdx, string strDName)
		{
			bool result = false;
			if (iListIdx >= 0)
			{
				mtDownloadingList.RemoveAt(iListIdx);
				mtDownloadingNameList.RemoveAt(iListIdx);
				result = true;
			}
			if (!string.IsNullOrEmpty(strDName) && mtRegisterdMap.ContainsKey(strDName))
			{
				CDnlContainer oTar = mtRegisterdMap[strDName];
				BR.KillObject(oTar);
				mtRegisterdMap.Remove(strDName);
				result = true;
			}
			return result;
		}

		private bool DoUpdateRednlOrDel()
		{
			if (mtDownloadingList == null || mtDownloadingList.Count <= 0)
			{
				return false;
			}
			bool result = false;
			CDnlContainer cDnlContainer = null;
			FStrProcOfVoid fStrProcOfVoid = null;
			for (int num = mtDownloadingList.Count - 1; num >= 0; num--)
			{
				cDnlContainer = mtDownloadingList[num];
				if (!cDnlContainer)
				{
					mtDownloadingList.RemoveAt(num);
					mtDownloadingNameList.RemoveAt(num);
				}
				else if (cDnlContainer.CurrentStatus == E_DownloadStatus.Error)
				{
					string inputFileName = cDnlContainer.InputFileName;
					if (cDnlContainer.DownloadCount > MaxRedownload || cDnlContainer.FileNotFoundCount > 0)
					{
						if (!mtNeverDownloadList.Contains(inputFileName))
						{
							mtNeverDownloadList.Add(inputFileName);
						}
						if (cDnlContainer.RequestInfo.FFailedCallBackList != null)
						{
							for (int i = 0; i < cDnlContainer.RequestInfo.FFailedCallBackList.Count; i++)
							{
								try
								{
									fStrProcOfVoid = cDnlContainer.RequestInfo.FFailedCallBackList[i];
									fStrProcOfVoid?.Invoke(inputFileName);
								}
								catch (Exception ex)
								{
									Debug.LogError($"下載檔{inputFileName} 註冊的失敗回調方法 {fStrProcOfVoid.ToString()} 發生錯誤! {ex.Message} {ex.StackTrace}");
								}
							}
							result = DoEraseOneInUpd(num, inputFileName);
							cDnlContainer.RequestInfo.FFailedCallBackList.Clear();
						}
					}
					else if (cDnlContainer.DoNotAutoRedown)
					{
						result = DoEraseOneInUpd(num, inputFileName);
					}
					else
					{
						ExecuteDownload(cDnlContainer);
					}
				}
			}
			return result;
		}

		private void DoUpdateRefreshNotFinish()
		{
			if (mtDownloadingList == null || mtDownloadingList.Count <= 0)
			{
				return;
			}
			CDnlContainer cDnlContainer = null;
			for (int i = 0; i < mtDownloadingList.Count; i++)
			{
				cDnlContainer = mtDownloadingList[i];
				if ((bool)cDnlContainer && cDnlContainer.CurrentStatus == E_DownloadStatus.NotFinish)
				{
					cDnlContainer.DoUpdateDownloadStatus();
				}
			}
		}

		private bool DoUpdateProcessComplete()
		{
			if (mtDownloadingList == null || mtDownloadingList.Count <= 0)
			{
				return false;
			}
			bool result = false;
			int num = 0;
			bool flag = FKeeper != null;
			CDnlContainer cDnlContainer = null;
			FDnlCallBack fDnlCallBack = null;
			string text = null;
			for (int num2 = mtDownloadingList.Count - 1; num2 >= 0; num2--)
			{
				cDnlContainer = mtDownloadingList[num2];
				if ((bool)cDnlContainer)
				{
					text = cDnlContainer.InputFileName;
					if (cDnlContainer.CurrentStatus == E_DownloadStatus.Complete)
					{
						WWW completeWWW = cDnlContainer.CompleteWWW;
						if (cDnlContainer.IsKeep && flag)
						{
							cDnlContainer.DeattachWWW();
							FKeeper.DoKeepOne(text, completeWWW);
						}
						if (cDnlContainer.IsBigAss)
						{
							num++;
							for (int i = 0; i < cDnlContainer.RequestInfo.FSuccCallBackList.Count; i++)
							{
								try
								{
									fDnlCallBack = cDnlContainer.RequestInfo.FSuccCallBackList[i];
									fDnlCallBack?.Invoke(cDnlContainer.InputFileName, completeWWW);
								}
								catch (Exception ex)
								{
									Debug.LogError($"下載檔{text} 註冊的下載成功回調方法 {fDnlCallBack.Method.Name.ToString()} 發生錯誤! {ex.Message} {ex.StackTrace}");
								}
							}
							cDnlContainer.RequestInfo.FSuccCallBackList.Clear();
						}
						result = DoEraseOneInUpd(num2, text);
						if (num > mbyCompleteCallPerUpd)
						{
							break;
						}
					}
				}
			}
			return result;
		}

		private void DoUpdateStartDownload()
		{
			if (mtRegisterdMap == null || mtRegisterdMap.Count <= 0)
			{
				return;
			}
			List<string> list = null;
			using (Dictionary<string, CDnlContainer>.Enumerator enumerator = mtRegisterdMap.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string key = enumerator.Current.Key;
					CDnlContainer value = enumerator.Current.Value;
					if (!value)
					{
						if (list == null)
						{
							list = new List<string>();
						}
						if (!string.IsNullOrEmpty(key) && !list.Contains(key))
						{
							list.Add(key);
						}
					}
					if (value.CurrentStatus == E_DownloadStatus.NotStart && ExecuteDownload(value) && !mtDownloadingList.Contains(value))
					{
						mtDownloadingList.Add(value);
						mtDownloadingNameList.Add(value.InputFileName);
					}
				}
			}
			if (list != null && list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					mtRegisterdMap.Remove(list[i]);
				}
				list.Clear();
				list = null;
			}
		}

		private bool ExecuteDownload(CDnlContainer cContainer)
		{
			if (cContainer == null)
			{
				return false;
			}
			if (cContainer.CurrentStatus != 0 && cContainer.CurrentStatus != E_DownloadStatus.Error)
			{
				return false;
			}
			if (FVerHolder == null)
			{
				return false;
			}
			int num = 0;
			string text = cContainer.InputFileName;
			if (!cContainer.IsFullUrlPath)
			{
				num = FVerHolder.GetBundleVersion(cContainer.InputFileName);
				text = GlobalFunc.CombineStr(GetFullDnlPathName(cContainer), "?v=", num);
			}
			WWW wWW = null;
			wWW = ((!cContainer.IsNoCacheDownload) ? WWW.LoadFromCacheOrDownload(text, num) : new WWW(text));
			Debug.Log("** DnlMgr Start WWW ** " + text);
			if (wWW != null)
			{
				cContainer.RecGo(wWW);
			}
			return true;
		}

		public void OnSetHolder(IBundleVerHolder cHolder)
		{
			FVerHolder = cHolder;
		}

		internal bool RegisterDownload(string strSubDirPathName, FDnlCallBack fCbSucc, FStrProcOfVoid fCbFailed, E_DownloadOption eOpt = E_DownloadOption.IsUnity3dPack)
		{
			if (string.IsNullOrEmpty(strSubDirPathName) || strSubDirPathName.Equals("0"))
			{
				return false;
			}
			if (mtNeverDownloadList.Contains(strSubDirPathName))
			{
				return false;
			}
			if (mtRegisterdMap.ContainsKey(strSubDirPathName))
			{
				CDnlContainer cDnlContainer = mtRegisterdMap[strSubDirPathName];
				if ((bool)cDnlContainer)
				{
					cDnlContainer.RequestInfo.AddSuccDo(fCbSucc);
					cDnlContainer.RequestInfo.AddFailedDo(fCbFailed);
					return true;
				}
			}
			CDnlContainer value = CDnlContainer.Create(strSubDirPathName, eOpt, fCbSucc, fCbFailed);
			if (!mtRegisterdMap.ContainsKey(strSubDirPathName))
			{
				mtRegisterdMap.Add(strSubDirPathName, value);
			}
			else
			{
				mtRegisterdMap[strSubDirPathName] = value;
			}
			return true;
		}

		internal bool CancelOneDownload(string strSubDirPathName, FDnlCallBack fCbSuccZ, FStrProcOfVoid fCbFailed)
		{
			if (!mtRegisterdMap.ContainsKey(strSubDirPathName))
			{
				return true;
			}
			CDnlContainer cDnlContainer = mtRegisterdMap[strSubDirPathName];
			if (!cDnlContainer)
			{
				return true;
			}
			bool flag = cDnlContainer.RequestInfo.DelSuccDo(fCbSuccZ);
			bool flag2 = cDnlContainer.RequestInfo.DelFailedDo(fCbFailed);
			if (flag && flag2)
			{
				mtRegisterdMap.Remove(strSubDirPathName);
				if (mtDownloadingList.Contains(cDnlContainer))
				{
					mtDownloadingNameList.Remove(cDnlContainer.InputFileName);
					mtDownloadingList.Remove(cDnlContainer);
				}
				BR.KillObject(cDnlContainer);
				return true;
			}
			return false;
		}

		internal bool IsHandling(string strSubDirPathName)
		{
			return mtRegisterdMap.ContainsKey(strSubDirPathName) || mtDownloadingNameList.Contains(strSubDirPathName);
		}
	}
}

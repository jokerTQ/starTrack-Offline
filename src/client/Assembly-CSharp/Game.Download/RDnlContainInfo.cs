using System.Collections.Generic;
using Defines;

namespace Game.Download
{
	public struct RDnlContainInfo
	{
		internal string FInputName;

		internal string FTargetname;

		internal string FSubDirPath;

		internal E_DownloadOption FDnlOpt;

		internal List<FDnlCallBack> FSuccCallBackList;

		internal List<FStrProcOfVoid> FFailedCallBackList;

		internal RDnlContainInfo(string strInputName, string strPureFileName, string strSubDir, E_DownloadOption opts, FDnlCallBack fCbSucc, FStrProcOfVoid fCbFailed)
		{
			FInputName = strInputName;
			FTargetname = strPureFileName;
			FSubDirPath = strSubDir;
			FDnlOpt = opts;
			FSuccCallBackList = null;
			FFailedCallBackList = null;
			AddSuccDo(fCbSucc);
			AddFailedDo(fCbFailed);
		}

		internal void OnDestroy()
		{
			if (FSuccCallBackList != null)
			{
				FSuccCallBackList.Clear();
			}
			FSuccCallBackList = null;
			if (FFailedCallBackList != null)
			{
				FFailedCallBackList.Clear();
			}
			FFailedCallBackList = null;
		}

		internal void AddSuccDo(FDnlCallBack fCbSucc)
		{
			if (fCbSucc != null)
			{
				if (FSuccCallBackList == null)
				{
					FSuccCallBackList = new List<FDnlCallBack>();
				}
				if (!FSuccCallBackList.Contains(fCbSucc))
				{
					FSuccCallBackList.Add(fCbSucc);
				}
			}
		}

		internal void AddFailedDo(FStrProcOfVoid fCbFailed)
		{
			if (fCbFailed != null)
			{
				if (FFailedCallBackList == null)
				{
					FFailedCallBackList = new List<FStrProcOfVoid>();
				}
				if (!FFailedCallBackList.Contains(fCbFailed))
				{
					FFailedCallBackList.Add(fCbFailed);
				}
			}
		}

		internal bool DelSuccDo(FDnlCallBack fCbSucc)
		{
			if (fCbSucc != null && FSuccCallBackList != null && FSuccCallBackList.Contains(fCbSucc))
			{
				FSuccCallBackList.Remove(fCbSucc);
			}
			return FSuccCallBackList == null || FSuccCallBackList.Count <= 0;
		}

		internal bool DelFailedDo(FStrProcOfVoid fCbFailed)
		{
			if (fCbFailed != null && FFailedCallBackList != null && FFailedCallBackList.Contains(fCbFailed))
			{
				FFailedCallBackList.Remove(fCbFailed);
			}
			return FFailedCallBackList == null || FFailedCallBackList.Count <= 0;
		}
	}
}

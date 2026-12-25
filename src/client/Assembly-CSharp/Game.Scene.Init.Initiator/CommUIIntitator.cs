using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Download;
using Game.Gui.Panel;
using MovementEffects;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public class CommUIIntitator : InitiatorBase
	{
		private List<string> _mtWaitingCommPnls;

		public static CommUIIntitator Instance { get; private set; }

		public override E_InitErrLv ErrorLevel
		{
			get
			{
				if (base.Error != null)
				{
					return E_InitErrLv.HALT;
				}
				return E_InitErrLv.PASS;
			}
		}

		private void Awake()
		{
			Instance = this;
		}

		private void OnDestroy()
		{
			BR.GCorePanelMgr.RemovePanel("panel_download");
			if (Instance == this)
			{
				Instance = null;
			}
		}

		private void OnCommPnlLaunchDone(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			string item = resObj.name;
			if (_mtWaitingCommPnls != null && _mtWaitingCommPnls.Contains(item))
			{
				_mtWaitingCommPnls.Remove(item);
			}
		}

		private void LaunchOneCommPanel(string strPanelName, PanelAnchor anchorTo, PanelControlOption eOpt, PanelGroup grp = PanelGroup.GameUI)
		{
			if (_mtWaitingCommPnls == null)
			{
				_mtWaitingCommPnls = new List<string>();
			}
			if (!_mtWaitingCommPnls.Contains(strPanelName))
			{
				_mtWaitingCommPnls.Add(strPanelName);
				BR.GCorePanelMgr.LaunchPanel(strPanelName, anchorTo, OnCommPnlLaunchDone, eOpt, -1, grp);
			}
		}

		private void SetDnlPatchUI()
		{
			PanelDownload panel = BR.GCorePanelMgr.GetPanel<PanelDownload>("panel_download");
			if ((bool)panel)
			{
				DownloadFirstPatchInitiator component = base.gameObject.GetComponent<DownloadFirstPatchInitiator>();
				if ((bool)component)
				{
					component.SetPanelDownload(panel);
				}
				DownloadPatchInitiator component2 = base.gameObject.GetComponent<DownloadPatchInitiator>();
				if ((bool)component2)
				{
					component2.SetPanelDownload(panel);
				}
				DownloadPatchHighModelInitiator component3 = base.gameObject.GetComponent<DownloadPatchHighModelInitiator>();
				if ((bool)component3)
				{
					component3.SetPanelDownload(panel);
				}
			}
		}

		private void InitGamePanelMgr()
		{
			BR.GPanelMgr.OnMaskObjReady();
			BR.GPanelMgr.DoAdjScreen();
			BR.GPanelMgr.OnGetLoadingMinor();
		}

		private bool OnCompleteLoadPanelAtlasRef(string strFileName, WWW cDownload)
		{
			SingletonBase<AtlasRefHandler>.FInstanced.ReadAll(strFileName, cDownload);
			return true;
		}

		private void OnFailLoadPanelAtlasRef(string strDnFileName)
		{
			Debug.LogError("載 " + strDnFileName + " 失敗");
			base.Error = new Exception("Load " + strDnFileName + " failed");
			SingletonBase<PanelSysMsgUtil>.FInstanced.ShowConfirmMsgAndReturnInit(SysMsgString.GetInitResourceFailed);
		}

		public IEnumerator<float> LoadAtlasRefFile()
		{
			SingletonBase<AtlasRefHandler>.Touch();
			yield return Timing.WaitForOneFrame;
			string strRefDataUri = "data/atlas_refs/all_atlas_mapping.bytes";
			if (!BR.CallDownload(strRefDataUri, OnCompleteLoadPanelAtlasRef, OnFailLoadPanelAtlasRef, E_DownloadOption.IsUnity3dPack | E_DownloadOption.NoVersionCtrl))
			{
				Debug.LogError("Call download " + strRefDataUri + " failed!");
			}
			else
			{
				yield return Timing.WaitForOneFrame;
			}
			while (!SingletonBase<AtlasRefHandler>.FInstanced.MappingFileReady && base.Error == null)
			{
				yield return Timing.WaitForOneFrame;
			}
		}

		protected override IEnumerator<float> OnExecute()
		{
			base.Error = null;
			if (BR.PanelBundleEnable)
			{
				while (string.IsNullOrEmpty(BR.GAssetMgr.BundleHost))
				{
					Debug.Log("BundleHost NOT ready..");
					yield return Timing.WaitForOneFrame;
				}
				IEnumerator<float> enu2 = LoadAtlasRefFile();
				while (enu2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				if (base.Error != null)
				{
					Debug.LogError("Atlas reference load failed " + base.Error);
					yield break;
				}
			}
			BR.GCorePanelMgr.LaunchPanel("CommPanel_ClickFX", PanelAnchor.Center, PanelControlOption.ActivePanel, 10000, PanelGroup.GameTopUI);
			LaunchOneCommPanel("panel_loading_minor", PanelAnchor.Center, PanelControlOption.ActivePanel);
			yield return Timing.WaitForOneFrame;
			LaunchOneCommPanel("Panel_Mask_T", PanelAnchor.Top, PanelControlOption.ActivePanel, PanelGroup.SysUI);
			LaunchOneCommPanel("Panel_Mask_R", PanelAnchor.Right, PanelControlOption.ActivePanel, PanelGroup.SysUI);
			LaunchOneCommPanel("Panel_Mask_B", PanelAnchor.Bottom, PanelControlOption.ActivePanel, PanelGroup.SysUI);
			LaunchOneCommPanel("Panel_Mask_L", PanelAnchor.Left, PanelControlOption.ActivePanel, PanelGroup.SysUI);
			yield return Timing.WaitForOneFrame;
			LaunchOneCommPanel("panel_download", PanelAnchor.Center, PanelControlOption.DontDo);
			yield return Timing.WaitForOneFrame;
			while (_mtWaitingCommPnls.Count > 0)
			{
				yield return Timing.WaitForOneFrame;
			}
			SetDnlPatchUI();
			InitGamePanelMgr();
		}
	}
}

using System;
using System.Collections.Generic;
using Game.Core.Asset;
using Game.Design;
using Game.Download;
using MovementEffects;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public sealed class DesignInitiator : InitiatorBase
	{
		[SerializeField]
		private string[] _initialForms = new string[0];

		private List<Type> _initFormTypes;

		private List<string> _mgrUriList;

		private RTDesignManager _currMgr;

		public override E_InitErrLv ErrorLevel
		{
			get
			{
				if (base.Error != null)
				{
					return E_InitErrLv.RETRY;
				}
				return E_InitErrLv.PASS;
			}
		}

		private void Awake()
		{
			if (_initialForms == null || _initialForms.Length <= 0)
			{
				return;
			}
			_initFormTypes = new List<Type>();
			for (int i = 0; i < _initialForms.Length; i++)
			{
				if (!string.IsNullOrEmpty(_initialForms[i]))
				{
					Type type = FileVsRTForm.FileNameToRTType(_initialForms[i]);
					if (type != null)
					{
						_initFormTypes.Add(type);
					}
				}
			}
		}

		private void OnDestroy()
		{
			_currMgr = null;
			_mgrUriList = null;
		}

		protected override IEnumerator<float> OnExecute()
		{
			RTDesignUtil.ClearStaticRef();
			_currMgr = BR.GRTDesignMgr;
			_mgrUriList = _currMgr.NeedLoadFormUri;
			base.Error = null;
			bool bLoadFromLocal = Application.isEditor && string.IsNullOrEmpty(BR.GAssetMgr.BundleHost);
			_currMgr.PrepareLoadInit(bLoadFromLocal);
			if (!bLoadFromLocal)
			{
				DownloadAll();
			}
			while (!IsAllInitialFormsLoaded())
			{
				if (_currMgr.Error != null)
				{
					throw _currMgr.Error;
				}
				yield return Timing.WaitForOneFrame;
			}
		}

		private bool IsAllInitialFormsLoaded()
		{
			if (_initFormTypes == null || _initFormTypes.Count <= 0)
			{
				return true;
			}
			for (int i = 0; i < _initFormTypes.Count; i++)
			{
				if (!_currMgr.HasForm(_initFormTypes[i]))
				{
					return false;
				}
			}
			return true;
		}

		private void DownloadAll()
		{
			if (_mgrUriList == null || _mgrUriList.Count <= 0)
			{
				return;
			}
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.AddToPnlOnLoadingList(_currMgr.GetType().FullName, _currMgr.OutputWaitingFormsName);
			}
			for (int num = _mgrUriList.Count - 1; num >= 0; num--)
			{
				string value = AssetManager.toFullBundleUri(_mgrUriList[num]);
				if (string.IsNullOrEmpty(value))
				{
					_mgrUriList.RemoveAt(num);
				}
				else
				{
					BR.CallDownload(_mgrUriList[num], OnCompleteDownload, OnFailDownload, E_DownloadOption.IsUnity3dPack | E_DownloadOption.NoVersionCtrl);
				}
			}
		}

		private bool OnCompleteDownload(string strDwnName, WWW dnlObj)
		{
			if (!_currMgr.LoadMultiDesignBytesFromBundle(dnlObj))
			{
				if (base.Error == null)
				{
					base.Error = new Exception(_currMgr.Error.Message);
				}
				else
				{
					base.Error = new Exception(base.Error.Message + "\r\n" + _currMgr.Error.Message);
				}
			}
			if (_currMgr.CheckCompleteLoadToParseAll(bIsDownload: true) && (bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.RemoveFromPnlLoadingList(_currMgr.GetType().FullName);
			}
			return true;
		}

		private void OnFailDownload(string strDnFileName)
		{
		}
	}
}

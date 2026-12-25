using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Common.Json;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Conf
{
	public class ConfigPatch : ScriptableObject
	{
		private enum E_WebApiPatchState
		{
			NotStart,
			Begin,
			Finish,
			DetailProcessed,
			Error
		}

		[JsonObject(MemberSerialization.OptIn)]
		public struct RPatchSerInfo
		{
			[JsonProperty("Name")]
			public string Name;

			[JsonProperty("Scheme")]
			public int Scheme;

			[JsonProperty("Host")]
			public string Host;

			[JsonProperty("PatchMiddleNameHost")]
			public string PatchMiddleNameHost;

			[JsonProperty("PandoraPath")]
			public string PandoraPath;
		}

		private const int c_switch_line_off = -1;

		[SerializeField]
		private string _patchServerDefault = string.Empty;

		[SerializeField]
		private PatchServer[] _patchServers = new PatchServer[0];

		[SerializeField]
		private bool _abdCacheEnabled = true;

		[SerializeField]
		private AssetManager.CacheAuthorization _abdCacheAuthorization;

		[SerializeField]
		private bool _downloadAllPatch;

		private Dictionary<string, PatchServer> _serverLookup;

		private E_WebApiPatchState _meWebPatchGot;

		private List<string> _mtPatchLineLst = new List<string>();

		private int _miNowSwitchedLineNum = -1;

		public string PatchServerDefault
		{
			get
			{
				return _patchServerDefault;
			}
			set
			{
				_patchServerDefault = value;
			}
		}

		public bool AssetBundleCacheEnabled
		{
			get
			{
				return _abdCacheEnabled;
			}
			set
			{
				_abdCacheEnabled = value;
			}
		}

		public AssetManager.CacheAuthorization AssetBundleCacheAuthorization
		{
			get
			{
				return _abdCacheAuthorization;
			}
			set
			{
				_abdCacheAuthorization = value;
			}
		}

		public bool DownloadAllPatch
		{
			get
			{
				return _downloadAllPatch;
			}
			set
			{
				_downloadAllPatch = value;
			}
		}

		private Dictionary<string, PatchServer> ServerLookup
		{
			get
			{
				if (_serverLookup == null)
				{
					_serverLookup = new Dictionary<string, PatchServer>();
					if (_patchServers != null)
					{
						for (int i = 0; i < _patchServers.Length; i++)
						{
							PatchServer patchServer = _patchServers[i];
							_serverLookup.Add(patchServer.Name, patchServer);
						}
					}
				}
				return _serverLookup;
			}
		}

		private void OnEnable()
		{
			_serverLookup = null;
			if (!string.IsNullOrEmpty(_patchServerDefault) && ServerLookup.ContainsKey(_patchServerDefault) && !_mtPatchLineLst.Contains(_patchServerDefault))
			{
				_mtPatchLineLst.Add(_patchServerDefault);
				_miNowSwitchedLineNum = _mtPatchLineLst.IndexOf(_patchServerDefault);
			}
		}

		public void Init()
		{
			_meWebPatchGot = E_WebApiPatchState.NotStart;
		}

		public int ToMaxReTryCount(int iBase)
		{
			return iBase * _mtPatchLineLst.Count;
		}

		public bool HasPatchServer(string serverName)
		{
			return ServerLookup.ContainsKey(serverName);
		}

		public PatchServer GetDefaultPatchServer()
		{
			if (ServerLookup.TryGetValue(PatchServerDefault, out var value))
			{
				return value;
			}
			return null;
		}

		public void ClearPatchServers()
		{
			_patchServers = null;
		}

		public bool TrySwitchPatchLine()
		{
			if (_meWebPatchGot != E_WebApiPatchState.DetailProcessed)
			{
				return false;
			}
			if (_mtPatchLineLst == null || _mtPatchLineLst.Count <= 1)
			{
				return false;
			}
			_miNowSwitchedLineNum++;
			if (_miNowSwitchedLineNum >= _mtPatchLineLst.Count)
			{
				_miNowSwitchedLineNum = 0;
			}
			PatchServerDefault = _mtPatchLineLst[_miNowSwitchedLineNum];
			BR.GAssetMgr.BundleHost = GetDefaultPatchServer().Uri;
			if (BR.GDeveLog)
			{
				Debug.Log("Patch Server Changed!");
			}
			return true;
		}

		public void ParseAndSetPatch(string patchJson)
		{
			if (string.IsNullOrEmpty(patchJson))
			{
				return;
			}
			List<RPatchSerInfo> obj = null;
			if (!JsonSerializationUtil.DeserializeObject(patchJson, ref obj) || obj == null || obj.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < obj.Count; i++)
			{
				string text = obj[i].Name;
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(obj[i].Host))
				{
					PatchServer value = null;
					if (_serverLookup.TryGetValue(text, out value))
					{
						value.ReplaceInfo(obj[i]);
					}
					else
					{
						_serverLookup[text] = new PatchServer(obj[i]);
					}
					if (!_mtPatchLineLst.Contains(text))
					{
						_mtPatchLineLst.Add(text);
					}
					if (i == 0)
					{
						PatchServerDefault = text;
						_miNowSwitchedLineNum = _mtPatchLineLst.IndexOf(_patchServerDefault);
					}
				}
			}
			_meWebPatchGot = E_WebApiPatchState.DetailProcessed;
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Conf
{
	public sealed class ConfigWebApis : ScriptableObject
	{
		public enum WebModule
		{
			Login,
			Billing,
			Game
		}

		public enum WebApiID
		{
			LoginAccCreate = 1,
			LoginTokenCreate = 2,
			BiliTokenVerifyAndGetLoginToken = 3,
			BiliUOTokenVerifyAndLoginApi = 4,
			ShareJoyTokenVerifyAndLoginApi = 5,
			UJMarsSDKTokenVerifyAndLogin = 6,
			RedeemCodeCreate = 17,
			RedeemCodeStatus = 18,
			RedeemCodeSubmit = 19,
			BillingGetList = 31,
			BillingPurchase = 33,
			BillingPurchaseVerify = 35,
			BillingPurchaseUpdate = 37,
			BillingGetMPPrepay = 39,
			BillingGetMPReport = 41,
			BillingGetOrderInfo = 44,
			BiliBilling = 45,
			UJMarsOrderListReq = 50,
			GameGetVersionReq = 101,
			GameGetLoginServer = 102,
			GetWebServerUrl = 103,
			GameGetNewApkUrl = 104,
			GameGetAllLoginServers = 105,
			GameGetGameHelperUrl = 107
		}

		[Serializable]
		public sealed class WebApiCnf
		{
			[SerializeField]
			private WebApiID _id;

			[SerializeField]
			private string _checksumKey;

			public WebApiID ID
			{
				get
				{
					return _id;
				}
				internal set
				{
					_id = value;
				}
			}

			public string ChecksumKey => _checksumKey;
		}

		[Serializable]
		public sealed class WebModuleCnf
		{
			[SerializeField]
			private WebModule _module;

			[SerializeField]
			private string _path;

			[SerializeField]
			private List<WebApiCnf> _webApiCnfs = new List<WebApiCnf>();

			internal WebModule Module
			{
				get
				{
					return _module;
				}
				set
				{
					_module = value;
				}
			}

			internal string Path
			{
				get
				{
					return _path;
				}
				set
				{
					_path = value;
				}
			}

			internal List<WebApiCnf> WebApiCnfs
			{
				get
				{
					return _webApiCnfs;
				}
				set
				{
					_webApiCnfs = value;
				}
			}
		}

		[SerializeField]
		private string[] _webUrl;

		[SerializeField]
		private List<WebModuleCnf> _modules = new List<WebModuleCnf>();

		[NonSerialized]
		private Dictionary<WebModule, Dictionary<WebApiID, string>> _apiLookup;

		[NonSerialized]
		private Dictionary<WebModule, string> _modPath;

		public string[] WebUrl
		{
			get
			{
				return _webUrl;
			}
			set
			{
				_webUrl = value;
			}
		}

		private Dictionary<WebModule, Dictionary<WebApiID, string>> ApiLookup
		{
			get
			{
				if (_apiLookup == null)
				{
					_apiLookup = new Dictionary<WebModule, Dictionary<WebApiID, string>>();
					for (int i = 0; i < _modules.Count; i++)
					{
						if (_modules[i].WebApiCnfs != null)
						{
							Dictionary<WebApiID, string> apis = new Dictionary<WebApiID, string>();
							_modules[i].WebApiCnfs.ForEach(delegate(WebApiCnf item)
							{
								apis.Add(item.ID, item.ChecksumKey);
							});
							_apiLookup.Add(_modules[i].Module, apis);
						}
					}
				}
				return _apiLookup;
			}
		}

		public void Refresh()
		{
			if (!Application.isEditor || Application.isPlaying)
			{
				return;
			}
			Dictionary<WebModule, List<WebApiID>> dictionary = new Dictionary<WebModule, List<WebApiID>>();
			dictionary.Add(WebModule.Login, new List<WebApiID>(new WebApiID[6]
			{
				WebApiID.LoginAccCreate,
				WebApiID.LoginTokenCreate,
				WebApiID.BiliTokenVerifyAndGetLoginToken,
				WebApiID.RedeemCodeCreate,
				WebApiID.RedeemCodeStatus,
				WebApiID.RedeemCodeSubmit
			}));
			dictionary.Add(WebModule.Billing, new List<WebApiID>(new WebApiID[8]
			{
				WebApiID.BillingGetList,
				WebApiID.BillingPurchase,
				WebApiID.BillingPurchaseVerify,
				WebApiID.BillingPurchaseUpdate,
				WebApiID.BillingGetMPPrepay,
				WebApiID.BillingGetMPReport,
				WebApiID.BillingGetOrderInfo,
				WebApiID.BiliBilling
			}));
			dictionary.Add(WebModule.Game, new List<WebApiID>(new WebApiID[5]
			{
				WebApiID.GameGetVersionReq,
				WebApiID.GameGetLoginServer,
				WebApiID.GetWebServerUrl,
				WebApiID.GameGetNewApkUrl,
				WebApiID.GameGetAllLoginServers
			}));
			Dictionary<WebModule, List<WebApiID>> dictionary2 = dictionary;
			List<WebModuleCnf> list = new List<WebModuleCnf>();
			Array values = Enum.GetValues(typeof(WebModule));
			for (int i = 0; i < values.Length; i++)
			{
				WebModule mod = (WebModule)(int)values.GetValue(i);
				WebModuleCnf webModuleCnf = _modules.Find((WebModuleCnf m) => m.Module == mod);
				if (webModuleCnf == null)
				{
					list.Add(new WebModuleCnf
					{
						Module = mod
					});
					webModuleCnf = list[list.Count - 1];
				}
				else
				{
					list.Add(webModuleCnf);
				}
				if (dictionary2.ContainsKey(mod))
				{
					RefreshApis(webModuleCnf, dictionary2[mod]);
				}
			}
			_modules = list;
		}

		private void RefreshApis(WebModuleCnf apis, List<WebApiID> ids)
		{
			if (!Application.isEditor || Application.isPlaying)
			{
				return;
			}
			List<WebApiCnf> newApis = new List<WebApiCnf>();
			ids.ForEach(delegate(WebApiID id)
			{
				WebApiCnf webApiCnf = apis.WebApiCnfs.Find((WebApiCnf item) => item.ID == id);
				if (webApiCnf == null)
				{
					newApis.Add(new WebApiCnf
					{
						ID = id
					});
				}
				else
				{
					newApis.Add(webApiCnf);
				}
			});
			apis.WebApiCnfs = newApis;
		}

		public void Reset()
		{
			if (Application.isEditor && !Application.isPlaying)
			{
				_modules.Clear();
				Refresh();
			}
		}

		private bool HasApi(WebModule mod, WebApiID id)
		{
			if (ApiLookup.ContainsKey(mod))
			{
				return ApiLookup[mod].ContainsKey(id);
			}
			return false;
		}

		public string GetApiChecksumKey(WebModule mod, WebApiID id)
		{
			if (HasApi(mod, id))
			{
				return ApiLookup[mod][id];
			}
			return null;
		}

		public string[] GetApiUri(WebModule mod)
		{
			if (_modPath == null)
			{
				_modPath = new Dictionary<WebModule, string>();
				for (int i = 0; i < _modules.Count; i++)
				{
					_modPath.Add(_modules[i].Module, _modules[i].Path);
				}
			}
			string text = ((!_modPath.ContainsKey(mod)) ? null : _modPath[mod]);
			string[] array = new string[WebUrl.Length];
			switch (mod)
			{
			case WebModule.Login:
			case WebModule.Billing:
			case WebModule.Game:
			{
				for (int j = 0; j < WebUrl.Length; j++)
				{
					if (string.IsNullOrEmpty(WebUrl[j]) || !WebUrl[j][WebUrl[j].Length - 1].Equals('/'))
					{
						array[j] = WebUrl[j] + "/" + text;
					}
					else
					{
						array[j] = WebUrl[j] + text;
					}
				}
				break;
			}
			}
			return array;
		}
	}
}

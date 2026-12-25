using System.Collections.Generic;
using UnityEngine;

namespace Game.Conf
{
	public sealed class ConfigBilling : ScriptableObject
	{
		public enum WebApiID
		{
			GetList = 31,
			Purchase = 33,
			PurchaseVerify = 35,
			PurchaseUpdate = 37,
			GetMPPrepay = 39,
			GetMPReport = 41
		}

		private class WebApiIDComparer : IEqualityComparer<WebApiID>
		{
			private static WebApiIDComparer _inst;

			internal static WebApiIDComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new WebApiIDComparer();
					}
					return _inst;
				}
			}

			public bool Equals(WebApiID x, WebApiID y)
			{
				return x == y;
			}

			public int GetHashCode(WebApiID x)
			{
				return (int)x;
			}
		}

		[SerializeField]
		private string _webApiUrl;

		[SerializeField]
		private BillingWebApi[] _webApis = new BillingWebApi[0];

		[SerializeField]
		private string _googleIABRsa;

		[SerializeField]
		private UJPlugin _ujPlugin;

		private Dictionary<WebApiID, BillingWebApi> _apiLookup;

		public string WebApiUrl
		{
			get
			{
				return _webApiUrl;
			}
			set
			{
				_webApiUrl = value;
			}
		}

		public BillingWebApi[] WebApis
		{
			get
			{
				return _webApis;
			}
			set
			{
				_webApis = value;
			}
		}

		public string GoogleIABRsa
		{
			get
			{
				return _googleIABRsa;
			}
			set
			{
				_googleIABRsa = value;
			}
		}

		public bool UJPluginTestMode => _ujPlugin.TestMode;

		public int UJPluginMyCard => _ujPlugin.MyCard;

		private Dictionary<WebApiID, BillingWebApi> ApiLookup
		{
			get
			{
				if (_apiLookup == null)
				{
					_apiLookup = new Dictionary<WebApiID, BillingWebApi>(WebApiIDComparer.CommInst);
					for (int i = 0; i < WebApis.Length; i++)
					{
						BillingWebApi billingWebApi = WebApis[i];
						_apiLookup.Add(billingWebApi.ID, billingWebApi);
					}
				}
				return _apiLookup;
			}
		}

		public bool HasBillingWebApi(WebApiID id)
		{
			return ApiLookup.ContainsKey(id);
		}

		public BillingWebApi GetBillingWebApi(WebApiID id)
		{
			return ApiLookup[id];
		}
	}
}

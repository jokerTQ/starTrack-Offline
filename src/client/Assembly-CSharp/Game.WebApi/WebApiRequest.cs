#define LOG_DEBUG
using System;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TitanUtil;
using UnityEngine;

namespace Game.WebApi
{
	public abstract class WebApiRequest : AsyncOpBase
	{
		private const int _ERRNO_API_OK = 0;

		private const int _ERRNO_API_ERROR = 1;

		private const int _ERRNO_BAD_INPUT = 2;

		internal const int _ERRNO_MAINTAIN = 3;

		private const string _URL_PARAM_ID = "id";

		private const string _URL_PARAM_TIME = "time";

		private const string _URL_PARAM_DATA = "data";

		private const string _URL_PARAM_CHECKSUM = "cs";

		private const string _RESPONSE_JSONKEY_ERRNO = "errno";

		private const string _RESPONSE_JSONKEY_DATA = "data";

		private const int _MAX_RETRY_TIMES = 10;

		private WWW _www;

		private WebApiException _ex;

		private string[] _uri;

		private WWWForm _form;

		private int _retryTimes;

		protected WebApiException Exception
		{
			get
			{
				if (_ex == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_ex = new WebApiException(1);
					}
					else
					{
						_ex = new WebApiException(2, base.InternalError.ToString());
					}
				}
				return _ex;
			}
		}

		public override ExceptionBase Error => Exception;

		public WebApiRequest(ulong id, float timeout)
			: base(id, timeout)
		{
			_www = null;
			_ex = null;
			_uri = null;
			_form = null;
			_retryTimes = 0;
		}

		~WebApiRequest()
		{
			_www = null;
			_ex = null;
			_uri = null;
			_form = null;
		}

		public override void Dispose()
		{
			if (_www != null)
			{
				_www.Dispose();
			}
			base.Dispose();
		}

		public void Done(WebApiException ex)
		{
			_ex = ex;
			Done();
		}

		protected override void OnTick()
		{
			if (_www == null || !_www.isDone)
			{
				return;
			}
			if (!string.IsNullOrEmpty(_www.error))
			{
				if (_retryTimes < 10)
				{
					_retryTimes++;
					Reset();
					if (_form != null)
					{
						_www = new WWW(_uri[UnityEngine.Random.Range(0, _uri.Length - 1)], _form);
					}
					else
					{
						_www = new WWW(_uri[UnityEngine.Random.Range(0, _uri.Length - 1)]);
					}
				}
				else
				{
					Done(new WebApiException(3, _www.error));
				}
				return;
			}
			Log.Debug("======= this._www.text: {0}", _www.text);
			JObject jObject = JsonConvert.DeserializeObject<JObject>(_www.text);
			if (jObject.Property("errno") == null || jObject.Property("data") == null)
			{
				Done(new WebApiException(19));
				return;
			}
			int num = (int)jObject["errno"];
			JToken jToken = jObject["data"];
			WebApiException ex = null;
			switch (num)
			{
			case 0:
				ex = ((!(jToken is JArray)) ? OnApiOk(jToken as JObject) : OnApiOk(jToken as JArray));
				break;
			case 1:
				ex = new WebApiException(16, num);
				break;
			case 2:
				ex = new WebApiException(18);
				break;
			case 3:
			{
				JArray jArray = jToken as JArray;
				int no = 20;
				if (jArray != null && jArray.Count > 0 && (int)jArray[0] == 3)
				{
					no = 21;
				}
				ex = new WebApiException(no);
				OnApiError(num, jArray);
				break;
			}
			default:
				ex = ((!(jToken is JArray)) ? OnApiError(num, jToken as JObject) : OnApiError(num, jToken as JArray));
				if (ex == null)
				{
					ex = new WebApiException(17, num);
				}
				break;
			}
			Done(ex);
		}

		protected override void OnReset()
		{
			_www = null;
			_ex = null;
		}

		protected virtual WebApiException OnApiOk(JObject data)
		{
			return null;
		}

		protected virtual WebApiException OnApiOk(JArray data)
		{
			return null;
		}

		protected virtual WebApiException OnApiError(int errno, JObject data)
		{
			return null;
		}

		protected virtual WebApiException OnApiError(int errno, JArray data)
		{
			return null;
		}

		protected void Send(WebApiMethod mothod, string[] uri, int? apiID, string checksumKey, JObject data)
		{
			if (data == null)
			{
				data = new JObject();
			}
			_www = ToWWW(mothod, uri, apiID, checksumKey, data);
		}

		private WWW ToWWW(WebApiMethod mothod, string[] uri, int? apiID, string checksumKey, object data)
		{
			int num = (int)EpochTime.Current;
			string text = JsonConvert.SerializeObject(data);
			string text2 = null;
			if (!string.IsNullOrEmpty(checksumKey) && apiID.HasValue)
			{
				text2 = CalcChecksum(apiID.Value, num, text, checksumKey);
			}
			if (mothod == WebApiMethod.POST)
			{
				WWWForm wWWForm = new WWWForm();
				if (apiID.HasValue)
				{
					wWWForm.AddField("id", apiID.Value);
				}
				wWWForm.AddField("time", num);
				wWWForm.AddField("data", text);
				if (!string.IsNullOrEmpty(text2))
				{
					wWWForm.AddField("cs", text2);
				}
				Log.Debug("======= {0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}", "id", apiID.Value, "time", num, "data", text, "cs", text2);
				_uri = uri;
				_form = wWWForm;
				return new WWW(uri[0], wWWForm);
			}
			for (int i = 0; i < uri.Length; i++)
			{
				if (apiID.HasValue)
				{
					uri[i] = AddWWWParam(uri[i], "id", apiID);
				}
				uri[i] = AddWWWParam(uri[i], "time", num);
				uri[i] = AddWWWParam(uri[i], "data", text);
				if (!string.IsNullOrEmpty(text2))
				{
					uri[i] = AddWWWParam(uri[i], "cs", text2);
				}
				Log.Debug("======= {0}", uri);
				uri[i] = Uri.EscapeUriString(uri[i]);
			}
			_uri = uri;
			return new WWW(uri[0]);
		}

		private string CalcChecksum(int apiID, int time, string dataSerialized, string checksumKey)
		{
			string input = $"{apiID}{time}{dataSerialized}{checksumKey}";
			return MD5Hash.Compute(input).ToLower();
		}

		private string AddWWWParam(string uri, string key, object value)
		{
			string text = "?";
			if (uri.IndexOf("?", StringComparison.Ordinal) >= 0)
			{
				text = "&";
			}
			return $"{uri}{text}{key}={value.ToString()}";
		}
	}
}

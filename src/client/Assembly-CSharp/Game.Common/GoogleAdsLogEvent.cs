using System;
using System.IO;
using System.Net;
using System.Text;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Util;
using LitJson;
using UnityEngine;

namespace Game.Common
{
	public class GoogleAdsLogEvent : MonoBehaviour
	{
		private const string _devToken = "vYMVNHTO6VKY9jfcd5S-XA";

		private const string _eventTypeNameFirstOpen = "first_open";

		private const string _eventTypeNameSessionStart = "session_start";

		private const string _eventTypeNameInAppPurchase = "in_app_purchase";

		private const string _eventTypeNameCustom = "custom";

		private const string _customEventNameCompletedRegistration = "sign_up";

		private const string _customEventNameCompletedTutorial = "tutorial_complete";

		private const string _customEventNameLevelUp = "level_up";

		private const string _url = "http://www.googleadservices.com/pagead/conversion/app/1.0?";

		private const string _currencyCode = "TWD";

		private const string _lat = "0";

		private const string _rdidType = "advertisingid";

		private static GoogleAdsLogEvent _googleAdsLogEvent;

		private string _app_version;

		private string _ip;

		private string _name = "AdMob";

		private string _version;

		private string _linkID = string.Empty;

		private string _rdid;

		private string _os_version;

		private string _os_and_version;

		private string _locale;

		private string _device;

		private string _build;

		public static GoogleAdsLogEvent instance
		{
			get
			{
				if (_googleAdsLogEvent == null)
				{
					GameObject gameObject = new GameObject("GoogleAdsLogEventObject");
					_googleAdsLogEvent = gameObject.AddComponent<GoogleAdsLogEvent>();
					UnityEngine.Object.DontDestroyOnLoad(_googleAdsLogEvent);
				}
				return _googleAdsLogEvent;
			}
		}

		private string _time()
		{
			return EpochTime.Current.ToString();
		}

		private string _user_agent()
		{
			string empty = string.Empty;
			return _name + " " + _version + " (" + _os_and_version + "; " + _locale + "; " + _device + "; " + _build + "; Proxy)";
		}

		public void Init()
		{
			ConfigVersion config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>();
			_app_version = config.Version;
			_ip = Network.player.ipAddress;
			_version = config.Version;
			ConfigLogin config2 = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			_linkID = config2.AndroidGoogleAdsId;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.ads.identifier.AdvertisingIdClient");
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass2.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getAdvertisingIdInfo", new object[1] { @static });
			_rdid = androidJavaObject.Call<string>("getId", new object[0]).ToString();
			_os_version = SystemInfo.operatingSystem;
			_os_and_version = "Android " + SystemInfo.operatingSystem;
			AndroidJavaClass androidJavaClass3 = new AndroidJavaClass("java.util.Locale");
			_locale = androidJavaClass3.CallStatic<AndroidJavaObject>("getDefault", new object[0]).ToString();
			AndroidJavaClass androidJavaClass4 = new AndroidJavaClass("android.os.Build");
			_device = androidJavaClass4.GetStatic<string>("MODEL");
			_build = "Build/" + androidJavaClass4.GetStatic<string>("ID");
		}

		public void FirstTimeOpen()
		{
			string query = string.Format("{0}={1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}&{12}={13}&{14}={15}&{16}={17}&{18}={19}", "dev_token", "vYMVNHTO6VKY9jfcd5S-XA", "link_id", _linkID, "app_event_type", "first_open", "rdid", _rdid, "id_type", "advertisingid", "lat", "0", "app_version", _app_version, "os_version", _os_version, "sdk_version", _app_version, "timestamp", _time());
			doPost(query);
		}

		public void AppStart()
		{
			string query = string.Format("{0}={1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}&{12}={13}&{14}={15}&{16}={17}&{18}={19}", "dev_token", "vYMVNHTO6VKY9jfcd5S-XA", "link_id", _linkID, "app_event_type", "session_start", "rdid", _rdid, "id_type", "advertisingid", "lat", "0", "app_version", _app_version, "os_version", _os_version, "sdk_version", _app_version, "timestamp", _time());
			doPost(query);
		}

		public void CompletedRegistration()
		{
			string query = string.Format("{0}={1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}&{12}={13}&{14}={15}&{16}={17}&{18}={19}&{20}={21}", "dev_token", "vYMVNHTO6VKY9jfcd5S-XA", "link_id", _linkID, "app_event_type", "custom", "app_event_name", "sign_up", "rdid", _rdid, "id_type", "advertisingid", "lat", "0", "app_version", _app_version, "os_version", _os_version, "sdk_version", _app_version, "timestamp", _time());
			JsonData jsonData = new JsonData();
			string text = "{\"RegistrationMethod\":UJMARS}";
			jsonData["app_event_data"] = text;
			doPost(query, jsonData.ToJson());
		}

		public void CompletedTutorial(int questId)
		{
			string query = string.Format("{0}={1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}&{12}={13}&{14}={15}&{16}={17}&{18}={19}&{20}={21}", "dev_token", "vYMVNHTO6VKY9jfcd5S-XA", "link_id", _linkID, "app_event_type", "custom", "app_event_name", "tutorial_complete", "rdid", _rdid, "id_type", "advertisingid", "lat", "0", "app_version", _app_version, "os_version", _os_version, "sdk_version", _app_version, "timestamp", _time());
			JsonData jsonData = new JsonData();
			string text = "{\"Success\":1,\"ContentID\":" + questId + "}";
			jsonData["app_event_data"] = text;
			doPost(query, jsonData.ToJson());
		}

		public void LevelUp(int level)
		{
			string query = string.Format("{0}={1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}&{12}={13}&{14}={15}&{16}={17}&{18}={19}&{20}={21}", "dev_token", "vYMVNHTO6VKY9jfcd5S-XA", "link_id", _linkID, "app_event_type", "custom", "app_event_name", "level_up", "rdid", _rdid, "id_type", "advertisingid", "lat", "0", "app_version", _app_version, "os_version", _os_version, "sdk_version", _app_version, "timestamp", _time());
			JsonData jsonData = new JsonData();
			string text = "{\"Level\":" + level + "}";
			jsonData["app_event_data"] = text;
			doPost(query, jsonData.ToJson());
		}

		public void InAppPurchase(int contentID, string contentType, int numItems, int costMoney)
		{
			string query = string.Format("{0}={1}&{2}={3}&{4}={5}&{6}={7}&{8}={9}&{10}={11}&{12}={13}&{14}={15}&{16}={17}&{18}={19}&{20}={21}&{22}={23}", "dev_token", "vYMVNHTO6VKY9jfcd5S-XA", "link_id", _linkID, "app_event_type", "in_app_purchase", "rdid", _rdid, "id_type", "advertisingid", "lat", "0", "app_version", _app_version, "os_version", _os_version, "sdk_version", _app_version, "timestamp", _time(), "value", costMoney, "currency_code", "TWD");
			JsonData jsonData = new JsonData();
			string text = "{\"NumItems\":" + numItems + ", \"ContentType\":" + contentType + ", \"ContentID\":" + contentID + "}";
			jsonData["app_event_data"] = text;
			doPost(query, jsonData.ToJson());
		}

		private void doPost(string query, string json = null)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("http://www.googleadservices.com/pagead/conversion/app/1.0?" + query);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/json; charset=utf-8";
			httpWebRequest.UserAgent = _user_agent();
			httpWebRequest.Headers.Set("X-Forwarded-For", _ip);
			if (json == null)
			{
				httpWebRequest.ContentLength = 0L;
			}
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
				{
					streamWriter.Write(json);
					streamWriter.Flush();
				}
			}
			catch (WebException ex)
			{
				Debug.Log(ex.ToString());
			}
			catch (Exception ex2)
			{
				Debug.Log(ex2.ToString());
			}
			try
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				using (Stream stream = httpWebResponse.GetResponseStream())
				{
					StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
					string text = streamReader.ReadToEnd();
					Debug.Log("Google Ads Success : " + text);
				}
			}
			catch (WebException ex3)
			{
				Debug.Log(ex3.ToString());
			}
			catch (Exception ex4)
			{
				Debug.Log(ex4.ToString());
			}
		}
	}
}

using System;
using UnityEngine;

namespace MarsSDK
{
	public class MarsTools
	{
		private static readonly DateTime Jan1st1970;

		private static bool _initialized;

		private static AndroidJavaClass _ujTools;

		private static AndroidJavaObject _WaitProgress;

		static MarsTools()
		{
			Jan1st1970 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			if (Application.platform == RuntimePlatform.Android && !_initialized)
			{
				DoInitialize();
			}
		}

		public static long CurrentTimeMillis()
		{
			return (long)(DateTime.UtcNow - Jan1st1970).TotalMilliseconds;
		}

		public static long DateTimeToMillis(DateTime dateTime)
		{
			return (long)(TimeZoneInfo.ConvertTimeToUtc(dateTime) - Jan1st1970).TotalMilliseconds;
		}

		public static void DoInitialize()
		{
			_ujTools = new AndroidJavaClass("com.userjoy.mars.core.common.utils.UjTools");
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.userjoy.mars.core.common.utils.WaitProgress"))
			{
				_WaitProgress = androidJavaClass.CallStatic<AndroidJavaObject>("Instance", new object[0]);
			}
			if (_WaitProgress != null && _ujTools != null)
			{
				_initialized = true;
			}
			else
			{
				Debug.Log("Initialize Failed!!");
			}
		}

		public static void SafeToast(string msg)
		{
			_ujTools.CallStatic("SafeToast", msg);
		}

		public static void ShowProgress(string msg)
		{
			_WaitProgress.Call("SetProgressMessage", msg);
			_WaitProgress.Call("ShowProgress");
		}

		public static void DismissProgress()
		{
			_WaitProgress.Call("DismissProgress");
		}

		public static bool CheckNetworkConnection()
		{
			return _ujTools.CallStatic<bool>("CheckNetworkConnection", new object[0]);
		}

		public static string GetNetworkType()
		{
			return _ujTools.CallStatic<string>("GetNetworkType", new object[0]);
		}

		public static void CopyToClipboard(string msg)
		{
			CopyToClipboard("Mars", msg);
		}

		public static void CopyToClipboard(string label, string msg)
		{
			_ujTools.CallStatic("CopyToClipboard", label, msg);
		}

		public static string GetDeviceLanguage()
		{
			return _ujTools.CallStatic<string>("GetDeviceLanguage", new object[0]);
		}

		public static int GetDeviceLanguageAfterMapping()
		{
			return _ujTools.CallStatic<int>("GetDeviceLanguageAfterMapping", new object[0]);
		}

		public static void SetSDKLanguage(int language)
		{
			_ujTools.CallStatic("SetSDKLanguage", language);
		}

		public static int GetSDKLanguage()
		{
			return _ujTools.CallStatic<int>("GetSDKLanguage", new object[0]);
		}

		public static void RestartUnity()
		{
			_ujTools.CallStatic("RestartUnity");
		}
	}
}

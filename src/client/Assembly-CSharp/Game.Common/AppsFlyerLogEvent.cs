using System.Collections.Generic;
using UnityEngine;

namespace Game.Common
{
	public class AppsFlyerLogEvent
	{
		private const string _APPSFLYER_DEV_KEY = "yqc9x6L7aEP3W5k2Dq5m5f";

		private const string _APPLE_ID = "1440454077";

		private static bool _isInitialized = false;

		private static Dictionary<string, string> _eventValues = new Dictionary<string, string>();

		public static void Init()
		{
			if (!_isInitialized)
			{
				AppsFlyer.setAppsFlyerKey("yqc9x6L7aEP3W5k2Dq5m5f");
				AppsFlyer.setIsDebug(isDebug: false);
				AppsFlyer.setCurrencyCode("JPY");
				string bundleIdentifier = GetBundleIdentifier();
				AppsFlyer.setAppID(bundleIdentifier);
				AppsFlyer.init("yqc9x6L7aEP3W5k2Dq5m5f", "AppsFlyerTrackerCallbacks");
				_isInitialized = true;
			}
		}

		public static void CompletedRegistration()
		{
			if (_isInitialized)
			{
				_eventValues.Clear();
				AppsFlyer.trackRichEvent("af_complete_registration", _eventValues);
			}
		}

		public static void CompletedTutorial()
		{
			if (_isInitialized)
			{
				_eventValues.Clear();
				AppsFlyer.trackRichEvent("af_tutorial_completion", _eventValues);
			}
		}

		public static void InAppPurchase(int costMoney)
		{
			if (_isInitialized)
			{
				_eventValues.Clear();
				_eventValues.Add("af_revenue", costMoney.ToString());
				AppsFlyer.trackRichEvent("af_purchase", _eventValues);
			}
		}

		public static void AchievedLevel(int levelAchieved)
		{
			if (_isInitialized)
			{
				_eventValues.Clear();
				_eventValues.Add("af_level", levelAchieved.ToString());
				AppsFlyer.trackRichEvent("af_level_achieved", _eventValues);
			}
		}

		public static void UnlockedAchievement()
		{
			if (_isInitialized)
			{
				_eventValues.Clear();
				AppsFlyer.trackRichEvent("af_achievement_unlocked", _eventValues);
			}
		}

		private static string GetBundleIdentifier()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			return @static.Call<string>("getPackageName", new object[0]);
		}
	}
}

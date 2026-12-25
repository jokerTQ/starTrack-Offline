using UnityEngine;

namespace TitanStack
{
	public static class AndroidBinding
	{
		private static AndroidJavaClass player;

		private static AndroidJavaObject activity;

		private static AndroidJavaClass titanstack;

		public static AndroidJavaClass UnityPlayer
		{
			get
			{
				if (player == null)
				{
					player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				}
				return player;
			}
		}

		public static AndroidJavaObject Activity
		{
			get
			{
				if (activity == null)
				{
					activity = UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
				}
				return activity;
			}
		}

		public static AndroidJavaClass TitanStack
		{
			get
			{
				if (titanstack == null)
				{
					titanstack = new AndroidJavaClass("com.userjoy.titanstack.android.lib.TitanStack");
					TitanStack.CallStatic("initLibrary", Activity);
				}
				return titanstack;
			}
		}

		public static void ResumeLibrary()
		{
			TitanStack.CallStatic("resumeLibrary");
		}

		public static bool IsApkSigned()
		{
			return TitanStack.CallStatic<bool>("isApkSigned", new object[0]);
		}

		public static bool IsMalwareDetected()
		{
			return TitanStack.CallStatic<bool>("isMalwareDetected", new object[0]);
		}

		public static string[] GetGoogleAccountArray()
		{
			return TitanStack.CallStatic<string[]>("getGoogleAccountArray", new object[0]);
		}

		public static bool IsNetworkAvailable()
		{
			return TitanStack.CallStatic<bool>("isNetworkAvailable", new object[0]);
		}

		public static NetworkType GetActiveNetworkType()
		{
			return (NetworkType)TitanStack.CallStatic<int>("getActiveNetworkType", new object[0]);
		}

		public static bool EnterImmersiveFullScreenMode()
		{
			return TitanStack.CallStatic<bool>("enterImmersiveFullScreenMode", new object[1] { Activity });
		}
	}
}

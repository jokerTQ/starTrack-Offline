using System.Collections.Generic;
using UnityEngine;

namespace MarsSDK
{
	public class PermissionManager
	{
		private delegate void PermissionProcess(string[] permissions);

		public const string PERMISSION_MSG_ONCANCEL = "0";

		public const string PERMISSION_MSG_ONCONFIRM = "1";

		public const string PERMISSION_MSG_USRDENIED = "2";

		private static PermissionManager mInstance;

		private static PermissionCallback _callback;

		private Dictionary<string, PermissionProcess> mPermissionProcess = new Dictionary<string, PermissionProcess>();

		public static AndroidJavaObject _permissionManager;

		public static bool _initialized;

		public PermissionManager()
		{
			mPermissionProcess.Add("0", PermissionProcessOnCancel);
			mPermissionProcess.Add("1", PermissionProcessOnConfirm);
			mPermissionProcess.Add("2", PermissionProcessOnDenied);
			DoInitialize();
		}

		public static PermissionManager Instance()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			@static.Call("runOnUiThread", (AndroidJavaRunnable)delegate
			{
				if (mInstance == null)
				{
					mInstance = new PermissionManager();
					Debug.Log("I'm running on the Java UI thread!");
				}
			});
			return mInstance;
		}

		public static void DoInitialize()
		{
		}

		public void DoMessageProcess(string msg, string[] args)
		{
			mPermissionProcess[msg](args);
		}

		public void RequestPermission(string permission, PermissionCallback callback = null)
		{
			if (callback == null)
			{
				_callback = new PermissionCallback();
			}
			else
			{
				_callback = callback;
			}
		}

		public void RequestPermissions(string[] permissions, PermissionCallback callback = null)
		{
			if (callback == null)
			{
				_callback = new PermissionCallback();
			}
			else
			{
				_callback = callback;
			}
		}

		public bool CheckPermission(string permission)
		{
			return false;
		}

		public void OpenPermissionSetting()
		{
		}

		private void PermissionProcessOnCancel(string[] permissions)
		{
			if (_callback != null)
			{
				_callback.OnCancel(permissions);
			}
		}

		private void PermissionProcessOnConfirm(string[] permissions)
		{
			if (_callback != null)
			{
				_callback.OnConfirm(permissions);
			}
		}

		private void PermissionProcessOnDenied(string[] permissions)
		{
			if (_callback != null)
			{
				_callback.OnDenied(permissions);
			}
		}
	}
}

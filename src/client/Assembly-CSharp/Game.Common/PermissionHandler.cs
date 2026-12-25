using System;
using Game.Core.Common;
using Game.Gui.Panel;

namespace Game.Common
{
	public class PermissionHandler
	{
		public static bool CanLogin;

		public static bool AskTwice;

		public static bool CheckPermission(string str)
		{
			return false;
		}

		public static void CheckMicrophonePermission()
		{
			string str = "android.permission.RECORD_AUDIO";
			if (!CheckPermission(str))
			{
				SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(SysMsgString.AskMicrophonePermissionFistTime, (Action<UnitSettingOption[]>)AskMicrophonePermission, (UnitSettingOption[])null);
			}
		}

		public static bool CheckStoragePermission()
		{
			string[] array = new string[2] { "android.permission.WRITE_EXTERNAL_STORAGE", "android.permission.READ_EXTERNAL_STORAGE" };
			if (!CheckPermission(array[0]) || !CheckPermission(array[1]))
			{
				SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(SysMsgString.AskStoragePermissionFistTime, (Action<UnitSettingOption[]>)AskStoragePermission, (UnitSettingOption[])null);
				return false;
			}
			CanLogin = true;
			return true;
		}

		public static void AskMicrophonePermission(UnitSettingOption[] unitSettingOption)
		{
		}

		private static void ReAskMicrophonePermission(SystemEvent e)
		{
			BR.Event.RemoveExistListener(2, ReAskMicrophonePermission);
			AskMicrophonePermission(null);
			AskTwice = true;
		}

		public static void AskStoragePermission(UnitSettingOption[] unitSettingOption)
		{
		}

		private static void ReAskStoragePermission(SystemEvent e)
		{
			BR.Event.RemoveExistListener(2, ReAskStoragePermission);
			AskStoragePermission(null);
			AskTwice = true;
		}
	}
}

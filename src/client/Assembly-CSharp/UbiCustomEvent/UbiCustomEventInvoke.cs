using System;
using System.IO;
using System.Runtime.InteropServices;
using TitanUtil;
using UnityEngine;

namespace UbiCustomEvent
{
	public class UbiCustomEventInvoke
	{
		private const string _UBITUS_PROJECT_NAME = "UJJBRM";

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool SetDllDirectory(string lpPathName);

		[DllImport("libUbiCustomEvent.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern int FUbiSendCustomEvent([MarshalAs(UnmanagedType.LPStr)] string p_cLabel, [MarshalAs(UnmanagedType.LPStr)] string p_cData);

		public static void SetDllDefault()
		{
			try
			{
				Log.Info("ret: " + SetDllDirectory(Path.Combine(Application.dataPath, "Addons/UbiCustomEvent")));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static void OpenStore()
		{
			Log.Info("ret: " + FUbiSendCustomEvent("UJJBRM", "open_store"));
		}

		public static void OpenIME(string defaultText = "")
		{
			string text = WWW.EscapeURL(defaultText);
			string p_cData = "launch_ime?text=" + text;
			Log.Info("ret: " + FUbiSendCustomEvent("UJJBRM", p_cData));
		}

		public static void CloseIME()
		{
			Log.Info("ret: " + FUbiSendCustomEvent("UJJBRM", "close_ime"));
		}

		public static void Restart()
		{
			Log.Info("ret: " + FUbiSendCustomEvent("UJJBRM", "restart"));
		}

		public static void SetMouse(int x, int y)
		{
			y = Screen.height - y;
			string text = "set_mouse?x=" + x + "&y=" + y;
			int num = FUbiSendCustomEvent("UJJBRM", text);
			Log.Info("ret: {0} args: {1}", num, text);
		}

		public static void ShowCursor()
		{
			Log.Info("ret: " + FUbiSendCustomEvent("UJJBRM", "show_cursor"));
		}

		public static void HideCursor()
		{
			Log.Info("ret: " + FUbiSendCustomEvent("UJJBRM", "hide_cursor"));
		}
	}
}

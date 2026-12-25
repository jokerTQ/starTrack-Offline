using UnityEngine;

namespace Dungeon2
{
	public static class DebugTool
	{
		public static int LOG_LEVEL = 5;

		public static void Log(string fmt, params object[] args)
		{
			Log(5, fmt, args);
		}

		public static void Log(int level, string fmt, params object[] args)
		{
			if (LOG_LEVEL > 0 && level <= LOG_LEVEL)
			{
				Debug.Log(string.Format(fmt, args));
			}
		}

		public static void LogError(string fmt, params object[] args)
		{
			if (LOG_LEVEL > 0)
			{
				Debug.LogError(string.Format(fmt, args));
			}
		}

		public static void LogWarn(string fmt, params object[] args)
		{
			if (LOG_LEVEL > 0)
			{
				Debug.LogWarning(string.Format(fmt, args));
			}
		}
	}
}

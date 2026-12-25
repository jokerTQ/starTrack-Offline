using System.Runtime.InteropServices;
using UnityEngine;

namespace Game.Battle.Common
{
	public static class BattlePs4Util
	{
		public static void FocusPs4Mouse(GameObject anchor)
		{
		}

		public static void MapFocusPs4Mouse(GameObject anchor)
		{
		}

		public static void CenterFocusPs4AMouse()
		{
		}

		public static void FocusPs4AMouseToOrigin()
		{
		}

		[DllImport("user32.dll")]
		private static extern bool SetCursorPos(int X, int Y);
	}
}

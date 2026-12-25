using System.Collections.Generic;
using UnityEngine;

namespace Game.HotKey
{
	public static class Define
	{
		public const int COMMON = 1;

		public const int BATTLE_DISC = 2;

		public const int Menu = 3;

		public const int BATTLE_DISC_DOWN = 101;

		public const int BATTLE_DISC_UP = 102;

		public const int BATTLE_DISC_STANDBY = 103;

		public const int BATTLE_DISC_AUTO = 104;

		public const int BATTLE_DISC_CHANGE = 105;

		public const int BATTLE_DISC_SBREAK = 106;

		public const int BATTLE_DISC_LOOK = 107;

		public const int CANCEL = 201;

		public const int CONFIRM = 202;

		public const int SWITCH = 203;

		public const int Menu_ELEMENT_DOWN = 301;

		public const int Menu_ELEMENT_UP = 302;

		public static List<KeyCode> BAN_KEY_SETTING = new List<KeyCode>
		{
			KeyCode.LeftControl,
			KeyCode.RightControl
		};

		public static List<HotKeyRow> HOTKEY_DEFALT_SETTING = new List<HotKeyRow>
		{
			new HotKeyRow(2, 101, KeyCode.UpArrow),
			new HotKeyRow(2, 102, KeyCode.DownArrow),
			new HotKeyRow(2, 103, KeyCode.Z),
			new HotKeyRow(2, 104, KeyCode.X),
			new HotKeyRow(2, 105, KeyCode.C),
			new HotKeyRow(2, 107, KeyCode.L),
			new HotKeyRow(1, 201, KeyCode.Escape),
			new HotKeyRow(1, 202, KeyCode.Return),
			new HotKeyRow(1, 203, KeyCode.Tab),
			new HotKeyRow(3, 302, KeyCode.UpArrow),
			new HotKeyRow(3, 301, KeyCode.DownArrow)
		};
	}
}

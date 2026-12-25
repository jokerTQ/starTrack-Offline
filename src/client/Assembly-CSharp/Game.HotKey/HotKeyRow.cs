using UnityEngine;

namespace Game.HotKey
{
	public class HotKeyRow
	{
		public int System { get; private set; }

		public int Command { get; private set; }

		public KeyCode KeyCode { get; private set; }

		public HotKeyRow(int system, int command, KeyCode keyCode)
		{
			System = system;
			Command = command;
			KeyCode = keyCode;
		}
	}
}

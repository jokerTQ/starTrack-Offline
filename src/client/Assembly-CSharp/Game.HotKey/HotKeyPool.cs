using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.HotKey
{
	[Serializable]
	public class HotKeyPool
	{
		private class KeyCodeComparer : IEqualityComparer<KeyCode>
		{
			private static KeyCodeComparer _inst;

			internal static KeyCodeComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new KeyCodeComparer();
					}
					return _inst;
				}
			}

			public bool Equals(KeyCode x, KeyCode y)
			{
				return x == y;
			}

			public int GetHashCode(KeyCode x)
			{
				return (int)x;
			}
		}

		[SerializeField]
		[JsonProperty]
		private Dictionary<int, KeyCode> _cmdKeyPool = new Dictionary<int, KeyCode>();

		[JsonProperty]
		[SerializeField]
		private Dictionary<KeyCode, int> _keyCmdPool = new Dictionary<KeyCode, int>(KeyCodeComparer.CommInst);

		public KeyCode GetKeyByCommand(int command)
		{
			if (_cmdKeyPool.ContainsKey(command))
			{
				return _cmdKeyPool[command];
			}
			return KeyCode.None;
		}

		public int GetCommandByKey(KeyCode key)
		{
			if (_keyCmdPool.ContainsKey(key))
			{
				return _keyCmdPool[key];
			}
			return 0;
		}

		public bool SetKeyCode(int command, KeyCode keyCode)
		{
			if (!_keyCmdPool.ContainsKey(keyCode))
			{
				_keyCmdPool[keyCode] = command;
				if (_cmdKeyPool.ContainsKey(command))
				{
					_keyCmdPool.Remove(_cmdKeyPool[command]);
				}
				_cmdKeyPool[command] = keyCode;
				return true;
			}
			return false;
		}

		public bool HasKeyCode(KeyCode keyCode)
		{
			return _keyCmdPool.ContainsKey(keyCode);
		}

		public bool HasCommand(int command)
		{
			return _cmdKeyPool.ContainsKey(command);
		}

		public bool Remove(KeyCode keyCode)
		{
			if (_keyCmdPool.ContainsKey(keyCode))
			{
				_cmdKeyPool.Remove(_keyCmdPool[keyCode]);
				_keyCmdPool.Remove(keyCode);
				return true;
			}
			return false;
		}

		public bool Remove(int command)
		{
			if (_cmdKeyPool.ContainsKey(command))
			{
				_keyCmdPool.Remove(_cmdKeyPool[command]);
				_cmdKeyPool.Remove(command);
				return true;
			}
			return false;
		}
	}
}

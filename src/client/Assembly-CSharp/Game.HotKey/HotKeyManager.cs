using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.HotKey
{
	public class HotKeyManager
	{
		private const string HOTKEY = "hotkey";

		private const int BAN = 0;

		private static HotKeyManager _instance;

		private Dictionary<int, HotKeyPool> _keyPool = new Dictionary<int, HotKeyPool>();

		public static HotKeyManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new HotKeyManager();
				}
				return _instance;
			}
		}

		public bool IsModify { get; private set; }

		private HotKeyManager()
		{
			Init();
		}

		public KeyCode GetKeyCode(int system, int key)
		{
			if (_keyPool.ContainsKey(system))
			{
				return _keyPool[system].GetKeyByCommand(key);
			}
			return KeyCode.None;
		}

		public Case SetKeyCode(int system, int command, KeyCode keyCode)
		{
			if (!_keyPool.ContainsKey(system))
			{
				_keyPool.Add(system, new HotKeyPool());
			}
			HotKeyPool hotKeyPool = _keyPool[system];
			if (_keyPool[0].HasKeyCode(keyCode))
			{
				return Case.Ban;
			}
			if (hotKeyPool.GetKeyByCommand(command) == keyCode)
			{
				return Case.Success;
			}
			if (hotKeyPool.SetKeyCode(command, keyCode))
			{
				IsModify = true;
				return Case.Success;
			}
			return Case.Repeat;
		}

		public void SetBanKey(KeyCode keyCode)
		{
			if (!_keyPool.ContainsKey(0))
			{
				_keyPool.Add(0, new HotKeyPool());
			}
			HotKeyPool hotKeyPool = _keyPool[0];
			if (hotKeyPool.SetKeyCode((int)keyCode, keyCode))
			{
				IsModify = true;
			}
		}

		public bool Remove(int system, KeyCode keyCode)
		{
			if (!_keyPool.ContainsKey(system))
			{
				return false;
			}
			HotKeyPool hotKeyPool = _keyPool[system];
			bool flag = hotKeyPool.Remove(keyCode);
			if (flag)
			{
				IsModify = true;
			}
			return flag;
		}

		public void Save()
		{
			if (IsModify)
			{
				PlayerPrefs.SetString("hotkey", SerializeKeyPool());
				IsModify = false;
			}
		}

		public void Cancel()
		{
			if (IsModify)
			{
				Init();
				IsModify = false;
			}
		}

		public void Clear()
		{
			if (_keyPool.Count != 0 && (_keyPool.Count != 1 || !_keyPool.ContainsKey(0)))
			{
				_keyPool.Clear();
				InitBanKey();
				IsModify = true;
			}
		}

		private void Init()
		{
			_keyPool = DeserializeKeyPool(PlayerPrefs.GetString("hotkey", string.Empty));
			if (_keyPool == null)
			{
				_keyPool = new Dictionary<int, HotKeyPool>();
				_keyPool.Add(0, new HotKeyPool());
				for (int i = 0; i < Define.HOTKEY_DEFALT_SETTING.Count; i++)
				{
					HotKeyRow hotKeyRow = Define.HOTKEY_DEFALT_SETTING[i];
					SetKeyCode(hotKeyRow.System, hotKeyRow.Command, hotKeyRow.KeyCode);
				}
			}
			else
			{
				for (int j = 0; j < Define.HOTKEY_DEFALT_SETTING.Count; j++)
				{
					HotKeyRow hotKeyRow2 = Define.HOTKEY_DEFALT_SETTING[j];
					if (GetKeyCode(hotKeyRow2.System, hotKeyRow2.Command) == KeyCode.None)
					{
						SetKeyCode(hotKeyRow2.System, hotKeyRow2.Command, hotKeyRow2.KeyCode);
					}
				}
			}
			InitBanKey();
			Save();
		}

		private void InitBanKey()
		{
			for (int i = 0; i < Define.BAN_KEY_SETTING.Count; i++)
			{
				SetBanKey(Define.BAN_KEY_SETTING[i]);
			}
		}

		private Dictionary<int, HotKeyPool> DeserializeKeyPool(string json)
		{
			Dictionary<int, HotKeyPool> result = null;
			if (json == string.Empty)
			{
				return result;
			}
			try
			{
				return JsonConvert.DeserializeObject<Dictionary<int, HotKeyPool>>(json);
			}
			finally
			{
			}
		}

		private string SerializeKeyPool()
		{
			string @string = PlayerPrefs.GetString("hotkey", string.Empty);
			if (_keyPool == null)
			{
				return @string;
			}
			try
			{
				return JsonConvert.SerializeObject(_keyPool);
			}
			finally
			{
			}
		}
	}
}

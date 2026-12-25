using System.Collections.Generic;

namespace Dungeon2
{
	public class InputCtrler
	{
		private List<string> _keyList = new List<string>();

		private int _count;

		public void Release()
		{
			_keyList.Clear();
			_keyList = null;
		}

		public bool HasAnyKey()
		{
			return _count != 0;
		}

		public void Add(string key)
		{
			_keyList.Add(key);
			_count = _keyList.Count;
		}

		public void Remove(string key)
		{
			_keyList.Remove(key);
			_count = _keyList.Count;
		}
	}
}

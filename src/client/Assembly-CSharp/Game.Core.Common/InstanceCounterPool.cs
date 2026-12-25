using System.Collections;
using System.Collections.Generic;

namespace Game.Core.Common
{
	public class InstanceCounterPool : IEnumerable, IEnumerable<KeyValuePair<string, InstanceCounter>>
	{
		private Dictionary<string, InstanceCounter> _pool = new Dictionary<string, InstanceCounter>();

		public int Count => (_pool != null) ? _pool.Count : 0;

		public InstanceCounter this[string key]
		{
			get
			{
				if (!_pool.ContainsKey(key))
				{
					_pool[key] = new InstanceCounter(key);
				}
				return _pool[key];
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public long GetRefCounter(string strKey)
		{
			if (!_pool.ContainsKey(strKey))
			{
				return 0L;
			}
			return _pool[strKey].Value;
		}

		public IEnumerator<KeyValuePair<string, InstanceCounter>> GetEnumerator()
		{
			return _pool.GetEnumerator();
		}
	}
}

using System.Collections.Generic;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntimeObjectPool
	{
		private Dictionary<string, object> _pool;

		public BscRuntimeObjectPool()
		{
			_pool = new Dictionary<string, object>();
		}

		public object TryGet(string uid)
		{
			object value = null;
			_pool.TryGetValue(uid, out value);
			return value;
		}

		public object Get(string uid)
		{
			return _pool[uid];
		}

		public void Set(string uid, object obj)
		{
			_pool[uid] = obj;
		}

		public object Unset(string uid)
		{
			object value = null;
			if (_pool.TryGetValue(uid, out value))
			{
				_pool.Remove(uid);
			}
			return value;
		}

		public bool Contains(string uid)
		{
			return _pool.ContainsKey(uid);
		}

		public IEnumerator<string> IEnuUids()
		{
			return _pool.Keys.GetEnumerator();
		}
	}
}

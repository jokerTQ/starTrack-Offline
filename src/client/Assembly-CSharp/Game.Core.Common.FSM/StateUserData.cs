using System;
using System.Collections.Generic;

namespace Game.Core.Common.FSM
{
	public class StateUserData : IDisposable
	{
		private List<string> _mtEraseLst;

		protected Dictionary<string, object> UserData { get; private set; }

		public object this[string key]
		{
			get
			{
				return UserData[key];
			}
			set
			{
				UserData[key] = value;
			}
		}

		public StateUserData()
		{
			UserData = new Dictionary<string, object>();
			_mtEraseLst = new List<string>();
		}

		public void Dispose()
		{
			if (UserData != null)
			{
				if (_mtEraseLst != null && _mtEraseLst.Count > 0)
				{
					for (int i = 0; i < _mtEraseLst.Count; i++)
					{
						string key = _mtEraseLst[i];
						object obj = UserData[key];
						if (obj != null && obj is IDisposable)
						{
							BR.KillObject(obj);
						}
					}
					_mtEraseLst.Clear();
				}
				UserData.Clear();
			}
			UserData = null;
		}

		public void Add(string key, object value, bool bEraseAble = false)
		{
			if (!UserData.ContainsKey(key))
			{
				UserData.Add(key, value);
				if (bEraseAble)
				{
					_mtEraseLst.Add(key);
				}
			}
		}

		public bool ContainsKey(string key)
		{
			return UserData.ContainsKey(key);
		}

		public void Remove(string key)
		{
			if (UserData.ContainsKey(key))
			{
				UserData.Remove(key);
			}
		}

		public void Clear()
		{
			UserData.Clear();
		}

		public T Get<T>(string key)
		{
			object value = null;
			if (!UserData.TryGetValue(key, out value))
			{
				return default(T);
			}
			if (value is T)
			{
				return (T)value;
			}
			return default(T);
		}
	}
}

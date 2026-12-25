using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Common.Serialization
{
	[Serializable]
	public abstract class SerializableDictionaryBase<TKey, TValue> : IEnumerable, IEnumerable<KeyValuePair<TKey, TValue>>
	{
		[SerializeField]
		private List<TKey> _keys = new List<TKey>();

		[SerializeField]
		private List<TValue> _values = new List<TValue>();

		private Dictionary<TKey, TValue> _realDic;

		public TValue this[TKey key]
		{
			get
			{
				if (Application.isPlaying)
				{
					ConvertRealDic();
					return _realDic[key];
				}
				int index = _keys.IndexOf(key);
				return _values[index];
			}
			set
			{
				if (Application.isPlaying)
				{
					ConvertRealDic();
					_realDic[key] = value;
				}
				else if (_keys.Contains(key))
				{
					int index = _keys.IndexOf(key);
					_values[index] = value;
				}
				else
				{
					_keys.Add(key);
					_values.Add(value);
				}
			}
		}

		public ICollection<TKey> Keys
		{
			get
			{
				if (Application.isPlaying)
				{
					ConvertRealDic();
					return _realDic.Keys;
				}
				return _keys;
			}
		}

		public ICollection<TValue> Values
		{
			get
			{
				if (Application.isPlaying)
				{
					ConvertRealDic();
					return _realDic.Values;
				}
				return _values;
			}
		}

		public int Count
		{
			get
			{
				if (Application.isPlaying)
				{
					ConvertRealDic();
					return _realDic.Count;
				}
				return Math.Min(_keys.Count, _values.Count);
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public bool ContainsKey(TKey key)
		{
			if (Application.isPlaying)
			{
				ConvertRealDic();
				return _realDic.ContainsKey(key);
			}
			return _keys.Contains(key);
		}

		public bool ContainsValue(TValue value)
		{
			if (Application.isPlaying)
			{
				ConvertRealDic();
				return _realDic.ContainsValue(value);
			}
			return _values.Contains(value);
		}

		public void ConvertRealDic()
		{
			if (Application.isPlaying && _realDic == null)
			{
				_realDic = new Dictionary<TKey, TValue>(_keys.Count);
				for (int i = 0; i < _keys.Count; i++)
				{
					_realDic[_keys[i]] = _values[i];
				}
				if (!Application.isEditor)
				{
					_keys.Clear();
					_keys = null;
					_values.Clear();
					_values = null;
				}
			}
		}

		public void Clear()
		{
			if (Application.isPlaying)
			{
				if (_realDic != null)
				{
					_realDic.Clear();
				}
			}
			else
			{
				_keys.Clear();
				_values.Clear();
			}
		}

		public void Add(TKey key, TValue value)
		{
			if (Application.isPlaying)
			{
				ConvertRealDic();
				_realDic.Add(key, value);
				return;
			}
			if (_keys.Contains(key))
			{
				throw new ArgumentException($"Have same key = {key}");
			}
			_keys.Add(key);
			_values.Add(value);
		}

		public bool Remove(TKey key)
		{
			if (Application.isPlaying)
			{
				ConvertRealDic();
				return _realDic.Remove(key);
			}
			if (!_keys.Contains(key))
			{
				return false;
			}
			int index = _keys.IndexOf(key);
			TValue item = _values[index];
			_keys.Remove(key);
			_values.Remove(item);
			return true;
		}

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			if (Application.isPlaying)
			{
				ConvertRealDic();
				IEnumerator<KeyValuePair<TKey, TValue>> it = _realDic.GetEnumerator();
				while (it.MoveNext())
				{
					yield return it.Current;
				}
			}
			else
			{
				IEnumerator<TKey> it2 = _keys.GetEnumerator();
				IEnumerator<TValue> it3 = _values.GetEnumerator();
				while (it2.MoveNext() && it3.MoveNext())
				{
					yield return new KeyValuePair<TKey, TValue>(it2.Current, it3.Current);
				}
			}
		}

		public bool TryGetValue(TKey tkey, out TValue val)
		{
			val = default(TValue);
			if (Application.isPlaying)
			{
				ConvertRealDic();
				return _realDic.TryGetValue(tkey, out val);
			}
			int num = _keys.IndexOf(tkey);
			if (num >= 0)
			{
				val = _values[num];
				return true;
			}
			return false;
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Common.Serialization
{
	[Serializable]
	public class SerializableListBase<T>
	{
		[SerializeField]
		private List<T> _list = new List<T>();

		public T this[int i]
		{
			get
			{
				return _list[i];
			}
			set
			{
				_list[i] = value;
			}
		}

		public List<T> List => _list;

		public int Count => _list.Count;

		public void Add(T item)
		{
			_list.Add(item);
		}

		public void Clear()
		{
			_list.Clear();
		}

		public bool Contains(T item)
		{
			return _list.Contains(item);
		}

		public bool Remove(T item)
		{
			return _list.Remove(item);
		}
	}
}

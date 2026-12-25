using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Event
{
	public class EventDispatcher<T> : IDisposable where T : EventBase
	{
		private static Dictionary<Type, T> _EmptyEvtMap = new Dictionary<Type, T>();

		private Dictionary<int, List<Action<T>>> _listenerLookup;

		public void Dispose()
		{
			ClearListeners(bRelease: true);
		}

		~EventDispatcher()
		{
			Dispose();
		}

		private List<Action<T>> GetListener(int iType)
		{
			if (_listenerLookup == null || _listenerLookup.Count <= 0)
			{
				return null;
			}
			List<Action<T>> value = null;
			if (!_listenerLookup.TryGetValue(iType, out value))
			{
				return null;
			}
			return value;
		}

		public void Dispatch(int type)
		{
			T value = (T)null;
			if (!_EmptyEvtMap.TryGetValue(typeof(T), out value))
			{
				value = (T)Activator.CreateInstance(typeof(T));
				_EmptyEvtMap[typeof(T)] = value;
			}
			Dispatch(type, value);
		}

		public void Dispatch(int type, T evt)
		{
			if (evt == null)
			{
				return;
			}
			List<Action<T>> listener = GetListener(type);
			if (listener == null || listener.Count <= 0)
			{
				return;
			}
			evt.EventType = type;
			for (int i = 0; i < listener.Count; i++)
			{
				try
				{
					listener[i](evt);
				}
				catch (Exception ex)
				{
					Debug.LogError("Dispatch ERROR: " + ex.Message + " trac: " + ex.StackTrace);
				}
			}
		}

		public bool HasListener(int type, Action<T> listener)
		{
			if (_listenerLookup == null || _listenerLookup.Count <= 0)
			{
				return false;
			}
			return GetListener(type)?.Contains(listener) ?? false;
		}

		public void AddListener(int type, Action<T> listener)
		{
			if (listener != null)
			{
				if (_listenerLookup == null)
				{
					_listenerLookup = new Dictionary<int, List<Action<T>>>();
				}
				List<Action<T>> list = GetListener(type);
				if (list == null)
				{
					list = new List<Action<T>>();
				}
				list.Add(listener);
				_listenerLookup[type] = list;
			}
		}

		public void RemoveListener(int type, Action<T> listener)
		{
			if (_listenerLookup != null && _listenerLookup.Count > 0 && _listenerLookup.ContainsKey(type))
			{
				List<Action<T>> list = _listenerLookup[type];
				if (list.Contains(listener))
				{
					list.Remove(listener);
				}
			}
		}

		public void AddNotExistListener(int itype, Action<T> listener)
		{
			if (!HasListener(itype, listener))
			{
				AddListener(itype, listener);
			}
		}

		public void RemoveExistListener(int itype, Action<T> listener)
		{
			RemoveListener(itype, listener);
		}

		public void ClearListeners(bool bRelease = false)
		{
			if (_listenerLookup == null || _listenerLookup.Count <= 0)
			{
				return;
			}
			using (Dictionary<int, List<Action<T>>>.ValueCollection.Enumerator enumerator = _listenerLookup.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current != null)
					{
						enumerator.Current.Clear();
					}
				}
			}
			_listenerLookup.Clear();
			_listenerLookup.Clear();
			if (bRelease)
			{
				_listenerLookup = null;
			}
		}
	}
}

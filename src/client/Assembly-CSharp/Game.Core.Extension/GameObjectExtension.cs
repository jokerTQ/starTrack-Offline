using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Extension
{
	public static class GameObjectExtension
	{
		public static bool IsDestroyed(this GameObject go)
		{
			return go == null && !object.ReferenceEquals(go, null);
		}

		public static T CloneAndGetComponent<T>(this GameObject go) where T : Component
		{
			return go.CloneAndGetComponent(typeof(T)) as T;
		}

		public static Component CloneAndGetComponent(this GameObject go, Type type)
		{
			return ((GameObject)UnityEngine.Object.Instantiate(go)).GetComponent(type);
		}

		public static T GetOrAddComponent<T>(this GameObject go) where T : Component
		{
			return go.GetOrAddComponent(typeof(T)) as T;
		}

		public static Component GetOrAddComponent(this GameObject go, Type type)
		{
			Component component = go.GetComponent(type);
			return (!(component != null)) ? go.AddComponent(type) : component;
		}

		public static T[] GetComponentsOnlyInChildren<T>(this GameObject go) where T : Component
		{
			return go.GetComponentsOnlyInChildren<T>(includeInactive: false);
		}

		public static T[] GetComponentsOnlyInChildren<T>(this GameObject go, bool includeInactive) where T : Component
		{
			List<T> list = new List<T>();
			go.GetComponentsOnlyInChildren(includeInactive, list);
			return list.ToArray();
		}

		public static void GetComponentsOnlyInChildren<T>(this GameObject go, List<T> results) where T : Component
		{
			go.GetComponentsOnlyInChildren(includeInactive: false, results);
		}

		public static void GetComponentsOnlyInChildren<T>(this GameObject go, bool includeInactive, List<T> results) where T : Component
		{
			results.Clear();
			for (int i = 0; i < go.transform.childCount; i++)
			{
				Transform child = go.transform.GetChild(i);
				results.AddRange(child.GetComponentsInChildren<T>(includeInactive));
			}
		}

		public static void MapInChildren(this GameObject go, Action<GameObject> func)
		{
			Map(go, rootIncluded: true, includeInactive: false, func);
		}

		public static void MapInChildren(this GameObject go, bool includeInactive, Action<GameObject> func)
		{
			Map(go, rootIncluded: true, includeInactive, func);
		}

		public static void MapOnlyInChildren(this GameObject go, Action<GameObject> func)
		{
			Map(go, rootIncluded: false, includeInactive: false, func);
		}

		public static void MapOnlyInChildren(this GameObject go, bool includeInactive, Action<GameObject> func)
		{
			Map(go, rootIncluded: false, includeInactive, func);
		}

		public static void MapComponentsInChildren<T>(this GameObject go, Action<T> func) where T : Component
		{
			MapComponents(go, includeRoot: true, includeInactive: false, func);
		}

		public static void MapComponentsInChildren<T>(this GameObject go, bool includeInactive, Action<T> func) where T : Component
		{
			MapComponents(go, includeRoot: true, includeInactive, func);
		}

		public static void MapComponentsOnlyInChildren<T>(this GameObject go, Action<T> func) where T : Component
		{
			MapComponents(go, includeRoot: false, includeInactive: false, func);
		}

		public static void MapComponentsOnlyInChildren<T>(this GameObject go, bool includeInactive, Action<T> func) where T : Component
		{
			MapComponents(go, includeRoot: false, includeInactive, func);
		}

		public static void SetLayer(this GameObject go, int layer, bool containChild = true)
		{
			go.layer = layer;
			if (containChild)
			{
				for (int i = 0; i < go.transform.childCount; i++)
				{
					Transform child = go.transform.GetChild(i);
					child.gameObject.SetLayer(layer);
				}
			}
		}

		public static void SetLayer(this GameObject go, int layer, Predicate<GameObject> match, bool containChild = true)
		{
			if (match != null && match(go))
			{
				go.layer = layer;
			}
			if (containChild)
			{
				for (int i = 0; i < go.transform.childCount; i++)
				{
					Transform child = go.transform.GetChild(i);
					child.gameObject.SetLayer(layer, match);
				}
			}
		}

		private static void Map(GameObject go, bool rootIncluded, bool includeInactive, Action<GameObject> func)
		{
			MapComponents(go, rootIncluded, includeInactive, delegate(Transform tran)
			{
				func(tran.gameObject);
			});
		}

		private static void MapComponents<T>(GameObject go, bool includeRoot, bool includeInactive, Action<T> func) where T : Component
		{
			List<T> list = new List<T>();
			if (includeRoot)
			{
				go.GetComponentsInChildren(includeInactive, list);
			}
			else
			{
				go.GetComponentsOnlyInChildren(includeInactive, list);
			}
			list.Map(func);
		}
	}
}

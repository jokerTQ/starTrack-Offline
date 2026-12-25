using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Extension
{
	public static class ComponentExtension
	{
		public static T[] GetComponentsOnlyInChildren<T>(this Component com) where T : Component
		{
			return com.gameObject.GetComponentsOnlyInChildren<T>(includeInactive: false);
		}

		public static T[] GetComponentsOnlyInChildren<T>(this Component com, bool includeInactive) where T : Component
		{
			return com.gameObject.GetComponentsOnlyInChildren<T>(includeInactive);
		}

		public static void GetComponentsOnlyInChildren<T>(this Component com, List<T> results) where T : Component
		{
			com.gameObject.GetComponentsOnlyInChildren(results);
		}

		public static void GetComponentsOnlyInChildren<T>(this Component com, bool includeInactive, List<T> results) where T : Component
		{
			com.gameObject.GetComponentsOnlyInChildren(includeInactive, results);
		}

		public static void MapComponentsInChildren<T>(this Component com, Action<T> func) where T : Component
		{
			com.gameObject.MapComponentsInChildren(func);
		}

		public static void MapComponentsInChildren<T>(this Component com, bool includeInactive, Action<T> func) where T : Component
		{
			com.gameObject.MapComponentsInChildren(includeInactive, func);
		}

		public static void MapComponentsOnlyInChildren<T>(this Component com, Action<T> func) where T : Component
		{
			com.gameObject.MapComponentsOnlyInChildren(func);
		}

		public static void MapComponentsOnlyInChildren<T>(this Component com, bool includeInactive, Action<T> func) where T : Component
		{
			com.gameObject.MapComponentsOnlyInChildren(includeInactive, func);
		}
	}
}

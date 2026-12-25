using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Game.Core.Extension
{
	public static class IListExtension
	{
		public static void AddRange<T>(this IList<T> list, IList<T> objs)
		{
			for (int i = 0; i < objs.Count; i++)
			{
				list.Add(objs[i]);
			}
		}

		public static void Sort<T>(this IList<T> list)
		{
			ArrayList.Adapter((IList)list).Sort();
		}

		public static void Sort<T>(this IList<T> list, IComparer<T> comparer)
		{
			ArrayList.Adapter((IList)list).Sort((IComparer)comparer);
		}

		public static T[] ToArray<T>(this IList<T> list)
		{
			T[] array = new T[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		public static T[] ToCloneArray<T>(this IList<T> list) where T : ICloneable
		{
			T[] array = new T[list.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (T)list[i].Clone();
			}
			return array;
		}

		public static string ToString<T>(this IList<T> source, string separator = ",")
		{
			if (source == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < source.Count; i++)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(separator);
				}
				stringBuilder.AppendFormat("[{0}] {1}", i, source[i].ToString());
			}
			return stringBuilder.ToString();
		}
	}
}

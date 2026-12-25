using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core.Extension
{
	public static class IEnumerableExtension
	{
		public static void Map<T>(this IEnumerable<T> source, Action<T> func)
		{
			foreach (T item in source)
			{
				func(item);
			}
		}

		public static T RandomChoice<T>(this IEnumerable<T> source)
		{
			return source.RandomChoice(1).Single();
		}

		public static IEnumerable<T> RandomChoice<T>(this IEnumerable<T> source, int count)
		{
			return source.Shuffle().Take(count);
		}

		public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source)
		{
			List<T> list = source.ToList();
			UnityEngine.Random.seed = (int)Time.time + list.GetHashCode();
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				T value = list[i];
				int index = UnityEngine.Random.Range(i, count);
				list[i] = list[index];
				list[index] = value;
			}
			return list;
		}
	}
}

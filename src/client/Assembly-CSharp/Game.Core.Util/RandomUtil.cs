using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Util
{
	public static class RandomUtil
	{
		public static int[] RandomsRange(int min, int max, int count)
		{
			List<int> list = new List<int>();
			int[] array = new int[count];
			for (int i = min; i < max; i++)
			{
				list.Add(i);
			}
			for (int j = 0; j < count; j++)
			{
				int index = Random.Range(0, list.Count);
				array[j] = list[index];
				list.RemoveAt(index);
			}
			return array;
		}
	}
}

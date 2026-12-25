using System.Collections.Generic;

namespace MarsSDK.UjRandom
{
	public class ExtRandom<T>
	{
		public static bool SplitChance()
		{
			return Random.Randrange(0, 2) == 0;
		}

		public static bool Chance(int nProbabilityFactor, int nProbabilitySpace)
		{
			return (Random.Randrange(0, nProbabilitySpace) < nProbabilityFactor) ? true : false;
		}

		public static T Choice(T[] array)
		{
			return array[Random.Randrange(0, array.Length)];
		}

		public static T Choice(List<T> list)
		{
			return list[Random.Randrange(0, list.Count)];
		}

		public static T WeightedChoice(T[] array, int[] nWeights)
		{
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				num += nWeights[i];
			}
			int num2 = Random.Randrange(0, num);
			for (int j = 0; j < array.Length; j++)
			{
				if (num2 < nWeights[j])
				{
					num2 = j;
					break;
				}
				num2 -= nWeights[j];
			}
			return array[num2];
		}

		public static T WeightedChoice(List<T> list, int[] nWeights)
		{
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				num += nWeights[i];
			}
			int num2 = Random.Randrange(0, num);
			for (int j = 0; j < list.Count; j++)
			{
				if (num2 < nWeights[j])
				{
					num2 = j;
					break;
				}
				num2 -= nWeights[j];
			}
			return list[num2];
		}

		public static T[] Shuffle(T[] array)
		{
			T[] array2 = new T[array.Length];
			List<int> list = new List<int>(0);
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(i);
			}
			for (int j = 0; j < array.Length; j++)
			{
				int num = list[Random.Randrange(0, list.Count)];
				array2[j] = array[num];
				list.Remove(num);
			}
			return array2;
		}

		public static List<T> Shuffle(List<T> list)
		{
			List<T> list2 = new List<T>(0);
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				int index = Random.Randrange(0, list.Count);
				list2.Add(list[index]);
				list.RemoveAt(index);
			}
			return list2;
		}
	}
}

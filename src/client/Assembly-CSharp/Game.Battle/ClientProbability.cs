using UnityEngine;

namespace Game.Battle
{
	public class ClientProbability
	{
		public static bool Calculate(float chance)
		{
			float num = Random.Range(0f, 100f);
			if (chance >= num)
			{
				return true;
			}
			return false;
		}

		public static int CalculateIndex(params float[] chances)
		{
			float num = 0f;
			for (int i = 0; i < chances.Length; i++)
			{
				num += chances[i];
			}
			float num2 = Random.Range(0f, num);
			float num3 = 0f;
			for (int j = 0; j < chances.Length; j++)
			{
				num3 += chances[j];
				if (num3 >= num2)
				{
					return j;
				}
			}
			return chances.Length - 1;
		}

		public static float FloatValue(float range)
		{
			return Random.Range(0f - range, range + 0.01f);
		}
	}
}

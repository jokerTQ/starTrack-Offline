using System;

namespace MarsSDK.UjRandom
{
	public class Random
	{
		private static int _holdRand = (int)(Environment.TickCount % 2147483648u);

		private static int _Rand()
		{
			return ((_holdRand = _holdRand * 214013 + 2531011) >> 16) & 0x7FFF;
		}

		public static int Randint(int v)
		{
			if (v <= 0)
			{
				return 0;
			}
			return _Rand() % v;
		}

		public static int Randrange(int min, int max)
		{
			return min + Randint(max - min);
		}

		public static int GetRandom()
		{
			return _Rand() % 100;
		}
	}
}

using System;

namespace Game.Core.Util
{
	public static class MathUtil
	{
		private const int _DEFAULT_DECIMALS = 8;

		public static double SafeFloor(double v, int decimals = 8)
		{
			return Math.Floor(Math.Round(v, decimals));
		}

		public static int SafeFloorToInt(double v, int decimals = 8)
		{
			return (int)Math.Floor(Math.Round(v, decimals));
		}

		public static double SafeCiel(double v, int decimals = 8)
		{
			return Math.Ceiling(Math.Round(v, decimals));
		}

		public static int SafeCielToInt(double v, int decimals = 8)
		{
			return (int)Math.Ceiling(Math.Round(v, decimals));
		}
	}
}

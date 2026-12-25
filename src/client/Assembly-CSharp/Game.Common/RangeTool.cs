using System;
using TitanUtil;

namespace Game.Common
{
	public static class RangeTool
	{
		public static bool IsOverflow(int value, int maxValue)
		{
			if (value >= maxValue || value < 0)
			{
				return true;
			}
			return false;
		}

		public static bool IsOverflow(int x, int y, int maxValue)
		{
			return IsOverflow(x, maxValue) || IsOverflow(y, maxValue);
		}

		public static bool IsOverflow(Point value, Point maxValue)
		{
			try
			{
				if (value != null && maxValue != null)
				{
					return IsOverflow(value.x, maxValue.x) || IsOverflow(value.y, maxValue.y);
				}
				return true;
			}
			catch (Exception ex)
			{
				Log.Error("{0}", ex);
				return false;
			}
		}
	}
}

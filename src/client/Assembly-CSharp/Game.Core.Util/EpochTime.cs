using System;

namespace Game.Core.Util
{
	public static class EpochTime
	{
		public static double Current => (DateTime.UtcNow - CreateOriginTime()).TotalSeconds;

		public static DateTime ToDateTime(double epochTime)
		{
			return CreateOriginTime().AddSeconds(epochTime);
		}

		public static DateTime CreateOriginTime()
		{
			return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		}
	}
}

using System;
using TitanUtil;

namespace Game.Player.Session
{
	public static class ServerCompatibilityVerifier
	{
		public static VersionCompatibility Verify(string clientVersion, string serverVersion, string compatibility)
		{
			try
			{
				return Verify(new Version(clientVersion), new Version(serverVersion), new Version(compatibility));
			}
			catch (Exception ex)
			{
				Log.Error("Failed to verify server compatibility: '{0}'", ex.ToString());
				return VersionCompatibility.Error;
			}
		}

		private static VersionCompatibility Verify(Version clientVersion, Version serverVersion, Version compatibility)
		{
			if (clientVersion < compatibility)
			{
				return VersionCompatibility.TooLow;
			}
			if (clientVersion > serverVersion)
			{
				return VersionCompatibility.TooHigh;
			}
			return VersionCompatibility.OK;
		}
	}
}

using Game.Core.Util;

namespace Defines
{
	public static class GameSdkTypeUtil
	{
		public static bool IsUsingMars(GameSdkType gameSdkType)
		{
			return HasType(GameSdkType.UJMars | GameSdkType.IOS_Mars | GameSdkType.UJMarsOfficial, gameSdkType);
		}

		public static bool IsUsingBili(GameSdkType gameSdkType)
		{
			return HasType(GameSdkType.Bili | GameSdkType.ShareJoy | GameSdkType.UO | GameSdkType.BiliUO | GameSdkType.IOS_Bili, gameSdkType);
		}

		public static bool IsIos(GameSdkType sdkType)
		{
			return HasType(GameSdkType.IOS_Bili | GameSdkType.IOS_Mars, sdkType);
		}

		public static bool IsUsingMarsOfficial(GameSdkType sdkType)
		{
			return HasType(GameSdkType.UJMarsOfficial, sdkType);
		}

		public static bool HasType(GameSdkType values, GameSdkType flag)
		{
			return BitwiseFlagHelper.HasFlag((int)values, (int)flag);
		}
	}
}

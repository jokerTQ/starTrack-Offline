using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;

namespace Game.Common
{
	public static class PlatformDefine
	{
		public static PlatformsType Type
		{
			get
			{
				PlatformsType platformsType = GetPlatformsType();
				if (platformsType == PlatformsType.Psv)
				{
					return PlatformsType.Web;
				}
				return platformsType;
			}
		}

		private static PlatformsType GetPlatformsType()
		{
			if (GameRuntime.IsShuttingDown)
			{
				return PlatformsType.Web;
			}
			return SingletonBase<ConfigManager>.Instance.GetConfig<ConfigGeneral>().GamePlatformType;
		}
	}
}

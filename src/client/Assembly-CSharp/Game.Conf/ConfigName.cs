using Game.Core.Conf;

namespace Game.Conf
{
	public static class ConfigName
	{
		[Config(typeof(ConfigPanel))]
		public const string CONFIG_PANEL = "common/panel";

		[Config(typeof(ConfigDesign))]
		public const string CONFIG_DESIGN = "common/design";

		[Config(typeof(ConfigGeneral))]
		public const string CONFIG_GENERAL = "system/general";

		[Config(typeof(ConfigLogin))]
		public const string CONFIG_LOGIN = "system/login";

		[Config(typeof(ConfigPatch))]
		public const string CONFIG_PATCH = "system/patch";

		[Config(typeof(ConfigVersion))]
		public const string CONFIG_VERSION = "system/version";

		[Config(typeof(ConfigWebApis))]
		public const string CONFIG_WEB_APIS = "system/webapis";

		[Config(typeof(ConfigSdk))]
		public const string CONFIG_SDK = "system/sdk";
	}
}

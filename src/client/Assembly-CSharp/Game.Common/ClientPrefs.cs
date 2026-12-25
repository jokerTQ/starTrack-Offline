using Game.Res.Audio;
using Game.Res.Common;

namespace Game.Common
{
	public static class ClientPrefs
	{
		public static readonly AudioSetting AUDIO_SETTING = new AudioSetting();

		public static readonly QualitySetting QUALITY_SETTING = new QualitySetting();

		public static readonly RemoteSetting REMOTE_SETTING = new RemoteSetting();

		public static readonly DownloadVersionSetting DOWNLOAD_VERSION_SETTING = new DownloadVersionSetting();

		public static readonly CDevicesPolicy DEVICE_POLICY = new CDevicesPolicy(BR.OnPolicyWarn);

		public static readonly ReloginSetting RELOGIN_SETTING = new ReloginSetting();

		public static readonly SaveEnergySetting SAVE_ENERGY_SETTING = new SaveEnergySetting();

		public static readonly LangSetting LANG_SETTING = new LangSetting();

		public static readonly ServerSetting SERVER_SETTING = new ServerSetting();

		public static readonly AdaptSetting ADAPT_SETTING = new AdaptSetting();
	}
}

using Game.Common;

namespace Game.Res.Audio.Handler
{
	public class AudioBgmHandler : AudioTypeHandlerBase
	{
		public override string Root => "audio/bgm";

		public override int ChannelCount => 1;

		public override bool Loop => true;

		public override float Fade => 0.5f;

		public override float OnGetVolume()
		{
			return (!ClientPrefs.AUDIO_SETTING.BgmMuted) ? ClientPrefs.AUDIO_SETTING.BgmVolume : 0f;
		}
	}
}

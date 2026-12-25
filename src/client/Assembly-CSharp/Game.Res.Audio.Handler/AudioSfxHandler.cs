using Game.Common;

namespace Game.Res.Audio.Handler
{
	public class AudioSfxHandler : AudioTypeHandlerBase
	{
		public override string Root => "audio/sfx";

		public override int ChannelCount => 16;

		public override float Fade => 0.05f;

		public override float OnGetVolume()
		{
			return (!ClientPrefs.AUDIO_SETTING.SfxMuted) ? ClientPrefs.AUDIO_SETTING.SfxVolume : 0f;
		}

		public override void OnSetVolume(float v)
		{
			NGUITools.soundVolume = v;
		}
	}
}

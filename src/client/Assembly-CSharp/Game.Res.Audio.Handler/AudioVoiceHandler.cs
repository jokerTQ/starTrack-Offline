using Game.Common;

namespace Game.Res.Audio.Handler
{
	public class AudioVoiceHandler : AudioTypeHandlerBase
	{
		public override string Root => "audio/voice";

		public override int ChannelCount => 3;

		public override float Fade => 0.05f;

		public override float OnGetVolume()
		{
			return (!ClientPrefs.AUDIO_SETTING.VoiceMuted) ? ClientPrefs.AUDIO_SETTING.VoiceVolume : 0f;
		}
	}
}

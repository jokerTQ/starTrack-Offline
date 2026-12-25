using Game.Common;

namespace Game.Res.Audio.Handler
{
	public class AudioAmbientHandler : AudioTypeHandlerBase
	{
		public override string Root => "audio/ambient";

		public override int ChannelCount => 1;

		public override bool Loop => true;

		public override float Fade => 0.5f;

		public override float OnGetVolume()
		{
			return (!ClientPrefs.AUDIO_SETTING.AmbientMuted) ? ClientPrefs.AUDIO_SETTING.AmbientVolume : 0f;
		}
	}
}

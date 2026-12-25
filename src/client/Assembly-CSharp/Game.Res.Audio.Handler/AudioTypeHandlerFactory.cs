using System.Collections.Generic;

namespace Game.Res.Audio.Handler
{
	public static class AudioTypeHandlerFactory
	{
		private static readonly Dictionary<AudioType, AudioTypeHandlerBase> _lookup = new Dictionary<AudioType, AudioTypeHandlerBase>(AudioTypeComparer.CommInst)
		{
			{
				AudioType.None,
				new AudioNoneHandler()
			},
			{
				AudioType.Ambient,
				new AudioAmbientHandler()
			},
			{
				AudioType.Bgm,
				new AudioBgmHandler()
			},
			{
				AudioType.Sfx,
				new AudioSfxHandler()
			},
			{
				AudioType.Voice,
				new AudioVoiceHandler()
			}
		};

		public static AudioTypeHandlerBase Create(AudioType type)
		{
			return (!_lookup.ContainsKey(type)) ? new AudioNoneHandler() : _lookup[type];
		}
	}
}

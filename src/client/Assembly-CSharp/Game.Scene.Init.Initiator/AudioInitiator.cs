using System.Collections.Generic;
using Game.Common;
using MovementEffects;

namespace Game.Scene.Init.Initiator
{
	public sealed class AudioInitiator : InitiatorBase
	{
		public override E_InitErrLv ErrorLevel => E_InitErrLv.PASS;

		protected override IEnumerator<float> OnExecute()
		{
			if (!ClientPrefs.AUDIO_SETTING.HasAudioKey("BgmVolume"))
			{
				ClientPrefs.AUDIO_SETTING.BgmVolume = 0.5f;
			}
			yield return Timing.WaitForOneFrame;
		}
	}
}

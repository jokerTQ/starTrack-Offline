using System.Collections.Generic;
using Game.Core.Common;
using Game.Res.Audio;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class TweenAudio : UITweener
	{
		[SerializeField]
		private AudioClip _clip;

		[SerializeField]
		private Game.Res.Audio.AudioType _type;

		[SerializeField]
		private float _startTime;

		[SerializeField]
		private float _fade;

		[SerializeField]
		private bool _loop;

		[SerializeField]
		private bool _stopOnDisable;

		private AudioChannel _ch;

		private void OnEnable()
		{
			Timing.RunCoroutine(PlayAudio(), GetInstanceID());
		}

		private void OnDisable()
		{
			Timing.KillCoroutines(GetInstanceID());
			if (!GameRuntime.IsShuttingDown && _stopOnDisable)
			{
				StopAudio();
			}
		}

		protected override void OnUpdate(float factor, bool isFinished)
		{
		}

		private IEnumerator<float> PlayAudio()
		{
			yield return Timing.WaitForSeconds(delay);
			_ch = ((!(_clip != null)) ? null : BR.GAudioMgr.Play(_type, _clip, 0, _loop, _startTime, _fade));
		}

		private void StopAudio()
		{
			if (!(_ch == null) && _ch.PlayingCmd != null && !(_ch.PlayingCmd.Clip != _clip))
			{
				_ch.Stop(_fade);
			}
		}
	}
}

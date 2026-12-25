using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscAudioSnapshoter : BscSnapshoter<AudioSource>
	{
		private float _time;

		private bool _loop;

		private float _volume;

		private float _pitch;

		private bool _isPlaying;

		protected override void OnSnapshot(AudioSource target)
		{
			_time = target.time;
			_loop = target.loop;
			_volume = target.volume;
			_pitch = target.pitch;
			_isPlaying = target.isPlaying;
		}

		protected override void OnApply(AudioSource target)
		{
			target.time = _time;
			target.loop = _loop;
			target.volume = _volume;
			target.pitch = _pitch;
			if (_isPlaying)
			{
				target.Play();
			}
			else
			{
				target.Stop();
			}
		}
	}
}

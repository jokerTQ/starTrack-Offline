using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Res.Audio
{
	[RequireComponent(typeof(AudioSource))]
	public sealed class AudioChannel : MonoBehaviour
	{
		public enum FadeType
		{
			None,
			In,
			Out
		}

		public sealed class AudioChannelCmd : ICloneable
		{
			public AudioClip Clip { get; set; }

			public int Priority { get; set; }

			public bool Loop { get; set; }

			public float Time { get; set; }

			public FadeType FadeType { get; set; }

			public float FadeTime { get; set; }

			public float FadeIval { get; set; }

			public float FadeVolume { get; set; }

			public float FadeVolumeStart { get; set; }

			public float FadeVolumeEnd { get; set; }

			public Action OnStopped { get; set; }

			~AudioChannelCmd()
			{
				Clip = null;
				OnStopped = null;
			}

			public object Clone()
			{
				return MemberwiseClone();
			}
		}

		private AudioSource _source;

		private AudioChannelCmd _currCmd;

		private AudioChannelCmd _nextCmd;

		private float _volume;

		public AudioType Type { get; set; }

		public bool IsPlaying
		{
			get
			{
				if (IsRealPlaying)
				{
					return true;
				}
				if (_currCmd == null || _currCmd.FadeType == FadeType.Out)
				{
					return _nextCmd != null;
				}
				return false;
			}
		}

		public AudioChannelCmd PlayingCmd
		{
			get
			{
				if (_currCmd == null || _currCmd.FadeType == FadeType.Out)
				{
					return (_nextCmd == null) ? null : ((AudioChannelCmd)_nextCmd.Clone());
				}
				if (_source.isPlaying)
				{
					AudioChannelCmd audioChannelCmd = (AudioChannelCmd)_currCmd.Clone();
					audioChannelCmd.Time = _source.time;
					return audioChannelCmd;
				}
				return null;
			}
		}

		public float Volume
		{
			get
			{
				return _volume;
			}
			set
			{
				_volume = Mathf.Clamp01(value);
				Fade();
			}
		}

		private bool IsRealPlaying => _currCmd != null && _source.isPlaying;

		public void Play(AudioClip clip, int priority, bool loop, float time, float fade = 0f, Action onStopped = null)
		{
			Play(new AudioChannelCmd
			{
				Clip = clip,
				Priority = priority,
				Loop = loop,
				Time = time,
				FadeIval = fade,
				OnStopped = onStopped
			});
		}

		public void Play(AudioChannelCmd cmd)
		{
			if (CanPlay(cmd.Clip, cmd.Priority))
			{
				if (IsRealPlaying)
				{
					Stop(cmd.FadeIval);
				}
				cmd.FadeType = FadeType.In;
				cmd.FadeTime = 0f;
				cmd.FadeVolume = 0f;
				cmd.FadeVolumeStart = 0f;
				cmd.FadeVolumeEnd = 1f;
				_nextCmd = cmd;
			}
		}

		public void Stop(float fade = 0f)
		{
			if (_currCmd != null)
			{
				_currCmd.FadeType = FadeType.Out;
				_currCmd.FadeIval = fade;
				_currCmd.FadeTime = 0f;
				_currCmd.FadeVolumeStart = _currCmd.FadeVolume;
				_currCmd.FadeVolumeEnd = 0f;
			}
			_nextCmd = null;
		}

		private void Awake()
		{
			_source = GetComponent<AudioSource>();
			_source.playOnAwake = false;
		}

		private void Update()
		{
			if (!IsRealPlaying)
			{
				if (_currCmd != null)
				{
					_currCmd.OnStopped.SafeInvoke();
				}
				_currCmd = _nextCmd;
				_nextCmd = null;
				if (_currCmd != null)
				{
					_source.clip = _currCmd.Clip;
					_source.time = _currCmd.Time;
					_source.loop = _currCmd.Loop;
					_source.Play();
				}
			}
			if (IsRealPlaying)
			{
				Fade();
			}
		}

		private void OnDestroy()
		{
			_source = null;
		}

		private bool CanPlay(AudioClip clip, int priority)
		{
			if (clip == null)
			{
				return false;
			}
			if (_currCmd != null && priority > _currCmd.Priority && _currCmd.FadeType != FadeType.Out)
			{
				return false;
			}
			if (_nextCmd != null && priority > _nextCmd.Priority)
			{
				return false;
			}
			return true;
		}

		private void Fade()
		{
			AudioChannelCmd currCmd = _currCmd;
			if (currCmd == null)
			{
				_source.volume = _volume;
				return;
			}
			switch (currCmd.FadeType)
			{
			case FadeType.In:
			case FadeType.Out:
				Fade(currCmd);
				_source.volume = currCmd.FadeVolume * _volume;
				if (IsFaded(currCmd))
				{
					if (currCmd.FadeType == FadeType.Out)
					{
						_source.Stop();
					}
					currCmd.FadeType = FadeType.None;
				}
				break;
			default:
				_source.volume = _volume;
				break;
			}
		}

		private void Fade(AudioChannelCmd cmd)
		{
			if (cmd.FadeIval > 0f && !IsFaded(cmd))
			{
				cmd.FadeTime += Time.deltaTime;
				float t = cmd.FadeTime / cmd.FadeIval;
				cmd.FadeVolume = Mathf.Lerp(cmd.FadeVolumeStart, cmd.FadeVolumeEnd, t);
			}
		}

		private bool IsFaded(AudioChannelCmd cmd)
		{
			return cmd.FadeTime >= cmd.FadeIval;
		}
	}
}

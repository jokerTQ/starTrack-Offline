using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Res.Audio.Handler;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Audio
{
	public class AudioPlayCtrl : MonoBehaviour
	{
		[SerializeField]
		[NonEditableField]
		private AudioType _audioType;

		[NonEditableField]
		[SerializeField]
		private AudioClip[] _clips = new AudioClip[0];

		[SerializeField]
		private int _priority;

		[SerializeField]
		private bool _loop;

		[SerializeField]
		private float _time;

		[SerializeField]
		private float _fade;

		private Dictionary<string, AudioClip> _clipLookup;

		public AudioType AudioType
		{
			get
			{
				return _audioType;
			}
			set
			{
				if (_audioType != value)
				{
					_audioType = value;
					AudioTypeHandlerBase audioTypeHandlerBase = AudioTypeHandlerFactory.Create(value);
					Priority = audioTypeHandlerBase.Priority;
					Loop = audioTypeHandlerBase.Loop;
					Time = audioTypeHandlerBase.Time;
					Fade = audioTypeHandlerBase.Fade;
				}
			}
		}

		public AudioClip DefaultClip => (_clips.Length <= 0) ? null : _clips[0];

		public AudioClip[] Clips
		{
			get
			{
				return _clips;
			}
			set
			{
				_clips = value;
				InitClipLookup();
			}
		}

		public int Priority
		{
			get
			{
				return _priority;
			}
			set
			{
				_priority = value;
			}
		}

		public bool Loop
		{
			get
			{
				return _loop;
			}
			set
			{
				_loop = value;
			}
		}

		public float Time
		{
			get
			{
				return _time;
			}
			set
			{
				_time = value;
			}
		}

		public float Fade
		{
			get
			{
				return _fade;
			}
			set
			{
				_fade = value;
			}
		}

		public float Volume => BR.GAudioMgr.GetVolume(AudioType);

		public AudioChannel Play(Action onStopped = null)
		{
			return (!(DefaultClip != null)) ? null : Play(DefaultClip, onStopped);
		}

		public AudioChannel Play(string clipName, Action onStopped = null)
		{
			return (!HasClip(clipName)) ? null : Play(GetClip(clipName), onStopped);
		}

		public bool HasClip(string clipName)
		{
			return _clipLookup.ContainsKey(clipName);
		}

		public AudioClip GetClip(string clipName)
		{
			return _clipLookup[clipName];
		}

		private void Awake()
		{
			SingletonBase<AudioManager>.Touch();
		}

		private AudioChannel Play(AudioClip clip)
		{
			return BR.GAudioMgr.Play(AudioType, clip, Priority, Loop, Time, Fade);
		}

		private AudioChannel Play(AudioClip clip, Action onStopped)
		{
			if (GameRuntime.IsShuttingDown)
			{
				Log.Warn("[Harmless] Game is shutting down, but something still request to play audio. Ignore it.");
				return null;
			}
			return BR.GAudioMgr.Play(AudioType, clip, Priority, Loop, Time, Fade, onStopped);
		}

		private void InitClipLookup()
		{
			_clipLookup = new Dictionary<string, AudioClip>();
			for (int i = 0; i < _clips.Length; i++)
			{
				AudioClip audioClip = _clips[i];
				if (!(audioClip == null))
				{
					if (_clipLookup.ContainsKey(audioClip.name))
					{
						Log.Warn("Duplicate clip '{0}' detected", audioClip.name);
					}
					_clipLookup[audioClip.name] = audioClip;
				}
			}
		}
	}
}

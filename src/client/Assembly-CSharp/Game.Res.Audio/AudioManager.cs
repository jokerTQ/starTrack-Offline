using System;
using System.Collections.Generic;
using Game.Common;
using Game.Common.Setting;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Util;
using Game.Res.Audio.Handler;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Audio
{
	[RequireComponent(typeof(AudioListener))]
	public sealed class AudioManager : SingletonBase<AudioManager>
	{
		private Dictionary<AudioType, AudioChannel[]> _channels;

		private Dictionary<AudioType, int> _ignoreCounters;

		public AudioChannel Play(AudioType type, AudioClip clip, int priority, bool loop, float time, float fade = 0f, Action onStopped = null)
		{
			if (Ignore(type))
			{
				Log.Info("Ignore to play audio clip '{0}'", clip.name);
				return null;
			}
			AudioChannel audioChannel = PickChannel(type);
			if (audioChannel == null)
			{
				Log.Warn("No suitable '{0}' channel found for audio clip '{1}'", type, clip.name);
				return null;
			}
			audioChannel.Play(clip, priority, loop, time, fade, onStopped);
			return audioChannel;
		}

		public void Stop(float fade = 0f)
		{
			foreach (KeyValuePair<AudioType, AudioChannel[]> channel in _channels)
			{
				channel.Value.Map(delegate(AudioChannel ch)
				{
					ch.Stop(fade);
				});
			}
		}

		public void Stop(AudioType type, float fade = 0f)
		{
			if (_channels.ContainsKey(type))
			{
				_channels[type].Map(delegate(AudioChannel ch)
				{
					ch.Stop(fade);
				});
			}
		}

		public void Ignore(AudioType type, int count)
		{
			_ignoreCounters[type] = Mathf.Max(count, 0);
		}

		public bool HasChannel(AudioType type, int i)
		{
			return _channels.ContainsKey(type) && i >= 0 && i < GetChannelCount(type);
		}

		public AudioChannel GetChannel(AudioType type, int i)
		{
			return _channels[type][i];
		}

		public int GetChannelCount(AudioType type)
		{
			return _channels.ContainsKey(type) ? _channels[type].Length : 0;
		}

		public float GetMainVolume()
		{
			return AudioListener.volume;
		}

		public float GetVolume(AudioType type)
		{
			return AudioTypeHandlerFactory.Create(type).OnGetVolume();
		}

		public void SetMainVolume(float v)
		{
			AudioListener.volume = Mathf.Clamp01(v);
		}

		public void SetVolume(AudioType type, float v)
		{
			v = Mathf.Clamp01(v);
			AudioTypeHandlerFactory.Create(type).OnSetVolume(v);
			if (_channels.ContainsKey(type))
			{
				_channels[type].Map(delegate(AudioChannel ch)
				{
					ch.Volume = v;
				});
			}
		}

		private void Awake()
		{
			ClientPrefs.AUDIO_SETTING.Event.AddNotExistListener(0, OnVolumeChanged);
			InitChannels();
			InitVolumes();
			InitIgnoreCounters();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				ClientPrefs.AUDIO_SETTING.Event.RemoveExistListener(0, OnVolumeChanged);
			}
		}

		private void InitChannels()
		{
			_channels = new Dictionary<AudioType, AudioChannel[]>(AudioTypeComparer.CommInst);
			AudioType[] array = (AudioType[])Enum.GetValues(typeof(AudioType));
			foreach (AudioType audioType in array)
			{
				int channelCount = AudioTypeHandlerFactory.Create(audioType).ChannelCount;
				if (channelCount > 0)
				{
					_channels[audioType] = new AudioChannel[channelCount];
					GameObject gameObject = new GameObject(audioType.ToString());
					base.transform.AddChild(gameObject.transform, resetLocal: true);
					for (int j = 0; j < channelCount; j++)
					{
						AudioChannel audioChannel = GameObjectUtil.CreateAndAddComponent<AudioChannel>();
						gameObject.transform.AddChild(audioChannel.transform, resetLocal: true);
						audioChannel.name = $"{audioChannel.name}({audioType}{j})";
						audioChannel.Type = audioType;
						_channels[audioType][j] = audioChannel;
					}
				}
			}
		}

		private void InitVolumes()
		{
			SetMainVolume(1f);
			AudioType[] array = (AudioType[])Enum.GetValues(typeof(AudioType));
			for (int i = 0; i < array.Length; i++)
			{
				float volume = GetVolume(array[i]);
				SetVolume(array[i], volume);
			}
		}

		private void InitIgnoreCounters()
		{
			_ignoreCounters = new Dictionary<AudioType, int>(AudioTypeComparer.CommInst);
		}

		private bool Ignore(AudioType type)
		{
			if (!_ignoreCounters.ContainsKey(type))
			{
				_ignoreCounters[type] = 0;
			}
			int num = _ignoreCounters[type];
			if (num == 0)
			{
				return false;
			}
			_ignoreCounters[type] = Mathf.Max(num - 1, 0);
			return true;
		}

		private AudioChannel PickChannel(AudioType type)
		{
			AudioChannel result = null;
			if (_channels.ContainsKey(type) && _channels[type].Length > 0)
			{
				result = PickUnoccupiedChannel(type);
				result = ((!(result != null)) ? _channels[type].RandomChoice() : result);
			}
			return result;
		}

		private AudioChannel PickUnoccupiedChannel(AudioType type)
		{
			AudioChannel result = null;
			if (_channels.ContainsKey(type) && _channels[type].Length > 0)
			{
				for (int i = 0; i < _channels[type].Length; i++)
				{
					if (!_channels[type][i].IsPlaying)
					{
						result = _channels[type][i];
						break;
					}
				}
			}
			return result;
		}

		private void ResetVolume(AudioType type)
		{
			float v = Mathf.Clamp01(GetVolume(type));
			SetVolume(type, v);
		}

		private void OnVolumeChanged(SettingEvent e)
		{
			SettingChangedEventArgs settingChangedEventArgs = e.EventArgs as SettingChangedEventArgs;
			if (settingChangedEventArgs.Type == SettingType.AudioSetting)
			{
				if (settingChangedEventArgs.Key.Equals("BgmVolume") || settingChangedEventArgs.Key.Equals("BgmMuted"))
				{
					ResetVolume(AudioType.Bgm);
				}
				else if (settingChangedEventArgs.Key.Equals("SfxVolume") || settingChangedEventArgs.Key.Equals("SfxMuted"))
				{
					ResetVolume(AudioType.Sfx);
				}
				else if (settingChangedEventArgs.Key.Equals("VoiceVolume") || settingChangedEventArgs.Key.Equals("VoiceMuted"))
				{
					ResetVolume(AudioType.Voice);
				}
			}
		}
	}
}

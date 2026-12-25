using Game.Common.Setting;
using UnityEngine;

namespace Game.Res.Audio
{
	public sealed class AudioSetting : SettingBase
	{
		public const string KEY_AMBIENT_VOLUME = "AmbientVolume";

		public const string KEY_AMBIENT_MUTED = "AmbientMuted";

		public const string KEY_BGM_VOLUME = "BgmVolume";

		public const string KEY_BGM_MUTED = "BgmMuted";

		public const string KEY_SFX_VOLUME = "SfxVolume";

		public const string KEY_SFX_MUTED = "SfxMuted";

		public const string KEY_VOICE_VOLUME = "VoiceVolume";

		public const string KEY_VOICE_MUTED = "VoiceMuted";

		public const string KSY_AUDIO_MUTED = "AudioMuted";

		public float AmbientVolume
		{
			get
			{
				return GetVolume("AmbientVolume");
			}
			set
			{
				SetVolume("AmbientVolume", value);
			}
		}

		public bool AudioMuted
		{
			get
			{
				return GetMuted("AudioMuted");
			}
			set
			{
				SetMuted("AudioMuted", value);
			}
		}

		public bool AmbientMuted
		{
			get
			{
				return GetMuted("AmbientMuted");
			}
			set
			{
				SetMuted("AmbientMuted", value);
			}
		}

		public float BgmVolume
		{
			get
			{
				return GetVolume("BgmVolume");
			}
			set
			{
				SetVolume("BgmVolume", value);
			}
		}

		public bool BgmMuted
		{
			get
			{
				return GetMuted("BgmMuted");
			}
			set
			{
				SetMuted("BgmMuted", value);
			}
		}

		public float SfxVolume
		{
			get
			{
				return GetVolume("SfxVolume");
			}
			set
			{
				SetVolume("SfxVolume", value);
			}
		}

		public bool SfxMuted
		{
			get
			{
				return GetMuted("SfxMuted");
			}
			set
			{
				SetMuted("SfxMuted", value);
			}
		}

		public float VoiceVolume
		{
			get
			{
				return GetVolume("VoiceVolume");
			}
			set
			{
				SetVolume("VoiceVolume", value);
			}
		}

		public bool VoiceMuted
		{
			get
			{
				return GetMuted("VoiceMuted");
			}
			set
			{
				SetMuted("VoiceMuted", value);
			}
		}

		public override SettingType GetSettingType()
		{
			return SettingType.AudioSetting;
		}

		public bool HasAudioKey(string key)
		{
			return HasKey(key);
		}

		private float GetVolume(string k)
		{
			return (!HasKey(k)) ? 1f : Mathf.Clamp01(GetFloatValue(k));
		}

		private bool GetMuted(string k)
		{
			return HasKey(k) && GetBoolValue(k);
		}

		private void SetVolume(string k, float v)
		{
			SetFloatValue(k, v, GetSettingType());
		}

		private void SetMuted(string k, bool v)
		{
			SetBoolValue(k, v, GetSettingType());
		}
	}
}

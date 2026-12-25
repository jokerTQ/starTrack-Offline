using System;
using Game.Core.Event;
using UnityEngine;

namespace Game.Common.Setting
{
	public abstract class SettingBase
	{
		public EventDispatcher<SettingEvent> Event { get; private set; }

		public SettingBase()
		{
			Event = new EventDispatcher<SettingEvent>();
		}

		protected void SetFloatValue(string key, float value, SettingType type)
		{
			if (GetFloatValue(key) != value)
			{
				PlayerPrefs.SetFloat(key, value);
				SettingChangedEventArgs settingChangedEventArgs = new SettingChangedEventArgs();
				settingChangedEventArgs.Type = type;
				settingChangedEventArgs.Key = key;
				Event.Dispatch(0, new SettingEvent(settingChangedEventArgs));
			}
		}

		protected void SetIntValue(string key, int value, SettingType type)
		{
			if (GetIntValue(key) != value)
			{
				PlayerPrefs.SetInt(key, value);
				SettingChangedEventArgs settingChangedEventArgs = new SettingChangedEventArgs();
				settingChangedEventArgs.Type = type;
				settingChangedEventArgs.Key = key;
				Event.Dispatch(0, new SettingEvent(settingChangedEventArgs));
			}
		}

		protected void SetStringValue(string key, string value, SettingType type)
		{
			if (!GetStringValue(key).Equals(value))
			{
				PlayerPrefs.SetString(key, value);
				SettingChangedEventArgs settingChangedEventArgs = new SettingChangedEventArgs();
				settingChangedEventArgs.Type = type;
				settingChangedEventArgs.Key = key;
				Event.Dispatch(0, new SettingEvent(settingChangedEventArgs));
			}
		}

		protected void SetBoolValue(string key, bool value, SettingType type)
		{
			if (GetBoolValue(key) != value)
			{
				PlayerPrefs.SetInt(key, Convert.ToInt32(value));
				SettingChangedEventArgs settingChangedEventArgs = new SettingChangedEventArgs();
				settingChangedEventArgs.Type = type;
				settingChangedEventArgs.Key = key;
				Event.Dispatch(0, new SettingEvent(settingChangedEventArgs));
			}
		}

		protected float GetFloatValue(string key)
		{
			if (PlayerPrefs.HasKey(key))
			{
				return PlayerPrefs.GetFloat(key);
			}
			return 0f;
		}

		protected int GetIntValue(string key)
		{
			if (PlayerPrefs.HasKey(key))
			{
				return PlayerPrefs.GetInt(key);
			}
			return 0;
		}

		protected string GetStringValue(string key)
		{
			if (PlayerPrefs.HasKey(key))
			{
				return PlayerPrefs.GetString(key);
			}
			return string.Empty;
		}

		protected bool GetBoolValue(string key)
		{
			if (PlayerPrefs.HasKey(key))
			{
				int @int = PlayerPrefs.GetInt(key);
				return Convert.ToBoolean(@int);
			}
			return false;
		}

		protected bool HasKey(string key)
		{
			return PlayerPrefs.HasKey(key);
		}

		protected void DeleteKey(string key)
		{
			PlayerPrefs.DeleteKey(key);
		}

		public abstract SettingType GetSettingType();
	}
}

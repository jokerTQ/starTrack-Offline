using System;
using Game.Common.Setting;
using UnityEngine;

namespace Game.Res.Common
{
	public sealed class SaveEnergySetting : SettingBase
	{
		private const string _KEY_SAVE_ENERGY = "SaveEnergy";

		private const float _SAVE_ENERGY_MODE_BRIGHTNESS = 0.15f;

		private const int _SAVE_ENERGY_MODE_FRAME = 30;

		private float _defaultIosBrightness = 1f;

		public bool SaveEnergy
		{
			get
			{
				return GetSaveEnergy("SaveEnergy");
			}
			set
			{
				SetSaveEnergy("SaveEnergy", value);
			}
		}

		public override SettingType GetSettingType()
		{
			return SettingType.SaveEnergySetting;
		}

		public void SetSaveEnergyMode(bool active)
		{
			if (active)
			{
				SetFrameRate(30);
				return;
			}
			SetBrightnessTo(-1f);
			SetFrameRate(60);
		}

		public void SetDefaultIosBrightness()
		{
		}

		public void SetBrightnessTo(float brightness)
		{
		}

		public void SetFrameRate(int value)
		{
			Application.targetFrameRate = value;
			BR.OnChangeTargetFPS(value);
		}

		private bool GetSaveEnergy(string k)
		{
			if (PlayerPrefs.HasKey(k))
			{
				int @int = PlayerPrefs.GetInt(k);
				return Convert.ToBoolean(@int);
			}
			PlayerPrefs.SetInt(k, 0);
			return false;
		}

		private void SetSaveEnergy(string k, bool v)
		{
			SetBoolValue(k, v, GetSettingType());
			PlayerPrefs.Save();
		}
	}
}

using Game.Common.Setting;
using UnityEngine;

namespace Game.Res.Common
{
	public sealed class QualitySetting : SettingBase
	{
		private const int _FASTEST = 0;

		private const int _FAST = 1;

		private const int _SIMPLE = 2;

		private const int _PERFORMANCE = 0;

		private const int _BALANCE = 1;

		private const int _QUALITY = 2;

		public const string KEY_QUALITY_LEVEL = "QualityLevel";

		private int[] qtable = new int[3] { 0, 1, 2 };

		private float _quality_level = -1f;

		public float QualityLevel
		{
			get
			{
				if (Mathf.Approximately(_quality_level, -1f))
				{
					_quality_level = _load_QualityLevel("QualityLevel");
				}
				return _quality_level;
			}
			set
			{
				if (_quality_level != value)
				{
					_save_QualityLevel("QualityLevel", value);
					_quality_level = value;
				}
			}
		}

		public static int GToGameQualityLevel(float fValue)
		{
			return (!(fValue < 0.3f)) ? ((!(fValue > 0.5f)) ? 1 : 2) : 0;
		}

		public override SettingType GetSettingType()
		{
			return SettingType.QualitySetting;
		}

		public void InitQualityLevel()
		{
			float fValue = _load_QualityLevel("QualityLevel");
			int num = GToGameQualityLevel(fValue);
			int qualityLevel = qtable[num];
			QualitySettings.SetQualityLevel(qualityLevel);
		}

		public bool QualityUseHighModel()
		{
			return QualityLevel > 0.99f || BR.GHighModelCloudTest;
		}

		private float _load_QualityLevel(string k)
		{
			return (!HasKey(k)) ? 0.66f : GetFloatValue(k);
		}

		private void _save_QualityLevel(string k, float v)
		{
			SetFloatValue(k, v, GetSettingType());
			PlayerPrefs.Save();
		}
	}
}

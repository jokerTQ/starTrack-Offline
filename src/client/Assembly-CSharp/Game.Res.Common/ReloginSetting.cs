using Game.Common.Setting;
using UnityEngine;

namespace Game.Res.Common
{
	public sealed class ReloginSetting : SettingBase
	{
		public const string KEY_RELOGIN_DATA = "ReLoginData";

		public override SettingType GetSettingType()
		{
			return SettingType.ReloginSetting;
		}

		public void GetBiliLoginData()
		{
		}

		public void SetCyLoginData(string v)
		{
			SetStringValue("ReLoginData", v, GetSettingType());
			PlayerPrefs.Save();
		}
	}
}

using Game.Common.Setting;

namespace Game.Res.Common
{
	public class AdaptSetting : SettingBase
	{
		public const string KEY_ADAPT_RATIO = "adaptRatio";

		public const string KEY_ADAPT_EBABLE = "adaptEnable";

		public float AdaptRatio
		{
			get
			{
				return GetAdaptRatio("adaptRatio");
			}
			set
			{
				SetAdaptRatio("adaptRatio", value);
			}
		}

		public bool AdaptEnable
		{
			get
			{
				return GetAdaptEnable("adaptEnable");
			}
			set
			{
				SetAdaptEnable("adaptEnable", value);
			}
		}

		public override SettingType GetSettingType()
		{
			return SettingType.AdaptSetting;
		}

		private float GetAdaptRatio(string k)
		{
			return (!HasKey(k)) ? 0.9f : GetFloatValue(k);
		}

		private void SetAdaptRatio(string k, float v)
		{
			SetFloatValue(k, v, GetSettingType());
		}

		private bool GetAdaptEnable(string k)
		{
			return HasKey(k) && GetBoolValue(k);
		}

		private void SetAdaptEnable(string k, bool v)
		{
			SetBoolValue(k, v, GetSettingType());
		}
	}
}

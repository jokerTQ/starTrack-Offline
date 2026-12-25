using Game.Common.Setting;

namespace Game.Res.Audio
{
	public sealed class RemoteSetting : SettingBase
	{
		public const string KEY_REMOTE = "Remote";

		public bool Remote
		{
			get
			{
				return GetRemote("Remote");
			}
			set
			{
				SetRemote("Remote", value);
			}
		}

		public override SettingType GetSettingType()
		{
			return SettingType.RemoteSetting;
		}

		private bool GetRemote(string k)
		{
			return !HasKey(k) || GetBoolValue(k);
		}

		private void SetRemote(string k, bool v)
		{
			SetBoolValue(k, v, GetSettingType());
		}
	}
}

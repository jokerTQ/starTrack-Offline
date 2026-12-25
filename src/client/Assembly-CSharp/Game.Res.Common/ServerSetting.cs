using Game.Common.Setting;

namespace Game.Res.Common
{
	public sealed class ServerSetting : SettingBase
	{
		public const string KEY_LAST_SERVER_ID = "last_sID";

		public int LastServerID => GetLastServerID("last_sID");

		public override SettingType GetSettingType()
		{
			return SettingType.ServerSetting;
		}

		internal void WebUrlSetSelectedServerID(int iSeleID)
		{
			SetLastServerID("last_sID", iSeleID);
		}

		private int GetLastServerID(string k)
		{
			return (!HasKey(k)) ? (-1) : GetIntValue(k);
		}

		private void SetLastServerID(string k, int v)
		{
			SetIntValue(k, v, GetSettingType());
		}
	}
}

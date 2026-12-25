using System;

namespace Game.Common
{
	public class UnitSetting
	{
		public int unitUid;

		public int msgId;

		public Action<UnitSettingOption[]> cb;

		public UnitSettingOption[] args;

		public string text;

		public bool HasArgs(int index = 0)
		{
			return args != null && args.Length > index;
		}
	}
}

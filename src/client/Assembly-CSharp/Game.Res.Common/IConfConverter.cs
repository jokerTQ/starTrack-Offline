using System;

namespace Game.Res.Common
{
	public interface IConfConverter
	{
		Type GetSettingType();

		void Convert(BaseGameConf target);
	}
}
